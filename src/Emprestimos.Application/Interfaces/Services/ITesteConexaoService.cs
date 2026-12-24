namespace Emprestimos.Application.Interfaces
{
    public interface ITesteConexaoService
    {
        // Retorna false, com a mensagem para a tela, se não for possível acessar o banco
        bool Testar(out string mensagem);
    }
}
