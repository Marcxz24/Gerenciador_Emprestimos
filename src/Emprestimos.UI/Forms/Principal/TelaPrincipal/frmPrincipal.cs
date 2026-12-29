using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Security;
using Gerenciador_de_Emprestimos.Forms;
using Gerenciador_de_Emprestimos.Navegacao;
using Gerenciador_de_Emprestimos.Utils;

namespace Gerenciador_de_Emprestimos
{
    // Janela única do sistema. Tem o menu, o rodapé e o painel onde o login e todas as telas são abertos
    public partial class frmPrincipal : Form
    {
        private readonly Navegador _navegador;
        private frmTelaIncial? _telaInicio;

        public frmPrincipal()
        {
            InitializeComponent();

            _navegador = new Navegador(pnlAreaTrabalho);

            ConfigurarMenus(false); // Inicia com os menus bloqueados
            AbrirLogin();
        }

        // --- SESSÃO: Login e Logoff ---

        private void AbrirLogin()
        {
            _navegador.Abrir<frmLoginFuncionario>(login => login.LoginConcluido += EntrarNoSistema, comTitulo: false);
        }

        // --- MÉTODO: Chamado pela tela de login quando o usuário e a senha estão corretos ---
        private void EntrarNoSistema()
        {
            _telaInicio = new frmTelaIncial();
            _telaInicio.PagamentoSolicitado += AbrirPagamento;
            _navegador.DefinirInicio(_telaInicio); // Aparece assim que o login se fechar

            toolStriCodUsuarioLogado.Text = $"Código: {Sessao.CodigoFuncionarioLogado}";
            statusLabelUsername.Text = $"Nome de Usuário: {Sessao.NomeFuncionarioLogado}";
            ConfigurarMenus(true);
        }

        // --- MÉTODO: Pede confirmação e só faz o logoff se a resposta for "Sim" ---
        private void SolicitarLogoff()
        {
            var resultado = MessageBox.Show("Deseja realmente fazer logoff do sistema?\nAs tarefas não concluídas serão interrompidas.", "Confirmação de Logoff", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                RealizarLogoff();
            }
        }

        // --- MÉTODO: Fecha todas as telas, encerra a sessão e volta para o login ---
        private void RealizarLogoff()
        {
            _navegador.FecharTudo();
            _telaInicio = null;
            Sessao.Encerrar(); // Remove o funcionário e os privilégios da sessão

            toolStriCodUsuarioLogado.Text = "";
            statusLabelUsername.Text = "";
            ConfigurarMenus(false);
            AbrirLogin();
        }

        // --- MÉTODO: Mostra só os menus que o funcionário logado pode usar ---
        private void ConfigurarMenus(bool logado)
        {
            // Cada item aparece somente com o privilégio da tela que ele abre
            MostrarSePermitido<frmCadastroCliente>(MenuStripCadastroCliente);
            MostrarSePermitido<frmCadastroClientePJ>(pessoaJurídicaCNPJToolStripMenuItem);
            MostrarSePermitido<frmCadastroFuncionario>(funcionárioToolStripMenuItem);
            MostrarSePermitido<frmCadastroMensagemCobranca>(mensagemWhatsAppToolStripMenuItem);
            MostrarSePermitido<frmNovosEmprestimos>(MenuStripNovosEmprestimos);
            MostrarSePermitido<frmPagamentoEmprestimo>(pagamentoDeParcelaToolStripMenuItem);
            MostrarSePermitido<frmEstornarPagamento>(estornarPagamentoCTRLEToolStripMenuItem);
            MostrarSePermitido<frmCobrancaWhatsApp>(cobrançaToolStripMenuItem);
            MostrarSePermitido<frmVisualizarEmprestimos>(MenuStripRelatoriosVisuEmprestimos);
            MostrarSePermitido<frmConsultarParcelas>(visualizarParcelasToolStripMenuItem);

            // O backup não tem privilégio próprio: aparece para quem gerencia os funcionários
            MostrarSePermitido<frmCadastroFuncionario>(backUpDoBancoDeDadosToolStripMenuItem);

            // Um menu sem nenhum item liberado também some
            OcultarSeVazio(MenuStripCadastro);
            OcultarSeVazio(MenuStripFinanceiro);
            OcultarSeVazio(funçõesOperacionaisToolStripMenuItem);
            OcultarSeVazio(MenuStripRelatorios);

            // Não dependem de privilégio, só do login
            ajudaToolStripMenuItem.Available = logado;
            logoffToolStripMenuItem.Available = logado;
            loginToolStripMenuItem.Available = !logado; // Só aparece se NÃO estiver logado
        }

        // Sem ninguém logado não há privilégios carregados, então o item fica oculto
        private static void MostrarSePermitido<T>(ToolStripMenuItem item) where T : Form
        {
            item.Available = ControleAcesso.PodeAcessar(typeof(T).Name);
        }

        // Começa pelos submenus. Visible e HasDropDownItems não servem aqui: ignoram itens de menus fechados ou ocultos
        private static void OcultarSeVazio(ToolStripMenuItem menu)
        {
            foreach (ToolStripMenuItem submenu in menu.DropDownItems.OfType<ToolStripMenuItem>().Where(item => item.DropDownItems.Count > 0))
            {
                OcultarSeVazio(submenu);
            }

            menu.Available = menu.DropDownItems.Cast<ToolStripItem>().Any(item => item.Available);
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e) => AbrirLogin();

        private void logoffToolStripMenuItem_Click(object sender, EventArgs e) => SolicitarLogoff();

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void frmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Não impede o desligamento do Windows, só o fechamento feito pelo usuário
            if (e.CloseReason == CloseReason.UserClosing && !_navegador.PodeSair())
            {
                e.Cancel = true;
            }
        }

        // --- NAVEGAÇÃO: Todas as telas do menu passam por aqui ---

        // O nome da classe da tela é o mesmo cadastrado na tabela telas_sistema
        private void AbrirTela<T>(Action<T>? preparar = null, Action? aoFechar = null) where T : Form, new()
        {
            if (!ControleAcesso.PodeAcessar(typeof(T).Name))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            _navegador.Abrir(preparar, aoFechar);
        }

        // --- MÉTODO: Abre o pagamento do empréstimo escolhido na lista e atualiza a lista ao voltar ---
        private void AbrirPagamento(int codigoEmprestimo)
        {
            AbrirTela<frmPagamentoEmprestimo>(
                tela =>
                {
                    tela.codigoEmprestimo = codigoEmprestimo;
                    tela.CarregarDadosParcela(codigoEmprestimo);
                },
                () => _telaInicio?.AtualizarLista());
        }

        private void clienteToolStripMenuItem1_Click(object sender, EventArgs e) => AbrirTela<frmCadastroCliente>();

        private void pessoaJurídicaCNPJToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmCadastroClientePJ>();

        private void funcionárioToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmCadastroFuncionario>();

        private void mensagemWhatsAppToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmCadastroMensagemCobranca>();

        private void novosEmprestimosToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmNovosEmprestimos>();

        private void pagamentoDeParcelaToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmPagamentoEmprestimo>();

        private void estornarPagamentoCTRLEToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmEstornarPagamento>();

        private void cobrançaToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmCobrancaWhatsApp>();

        private void visualizarEmprestimosToolStripMenuItem1_Click(object sender, EventArgs e) => AbrirTela<frmVisualizarEmprestimos>();

        private void visualizarParcelasToolStripMenuItem_Click(object sender, EventArgs e) => AbrirTela<frmConsultarParcelas>();

        // A tela Sobre não exige privilégio
        private void sobreToolStripMenuItem_Click(object sender, EventArgs e) => _navegador.Abrir<frmSobreEmpresa>();

        // --- EVENTO: Suporte Técnico ---
        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Servicos.Obter<ISuporteService>().AbrirChatWhatsApp(); // Abre o link externo de suporte
        }

        private void backUpDoBancoDeDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show(
                "Você realmente deseja realizar o BackUp do Banco de Dados?",
                "Atenção!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );

            if (resposta == DialogResult.Yes)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Backup SQL|*.sql";
                sfd.FileName = $"backup_emprestimos_{DateTime.Now:yyyyMMdd_HHmmss}.sql";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    IBackupService serviceBkp = Servicos.Obter<IBackupService>();

                    bool backupRealizado = false;

                    try
                    {
                        backupRealizado = serviceBkp.RealizarBackup(sfd.FileName);
                    }
                    catch (ErroOperacaoException ex)
                    {
                        Funcoes.MensagemWarning(ex.Message);
                        return;
                    }

                    if (backupRealizado)
                    {
                        Funcoes.MensagemInformation("BackUp Realizado com Sucesso!");
                    }
                    else
                    {
                        Funcoes.MensagemErro("Ocorreu um erro ao realizar o backup. Verifique as permissões de acesso ao local selecionado e tente novamente.");
                    }
                }
            }
        }

        // --- ATALHOS DE TECLADO ---

        // --- MÉTODO: Verifica se o foco está em um controle que usa Home ou CTRL + C para outra coisa ---
        private bool FocoUsaTeclado()
        {
            Control? controle = ActiveControl;

            // Desce pelas telas internas até o controle que realmente tem o foco
            while (controle is ContainerControl container && container.ActiveControl != null)
            {
                controle = container.ActiveControl;
            }

            return controle is TextBoxBase or ListControl or DataGridView or DateTimePicker;
        }

        private void frmPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            // Sem usuário logado, nenhum atalho funciona
            if (!Sessao.Ativa)
                return;

            // KeyData compara a combinação exata: Shift+Home ou AltGr+C, por exemplo, não disparam atalhos
            Action? atalho = e.KeyData switch
            {
                Keys.Home when _navegador.NoInicio && !FocoUsaTeclado() => SolicitarLogoff,
                Keys.Control | Keys.C when !FocoUsaTeclado() => () => AbrirTela<frmCobrancaWhatsApp>(),
                Keys.Control | Keys.N => () => AbrirTela<frmNovosEmprestimos>(),
                Keys.Control | Keys.P => () => AbrirTela<frmPagamentoEmprestimo>(),
                Keys.Control | Keys.E => () => AbrirTela<frmEstornarPagamento>(),
                _ => null
            };

            if (atalho == null)
                return;

            e.SuppressKeyPress = true; // Evita que a tecla também chegue ao controle com foco
            atalho();
        }
    }
}
