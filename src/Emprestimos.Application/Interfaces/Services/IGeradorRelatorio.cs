using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IGeradorRelatorio
    {
        decimal ValorTotalReceber { get; set; }
        int NumeroDeRegistros { get; set; }
        decimal ValorTotalEmprestado { get; set; }

        void RelatorioEmprestimoPdf(DataTable tabela);
        void RelatorioParcelas(DataTable dataTable);
    }
}
