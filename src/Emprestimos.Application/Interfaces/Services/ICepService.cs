namespace Emprestimos.Application.Interfaces
{
    public interface ICepService
    {
        Task<dynamic> ConsultarCep(string cep);
    }
}
