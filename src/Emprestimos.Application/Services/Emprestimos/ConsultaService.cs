using Emprestimos.Application.Interfaces;
using System.Data;

namespace Emprestimos.Application.Services
{
    public class ConsultaService
    {
        private readonly IEmprestimosConsultaDAO _emprestimosConsultaDao;
        private readonly IParcelaConsultaDAO _parcelaConsultaDao;
        private readonly IPagamentoParcelaConsultaDAO _pagamentoParcelaConsultaDao;

        public ConsultaService(IEmprestimosConsultaDAO emprestimosConsultaDao, IParcelaConsultaDAO parcelaConsultaDao, IPagamentoParcelaConsultaDAO pagamentoParcelaConsultaDao)
        {
            _emprestimosConsultaDao = emprestimosConsultaDao;
            _parcelaConsultaDao = parcelaConsultaDao;
            _pagamentoParcelaConsultaDao = pagamentoParcelaConsultaDao;
        }

        public DataTable ConsultaEmprestimos(int? CodigoCliente, string NomeCliente, string StatusEmprestimo, decimal ValorEmprestado, decimal ValorParcela, decimal ValorJurosMonetario, int? QtnParcela, decimal ValorTotal) => _emprestimosConsultaDao.ConsultaEmprestimos(CodigoCliente, NomeCliente, StatusEmprestimo, ValorEmprestado, ValorParcela, ValorJurosMonetario, QtnParcela, ValorTotal);

        public DataTable ConsultaParcela(int? CodigoEmprestimo, int? CodigoCliente, string NomeCliente, string StatusParcela, decimal ValorTotal, decimal ValorParcela, int? NumeroParcela) => _parcelaConsultaDao.ConsultaParcela(CodigoEmprestimo, CodigoCliente, NomeCliente, StatusParcela, ValorTotal, ValorParcela, NumeroParcela);

        public DataTable ConsultaClienteEmprestimo(int? codigoCliente, int? codigoEmprestimo, decimal valorJuros, decimal valorTotal, decimal valorParcela) => _pagamentoParcelaConsultaDao.ConsultaClienteEmprestimo(codigoCliente, codigoEmprestimo, valorJuros, valorTotal, valorParcela);
    }
}
