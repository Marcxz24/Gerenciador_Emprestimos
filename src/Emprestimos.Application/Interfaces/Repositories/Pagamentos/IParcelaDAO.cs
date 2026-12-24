using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IParcelaDAO
    {
        ParcelaDTO GetParcela(int codigoParcela);
        decimal GetValorPago(int codigoParcela);
        int UpdateValorPagoPartial(int codigoParcela, decimal valorPagoAnterior, decimal valorPagoTotal, decimal valorParcela);
        int MarkParcelaPaga(int codigoParcela, decimal valorPagoAnterior, decimal valorPagoTotal, decimal valorParcela);
        int CountParcelasAbertas(int codigoEmprestimo);
        int CountParcelasAnterioresAbertas(int codigoEmprestimo, int numeroParcela);
        int UpdateParcelaValorJuros(ParcelaDTO parcela, decimal novoValor, DateTime dataUltimoCalculo);
        void AddObservacoes(int codigoParcela, string observacoes);
        bool IsParcelaPaga(int codigoParcela);
        DataTable ConsultaParcela(ParcelaDTO parcela);
    }
}
