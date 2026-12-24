using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IEstornoPagamentoDAO
    {
        bool ValidarSequenciaEstorno(EstornoPagamentoDTO dto);
        decimal? ObterValorPago(int? codigoParcela);
        bool EstornarPagamento(EstornoPagamentoDTO dto);
        DataTable ListarParcelasParaEstorno(EstornoPagamentoDTO dto);
    }
}
