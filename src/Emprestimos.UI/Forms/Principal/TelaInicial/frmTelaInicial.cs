using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Services;
using Gerenciador_de_Emprestimos.Forms;
using Emprestimos.Domain.Models;
using Emprestimos.Application.Security;
using Gerenciador_de_Emprestimos.Utils;
using System.Data;
using System.Runtime.InteropServices;

namespace Gerenciador_de_Emprestimos
{
    public partial class frmTelaIncial : Form
    {
        // --- CONSTRUTOR DA TELA PRINCIPAL ---
        public frmTelaIncial()
        {
            InitializeComponent();
            this.KeyPreview = true; // Permite que o formulário capture eventos de teclado antes dos componentes

            // Inicia o sistema com os menus bloqueados
            ConfigurarAcesso(false);

            // Instancia e configura a tela de login como a primeira interação
            frmLoginFuncionario loginFuncionario = new frmLoginFuncionario();
            loginFuncionario.Owner = this; // Define esta tela como "dona" para permitir comunicação
            loginFuncionario.StartPosition = FormStartPosition.CenterScreen;
            loginFuncionario.Show();
        }

        // --- EVENTO: Load do Formulário ---
        private void frmTelaIncial_Load(object sender, EventArgs e)
        {
            // 1. Garante que o acesso esteja bloqueado
            ConfigurarAcesso(false);

            // 1. Força o layout da barra para aceitar o empilhamento correto
            this.stsStripSistemVersion.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;

            // 2. Configura o Usuário (Esquerda)
            this.statusLabelUsername.Spring = false;
            this.statusLabelUsername.AutoSize = true;

            // 3. Configura o Espaçador (Meio)
            // Se você não tiver nomeado ele, use o índice (ex: Items[1]) ou dê um nome no Designer
            this.lblEspacoVazio.Spring = true;
            this.lblEspacoVazio.Text = "";

            // 4. Configura a Versão (Direita)
            this.toolStsStripSistemVersion.Spring = false;
            this.toolStsStripSistemVersion.AutoSize = true;
            this.toolStsStripSistemVersion.TextAlign = ContentAlignment.MiddleRight;

            // TRUQUE EXTRA: Define o alinhamento do ITEM na barra, não só do texto
            this.toolStsStripSistemVersion.Alignment = ToolStripItemAlignment.Right;
        }

        // --- MÉTODO: Atualiza o nome do funcionário no rodapé (StatusStrip) ---
        public void AtualizarUsuarioLogado(int codigoLogado, string nomeFuncionario)
        {
            toolStriCodUsuarioLogado.Text = $"Código: {codigoLogado}";
            statusLabelUsername.Text = $"Nome de Usuário: {nomeFuncionario}";

            Sessao.CodigoFuncionarioLogado = codigoLogado;
        }

        // --- MÉTODO: Controla a visibilidade e permissão de todos os menus e elementos visuais ---
        // Este método é chamado tanto no Login (true) quanto no Logoff (false)
        public void ConfigurarAcesso(bool logado)
        {
            // Menus Principais
            MenuStripCadastro.Enabled = logado;
            MenuStripCadastro.Visible = logado;

            MenuStripFinanceiro.Enabled = logado;
            MenuStripFinanceiro.Visible = logado;

            MenuStripRelatorios.Enabled = logado;
            MenuStripRelatorios.Visible = logado;

            ajudaToolStripMenuItem.Enabled = logado;
            ajudaToolStripMenuItem.Visible = logado;

            funçõesOperacionaisToolStripMenuItem.Enabled = logado;
            funçõesOperacionaisToolStripMenuItem.Visible = logado;

            // Botões de Lista de Empréstimos e Novo Lembrete
            btnListaEmprestimos.Visible = logado;
            btnLembretes.Visible = logado;
            btnNovoLembrete.Visible = logado;
            btnAtualizarLista.Visible = logado;

            // Mural de Lembretes
            flwMuralLembretes.Visible = logado;

            // Controle de Login/Logoff
            loginToolStripMenuItem.Enabled = !logado; // Só aparece se NÃO estiver logado
            loginToolStripMenuItem.Visible = !logado;

            logoffToolStripMenuItem.Enabled = logado; // Só aparece se ESTIVER logado
            logoffToolStripMenuItem.Visible = logado;

            // Elementos Visuais e Logotipos
            picBoxLogoSistema.Visible = logado;
            picBoxLogoSistema2.Visible = logado;

            lblTituloInicial.Visible = logado;
            lblTituloInicial.BringToFront(); // Garante que o título fique sobre outros elementos
            lblTituloSistemas.Visible = logado;

            if (logado)
            {
                AtualizarMural(); // Atualiza o mural de lembretes ao fazer login
            }
        }

        // --- EVENTOS DE CLIQUE: Abertura dos Formulários do Sistema ---

        private void clienteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmCadastroCliente"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmCadastroCliente formularioCadastroCliente = new frmCadastroCliente();
            formularioCadastroCliente.ShowDialog();
        }

        private void novosEmprestimosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmNovosEmprestimos"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmNovosEmprestimos formularioEmprestimos = new frmNovosEmprestimos();
            formularioEmprestimos.ShowDialog();
        }

        private void visualizarEmprestimosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmVisualizarEmprestimos"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmVisualizarEmprestimos frmVisualizarEmprestimos = new frmVisualizarEmprestimos();
            frmVisualizarEmprestimos.Show();
        }

        private void sairDoSistemaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0); // Encerra completamente o processo da aplicação
        }

        private void visualizarEmprestimosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmVisualizarEmprestimos"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmVisualizarEmprestimos frmVisualizarEmprestimos = new frmVisualizarEmprestimos();
            frmVisualizarEmprestimos.Show();
        }

        private void recebimentoDeParcelaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmPagamentoEmprestimo"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmPagamentoEmprestimo frmPagamentoParcela = new frmPagamentoEmprestimo();
            frmPagamentoParcela.ShowDialog();
        }

        private void visualizarParcelasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmConsultarParcelas"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmConsultarParcelas frmConsultaParcela = new frmConsultarParcelas();
            frmConsultaParcela.Show();
        }

        private void pagamentoDeParcelaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmPagamentoEmprestimo"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmPagamentoEmprestimo frmPagamento = new frmPagamentoEmprestimo();
            frmPagamento.ShowDialog();
        }

        private void funcionárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmCadastroFuncionario"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmCadastroFuncionario frmCadastroFuncionario = new frmCadastroFuncionario();
            frmCadastroFuncionario.ShowDialog();
        }

        // --- EVENTOS DE SESSÃO: Login e Logoff ---

        private void logoffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show("Deseja realmente fazer logoff do sistema?\nAs tarefas não concluídas serão interrompidas.", "Confirmação de Logoff", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Se o usuário confirmar ou prosseguir, executa o método de limpeza de sessão
            RealizarLogoff();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoginFuncionario loginFuncionario = new frmLoginFuncionario();
            loginFuncionario.Owner = this;
            loginFuncionario.Show();
        }

        // --- EVENTO: Suporte Técnico ---
        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Servicos.Obter<ISuporteService>().AbrirChatWhatsApp(); // Abre o link externo de suporte
        }

        // --- MÉTODO: Reseta o estado do sistema e volta para a tela de login ---
        private void RealizarLogoff()
        {
            ConfigurarAcesso(false); // Bloqueia menus
            AlternarVisualizacao(false);
            statusLabelUsername.Text = ""; // Limpa nome do usuário no rodapé
            toolStriCodUsuarioLogado.Text = ""; // Limpa código do usuário no rodapé
            dataGridListaEmprestimos.Visible = false; // Esconde a lista de empréstimos
            lblListaEmprestimos.Visible = false; // Esconde o rótulo da lista de empréstimos
            btnAtualizarLista.Visible = false; // Esconde o botão de atualizar lista
            btnNovoLembrete.Visible = false;
            flwMuralLembretes.Visible = false;
            frmLoginFuncionario loginFuncionario = new frmLoginFuncionario();
            loginFuncionario.Owner = this;
            loginFuncionario.Show();
        }

        // --- EVENTO: Atalhos de Teclado ---
        private void frmTelaIncial_KeyDown(object sender, KeyEventArgs e)
        {
            // Verifica as combinações de teclas para os atalhos
            // HOME: Logoff
            // CTRL + N: Novo Empréstimo
            // CTRL + P: Pagamento de Empréstimo
            // CTRL + C: Cobrança via WhatsApp
            // CTRL + E: Estorno de Pagamento
            switch (e.KeyCode)
            {
                // caso o a tecla HOME seja pressionada, executa o processo de logoff
                case Keys.Home:
                    e.SuppressKeyPress = true; // Evita que a tecla HOME execute ações indesejadas
                    var resultado = MessageBox.Show("Deseja realmente fazer logoff do sistema?\nAs tarefas não concluídas serão interrompidas.", "Confirmação de Logoff", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultado == DialogResult.Yes)
                    {
                        RealizarLogoff();
                    }
                    break;

                // caso o atalho CTRL + N seja pressionado, verifica o acesso e abre o formulário de novos empréstimos
                case Keys.N when e.Control:
                    e.SuppressKeyPress = true; // Evita que o atalho execute ações indesejadas
                    if (!ControleAcesso.PodeAcessar("frmNovosEmprestimos"))
                    {
                        Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                        return;
                    }
                    else
                    {
                        frmNovosEmprestimos formularioEmprestimos = new frmNovosEmprestimos();
                        formularioEmprestimos.ShowDialog();
                    }
                    break;

                // caso o atalho CTRL + P seja pressionado, verifica o acesso e abre o formulário de pagamento de empréstimos
                case Keys.P when e.Control:
                    e.SuppressKeyPress = true; // Evita que o atalho execute ações indesejadas
                    if (!ControleAcesso.PodeAcessar("frmPagamentoEmprestimo"))
                    {
                        Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                        return;
                    }
                    else
                    {
                        frmPagamentoEmprestimo frmPagamento = new frmPagamentoEmprestimo();
                        frmPagamento.ShowDialog();
                    }
                    break;

                case Keys.C when e.Control:
                    e.SuppressKeyPress = true; // Evita que o atalho execute ações indesejadas
                    if (!ControleAcesso.PodeAcessar("frmCobrancaWhatsApp"))
                    {
                        Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                        return;
                    }
                    else
                    {
                        frmCobrancaWhatsApp frmCobranca = new frmCobrancaWhatsApp();
                        frmCobranca.ShowDialog();
                    }
                    break;

                case Keys.E when e.Control:
                    e.SuppressKeyPress = true;
                    if (!ControleAcesso.PodeAcessar("frmEstornarPagamento"))
                    {
                        Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                        return;
                    }
                    else
                    {
                        frmEstornarPagamento estornoPagamento = new frmEstornarPagamento();
                        estornoPagamento.ShowDialog();
                    }
                    break;

                default:
                    // Para outras teclas, não faz nada especial
                    break;
            }
        }

        private void frmTelaIncial_Resize(object sender, EventArgs e)
        {
            painelLogoSistema.Left = this.ClientSize.Width - painelLogoSistema.Width - 20; // 20 de margem da direita
            painelLogoSistema.Top = this.ClientSize.Height - painelLogoSistema.Height - stsStripSistemVersion.Height - 10; // 10 acima da barra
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
            flwMuralLembretes.Controls.Clear();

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
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };
            }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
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

        // --- EVENTO: Cobrança via WhatsApp ---
        // Este evento é disparado quando o usuário não tem privilégios para acessar o formulário de cobrança via WhatsApp.
        private void cobrançaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmCobrancaWhatsApp"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmCobrancaWhatsApp frmCobranca = new frmCobrancaWhatsApp();
            frmCobranca.ShowDialog();
        }

        // --- EVENTO: Cadastro de Mensagem de Cobrança ---
        // Este evento é disparado quando o usuário não tem privilégios para acessar o formulário de cadastro de mensagens de cobrança.
        private void mensagemWhatsAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmCadastroMensagemCobranca"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmCadastroMensagemCobranca frmCadastroMsgCobranca = new frmCadastroMensagemCobranca();
            frmCadastroMsgCobranca.ShowDialog();
        }

        // --- EVENTO: Cadastro de Pessoa Jurídica (CNPJ) ---
        // dispara quando o usuário não tem privilégios para acessar o formulário de cadastro de clientes PJ (Pessoa Jurídica) e exibe uma mensagem de aviso.
        private void pessoaJurídicaCNPJToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmCadastroClientePJ"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmCadastroClientePJ cadastroClientePJ = new frmCadastroClientePJ();
            cadastroClientePJ.ShowDialog();
        }

        // Evento para abrir o formulário de estorno de pagamento quando as teclas de atalho CTRL + E forem pressionadas
        private void estornarPagamentoCTRLEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ControleAcesso.PodeAcessar("frmEstornarPagamento"))
            {
                Funcoes.MensagemWarning("Você não tem Privilégio para Realizar esta operação.");
                return;
            }

            frmEstornarPagamento estornoPagamento = new frmEstornarPagamento();
            estornoPagamento.ShowDialog();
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
                        frmPagamentoEmprestimo frmPagamento = new frmPagamentoEmprestimo();

                        frmPagamento.codigoEmprestimo = emprestimoSelecionado.Codigo;

                        frmPagamento.CarregarDadosParcela(emprestimoSelecionado.Codigo);

                        frmPagamento.ShowDialog();

                        btnAtualizarLista.PerformClick(); // Atualiza a lista após fechar o formulário de pagamento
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

        // --- EVENTO: Sobre a Empresa ---
        // Quando o usuário clica em "Sobre" no menu, este evento é disparado para abrir a tela de informações da empresa.
        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSobreEmpresa frmSobre = new frmSobreEmpresa();
            frmSobre.ShowDialog();
        }
    }
}
