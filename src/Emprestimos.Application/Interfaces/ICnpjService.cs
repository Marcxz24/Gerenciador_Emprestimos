using Emprestimos.Domain.Models;

namespace Emprestimos.Application.Interfaces
{
    public interface ICnpjService
    {
        Task<EmpresaDTO> ConsultarCnpj(string cnpj);
    }
}
