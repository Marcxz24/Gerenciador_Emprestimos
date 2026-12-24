using Emprestimos.Domain.Models;

namespace Emprestimos.Domain.Calculos
{
    /// <summary>
    /// Cálculos da parcela: vencimento, atraso e juros por período.
    /// </summary>
    public static class CalculadoraParcela
    {
        // Vencimento da parcela de número informado (1, 2, 3...), a partir do vencimento inicial
        public static DateTime CalcularVencimento(EmprestimoDTO emprestimo, int numeroParcela)
        {
            DateTime vencimentoInicial = emprestimo.DataVencimentoInicial.ToDateTime(TimeOnly.MinValue);

            return emprestimo.TipoJuros == "DIARIO"
                ? vencimentoInicial.AddDays(numeroParcela - 1)
                : vencimentoInicial.AddMonths(numeroParcela - 1);
        }

        // Se já houve cálculo de juros, usa essa data. Se não, usa o vencimento.
        public static DateTime ObterReferencia(ParcelaDTO parcela)
        {
            return parcela.DataUltimoCalculoJuros.HasValue
                ? parcela.DataUltimoCalculoJuros.Value.ToDateTime(TimeOnly.MinValue)
                : parcela.DataVencimento.ToDateTime(TimeOnly.MinValue);
        }

        public static bool EstaEmAtraso(ParcelaDTO parcela, DateTime hoje)
        {
            return hoje > ObterReferencia(parcela).Date;
        }

        // Aplica a taxa de um período sobre o valor atual da parcela
        public static decimal CalcularValorComJuros(ParcelaDTO parcela)
        {
            decimal taxa = parcela.PercentualJuros / 100m;
            return Math.Round(parcela.ValorParcela * (1m + taxa), 2, MidpointRounding.AwayFromZero);
        }

        // Avança a data de controle em um período: um dia (DIARIO) ou um mês (demais)
        public static DateTime AvancarReferencia(ParcelaDTO parcela)
        {
            DateTime referencia = ObterReferencia(parcela);
            return parcela.TipoJuros == "DIARIO" ? referencia.AddDays(1) : referencia.AddMonths(1);
        }
    }
}
