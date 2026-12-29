using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Gerenciador_de_Emprestimos.Navegacao
{
    /// <summary>
    /// Único lugar do sistema que abre, troca e descarta as telas do painel principal.
    /// Mostra uma tela por vez, com a tela de início sempre visível em segundo plano até o logoff.
    /// </summary>
    internal class Navegador
    {
        private const int WM_SETREDRAW = 0x000B;

        // Telas que já estão saindo do painel, consultadas por EstaFechando
        private static readonly ConditionalWeakTable<Form, object> _telasFechando = new();

        private readonly Panel _area;
        private Form? _inicio;
        private Form? _atual;
        private MolduraTela? _moldura;
        private Action? _aoFechar;

        public Navegador(Panel area)
        {
            _area = area;
            _area.Resize += (s, e) => CentralizarMoldura();
        }

        /// <summary>
        /// Indica que nenhuma tela está aberta por cima da tela de início.
        /// </summary>
        public bool NoInicio => _atual == null;

        /// <summary>
        /// Indica que a tela está saindo do painel ou já foi descartada.
        /// Eventos demorados, como a busca de CEP, consultam isto antes de mexer nos campos.
        /// </summary>
        public static bool EstaFechando(Form tela) =>
            tela.IsDisposed || tela.Disposing || _telasFechando.TryGetValue(tela, out _);

        /// <summary>
        /// Abre a tela no painel e descarta a anterior. Se ela já estiver aberta, apenas devolve o foco.
        /// </summary>
        /// <param name="preparar">Carrega os dados antes de a tela aparecer. Se falhar, a tela anterior continua aberta.</param>
        /// <param name="aoFechar">Executado quando a tela sai do painel.</param>
        public void Abrir<T>(Action<T>? preparar = null, Action? aoFechar = null, bool comTitulo = true) where T : Form, new()
        {
            if (_atual is T)
            {
                Focar(_atual);
                return;
            }

            if (!PodeSair())
                return;

            var tela = new T();

            try
            {
                preparar?.Invoke(tela);
            }
            catch
            {
                tela.Dispose();
                throw;
            }

            Action? aoFecharAnterior = _aoFechar;

            SemPiscar(() =>
            {
                DescartarAtual();
                Mostrar(tela, comTitulo);
                _aoFechar = aoFechar;
            });

            aoFecharAnterior?.Invoke();
            Focar(tela);
            _moldura?.RolarParaOInicio(); // O foco pode rolar uma tela que não cabe inteira no painel
        }

        /// <summary>
        /// Define a tela que ocupa o painel quando nenhuma outra está aberta.
        /// </summary>
        public void DefinirInicio(Form tela)
        {
            _inicio?.Dispose();
            _inicio = tela;

            Embutir(tela);
            tela.Dock = DockStyle.Fill;
            _area.Controls.Add(tela);

            if (_atual == null)
                MostrarInicio();
        }

        /// <summary>
        /// Fecha tudo, inclusive a tela de início, sem pedir confirmação. Usado no logoff.
        /// </summary>
        public void FecharTudo()
        {
            SemPiscar(() =>
            {
                _aoFechar = null;
                DescartarAtual();

                if (_inicio != null)
                {
                    _area.Controls.Remove(_inicio);
                    _inicio.Dispose();
                    _inicio = null;
                }
            });
        }

        /// <summary>
        /// Pede confirmação se a tela atual tiver dados que ainda não foram salvos.
        /// </summary>
        public bool PodeSair()
        {
            if (_atual is not ITelaComEdicao { EdicaoEmAndamento: true })
                return true;

            var resposta = MessageBox.Show(
                $"Há dados não salvos na tela \"{_atual.Text.Trim()}\".\n\nDeseja sair mesmo assim?",
                "Dados não salvos", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            return resposta == DialogResult.Yes;
        }

        private static void Embutir(Form tela)
        {
            // Trocar a borda pode alterar o tamanho, então a área útil é guardada e devolvida
            Size areaUtil = tela.ClientSize;

            // Em monitores baixos o Windows corta a altura das janelas maiores que ele. Dentro do painel não há
            // esse limite, então a altura volta a mostrar todos os campos
            int fimDosCampos = tela.Controls.Cast<Control>().Select(c => c.Bottom).DefaultIfEmpty().Max();
            if (fimDosCampos > areaUtil.Height)
                areaUtil.Height = fimDosCampos + tela.LogicalToDeviceUnits(8);

            tela.TopMost = false;
            tela.TopLevel = false;
            tela.FormBorderStyle = FormBorderStyle.None;
            tela.ClientSize = areaUtil;
        }

        private void Mostrar(Form tela, bool comTitulo)
        {
            Embutir(tela);

            _atual = tela;
            _moldura = new MolduraTela(tela, comTitulo);
            _moldura.FecharClicado += (s, e) =>
            {
                if (PodeSair())
                    tela.Close();
            };
            tela.FormClosing += Tela_FormClosing;
            tela.FormClosed += Tela_FormClosed;

            LiberarInicio(false);
            _area.Controls.Add(_moldura);
            _moldura.BringToFront();
            CentralizarMoldura();
            tela.Show();

            // O tamanho pode mudar ao abrir ou quando a escala do Windows muda
            tela.SizeChanged += (s, e) => CentralizarMoldura();
            CentralizarMoldura();
        }

        private void MostrarInicio()
        {
            if (_inicio == null)
                return;

            _inicio.Show();
            LiberarInicio(true);
            Focar(_inicio);
        }

        // Com o desenho suspenso o Windows recusa o foco, então ele é pedido de novo direto para o campo
        private static void Focar(Form tela)
        {
            tela.Focus();

            if (tela.ActiveControl == null)
                tela.SelectNextControl(null, true, true, true, false);
            else
                tela.ActiveControl.Focus();
        }

        // Troca de tela: sai a atual sem voltar para o início
        private void DescartarAtual()
        {
            if (_atual == null || _moldura == null)
                return;

            Form tela = _atual;
            MolduraTela moldura = _moldura;

            tela.FormClosing -= Tela_FormClosing;
            tela.FormClosed -= Tela_FormClosed;
            _atual = null;
            _moldura = null;

            _telasFechando.AddOrUpdate(tela, tela);
            _area.Controls.Remove(moldura);
            moldura.Dispose(); // Descarta também a tela, que está dentro dela
        }

        private void Tela_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!e.Cancel && sender is Form tela)
                _telasFechando.AddOrUpdate(tela, tela);
        }

        // A própria tela se fechou, pelo X da faixa ou por um botão dela
        private void Tela_FormClosed(object? sender, FormClosedEventArgs e)
        {
            MolduraTela? moldura = _moldura;
            Action? aoFechar = _aoFechar;

            _atual = null;
            _moldura = null;
            _aoFechar = null;

            SemPiscar(() =>
            {
                moldura?.Hide();
                MostrarInicio();
            });

            if (_inicio != null)
                Focar(_inicio);

            // A tela ainda está terminando de fechar, então a moldura só é descartada depois
            if (moldura != null)
                _area.BeginInvoke(moldura.Dispose);

            aoFechar?.Invoke();
        }

        private void CentralizarMoldura()
        {
            // Minimizada, a janela informa tamanho zero
            if (_area.ClientSize.Width > 0 && _area.ClientSize.Height > 0)
                _moldura?.CentralizarEm(_area.ClientSize);
        }

        // Com uma tela aberta, a de início aparece atrás dela mas não responde a cliques, como acontecia
        // com as janelas. Usa a função do Windows porque Enabled = false deixaria os botões cinza
        private void LiberarInicio(bool liberar)
        {
            if (_inicio is { IsHandleCreated: true })
                EnableWindow(_inicio.Handle, liberar);
        }

        // Suspende o desenho do painel durante a troca e redesenha uma única vez no final
        private void SemPiscar(Action troca)
        {
            if (!_area.IsHandleCreated || !_area.Visible)
            {
                troca();
                return;
            }

            SendMessage(_area.Handle, WM_SETREDRAW, 0, 0);

            try
            {
                troca();
            }
            finally
            {
                SendMessage(_area.Handle, WM_SETREDRAW, 1, 0);
                _area.Refresh();
            }
        }

        [DllImport("user32.dll")]
        private static extern bool EnableWindow(nint janela, bool habilitar);

        [DllImport("user32.dll")]
        private static extern nint SendMessage(nint janela, int mensagem, nint wParam, nint lParam);
    }
}
