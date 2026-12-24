using Emprestimos.Application.Services;
using Emprestimos.Domain.Calculos;
using Emprestimos.Domain.Models;
using Emprestimos.Tests.Fakes;

namespace Emprestimos.Tests
{
    public class EmprestimoTests
    {
        private readonly BancoFalso _banco = new();
        private readonly EmprestimoServices _service;

        public EmprestimoTests() => _service = new EmprestimoServices(_banco);

        [Theory]
        [InlineData("DIARIO", 1000, 1, 10, 1104.62)]
        [InlineData("MENSAL", 1000, 10, 3, 1331.00)]
        [InlineData("MENSAL", 500, 0, 5, 500.00)]
        public void Calcula_juros_compostos_por_periodo(string tipo, decimal valor, decimal taxa, int parcelas, decimal totalEsperado)
        {
            var dto = new EmprestimoDTO { TipoJuros = tipo, ValorEmprestado = valor, ValorJurosPercentual = taxa, QuantidadeParcela = parcelas };

            Assert.True(_service.CalcularEmprestimoCompleto(dto, out string mensagem));

            Assert.Equal("", mensagem);
            Assert.Equal(totalEsperado, dto.ValorTotal);
            Assert.Equal(totalEsperado - valor, dto.ValorJurosMonetario);
            Assert.Equal(totalEsperado / parcelas, dto.ValorParcela);
        }

        [Fact]
        public void Mais_de_100_parcelas_devolve_mensagem()
        {
            var dto = new EmprestimoDTO { TipoJuros = "MENSAL", ValorEmprestado = 100, QuantidadeParcela = 101 };

            Assert.False(_service.CalcularEmprestimoCompleto(dto, out string mensagem));
            Assert.Equal("Quantidade de parcelas inválida (Máximo 100).", mensagem);
        }

        [Theory]
        [InlineData("DIARIO", 1, "2026-01-31")]
        [InlineData("DIARIO", 3, "2026-02-02")]
        [InlineData("MENSAL", 2, "2026-02-28")]
        [InlineData("MENSAL", 3, "2026-03-31")]
        public void Vencimento_avanca_conforme_o_tipo_de_juros(string tipo, int numero, string esperado)
        {
            var dto = new EmprestimoDTO { TipoJuros = tipo, DataVencimentoInicial = new DateOnly(2026, 1, 31) };

            Assert.Equal(DateTime.Parse(esperado), CalculadoraParcela.CalcularVencimento(dto, numero));
        }

        [Theory]
        [InlineData(false, false, true, "")]
        [InlineData(true, false, false, "Este Cliente Já está com um Emprestimo 'ATIVO'")]
        [InlineData(false, true, false, "Não é possível realizar emprestimos para Clientes 'INATIVOS'")]
        public void Valida_situacao_do_cliente(bool temAtivo, bool inativo, bool permitido, string mensagemEsperada)
        {
            _banco.ClienteTemEmprestimoAtivo = temAtivo;
            _banco.ClienteInativo = inativo;

            Assert.Equal(permitido, _service.ClientePodeReceberEmprestimo("1", out string mensagem));
            Assert.Equal(mensagemEsperada, mensagem);
        }

        [Fact]
        public void Gerar_emprestimo_ativa_e_grava()
        {
            var dto = new EmprestimoDTO { StatusEmprestimo = "QUITADO" };

            Assert.True(_service.GerarEmprestimo(dto));
            Assert.Same(dto, _banco.EmprestimoGravado);
            Assert.Equal("ATIVO", dto.StatusEmprestimo);
            Assert.Equal(DateOnly.FromDateTime(DateTime.Today), dto.DataEmprestimo);
        }
    }
}
