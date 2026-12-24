using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IEmprestimoDAO
    {
        ParcelaDTO BuscarMenorParcelaAberta(int codigoEmprestimo);
        DataTable ConsultaEmprestimos(int? CodigoCliente, string NomeCliente, string StatusEmprestimo, decimal ValorEmprestado, decimal ValorParcela, decimal ValorJurosMonetario, int? QtnParcela, decimal ValorTotal);
        DataTable ConsultaEmprestimosPorCodigo(int codigoEmprestimo);
        bool ValidarClienteEmprestimo(string codigoCliente);
        bool validarClienteInativo(string codigoClienteInativo);
        bool InserirDadosEmprestimo(EmprestimoDTO emprestimo);
        void QuitarEmprestimo(int CodigoEmprestimo);
        DataTable ListarEmprestimos();
    }
}
