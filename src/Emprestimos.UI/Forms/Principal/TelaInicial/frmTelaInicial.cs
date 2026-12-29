using Emprestimos.Application.Services;
using Emprestimos.Domain.Models;
using Emprestimos.Application.Security;
using Gerenciador_de_Emprestimos.Utils;
using System.Data;

namespace Gerenciador_de_Emprestimos
{
    // Tela de início, com os lembretes e a lista de empréstimos. É aberta dentro do frmPrincipal após o login
    public partial class frmTelaIncial : Form
    {
        // Avisa o frmPrincipal que o usuário escolheu um empréstimo para pagar. Informa o código do empréstimo
        public event Action<int>? PagamentoSolicitado;

        // --- CONSTRUTOR DA TELA DE INÍCIO ---
        public frmTelaIncial()
        {
            InitializeComponent();
            AjustarAoPainel();
            lblTituloInicial.BringToFront(); // Garante que o título fique sobre outros elementos
            AlternarVisualizacao(false);
            AtualizarMural();
        }

        // --- MÉTODO: Compensa o menu e o rodapé, que ficavam nesta tela e agora estão no frmPrincipal ---
        private void AjustarAoPainel()
        {
            // Medidas em 100% de escala. LogicalToDeviceUnits converte para a escala atual do Windows
            int alturaMenu = LogicalToDeviceUnits(22);
            int margemInferior = LogicalToDeviceUnits(24);

            // Volta ao tamanho em que a tela foi desenhada, sem que a lista e o mural se estiquem junto.
            // As margens usadas pela ancoragem são calculadas a partir dele
            panelDataGridListarEmprestimos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            flwMuralLembretes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            ClientSize = LogicalToDeviceUnits(new Size(1529, 742));

            Control[] controlesDoTopo =
            {
                btnLembretes, btnListaEmprestimos, btnNovoLembrete, lblListaEmprestimos, btnAtualizarLista,
                btnLimparListaEmprestimos, panelDataGridListarEmprestimos, flwMuralLembretes
            };

            foreach (Control controle in controlesDoTopo)
            {
                controle.Top -= alturaMenu;
            }

            panelDataGridListarEmprestimos.Height = ClientSize.Height - panelDataGridListarEmprestimos.Top - margemInferior;
            panelDataGridListarEmprestimos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // O mural passa a acompanhar a altura da janela
            flwMuralLembretes.Height = ClientSize.Height - flwMuralLembretes.Top - margemInferior;
            flwMuralLembretes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        }

        private void frmTelaIncial_Resize(object sender, EventArgs e)
        {
            painelLogoSistema.Left = this.ClientSize.Width - painelLogoSistema.Width - 20; // 20 de margem da direita
            painelLogoSistema.Top = this.ClientSize.Height - painelLogoSistema.Height - 10; // 10 acima do rodapé
        }

        private void AlternarVisualizacao(bool mostrarLista)
        {
            // Elementos da Lista (Grid)
            lblListaEmprestimos.Visible = mostrarLista;
            btnLimparListaEmprestimos.Visible = mostrarLista;
            btnAtualizarLista.Visible = mostrarLista;
            dataGridListaEmprestimos.Visible = mostrarLista;

            // Elementos do Mural (Cards)
            btnNovoLembrete.Visible = !mostrarLista; // O '!' inverte o valor
            flwMuralLembretes.Visible = !mostrarLista;
        }

        private void btnListaEmprestimos_Click(object sender, EventArgs e)
        {
            AlternarVisualizacao(true);
        }

        private void btnNovoLembrete_Click(object sender, EventArgs e)
        {
            AlternarVisualizacao(false);
        }

        private void btnAtualizarLista_Click(object sender, EventArgs e)
        {
            AtualizarLista();
        }

        // --- MÉTODO: Busca os empréstimos no banco e mostra na lista ---
        public void AtualizarLista()
        {
            try
            {
                EmprestimoServices emprestimoLisTa = Servicos.Obter<EmprestimoServices>();

                dataGridListaEmprestimos.DataSource = emprestimoLisTa.ListarEmprestimos();

                if (dataGridListaEmprestimos.Columns.Count > 0)
                {
                    dataGridListaEmprestimos.Columns["codigo_emprestimo"].HeaderText = "CÓD. EMPRÉSTIMO";
                    dataGridListaEmprestimos.Columns["codigo_cliente"].HeaderText = "CÓD. CLIENTE";
                    dataGridListaEmprestimos.Columns["nome_cliente"].HeaderText = "NOME DO CLIENTE";
                    dataGridListaEmprestimos.Columns["valor_total"].HeaderText = "VALOR TOTAL";
                    dataGridListaEmprestimos.Columns["valor_pago"].HeaderText = "VALOR PAGO";
                    dataGridListaEmprestimos.Columns["numero_parcela"].HeaderText = "N° PARCELA";
                    dataGridListaEmprestimos.Columns["percentual_juros"].HeaderText = "(%) JUROS";
                    dataGridListaEmprestimos.Columns["data_pagar"].HeaderText = "VENCIMENTO";
                    dataGridListaEmprestimos.Columns["data_ultimo_calculo_juros"].HeaderText = "PRÓXIMO VENCIMENTO";
                    dataGridListaEmprestimos.Columns["status_emprestimo"].HeaderText = "STATUS";
                    dataGridListaEmprestimos.Columns["observacoes"].HeaderText = "OBS EMPRÉSTIMO";
                    dataGridListaEmprestimos.Columns["obs_parcela"].HeaderText = "OBS PARCELA";

                    // Formatação de Moeda e Alinhamento
                    dataGridListaEmprestimos.Columns["valor_total"].DefaultCellStyle.Format = "C2";
                    dataGridListaEmprestimos.Columns["percentual_juros"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                Funcoes.MensagemWarning("Ocorreu um erro ao carregar a lista de empréstimos. Tente novamente mais tarde.\nDetalhes do erro: " + ex.Message);
                Serilog.Log.Error("Erro ao atualizar a lista de empréstimos: " + ex.Message);
            }
        }

        private void btnNovoLembrete_Click_1(object sender, EventArgs e)
        {
            string tituloPadrao = "Titulo do lembrete";
            string? descricao = null;

            LembreteService novoLembrete = Servicos.Obter<LembreteService>();

            LembreteDTO dtoLembrete = new LembreteDTO
            {
                CodigoFuncionario = Sessao.CodigoFuncionarioLogado,
                Titulo = tituloPadrao,
                Descricao = descricao
            };

            try
            {

                novoLembrete.CriarLembrete(dtoLembrete);
                AtualizarMural(); // Atualiza o mural para mostrar o novo lembrete

                if (flwMuralLembretes.Controls.Count > 0)
                {
                    flwMuralLembretes.ScrollControlIntoView(flwMuralLembretes.Controls[flwMuralLembretes.Controls.Count - 1]);
                }
            }
            catch (Exception ex)
            {
                Funcoes.MensagemErro("Ocorreu um erro ao criar o lembrete. Tente novamente mais tarde.\nDetalhes do erro: " + ex.Message);
                Serilog.Log.Error("Erro ao criar novo lembrete: " + ex.Message);
            }
        }

        private void AtualizarMural()
        {
            // Clear apenas tira os cartões da tela. O Dispose libera a memória deles
            foreach (Control cartao in flwMuralLembretes.Controls.Cast<Control>().ToArray())
            {
                cartao.Dispose();
            }

            LembreteService lembrete = Servicos.Obter<LembreteService>();

            int codigoLogado = Sessao.CodigoFuncionarioLogado;

            var listaDeLembretes = lembrete.ListarLembretes(codigoLogado);

            foreach (var item in listaDeLembretes)
            {
                Panel card = new Panel();
                card.Tag = item.Codigo;
                card.Size = new Size(250, 140);
                card.BackColor = Color.LightYellow;
                card.BorderStyle = BorderStyle.FixedSingle;
                card.Margin = new Padding(10);

                // 1. Barrinha do Título
                Panel pnlHeader = new Panel();
                pnlHeader.BackColor = Color.Khaki;
                pnlHeader.Dock = DockStyle.Top;
                pnlHeader.Height = 30;

                // 2. Título Editável (TextBox)
                TextBox txtTitulo = new TextBox();
                txtTitulo.Text = item.Titulo;
                txtTitulo.Font = new Font("Arial", 9, FontStyle.Bold);
                txtTitulo.BackColor = Color.Khaki; // Mesma cor da barrinha
                txtTitulo.BorderStyle = BorderStyle.None; // Tira a borda de "caixa"
                txtTitulo.Dock = DockStyle.Fill;
                txtTitulo.Multiline = false;
                // Centralizar verticalmente no header
                txtTitulo.Margin = new Padding(5, 7, 0, 0);

                // 3. Botões (Mantendo o que fizemos antes)
                Button btnExcluir = new Button { Text = "X", Size = new Size(25, 25), Dock = DockStyle.Right, FlatStyle = FlatStyle.Flat };
                btnExcluir.FlatAppearance.BorderSize = 0;

                Button btnSalvar = new Button { Text = "S", Size = new Size(25, 25), Dock = DockStyle.Right, FlatStyle = FlatStyle.Flat };
                btnSalvar.FlatAppearance.BorderSize = 0;

                // 4. Descrição Editável (TextBox Multiline)
                TextBox txtDesc = new TextBox();
                txtDesc.Text = item.Descricao;
                txtDesc.Font = new Font("Arial", 9, FontStyle.Regular);
                txtDesc.BackColor = Color.LightYellow; // Cor do fundo do card
                txtDesc.BorderStyle = BorderStyle.None; // Fica invisível, parece apenas texto
                txtDesc.Multiline = true; // Permite várias linhas
                txtDesc.Dock = DockStyle.Fill;
                txtDesc.ScrollBars = ScrollBars.None; // Opcional: tira a barra lateral

                // --- MONTAGEM ---
                pnlHeader.Controls.Add(txtTitulo);
                pnlHeader.Controls.Add(btnSalvar);
                pnlHeader.Controls.Add(btnExcluir);

                card.Controls.Add(txtDesc);
                card.Controls.Add(pnlHeader);

                flwMuralLembretes.Controls.Add(card);

                // EVENTO DE SALVAR: Captura o que foi digitado
                btnSalvar.Click += (s, e) =>
                {
                    try
                    {
                        // 1. Atualizamos o objeto 'item' com o que está escrito nos campos agora
                        item.Titulo = txtTitulo.Text;
                        item.Descricao = txtDesc.Text;

                        // 2. Chamamos o método Responsável por Editar
                        lembrete.EditarLembrete(item.Codigo, item.Titulo, item.Descricao);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                btnExcluir.Click += (s, e) =>
                {
                    var confirmacao = MessageBox.Show("Deseja realmente excluir este lembrete?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirmacao == DialogResult.Yes)
                    {
                        try
                        {
                            lembrete.ExcluirLembrete(item.Codigo);
                            flwMuralLembretes.Controls.Remove(card); // Remove o card da interface
                            BeginInvoke(card.Dispose); // Descarta depois que o clique do botão terminar
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };
            }
        }

        private void btnLimparListaEmprestimos_Click(object sender, EventArgs e)
        {
            // 1. Garante que ele não invente colunas novas
            dataGridListaEmprestimos.AutoGenerateColumns = false;

            // 2. Desvincula o gerenciador de dados
            dataGridListaEmprestimos.BindingContext = new BindingContext();

            // 3. Atribui uma lista vazia
            dataGridListaEmprestimos.DataSource = null;
        }

        // --- EVENTO: Duplo clique na lista de empréstimos ---
        // Este evento é disparado quando o usuário dá um duplo clique em uma linha da lista de empréstimos.
        // abre o formulário de pagamento do empréstimo selecionado, caso ele esteja ativo.
        private void dataGridListaEmprestimos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                if (dataGridListaEmprestimos.Rows[e.RowIndex].DataBoundItem is DataRowView rowView)
                {
                    var emprestimoSelecionado = new EmprestimoDTO
                    {
                        Codigo = Convert.ToInt32(rowView["codigo_emprestimo"]),
                        CodigoCliente = Convert.ToInt32(rowView["codigo_cliente"]),
                        NomeCliente = Convert.ToString(rowView["nome_cliente"]),
                        ValorTotal = Convert.ToDecimal(rowView["valor_total"]),
                        ValorJurosPercentual = Convert.ToDecimal(rowView["percentual_juros"]),
                        DataVencimentoInicial = rowView["data_pagar"] != DBNull.Value
                            ? DateOnly.FromDateTime(Convert.ToDateTime(rowView["data_pagar"]))
                            : default,
                        ObservacoesEmprestimos = Convert.ToString(rowView["observacoes"]),
                        StatusEmprestimo = Convert.ToString(rowView["status_emprestimo"])
                    };

                    if (emprestimoSelecionado.StatusEmprestimo == "ATIVO")
                    {
                        PagamentoSolicitado?.Invoke(emprestimoSelecionado.Codigo);
                    }
                }
            }
            catch (Exception ex)
            {
                Funcoes.MensagemWarning("Ocorreu um erro ao tentar acessar os detalhes do empréstimo. Tente novamente mais tarde.\nDetalhes do erro: " + ex.Message);
                Serilog.Log.Error("Erro ao acessar detalhes do empréstimo: " + ex.Message);
                return;
            }

        }
    }
}
