namespace Gerenciador_de_Emprestimos
{
    partial class frmTelaIncial
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTelaIncial));
            painelLogoSistema = new Panel();
            lblTituloInicial = new Label();
            lblTituloSistemas = new Label();
            picBoxLogoSistema2 = new PictureBox();
            picBoxLogoSistema = new PictureBox();
            btnListaEmprestimos = new Button();
            lblListaEmprestimos = new Label();
            btnAtualizarLista = new Button();
            btnLembretes = new Button();
            btnNovoLembrete = new Button();
            panelDataGridListarEmprestimos = new Panel();
            dataGridListaEmprestimos = new DataGridView();
            flwMuralLembretes = new FlowLayoutPanel();
            btnLimparListaEmprestimos = new Button();
            painelLogoSistema.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBoxLogoSistema2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxLogoSistema).BeginInit();
            panelDataGridListarEmprestimos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridListaEmprestimos).BeginInit();
            SuspendLayout();
            // 
            // painelLogoSistema
            // 
            resources.ApplyResources(painelLogoSistema, "painelLogoSistema");
            painelLogoSistema.BackColor = Color.Transparent;
            painelLogoSistema.Controls.Add(lblTituloInicial);
            painelLogoSistema.Controls.Add(lblTituloSistemas);
            painelLogoSistema.Controls.Add(picBoxLogoSistema2);
            painelLogoSistema.Controls.Add(picBoxLogoSistema);
            painelLogoSistema.Name = "painelLogoSistema";
            // 
            // lblTituloInicial
            // 
            resources.ApplyResources(lblTituloInicial, "lblTituloInicial");
            lblTituloInicial.BackColor = Color.Transparent;
            lblTituloInicial.Name = "lblTituloInicial";
            // 
            // lblTituloSistemas
            // 
            resources.ApplyResources(lblTituloSistemas, "lblTituloSistemas");
            lblTituloSistemas.BackColor = Color.Transparent;
            lblTituloSistemas.Name = "lblTituloSistemas";
            // 
            // picBoxLogoSistema2
            // 
            resources.ApplyResources(picBoxLogoSistema2, "picBoxLogoSistema2");
            picBoxLogoSistema2.BackColor = Color.Transparent;
            picBoxLogoSistema2.Name = "picBoxLogoSistema2";
            picBoxLogoSistema2.TabStop = false;
            // 
            // picBoxLogoSistema
            // 
            resources.ApplyResources(picBoxLogoSistema, "picBoxLogoSistema");
            picBoxLogoSistema.BackColor = Color.Transparent;
            picBoxLogoSistema.Image = Properties.Resources.emprestimo_seguro;
            picBoxLogoSistema.Name = "picBoxLogoSistema";
            picBoxLogoSistema.TabStop = false;
            // 
            // btnListaEmprestimos
            // 
            resources.ApplyResources(btnListaEmprestimos, "btnListaEmprestimos");
            btnListaEmprestimos.Name = "btnListaEmprestimos";
            btnListaEmprestimos.UseVisualStyleBackColor = true;
            btnListaEmprestimos.Click += btnListaEmprestimos_Click;
            // 
            // lblListaEmprestimos
            // 
            resources.ApplyResources(lblListaEmprestimos, "lblListaEmprestimos");
            lblListaEmprestimos.BackColor = Color.Transparent;
            lblListaEmprestimos.ForeColor = SystemColors.MenuText;
            lblListaEmprestimos.Name = "lblListaEmprestimos";
            // 
            // btnAtualizarLista
            // 
            resources.ApplyResources(btnAtualizarLista, "btnAtualizarLista");
            btnAtualizarLista.ForeColor = SystemColors.HotTrack;
            btnAtualizarLista.Name = "btnAtualizarLista";
            btnAtualizarLista.UseVisualStyleBackColor = true;
            btnAtualizarLista.Click += btnAtualizarLista_Click;
            // 
            // btnLembretes
            // 
            resources.ApplyResources(btnLembretes, "btnLembretes");
            btnLembretes.Name = "btnLembretes";
            btnLembretes.UseVisualStyleBackColor = true;
            btnLembretes.Click += btnNovoLembrete_Click;
            // 
            // btnNovoLembrete
            // 
            resources.ApplyResources(btnNovoLembrete, "btnNovoLembrete");
            btnNovoLembrete.Image = Properties.Resources.alfinete;
            btnNovoLembrete.Name = "btnNovoLembrete";
            btnNovoLembrete.UseVisualStyleBackColor = true;
            btnNovoLembrete.Click += btnNovoLembrete_Click_1;
            // 
            // panelDataGridListarEmprestimos
            // 
            resources.ApplyResources(panelDataGridListarEmprestimos, "panelDataGridListarEmprestimos");
            panelDataGridListarEmprestimos.BackColor = Color.Transparent;
            panelDataGridListarEmprestimos.Controls.Add(dataGridListaEmprestimos);
            panelDataGridListarEmprestimos.Name = "panelDataGridListarEmprestimos";
            // 
            // dataGridListaEmprestimos
            // 
            resources.ApplyResources(dataGridListaEmprestimos, "dataGridListaEmprestimos");
            dataGridListaEmprestimos.AllowUserToAddRows = false;
            dataGridListaEmprestimos.AllowUserToDeleteRows = false;
            dataGridListaEmprestimos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridListaEmprestimos.Name = "dataGridListaEmprestimos";
            dataGridListaEmprestimos.ReadOnly = true;
            dataGridListaEmprestimos.CellDoubleClick += dataGridListaEmprestimos_CellDoubleClick;
            // 
            // flwMuralLembretes
            // 
            resources.ApplyResources(flwMuralLembretes, "flwMuralLembretes");
            flwMuralLembretes.BackColor = Color.Transparent;
            flwMuralLembretes.Name = "flwMuralLembretes";
            // 
            // btnLimparListaEmprestimos
            // 
            resources.ApplyResources(btnLimparListaEmprestimos, "btnLimparListaEmprestimos");
            btnLimparListaEmprestimos.Name = "btnLimparListaEmprestimos";
            btnLimparListaEmprestimos.UseVisualStyleBackColor = true;
            btnLimparListaEmprestimos.Click += btnLimparListaEmprestimos_Click;
            // 
            // frmTelaIncial
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.AliceBlue;
            BackgroundImage = Properties.Resources.gra_cad_cliente;
            Controls.Add(flwMuralLembretes);
            Controls.Add(btnLimparListaEmprestimos);
            Controls.Add(panelDataGridListarEmprestimos);
            Controls.Add(btnLembretes);
            Controls.Add(btnAtualizarLista);
            Controls.Add(lblListaEmprestimos);
            Controls.Add(btnListaEmprestimos);
            Controls.Add(painelLogoSistema);
            Controls.Add(btnNovoLembrete);
            DoubleBuffered = true;
            Name = "frmTelaIncial";
            Resize += frmTelaIncial_Resize;
            painelLogoSistema.ResumeLayout(false);
            painelLogoSistema.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBoxLogoSistema2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxLogoSistema).EndInit();
            panelDataGridListarEmprestimos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridListaEmprestimos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel painelLogoSistema;
        private PictureBox picBoxLogoSistema2;
        private Label lblTituloInicial;
        private Label lblTituloSistemas;
        private PictureBox picBoxLogoSistema;
        private Button btnListaEmprestimos;
        private Label lblListaEmprestimos;
        private Button btnAtualizarLista;
        private Button btnLembretes;
        private Button btnNovoLembrete;
        private Panel panelDataGridListarEmprestimos;
        private FlowLayoutPanel flwMuralLembretes;
        private Button btnLimparListaEmprestimos;
        private DataGridView dataGridListaEmprestimos;
    }
}
