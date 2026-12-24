namespace Emprestimos.Application.Exceptions
{
    /// <summary>
    /// Erro cuja mensagem já está pronta para ser exibida ao usuário pela tela.
    /// </summary>
    public class ErroOperacaoException : Exception
    {
        public ErroOperacaoException(string mensagem, Exception? causa = null) : base(mensagem, causa)
        {
        }
    }
}
