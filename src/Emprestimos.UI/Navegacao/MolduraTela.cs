namespace Gerenciador_de_Emprestimos.Navegacao
{
    /// <summary>
    /// Envolve uma tela aberta no painel. Com título, mostra a faixa que substitui a barra da janela do Windows.
    /// </summary>
    internal class MolduraTela : Panel
    {
        private readonly Form _tela;
        private readonly Panel? _faixa;
        private readonly Panel _conteudo;

        public event EventHandler? FecharClicado;

        public MolduraTela(Form tela, bool comTitulo)
        {
            _tela = tela;
            DoubleBuffered = true;
            BorderStyle = BorderStyle.FixedSingle;

            _conteudo = new Panel { Dock = DockStyle.Fill };
            tela.Location = Point.Empty;
            _conteudo.Controls.Add(tela);
            Controls.Add(_conteudo);

            if (comTitulo)
            {
                _faixa = CriarFaixa(tela);
                Controls.Add(_faixa);
            }
        }

        /// <summary>
        /// Deixa a moldura do tamanho exato da tela, no centro da área.
        /// Se a tela não couber, a rolagem aparece dentro da moldura e o título continua visível.
        /// </summary>
        public void CentralizarEm(Size area)
        {
            int alturaFaixa = _faixa?.Height ?? 0;
            Size borda = Size - ClientSize;
            Size espaco = area - borda - new Size(0, alturaFaixa);

            bool rolagemVertical = _tela.Height > espaco.Height;
            int largura = _tela.Width + (rolagemVertical ? SystemInformation.VerticalScrollBarWidth : 0);
            bool rolagemHorizontal = largura > espaco.Width;
            int altura = _tela.Height + (rolagemHorizontal ? SystemInformation.HorizontalScrollBarHeight : 0);

            var tamanho = new Size(
                Math.Min(largura, espaco.Width) + borda.Width,
                Math.Min(altura, espaco.Height) + borda.Height + alturaFaixa);

            _conteudo.AutoScroll = rolagemVertical || rolagemHorizontal;

            Bounds = new Rectangle(
                Math.Max(0, (area.Width - tamanho.Width) / 2),
                Math.Max(0, (area.Height - tamanho.Height) / 2),
                tamanho.Width, tamanho.Height);
        }

        public void RolarParaOInicio() => _conteudo.AutoScrollPosition = Point.Empty;

        // Ícone, título e X, como na barra da janela que a tela tinha
        private Panel CriarFaixa(Form tela)
        {
            var faixa = new Panel
            {
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(30),
                BackColor = Color.White
            };

            var titulo = new Label
            {
                Text = tela.Text.Trim(),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(LogicalToDeviceUnits(4), 0, 0, 0)
            };

            var fechar = new BotaoFechar
            {
                Text = "X",
                Dock = DockStyle.Right,
                Width = LogicalToDeviceUnits(44),
                FlatStyle = FlatStyle.Flat,
                AccessibleName = "Fechar tela"
            };
            fechar.FlatAppearance.BorderSize = 0;
            fechar.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            fechar.MouseEnter += (s, e) => fechar.ForeColor = Color.White;
            fechar.MouseLeave += (s, e) => fechar.ForeColor = SystemColors.ControlText;
            fechar.Click += (s, e) => FecharClicado?.Invoke(this, EventArgs.Empty);

            faixa.Controls.Add(titulo);
            faixa.Controls.Add(fechar);

            if (tela.ShowIcon && tela.Icon != null)
                faixa.Controls.Add(CriarIcone(tela.Icon));

            return faixa;
        }

        private PictureBox CriarIcone(Icon icone)
        {
            int lado = LogicalToDeviceUnits(16);
            var imagem = new Bitmap(lado, lado);

            using (Graphics desenho = Graphics.FromImage(imagem))
            using (Bitmap original = icone.ToBitmap())
            {
                desenho.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                desenho.DrawImage(original, 0, 0, lado, lado);
            }

            var caixa = new PictureBox
            {
                Dock = DockStyle.Left,
                Width = LogicalToDeviceUnits(28),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Image = imagem
            };
            caixa.Disposed += (s, e) => imagem.Dispose();

            return caixa;
        }

        // Não recebe o foco. Assim, clicar no X não dispara a validação do campo que estava sendo digitado
        private class BotaoFechar : Button
        {
            public BotaoFechar() => SetStyle(ControlStyles.Selectable, false);
        }
    }
}
