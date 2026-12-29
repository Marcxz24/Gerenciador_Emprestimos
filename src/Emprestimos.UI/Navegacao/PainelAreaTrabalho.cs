namespace Gerenciador_de_Emprestimos.Navegacao
{
    /// <summary>
    /// Painel que recebe as telas do sistema. O desenho em memória evita que ele pisque.
    /// </summary>
    internal class PainelAreaTrabalho : Panel
    {
        public PainelAreaTrabalho()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
