namespace Gerenciador_de_Emprestimos
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            stsStripSistemVersion = new StatusStrip();
            toolStripUserName = new ToolStripStatusLabel();
            lblEspacoVazio = new ToolStripStatusLabel();
            toolStriCodUsuarioLogado = new ToolStripStatusLabel();
            toolStrSeparador = new ToolStripStatusLabel();
            statusLabelUsername = new ToolStripStatusLabel();
            toolStsStripSistemVersion = new ToolStripStatusLabel();
            MenuStripMenusSistema = new MenuStrip();
            arquivoToolStripMenuItem = new ToolStripMenuItem();
            loginToolStripMenuItem = new ToolStripMenuItem();
            logoffToolStripMenuItem = new ToolStripMenuItem();
            sairDoSistemaToolStripMenuItem = new ToolStripMenuItem();
            MenuStripCadastro = new ToolStripMenuItem();
            MenuStripCliente = new ToolStripMenuItem();
            MenuStripCadastroCliente = new ToolStripMenuItem();
            pessoaJurídicaCNPJToolStripMenuItem = new ToolStripMenuItem();
            empresaToolStripMenuItem = new ToolStripMenuItem();
            funcionárioToolStripMenuItem = new ToolStripMenuItem();
            mensagemWhatsAppToolStripMenuItem = new ToolStripMenuItem();
            MenuStripFinanceiro = new ToolStripMenuItem();
            MenuStripEmprestimos = new ToolStripMenuItem();
            MenuStripNovosEmprestimos = new ToolStripMenuItem();
            pagamentoDeParcelaToolStripMenuItem = new ToolStripMenuItem();
            estornarPagamentoCTRLEToolStripMenuItem = new ToolStripMenuItem();
            funçõesOperacionaisToolStripMenuItem = new ToolStripMenuItem();
            backUpDoBancoDeDadosToolStripMenuItem = new ToolStripMenuItem();
            whatsAppToolStripMenuItem = new ToolStripMenuItem();
            cobrançaToolStripMenuItem = new ToolStripMenuItem();
            MenuStripRelatorios = new ToolStripMenuItem();
            MenuStripRelatoriosEmprestimos = new ToolStripMenuItem();
            MenuStripRelatoriosVisuEmprestimos = new ToolStripMenuItem();
            visualizarParcelasToolStripMenuItem = new ToolStripMenuItem();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            chamadoToolStripMenuItem = new ToolStripMenuItem();
            novoToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            pnlAreaTrabalho = new Gerenciador_de_Emprestimos.Navegacao.PainelAreaTrabalho();
            stsStripSistemVersion.SuspendLayout();
            MenuStripMenusSistema.SuspendLayout();
            SuspendLayout();
            // 
            // stsStripSistemVersion
            // 
            stsStripSistemVersion.BackColor = SystemColors.Window;
            stsStripSistemVersion.ImageScalingSize = new Size(20, 20);
            stsStripSistemVersion.Items.AddRange(new ToolStripItem[] { toolStripUserName, lblEspacoVazio, toolStriCodUsuarioLogado, toolStrSeparador, statusLabelUsername, toolStsStripSistemVersion });
            stsStripSistemVersion.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            stsStripSistemVersion.Location = new Point(0, 956);
            stsStripSistemVersion.Name = "stsStripSistemVersion";
            stsStripSistemVersion.Size = new Size(1911, 26);
            stsStripSistemVersion.TabIndex = 1;
            // 
            // toolStripUserName
            // 
            toolStripUserName.BackColor = SystemColors.Window;
            toolStripUserName.Name = "toolStripUserName";
            toolStripUserName.Size = new Size(0, 20);
            // 
            // lblEspacoVazio
            // 
            lblEspacoVazio.Name = "lblEspacoVazio";
            lblEspacoVazio.Size = new Size(0, 20);
            lblEspacoVazio.Spring = true;
            // 
            // toolStriCodUsuarioLogado
            // 
            toolStriCodUsuarioLogado.Name = "toolStriCodUsuarioLogado";
            toolStriCodUsuarioLogado.Size = new Size(0, 20);
            // 
            // toolStrSeparador
            // 
            toolStrSeparador.Name = "toolStrSeparador";
            toolStrSeparador.Size = new Size(13, 20);
            toolStrSeparador.Text = "|";
            // 
            // statusLabelUsername
            // 
            statusLabelUsername.BackColor = SystemColors.Window;
            statusLabelUsername.Name = "statusLabelUsername";
            statusLabelUsername.Size = new Size(0, 20);
            // 
            // toolStsStripSistemVersion
            // 
            toolStsStripSistemVersion.Alignment = ToolStripItemAlignment.Right;
            toolStsStripSistemVersion.AutoToolTip = true;
            toolStsStripSistemVersion.BackColor = SystemColors.Window;
            toolStsStripSistemVersion.Name = "toolStsStripSistemVersion";
            toolStsStripSistemVersion.Padding = new Padding(0, 0, 10, 0);
            toolStsStripSistemVersion.Size = new Size(178, 20);
            toolStsStripSistemVersion.Text = "Versão do Sistema: 2.2.0";
            toolStsStripSistemVersion.TextAlign = ContentAlignment.MiddleRight;
            toolStsStripSistemVersion.TextDirection = ToolStripTextDirection.Horizontal;
            // 
            // MenuStripMenusSistema
            // 
            MenuStripMenusSistema.BackColor = SystemColors.ButtonFace;
            MenuStripMenusSistema.ImageScalingSize = new Size(20, 20);
            MenuStripMenusSistema.Items.AddRange(new ToolStripItem[] { arquivoToolStripMenuItem, MenuStripCadastro, MenuStripFinanceiro, funçõesOperacionaisToolStripMenuItem, MenuStripRelatorios, ajudaToolStripMenuItem });
            MenuStripMenusSistema.Location = new Point(0, 0);
            MenuStripMenusSistema.Name = "MenuStripMenusSistema";
            MenuStripMenusSistema.Size = new Size(1911, 28);
            MenuStripMenusSistema.TabIndex = 2;
            // 
            // arquivoToolStripMenuItem
            // 
            arquivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { loginToolStripMenuItem, logoffToolStripMenuItem, sairDoSistemaToolStripMenuItem });
            arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            arquivoToolStripMenuItem.Size = new Size(75, 24);
            arquivoToolStripMenuItem.Text = "Arquivo";
            // 
            // loginToolStripMenuItem
            // 
            loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            loginToolStripMenuItem.Size = new Size(136, 26);
            loginToolStripMenuItem.Text = "Login";
            loginToolStripMenuItem.Click += loginToolStripMenuItem_Click;
            // 
            // logoffToolStripMenuItem
            // 
            logoffToolStripMenuItem.Name = "logoffToolStripMenuItem";
            logoffToolStripMenuItem.Size = new Size(136, 26);
            logoffToolStripMenuItem.Text = "Logoff";
            logoffToolStripMenuItem.Click += logoffToolStripMenuItem_Click;
            // 
            // sairDoSistemaToolStripMenuItem
            // 
            sairDoSistemaToolStripMenuItem.Name = "sairDoSistemaToolStripMenuItem";
            sairDoSistemaToolStripMenuItem.Size = new Size(136, 26);
            sairDoSistemaToolStripMenuItem.Text = "Sair";
            sairDoSistemaToolStripMenuItem.Click += sairDoSistemaToolStripMenuItem_Click;
            // 
            // MenuStripCadastro
            // 
            MenuStripCadastro.DropDownItems.AddRange(new ToolStripItem[] { MenuStripCliente, empresaToolStripMenuItem, mensagemWhatsAppToolStripMenuItem });
            MenuStripCadastro.Name = "MenuStripCadastro";
            MenuStripCadastro.Size = new Size(82, 24);
            MenuStripCadastro.Text = "Cadastro";
            // 
            // MenuStripCliente
            // 
            MenuStripCliente.DropDownItems.AddRange(new ToolStripItem[] { MenuStripCadastroCliente, pessoaJurídicaCNPJToolStripMenuItem });
            MenuStripCliente.Name = "MenuStripCliente";
            MenuStripCliente.Size = new Size(248, 26);
            MenuStripCliente.Text = "Cliente";
            // 
            // MenuStripCadastroCliente
            // 
            MenuStripCadastroCliente.Name = "MenuStripCadastroCliente";
            MenuStripCadastroCliente.Size = new Size(236, 26);
            MenuStripCadastroCliente.Text = "Cliente";
            MenuStripCadastroCliente.Click += clienteToolStripMenuItem1_Click;
            // 
            // pessoaJurídicaCNPJToolStripMenuItem
            // 
            pessoaJurídicaCNPJToolStripMenuItem.Name = "pessoaJurídicaCNPJToolStripMenuItem";
            pessoaJurídicaCNPJToolStripMenuItem.Size = new Size(236, 26);
            pessoaJurídicaCNPJToolStripMenuItem.Text = "Pessoa Jurídica (CNPJ)";
            pessoaJurídicaCNPJToolStripMenuItem.Click += pessoaJurídicaCNPJToolStripMenuItem_Click;
            // 
            // empresaToolStripMenuItem
            // 
            empresaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { funcionárioToolStripMenuItem });
            empresaToolStripMenuItem.Name = "empresaToolStripMenuItem";
            empresaToolStripMenuItem.Size = new Size(248, 26);
            empresaToolStripMenuItem.Text = "Empresa";
            // 
            // funcionárioToolStripMenuItem
            // 
            funcionárioToolStripMenuItem.Name = "funcionárioToolStripMenuItem";
            funcionárioToolStripMenuItem.Size = new Size(169, 26);
            funcionárioToolStripMenuItem.Text = "Funcionário";
            funcionárioToolStripMenuItem.Click += funcionárioToolStripMenuItem_Click;
            // 
            // mensagemWhatsAppToolStripMenuItem
            // 
            mensagemWhatsAppToolStripMenuItem.Name = "mensagemWhatsAppToolStripMenuItem";
            mensagemWhatsAppToolStripMenuItem.Size = new Size(248, 26);
            mensagemWhatsAppToolStripMenuItem.Text = "Mensagem (WhatsApp)";
            mensagemWhatsAppToolStripMenuItem.Click += mensagemWhatsAppToolStripMenuItem_Click;
            // 
            // MenuStripFinanceiro
            // 
            MenuStripFinanceiro.DropDownItems.AddRange(new ToolStripItem[] { MenuStripEmprestimos });
            MenuStripFinanceiro.Name = "MenuStripFinanceiro";
            MenuStripFinanceiro.Size = new Size(91, 24);
            MenuStripFinanceiro.Text = "Financeiro";
            // 
            // MenuStripEmprestimos
            // 
            MenuStripEmprestimos.DropDownItems.AddRange(new ToolStripItem[] { MenuStripNovosEmprestimos, pagamentoDeParcelaToolStripMenuItem, estornarPagamentoCTRLEToolStripMenuItem });
            MenuStripEmprestimos.Name = "MenuStripEmprestimos";
            MenuStripEmprestimos.Size = new Size(178, 26);
            MenuStripEmprestimos.Text = "Emprestimos";
            // 
            // MenuStripNovosEmprestimos
            // 
            MenuStripNovosEmprestimos.Name = "MenuStripNovosEmprestimos";
            MenuStripNovosEmprestimos.Size = new Size(312, 26);
            MenuStripNovosEmprestimos.Text = "Novos Emprestimos (CTRL + N)";
            MenuStripNovosEmprestimos.Click += novosEmprestimosToolStripMenuItem_Click;
            // 
            // pagamentoDeParcelaToolStripMenuItem
            // 
            pagamentoDeParcelaToolStripMenuItem.Name = "pagamentoDeParcelaToolStripMenuItem";
            pagamentoDeParcelaToolStripMenuItem.Size = new Size(312, 26);
            pagamentoDeParcelaToolStripMenuItem.Text = "Pagamento de Parcela (CTRL + P)";
            pagamentoDeParcelaToolStripMenuItem.Click += pagamentoDeParcelaToolStripMenuItem_Click;
            // 
            // estornarPagamentoCTRLEToolStripMenuItem
            // 
            estornarPagamentoCTRLEToolStripMenuItem.Name = "estornarPagamentoCTRLEToolStripMenuItem";
            estornarPagamentoCTRLEToolStripMenuItem.Size = new Size(312, 26);
            estornarPagamentoCTRLEToolStripMenuItem.Text = "Estornar Pagamento (CTRL + E)";
            estornarPagamentoCTRLEToolStripMenuItem.Click += estornarPagamentoCTRLEToolStripMenuItem_Click;
            // 
            // funçõesOperacionaisToolStripMenuItem
            // 
            funçõesOperacionaisToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { backUpDoBancoDeDadosToolStripMenuItem, whatsAppToolStripMenuItem });
            funçõesOperacionaisToolStripMenuItem.Name = "funçõesOperacionaisToolStripMenuItem";
            funçõesOperacionaisToolStripMenuItem.Size = new Size(167, 24);
            funçõesOperacionaisToolStripMenuItem.Text = "Funções Operacionais";
            // 
            // backUpDoBancoDeDadosToolStripMenuItem
            // 
            backUpDoBancoDeDadosToolStripMenuItem.Name = "backUpDoBancoDeDadosToolStripMenuItem";
            backUpDoBancoDeDadosToolStripMenuItem.Size = new Size(283, 26);
            backUpDoBancoDeDadosToolStripMenuItem.Text = "Back-Up do Banco de Dados";
            backUpDoBancoDeDadosToolStripMenuItem.Click += backUpDoBancoDeDadosToolStripMenuItem_Click;
            // 
            // whatsAppToolStripMenuItem
            // 
            whatsAppToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cobrançaToolStripMenuItem });
            whatsAppToolStripMenuItem.Name = "whatsAppToolStripMenuItem";
            whatsAppToolStripMenuItem.Size = new Size(283, 26);
            whatsAppToolStripMenuItem.Text = "WhatsApp";
            // 
            // cobrançaToolStripMenuItem
            // 
            cobrançaToolStripMenuItem.Name = "cobrançaToolStripMenuItem";
            cobrançaToolStripMenuItem.Size = new Size(229, 26);
            cobrançaToolStripMenuItem.Text = "Cobrança (CTRL + C)";
            cobrançaToolStripMenuItem.Click += cobrançaToolStripMenuItem_Click;
            // 
            // MenuStripRelatorios
            // 
            MenuStripRelatorios.DropDownItems.AddRange(new ToolStripItem[] { MenuStripRelatoriosEmprestimos });
            MenuStripRelatorios.Name = "MenuStripRelatorios";
            MenuStripRelatorios.Size = new Size(90, 24);
            MenuStripRelatorios.Text = "Relatórios";
            // 
            // MenuStripRelatoriosEmprestimos
            // 
            MenuStripRelatoriosEmprestimos.DropDownItems.AddRange(new ToolStripItem[] { MenuStripRelatoriosVisuEmprestimos, visualizarParcelasToolStripMenuItem });
            MenuStripRelatoriosEmprestimos.Name = "MenuStripRelatoriosEmprestimos";
            MenuStripRelatoriosEmprestimos.Size = new Size(178, 26);
            MenuStripRelatoriosEmprestimos.Text = "Emprestimos";
            // 
            // MenuStripRelatoriosVisuEmprestimos
            // 
            MenuStripRelatoriosVisuEmprestimos.Name = "MenuStripRelatoriosVisuEmprestimos";
            MenuStripRelatoriosVisuEmprestimos.Size = new Size(245, 26);
            MenuStripRelatoriosVisuEmprestimos.Text = "Visualizar Emprestimos";
            MenuStripRelatoriosVisuEmprestimos.Click += visualizarEmprestimosToolStripMenuItem1_Click;
            // 
            // visualizarParcelasToolStripMenuItem
            // 
            visualizarParcelasToolStripMenuItem.Name = "visualizarParcelasToolStripMenuItem";
            visualizarParcelasToolStripMenuItem.Size = new Size(245, 26);
            visualizarParcelasToolStripMenuItem.Text = "Visualizar Parcelas";
            visualizarParcelasToolStripMenuItem.Click += visualizarParcelasToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { chamadoToolStripMenuItem, sobreToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            ajudaToolStripMenuItem.Size = new Size(62, 24);
            ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // chamadoToolStripMenuItem
            // 
            chamadoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoToolStripMenuItem });
            chamadoToolStripMenuItem.Name = "chamadoToolStripMenuItem";
            chamadoToolStripMenuItem.Size = new Size(156, 26);
            chamadoToolStripMenuItem.Text = "Chamado";
            // 
            // novoToolStripMenuItem
            // 
            novoToolStripMenuItem.Name = "novoToolStripMenuItem";
            novoToolStripMenuItem.Size = new Size(194, 26);
            novoToolStripMenuItem.Text = "Novo (Suporte)";
            novoToolStripMenuItem.Click += novoToolStripMenuItem_Click;
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(156, 26);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // pnlAreaTrabalho
            // 
            pnlAreaTrabalho.BackgroundImage = Properties.Resources.gra_cad_cliente;
            pnlAreaTrabalho.BackgroundImageLayout = ImageLayout.Stretch;
            pnlAreaTrabalho.Dock = DockStyle.Fill;
            pnlAreaTrabalho.Location = new Point(0, 28);
            pnlAreaTrabalho.Name = "pnlAreaTrabalho";
            pnlAreaTrabalho.Size = new Size(1911, 928);
            pnlAreaTrabalho.TabIndex = 0;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1911, 982);
            Controls.Add(pnlAreaTrabalho);
            Controls.Add(stsStripSistemVersion);
            Controls.Add(MenuStripMenusSistema);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MainMenuStrip = MenuStripMenusSistema;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gerenciador de Empréstimos";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmPrincipal_FormClosing;
            KeyDown += frmPrincipal_KeyDown;
            stsStripSistemVersion.ResumeLayout(false);
            stsStripSistemVersion.PerformLayout();
            MenuStripMenusSistema.ResumeLayout(false);
            MenuStripMenusSistema.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip stsStripSistemVersion;
        private ToolStripStatusLabel toolStsStripSistemVersion;
        private MenuStrip MenuStripMenusSistema;
        private ToolStripMenuItem MenuStripCadastro;
        private ToolStripMenuItem MenuStripCliente;
        private ToolStripMenuItem MenuStripCadastroCliente;
        private ToolStripMenuItem MenuStripFinanceiro;
        private ToolStripMenuItem MenuStripEmprestimos;
        private ToolStripMenuItem MenuStripNovosEmprestimos;
        private ToolStripMenuItem arquivoToolStripMenuItem;
        private ToolStripMenuItem sairDoSistemaToolStripMenuItem;
        private ToolStripMenuItem MenuStripRelatorios;
        private ToolStripMenuItem MenuStripRelatoriosEmprestimos;
        private ToolStripMenuItem MenuStripRelatoriosVisuEmprestimos;
        private ToolStripMenuItem visualizarParcelasToolStripMenuItem;
        private ToolStripMenuItem pagamentoDeParcelaToolStripMenuItem;
        private ToolStripMenuItem empresaToolStripMenuItem;
        private ToolStripMenuItem funcionárioToolStripMenuItem;
        private ToolStripMenuItem logoffToolStripMenuItem;
        private ToolStripMenuItem loginToolStripMenuItem;
        private ToolStripStatusLabel toolStripUserName;
        private ToolStripMenuItem ajudaToolStripMenuItem;
        private ToolStripMenuItem chamadoToolStripMenuItem;
        private ToolStripMenuItem novoToolStripMenuItem;
        private ToolStripStatusLabel statusLabelUsername;
        private ToolStripStatusLabel lblEspacoVazio;
        private ToolStripMenuItem funçõesOperacionaisToolStripMenuItem;
        private ToolStripMenuItem backUpDoBancoDeDadosToolStripMenuItem;
        private ToolStripStatusLabel toolStriCodUsuarioLogado;
        private ToolStripMenuItem whatsAppToolStripMenuItem;
        private ToolStripMenuItem cobrançaToolStripMenuItem;
        private ToolStripMenuItem mensagemWhatsAppToolStripMenuItem;
        private ToolStripMenuItem estornarPagamentoCTRLEToolStripMenuItem;
        private ToolStripMenuItem pessoaJurídicaCNPJToolStripMenuItem;
        private ToolStripStatusLabel toolStrSeparador;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private Gerenciador_de_Emprestimos.Navegacao.PainelAreaTrabalho pnlAreaTrabalho;
    }
}
