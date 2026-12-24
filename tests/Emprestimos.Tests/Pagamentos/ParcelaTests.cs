using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Services;
using Emprestimos.Domain.Calculos;
using Emprestimos.Domain.Models;
using Emprestimos.Tests.Fakes;

namespace Emprestimos.Tests
{
    public class ParcelaTests
    {
        private const int Emprestimo = 7;
        private readonly BancoFalso _banco = new();
        private readonly ParcelaService _service;

        public ParcelaTests()
        {
            _service = new ParcelaService(_banco, _banco);

            for (int i = 1; i <= 2; i++)
                _banco.Parcelas.Add(new ParcelaDTO { Codigo = i, CodigoEmprestimo = Emprestimo, NumeroParcela = i, ValorParcela = 100m, StatusParcela = "ABERTA" });
        }

        private bool Pagar(int parcela, decimal valor, out string mensagem) =>
            _service.RealizarPagamento(parcela, Emprestimo, parcela, valor, 100m, out mensagem);

        [Fact]
        public void Pagamento_parcial_acumula_e_mantem_aberta()
        {
            Assert.True(Pagar(1, 30m, out _));
            Assert.True(Pagar(1, 20m, out _));

            Assert.Equal(50m, _banco.Parcelas[0].ValorPago);
            Assert.Equal("ABERTA", _banco.Parcelas[0].StatusParcela);
            Assert.Empty(_banco.EmprestimosQuitados);
        }

        [Fact]
        public void Parciais_que_completam_o_valor_quitam_a_parcela()
        {
            Pagar(1, 60m, out _);

            Assert.True(Pagar(1, 40m, out _));
            Assert.Equal("PAGA", _banco.Parcelas[0].StatusParcela);
            Assert.Empty(_banco.EmprestimosQuitados);
        }

        [Fact]
        public void Pagar_a_ultima_parcela_quita_o_emprestimo()
        {
            Pagar(1, 100m, out _);

            Assert.True(Pagar(2, 100m, out _));
            Assert.Equal(new[] { Emprestimo }, _banco.EmprestimosQuitados);
        }

        [Fact]
        public void Recusa_parcela_ja_paga()
        {
            Pagar(1, 100m, out _);

            Assert.False(Pagar(1, 10m, out string mensagem));
            Assert.Equal("Esta parcela já foi Paga", mensagem);
        }

        [Fact]
        public void Recusa_pular_parcela_aberta()
        {
            Assert.False(Pagar(2, 100m, out string mensagem));
            Assert.StartsWith("Existem parcelas anteriores em aberto.", mensagem);
            Assert.Equal(0m, _banco.Parcelas[1].ValorPago);
        }

        [Fact]
        public void Recusa_valor_maior_que_a_parcela()
        {
            Pagar(1, 60m, out _);

            Assert.False(Pagar(1, 40.01m, out string mensagem));
            Assert.Equal("O valor informado não pode ser maior que o valor da parcela.", mensagem);
            Assert.Equal(60m, _banco.Parcelas[0].ValorPago);
        }

        [Theory]
        [InlineData(30)]  // parcial
        [InlineData(100)] // quitação
        public void Nao_sobrescreve_pagamento_feito_em_outra_maquina(decimal valor)
        {
            _banco.AntesDeGravar = () => _banco.Parcelas[0].ValorPago = 50m;

            Assert.False(Pagar(1, valor, out string mensagem));
            Assert.StartsWith("Esta parcela foi alterada em outra máquina.", mensagem);
            Assert.Equal(50m, _banco.Parcelas[0].ValorPago);
        }

        [Fact]
        public void Nao_aplica_juros_duas_vezes_quando_outra_maquina_ja_aplicou()
        {
            var lidaAntes = new ParcelaDTO { Codigo = 1, ValorParcela = 100m, PercentualJuros = 10m, TipoJuros = "MENSAL", DataVencimento = new DateOnly(2026, 1, 31) };
            _banco.Parcelas[0].ValorParcela = 110m;
            _banco.Parcelas[0].DataUltimoCalculoJuros = new DateOnly(2026, 2, 28);

            Assert.Throws<ErroOperacaoException>(() => _service.RecalcularJuros(lidaAntes));
            Assert.Equal(110m, _banco.Parcelas[0].ValorParcela);
        }

        [Theory]
        [InlineData("DIARIO", "2026-02-01")]
        [InlineData("MENSAL", "2026-02-28")]
        public void Recalcular_aplica_um_periodo_e_avanca_a_data(string tipo, string novaData)
        {
            var parcela = _banco.Parcelas[0];
            parcela.TipoJuros = tipo;
            parcela.PercentualJuros = 10m;
            parcela.ValorParcela = 100.55m;
            parcela.DataVencimento = new DateOnly(2026, 1, 31);

            Assert.True(_service.RecalcularJuros(parcela));

            Assert.Equal(110.61m, parcela.ValorParcela); // 110,605 arredonda para cima
            Assert.Equal(DateOnly.Parse(novaData), parcela.DataUltimoCalculoJuros);
            Assert.Equal("ATRASADA", parcela.StatusParcela);
        }

        [Fact]
        public void Atraso_usa_o_ultimo_calculo_quando_existe()
        {
            var parcela = new ParcelaDTO { DataVencimento = new DateOnly(2026, 1, 10) };

            Assert.False(CalculadoraParcela.EstaEmAtraso(parcela, new DateTime(2026, 1, 10)));
            Assert.True(CalculadoraParcela.EstaEmAtraso(parcela, new DateTime(2026, 1, 11)));

            parcela.DataUltimoCalculoJuros = new DateOnly(2026, 2, 10);
            Assert.False(CalculadoraParcela.EstaEmAtraso(parcela, new DateTime(2026, 1, 11)));
        }
    }
}
