using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Tests.Fakes
{
    /// <summary>
    /// Substitui o banco nos testes: guarda as parcelas em memória com as mesmas regras de gravação dos DAOs.
    /// </summary>
    internal class BancoFalso : IParcelaDAO, IEmprestimoDAO, IEstornoPagamentoDAO
    {
        public List<ParcelaDTO> Parcelas { get; } = new();
        public List<int> EmprestimosQuitados { get; } = new();
        public List<EstornoPagamentoDTO> Estornos { get; } = new();
        public EmprestimoDTO? EmprestimoGravado { get; private set; }
        public bool ClienteTemEmprestimoAtivo { get; set; }
        public bool ClienteInativo { get; set; }

        private ParcelaDTO Buscar(int? codigo) => Parcelas.Single(p => p.Codigo == codigo);

        public ParcelaDTO GetParcela(int codigoParcela) => Buscar(codigoParcela);
        public decimal GetValorPago(int codigoParcela) => Buscar(codigoParcela).ValorPago;
        public bool IsParcelaPaga(int codigoParcela) => Buscar(codigoParcela).StatusParcela == "PAGA";

        // Simula outra máquina alterando a parcela entre a leitura e a gravação
        public Action? AntesDeGravar { get; set; }

        private bool NaoMudou(int codigo, decimal valorPagoAnterior, decimal valorParcela)
        {
            AntesDeGravar?.Invoke();
            var parcela = Buscar(codigo);
            return parcela.StatusParcela != "PAGA" && parcela.ValorPago == valorPagoAnterior && parcela.ValorParcela == valorParcela;
        }

        public int UpdateValorPagoPartial(int codigoParcela, decimal valorPagoAnterior, decimal valorPagoTotal, decimal valorParcela)
        {
            if (!NaoMudou(codigoParcela, valorPagoAnterior, valorParcela)) return 0;
            Buscar(codigoParcela).ValorPago = valorPagoTotal;
            Buscar(codigoParcela).StatusParcela = "ABERTA";
            return 1;
        }

        public int MarkParcelaPaga(int codigoParcela, decimal valorPagoAnterior, decimal valorPagoTotal, decimal valorParcela)
        {
            if (!NaoMudou(codigoParcela, valorPagoAnterior, valorParcela)) return 0;
            Buscar(codigoParcela).ValorPago = valorPagoTotal;
            Buscar(codigoParcela).StatusParcela = "PAGA";
            return 1;
        }

        public int CountParcelasAbertas(int codigoEmprestimo) =>
            Parcelas.Count(p => p.CodigoEmprestimo == codigoEmprestimo && p.StatusParcela == "ABERTA");

        public int CountParcelasAnterioresAbertas(int codigoEmprestimo, int numeroParcela) =>
            Parcelas.Count(p => p.CodigoEmprestimo == codigoEmprestimo && p.NumeroParcela < numeroParcela && p.StatusParcela == "ABERTA");

        public int UpdateParcelaValorJuros(ParcelaDTO lida, decimal novoValor, DateTime dataUltimoCalculo)
        {
            var parcela = Buscar(lida.Codigo);
            if (parcela.ValorParcela != lida.ValorParcela || parcela.DataUltimoCalculoJuros != lida.DataUltimoCalculoJuros) return 0;
            parcela.ValorParcela = novoValor;
            parcela.DataUltimoCalculoJuros = DateOnly.FromDateTime(dataUltimoCalculo);
            parcela.StatusParcela = "ATRASADA";
            return 1;
        }

        public void QuitarEmprestimo(int CodigoEmprestimo) => EmprestimosQuitados.Add(CodigoEmprestimo);
        public bool ValidarClienteEmprestimo(string codigoCliente) => ClienteTemEmprestimoAtivo;
        public bool validarClienteInativo(string codigoClienteInativo) => ClienteInativo;

        public bool InserirDadosEmprestimo(EmprestimoDTO emprestimo)
        {
            EmprestimoGravado = emprestimo;
            return true;
        }

        public bool ValidarSequenciaEstorno(EstornoPagamentoDTO dto) =>
            !Parcelas.Any(p => p.CodigoEmprestimo == dto.CodigoEmprestimo && p.NumeroParcela > dto.NumeroParcela && p.StatusParcela == "PAGA");

        public decimal? ObterValorPago(int? codigoParcela) => Parcelas.SingleOrDefault(p => p.Codigo == codigoParcela)?.ValorPago;

        public bool EstornarPagamento(EstornoPagamentoDTO dto)
        {
            AntesDeGravar?.Invoke();
            if (Buscar(dto.CodigoParcela).ValorPago < dto.ValorEstornado) return false;
            Buscar(dto.CodigoParcela).ValorPago -= dto.ValorEstornado;
            Estornos.Add(dto);
            return true;
        }

        // Não usados nos testes
        public void AddObservacoes(int codigoParcela, string observacoes) => throw new NotSupportedException();
        public DataTable ConsultaParcela(ParcelaDTO parcela) => throw new NotSupportedException();
        public ParcelaDTO BuscarMenorParcelaAberta(int codigoEmprestimo) => throw new NotSupportedException();
        public DataTable ConsultaEmprestimos(int? CodigoCliente, string NomeCliente, string StatusEmprestimo, decimal ValorEmprestado, decimal ValorParcela, decimal ValorJurosMonetario, int? QtnParcela, decimal ValorTotal) => throw new NotSupportedException();
        public DataTable ConsultaEmprestimosPorCodigo(int codigoEmprestimo) => throw new NotSupportedException();
        public DataTable ListarEmprestimos() => throw new NotSupportedException();
        public DataTable ListarParcelasParaEstorno(EstornoPagamentoDTO dto) => throw new NotSupportedException();
    }
}
