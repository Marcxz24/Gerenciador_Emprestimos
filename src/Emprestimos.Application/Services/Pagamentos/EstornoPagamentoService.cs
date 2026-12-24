using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Services
{
    // Regras de negócio do estorno de pagamento.
    public class EstornoPagamentoService
    {
        private readonly IEstornoPagamentoDAO _estornoDao;

        public EstornoPagamentoService(IEstornoPagamentoDAO estornoDao)
        {
            _estornoDao = estornoDao;
        }

        public DataTable ListarParcelasParaEstorno(EstornoPagamentoDTO dto) => _estornoDao.ListarParcelasParaEstorno(dto);

        // Valida e executa o estorno. Regra violada lança ErroOperacaoException com a mensagem para a tela.
        public bool EstornarPagamento(EstornoPagamentoDTO dto)
        {
            if (!_estornoDao.ValidarSequenciaEstorno(dto))
                throw new ErroOperacaoException("Existem parcelas posteriores (ex: 3, 4...) que já estão pagas.\n\nPara manter a integridade, você deve estornar as parcelas na ordem inversa (da última paga para a primeira).");

            decimal? valorPago = _estornoDao.ObterValorPago(dto.CodigoParcela);

            if (valorPago == null)
                throw new ErroOperacaoException("Bloqueio: Parcela não encontrada no sistema.");

            if (valorPago <= 0)
                throw new ErroOperacaoException("Bloqueio: Esta parcela não possui saldo pago disponível para estorno.");

            if (dto.ValorEstornado > valorPago)
                throw new ErroOperacaoException($"Bloqueio: Valor de estorno ({dto.ValorEstornado:C2}) maior que o saldo pago ({valorPago:C2}).");

            // O DAO só grava se ainda houver saldo pago suficiente no momento do estorno
            if (!_estornoDao.EstornarPagamento(dto))
                throw new ErroOperacaoException("Não foi possível concluir o estorno. A parcela pode ter sido alterada em outra máquina: busque-a novamente.");

            return true;
        }
    }
}
