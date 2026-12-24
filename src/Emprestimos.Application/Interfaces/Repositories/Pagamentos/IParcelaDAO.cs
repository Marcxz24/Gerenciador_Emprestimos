using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IParcelaDAO
    {
        ParcelaDTO GetParcela(int codigoParcela);
        decimal GetValorPago(int codigoParcela);
        void UpdateValorPagoPartial(int codigoParcela, decimal valorPagoTotal);
        int MarkParcelaPaga(int codigoParcela, decimal valorPagoTotal);
        int CountParcelasAbertas(int codigoEmprestimo);
        int CountParcelasAnterioresAbertas(int codigoEmprestimo, int numeroParcela);
        int UpdateParcelaValorJuros(int codigoParcela, decimal novoValor, DateTime dataUltimoCalculo);
        void AddObservacoes(int codigoParcela, string observacoes);
        bool IsParcelaPaga(int codigoParcela);
        DataTable ConsultaParcela(ParcelaDTO parcela);
    }
}
