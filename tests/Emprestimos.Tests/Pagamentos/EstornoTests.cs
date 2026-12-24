using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Services;
using Emprestimos.Domain.Models;
using Emprestimos.Tests.Fakes;

namespace Emprestimos.Tests
{
    public class EstornoTests
    {
        private readonly BancoFalso _banco = new();
        private readonly EstornoPagamentoService _service;

        public EstornoTests()
        {
            _service = new EstornoPagamentoService(_banco);
            _banco.Parcelas.Add(new ParcelaDTO { Codigo = 1, CodigoEmprestimo = 7, NumeroParcela = 1, ValorParcela = 100m, ValorPago = 100m, StatusParcela = "PAGA" });
            _banco.Parcelas.Add(new ParcelaDTO { Codigo = 2, CodigoEmprestimo = 7, NumeroParcela = 2, ValorParcela = 100m, StatusParcela = "ABERTA" });
        }

        private static EstornoPagamentoDTO Estorno(int parcela, decimal valor) =>
            new() { CodigoParcela = parcela, NumeroParcela = parcela, CodigoEmprestimo = 7, ValorEstornado = valor };

        [Theory]
        [InlineData(100, 0)]
        [InlineData(40, 60)]
        public void Estorna_total_ou_parcial(decimal valor, decimal saldo)
        {
            Assert.True(_service.EstornarPagamento(Estorno(1, valor)));
            Assert.Equal(saldo, _banco.Parcelas[0].ValorPago);
        }

        [Fact]
        public void Recusa_estorno_fora_da_ordem()
        {
            _banco.Parcelas[1].ValorPago = 100m;
            _banco.Parcelas[1].StatusParcela = "PAGA";

            Recusa(Estorno(1, 100m), "Existem parcelas posteriores");
        }

        [Fact]
        public void Recusa_valor_maior_que_o_pago() => Recusa(Estorno(1, 100.01m), "Bloqueio: Valor de estorno");

        [Fact]
        public void Recusa_parcela_sem_saldo_pago() => Recusa(Estorno(2, 10m), "Bloqueio: Esta parcela não possui saldo pago");

        [Fact]
        public void Recusa_parcela_inexistente() => Recusa(Estorno(99, 10m), "Bloqueio: Parcela não encontrada");

        [Fact]
        public void Recusa_quando_outra_maquina_ja_estornou()
        {
            _banco.AntesDeGravar = () => _banco.Parcelas[0].ValorPago = 0m;

            Recusa(Estorno(1, 100m), "Não foi possível concluir o estorno.");
        }

        private void Recusa(EstornoPagamentoDTO dto, string inicioDaMensagem)
        {
            var erro = Assert.Throws<ErroOperacaoException>(() => _service.EstornarPagamento(dto));

            Assert.StartsWith(inicioDaMensagem, erro.Message);
            Assert.Empty(_banco.Estornos);
        }
    }
}
