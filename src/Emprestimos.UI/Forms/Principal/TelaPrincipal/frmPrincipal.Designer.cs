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
            toolStsStripSistemVersion = new ToolStripStatusLabel();
            MenuStripMenusSistema = new MenuStrip();
            MenuStripCadastro = new ToolStripMenuItem();
            MenuStripCliente = new ToolStripMenuItem();
            MenuStripCadastroCliente = new ToolStripMenuItem();
            MenuStripFinanceiro = new ToolStripMenuItem();
            MenuStripEmprestimos = new ToolStripMenuItem();
            MenuStripNovosEmprestimos = new ToolStripMenuItem();
            arquivoToolStripMenuItem = new ToolStripMenuItem();
            sairDoSistemaToolStripMenuItem = new ToolStripMenuItem();
            MenuStripRelatorios = new ToolStripMenuItem();
            MenuStripRelatoriosEmprestimos = new ToolStripMenuItem();
            MenuStripRelatoriosVisuEmprestimos = new ToolStripMenuItem();
            visualizarParcelasToolStripMenuItem = new ToolStripMenuItem();
            pagamentoDeParcelaToolStripMenuItem = new ToolStripMenuItem();
            empresaToolStripMenuItem = new ToolStripMenuItem();
            funcionárioToolStripMenuItem = new ToolStripMenuItem();
            logoffToolStripMenuItem = new ToolStripMenuItem();
            loginToolStripMenuItem = new ToolStripMenuItem();
            toolStripUserName = new ToolStripStatusLabel();
            ajudaToolStripMenuItem = new ToolStripMenuItem();
            chamadoToolStripMenuItem = new ToolStripMenuItem();
            novoToolStripMenuItem = new ToolStripMenuItem();
            statusLabelUsername = new ToolStripStatusLabel();
            lblEspacoVazio = new ToolStripStatusLabel();
            funçõesOperacionaisToolStripMenuItem = new ToolStripMenuItem();
            backUpDoBancoDeDadosToolStripMenuItem = new ToolStripMenuItem();
            toolStriCodUsuarioLogado = new ToolStripStatusLabel();
            whatsAppToolStripMenuItem = new ToolStripMenuItem();
            cobrançaToolStripMenuItem = new ToolStripMenuItem();
            mensagemWhatsAppToolStripMenuItem = new ToolStripMenuItem();
            estornarPagamentoCTRLEToolStripMenuItem = new ToolStripMenuItem();
            pessoaJurídicaCNPJToolStripMenuItem = new ToolStripMenuItem();
            toolStrSeparador = new ToolStripStatusLabel();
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
            stsStripSistemVersion.Name = "stsStripSistemVersion";
            // 
            // toolStripUserName
            // 
            toolStripUserName.BackColor = SystemColors.Window;
            toolStripUserName.Name = "toolStripUserName";
            // 
            // lblEspacoVazio
            // 
            lblEspacoVazio.Name = "lblEspacoVazio";
            lblEspacoVazio.Spring = true;
            // 
            // toolStriCodUsuarioLogado
            // 
            toolStriCodUsuarioLogado.Name = "toolStriCodUsuarioLogado";
            // 
            // toolStrSeparador
            // 
            toolStrSeparador.Text = "|";
            toolStrSeparador.Name = "toolStrSeparador";
            // 
            // statusLabelUsername
            // 
            statusLabelUsername.BackColor = SystemColors.Window;
            statusLabelUsername.Name = "statusLabelUsername";
            // 
            // toolStsStripSistemVersion
            // 
            toolStsStripSistemVersion.Text = "Versão do Sistema: 2.1.0";
            toolStsStripSistemVersion.Alignment = ToolStripItemAlignment.Right;
            toolStsStripSistemVersion.AutoToolTip = true;
            toolStsStripSistemVersion.BackColor = SystemColors.Window;
            toolStsStripSistemVersion.Name = "toolStsStripSistemVersion";
            toolStsStripSistemVersion.Padding = new Padding(0, 0, 10, 0);
            toolStsStripSistemVersion.TextDirection = ToolStripTextDirection.Horizontal;
            toolStsStripSistemVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MenuStripMenusSistema
            // 
            MenuStripMenusSistema.BackColor = SystemColors.ButtonFace;
            MenuStripMenusSistema.ImageScalingSize = new Size(20, 20);
            MenuStripMenusSistema.Items.AddRange(new ToolStripItem[] { arquivoToolStripMenuItem, MenuStripCadastro, MenuStripFinanceiro, funçõesOperacionaisToolStripMenuItem, MenuStripRelatorios, ajudaToolStripMenuItem });
            MenuStripMenusSistema.Name = "MenuStripMenusSistema";
            // 
            // arquivoToolStripMenuItem
            // 
            arquivoToolStripMenuItem.Text = "Arquivo";
            arquivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { loginToolStripMenuItem, logoffToolStripMenuItem, sairDoSistemaToolStripMenuItem });
            arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            // 
            // loginToolStripMenuItem
            // 
            loginToolStripMenuItem.Text = "Login";
            loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            loginToolStripMenuItem.Click += loginToolStripMenuItem_Click;
            // 
            // logoffToolStripMenuItem
            // 
            logoffToolStripMenuItem.Text = "Logoff";
            logoffToolStripMenuItem.Name = "logoffToolStripMenuItem";
            logoffToolStripMenuItem.Click += logoffToolStripMenuItem_Click;
            // 
            // sairDoSistemaToolStripMenuItem
            // 
            sairDoSistemaToolStripMenuItem.Text = "Sair";
            sairDoSistemaToolStripMenuItem.Name = "sairDoSistemaToolStripMenuItem";
            sairDoSistemaToolStripMenuItem.Click += sairDoSistemaToolStripMenuItem_Click;
            // 
            // MenuStripCadastro
            // 
            MenuStripCadastro.Text = "Cadastro";
            MenuStripCadastro.DropDownItems.AddRange(new ToolStripItem[] { MenuStripCliente, empresaToolStripMenuItem, mensagemWhatsAppToolStripMenuItem });
            MenuStripCadastro.Name = "MenuStripCadastro";
            // 
            // MenuStripCliente
            // 
            MenuStripCliente.Text = "Cliente";
            MenuStripCliente.DropDownItems.AddRange(new ToolStripItem[] { MenuStripCadastroCliente, pessoaJurídicaCNPJToolStripMenuItem });
            MenuStripCliente.Name = "MenuStripCliente";
            // 
            // MenuStripCadastroCliente
            // 
            MenuStripCadastroCliente.Text = "Cliente";
            MenuStripCadastroCliente.Name = "MenuStripCadastroCliente";
            MenuStripCadastroCliente.Click += clienteToolStripMenuItem1_Click;
            // 
            // pessoaJurídicaCNPJToolStripMenuItem
            // 
            pessoaJurídicaCNPJToolStripMenuItem.Text = "Pessoa Jurídica (CNPJ)";
            pessoaJurídicaCNPJToolStripMenuItem.Name = "pessoaJurídicaCNPJToolStripMenuItem";
            pessoaJurídicaCNPJToolStripMenuItem.Click += pessoaJurídicaCNPJToolStripMenuItem_Click;
            // 
            // empresaToolStripMenuItem
            // 
            empresaToolStripMenuItem.Text = "Empresa";
            empresaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { funcionárioToolStripMenuItem });
            empresaToolStripMenuItem.Name = "empresaToolStripMenuItem";
            // 
            // funcionárioToolStripMenuItem
            // 
            funcionárioToolStripMenuItem.Text = "Funcionário";
            funcionárioToolStripMenuItem.Name = "funcionárioToolStripMenuItem";
            funcionárioToolStripMenuItem.Click += funcionárioToolStripMenuItem_Click;
            // 
            // mensagemWhatsAppToolStripMenuItem
            // 
            mensagemWhatsAppToolStripMenuItem.Text = "Mensagem (WhatsApp)";
            mensagemWhatsAppToolStripMenuItem.Name = "mensagemWhatsAppToolStripMenuItem";
            mensagemWhatsAppToolStripMenuItem.Click += mensagemWhatsAppToolStripMenuItem_Click;
            // 
            // MenuStripFinanceiro
            // 
            MenuStripFinanceiro.Text = "Financeiro";
            MenuStripFinanceiro.DropDownItems.AddRange(new ToolStripItem[] { MenuStripEmprestimos });
            MenuStripFinanceiro.Name = "MenuStripFinanceiro";
            // 
            // MenuStripEmprestimos
            // 
            MenuStripEmprestimos.Text = "Emprestimos";
            MenuStripEmprestimos.DropDownItems.AddRange(new ToolStripItem[] { MenuStripNovosEmprestimos, pagamentoDeParcelaToolStripMenuItem, estornarPagamentoCTRLEToolStripMenuItem });
            MenuStripEmprestimos.Name = "MenuStripEmprestimos";
            // 
            // MenuStripNovosEmprestimos
            // 
            MenuStripNovosEmprestimos.Text = "Novos Emprestimos (CTRL + N)";
            MenuStripNovosEmprestimos.Name = "MenuStripNovosEmprestimos";
            MenuStripNovosEmprestimos.Click += novosEmprestimosToolStripMenuItem_Click;
            // 
            // pagamentoDeParcelaToolStripMenuItem
            // 
            pagamentoDeParcelaToolStripMenuItem.Text = "Pagamento de Parcela (CTRL + P)";
            pagamentoDeParcelaToolStripMenuItem.Name = "pagamentoDeParcelaToolStripMenuItem";
            pagamentoDeParcelaToolStripMenuItem.Click += pagamentoDeParcelaToolStripMenuItem_Click;
            // 
            // estornarPagamentoCTRLEToolStripMenuItem
            // 
            estornarPagamentoCTRLEToolStripMenuItem.Text = "Estornar Pagamento (CTRL + E)";
            estornarPagamentoCTRLEToolStripMenuItem.Name = "estornarPagamentoCTRLEToolStripMenuItem";
            estornarPagamentoCTRLEToolStripMenuItem.Click += estornarPagamentoCTRLEToolStripMenuItem_Click;
            // 
            // funçõesOperacionaisToolStripMenuItem
            // 
            funçõesOperacionaisToolStripMenuItem.Text = "Funções Operacionais";
            funçõesOperacionaisToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { backUpDoBancoDeDadosToolStripMenuItem, whatsAppToolStripMenuItem });
            funçõesOperacionaisToolStripMenuItem.Name = "funçõesOperacionaisToolStripMenuItem";
            // 
            // backUpDoBancoDeDadosToolStripMenuItem
            // 
            backUpDoBancoDeDadosToolStripMenuItem.Text = "Back-Up do Banco de Dados";
            backUpDoBancoDeDadosToolStripMenuItem.Name = "backUpDoBancoDeDadosToolStripMenuItem";
            backUpDoBancoDeDadosToolStripMenuItem.Click += backUpDoBancoDeDadosToolStripMenuItem_Click;
            // 
            // whatsAppToolStripMenuItem
            // 
            whatsAppToolStripMenuItem.Text = "WhatsApp";
            whatsAppToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cobrançaToolStripMenuItem });
            whatsAppToolStripMenuItem.Name = "whatsAppToolStripMenuItem";
            // 
            // cobrançaToolStripMenuItem
            // 
            cobrançaToolStripMenuItem.Text = "Cobrança (CTRL + C)";
            cobrançaToolStripMenuItem.Name = "cobrançaToolStripMenuItem";
            cobrançaToolStripMenuItem.Click += cobrançaToolStripMenuItem_Click;
            // 
            // MenuStripRelatorios
            // 
            MenuStripRelatorios.Text = "Relatórios";
            MenuStripRelatorios.DropDownItems.AddRange(new ToolStripItem[] { MenuStripRelatoriosEmprestimos });
            MenuStripRelatorios.Name = "MenuStripRelatorios";
            // 
            // MenuStripRelatoriosEmprestimos
            // 
            MenuStripRelatoriosEmprestimos.Text = "Emprestimos";
            MenuStripRelatoriosEmprestimos.DropDownItems.AddRange(new ToolStripItem[] { MenuStripRelatoriosVisuEmprestimos, visualizarParcelasToolStripMenuItem });
            MenuStripRelatoriosEmprestimos.Name = "MenuStripRelatoriosEmprestimos";
            // 
            // MenuStripRelatoriosVisuEmprestimos
            // 
            MenuStripRelatoriosVisuEmprestimos.Text = "Visualizar Emprestimos";
            MenuStripRelatoriosVisuEmprestimos.Name = "MenuStripRelatoriosVisuEmprestimos";
            MenuStripRelatoriosVisuEmprestimos.Click += visualizarEmprestimosToolStripMenuItem1_Click;
            // 
            // visualizarParcelasToolStripMenuItem
            // 
            visualizarParcelasToolStripMenuItem.Text = "Visualizar Parcelas";
            visualizarParcelasToolStripMenuItem.Name = "visualizarParcelasToolStripMenuItem";
            visualizarParcelasToolStripMenuItem.Click += visualizarParcelasToolStripMenuItem_Click;
            // 
            // ajudaToolStripMenuItem
            // 
            ajudaToolStripMenuItem.Text = "Ajuda";
            ajudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { chamadoToolStripMenuItem, sobreToolStripMenuItem });
            ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            // 
            // chamadoToolStripMenuItem
            // 
            chamadoToolStripMenuItem.Text = "Chamado";
            chamadoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoToolStripMenuItem });
            chamadoToolStripMenuItem.Name = "chamadoToolStripMenuItem";
            // 
            // novoToolStripMenuItem
            // 
            novoToolStripMenuItem.Text = "Novo (Suporte)";
            novoToolStripMenuItem.Name = "novoToolStripMenuItem";
            novoToolStripMenuItem.Click += novoToolStripMenuItem_Click;
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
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
