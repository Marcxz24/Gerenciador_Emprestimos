using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Calculos;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Services
{
    public class EmprestimoServices
    {
        private readonly IEmprestimoDAO _emprestimoDao;

        public EmprestimoServices(IEmprestimoDAO emprestimoDao)
        {
            _emprestimoDao = emprestimoDao;
        }

        // Retorna false, com a mensagem para a tela, se a quantidade de parcelas for inválida
        public bool CalcularEmprestimoCompleto(EmprestimoDTO emprestimo, out string mensagem)
        {
            bool parcelasValidas = CalculadoraEmprestimo.Calcular(emprestimo);
            mensagem = parcelasValidas ? "" : "Quantidade de parcelas inválida (Máximo 100).";
            return parcelasValidas;
        }

        // Data anterior à mínima aceita pelo sistema
        public bool DataAnteriorAoMinimo(DateOnly data)
        {
            return data < new DateOnly(2025, 1, 1);
        }

        // Data anterior ao dia de hoje
        public bool DataRetroativa(DateOnly data)
        {
            return data < DateOnly.FromDateTime(DateTime.Today);
        }

        // Regras que impedem o cliente de receber um novo empréstimo
        public bool ClientePodeReceberEmprestimo(string codigoCliente, out string mensagem)
        {
            mensagem = "";

            // Impede que um cliente pegue dois empréstimos ao mesmo tempo
            if (_emprestimoDao.ValidarClienteEmprestimo(codigoCliente))
            {
                mensagem = "Este Cliente Já está com um Emprestimo 'ATIVO'";
                return false;
            }

            // Impede que clientes bloqueados/inativos operem
            if (_emprestimoDao.validarClienteInativo(codigoCliente))
            {
                mensagem = "Não é possível realizar emprestimos para Clientes 'INATIVOS'";
                return false;
            }

            return true;
        }

        // Ativa o empréstimo com a data de hoje e grava com as parcelas
        public bool GerarEmprestimo(EmprestimoDTO emprestimo)
        {
            emprestimo.StatusEmprestimo = "ATIVO";
            emprestimo.DataEmprestimo = DateOnly.FromDateTime(DateTime.Today);

            return _emprestimoDao.InserirDadosEmprestimo(emprestimo);
        }

        public ParcelaDTO BuscarMenorParcelaAberta(int codigoEmprestimo) => _emprestimoDao.BuscarMenorParcelaAberta(codigoEmprestimo);

        public DataTable ListarEmprestimos() => _emprestimoDao.ListarEmprestimos();
    }
}
