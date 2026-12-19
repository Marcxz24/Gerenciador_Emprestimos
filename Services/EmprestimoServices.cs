using Gerenciador_de_Emprestimos.Database;
using Gerenciador_de_Emprestimos.Models;
using Gerenciador_de_Emprestimos.Utils;
using MySql.Data.MySqlClient;

namespace Gerenciador_de_Emprestimos.Services
{
    internal class EmprestimoServices
    {
        // Executa a cadeia de cálculos financeiros
        public void CalcularEmprestimoCompleto(EmprestimoDTO emprestimo)
        {
            CalcularJurosMonetario(emprestimo);
            SomarJurosAoTotal(emprestimo);
            DividirParcelas(emprestimo);
        }

        // Juros compostos: Montante = Valor * (1 + taxa)^n
        // A taxa informada vale por período, conforme o tipo de juros:
        //   - DIARIO: taxa ao dia, n = quantidade de parcelas diárias
        //   - MENSAL: taxa ao mês, n = quantidade de parcelas mensais
        private void CalcularJurosMonetario(EmprestimoDTO emprestimo)
        {
            decimal taxa = emprestimo.ValorJurosPercentual / 100m;
            int periodos = Math.Max(emprestimo.QuantidadeParcela, 1);

            decimal fator = 1m;
            for (int i = 0; i < periodos; i++)
                fator *= (1m + taxa);

            decimal montante = Math.Round(emprestimo.ValorEmprestado * fator, 2, MidpointRounding.AwayFromZero);
            emprestimo.ValorJurosMonetario = montante - emprestimo.ValorEmprestado;
        }

        private void SomarJurosAoTotal(EmprestimoDTO emprestimo)
        {
            emprestimo.ValorTotal = emprestimo.ValorEmprestado + emprestimo.ValorJurosMonetario;
        }

        public bool DividirParcelas(EmprestimoDTO emprestimo)
        {
            // Validação de negócio: limite de parcelas
            if (emprestimo.QuantidadeParcela >= 1 && emprestimo.QuantidadeParcela <= 100)
            {
                emprestimo.ValorParcela = emprestimo.ValorTotal / emprestimo.QuantidadeParcela;
                return true;
            }
            else
            {
                Funcoes.MensagemWarning("Quantidade de parcelas inválida (Máximo 100).");
                return false;
            }
        }

        public void PrepararAtivacao(EmprestimoDTO emprestimo)
        {
            emprestimo.StatusEmprestimo = "ATIVO";
            emprestimo.DataEmprestimo = DateOnly.FromDateTime(DateTime.Today);
        }
    }
}