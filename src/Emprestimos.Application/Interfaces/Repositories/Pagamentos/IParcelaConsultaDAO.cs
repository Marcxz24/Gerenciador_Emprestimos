using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IParcelaConsultaDAO
    {
        DataTable ConsultaParcela(int? CodigoEmprestimo, int? CodigoCliente, string NomeCliente, string StatusParcela, decimal ValorTotal, decimal ValorParcela, int? NumeroParcela);
    }
}
