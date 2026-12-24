using Emprestimos.Domain.Models;

namespace Emprestimos.Domain.Calculos
{
    /// <summary>
    /// Cálculos financeiros do empréstimo: juros, total e valor de cada parcela.
    /// </summary>
    public static class CalculadoraEmprestimo
    {
        // Executa a cadeia de cálculos financeiros.
        // Retorna false se a quantidade de parcelas for inválida (juros e total são calculados mesmo assim).
        public static bool Calcular(EmprestimoDTO emprestimo)
        {
            CalcularJurosMonetario(emprestimo);
            SomarJurosAoTotal(emprestimo);
            return DividirParcelas(emprestimo);
        }

        // Juros compostos: Montante = Valor * (1 + taxa)^n
        // A taxa informada vale por período, conforme o tipo de juros:
        //   - DIARIO: taxa ao dia, n = quantidade de parcelas diárias
        //   - MENSAL: taxa ao mês, n = quantidade de parcelas mensais
        private static void CalcularJurosMonetario(EmprestimoDTO emprestimo)
        {
            decimal taxa = emprestimo.ValorJurosPercentual / 100m;
            int periodos = Math.Max(emprestimo.QuantidadeParcela, 1);

            decimal fator = 1m;
            for (int i = 0; i < periodos; i++)
                fator *= (1m + taxa);

            decimal montante = Math.Round(emprestimo.ValorEmprestado * fator, 2, MidpointRounding.AwayFromZero);
            emprestimo.ValorJurosMonetario = montante - emprestimo.ValorEmprestado;
        }

        private static void SomarJurosAoTotal(EmprestimoDTO emprestimo)
        {
            emprestimo.ValorTotal = emprestimo.ValorEmprestado + emprestimo.ValorJurosMonetario;
        }

        private static bool DividirParcelas(EmprestimoDTO emprestimo)
        {
            // Validação de negócio: limite de parcelas
            if (emprestimo.QuantidadeParcela >= 1 && emprestimo.QuantidadeParcela <= 100)
            {
                emprestimo.ValorParcela = emprestimo.ValorTotal / emprestimo.QuantidadeParcela;
                return true;
            }

            return false;
        }
    }
}
