namespace Emprestimos.Application.Interfaces
{
    public interface IWhatsAppService
    {
        void EnviarMensagem(string telefone, string mensagem);
    }
}
