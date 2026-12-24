using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IEmprestimosConsultaDAO
    {
        DataTable ConsultaEmprestimos(int? CodigoCliente, string NomeCliente, string StatusEmprestimo, decimal ValorEmprestado, decimal ValorParcela, decimal ValorJurosMonetario, int? QtnParcela, decimal ValorTotal);
        DataTable ConsultaEmprestimosPorCodigo(int codigoEmprestimo);
    }
}
