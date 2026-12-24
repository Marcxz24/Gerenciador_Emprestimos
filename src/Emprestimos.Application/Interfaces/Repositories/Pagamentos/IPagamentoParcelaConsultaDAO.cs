using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IPagamentoParcelaConsultaDAO
    {
        DataTable ConsultaClienteEmprestimo(int? codigoCliente, int? codigoEmprestimo, decimal valorJuros, decimal valorTotal, decimal valorParcela);
    }
}
