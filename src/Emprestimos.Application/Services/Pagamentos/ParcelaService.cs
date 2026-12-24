using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Calculos;
using Emprestimos.Domain.Models;

namespace Emprestimos.Application.Services
{
    // Serviço com regras de negócio relacionadas a parcelas.
    public class ParcelaService
    {
        private const string ParcelaAlterada = "Esta parcela foi alterada em outra máquina. Busque a parcela novamente e confira os valores.";

        private readonly IParcelaDAO _parcelaDao;
        private readonly IEmprestimoDAO _emprestimoDao;

        public ParcelaService(IParcelaDAO parcelaDao, IEmprestimoDAO emprestimoDao)
        {
            _parcelaDao = parcelaDao;
            _emprestimoDao = emprestimoDao;
        }

        // Busca a parcela pelo código
        public ParcelaDTO GetParcela(int codigoParcela)
        {
            return _parcelaDao.GetParcela(codigoParcela);
        }

        // Realiza validações de negócio e aplica pagamento parcial ou quitação.
        public bool RealizarPagamento(int codigoParcela, int codigoEmprestimo, int numeroParcela, decimal valorInformado, decimal valorParcela, out string mensagem)
        {
            mensagem = "";

            // Parcela já paga?
            if (_parcelaDao.IsParcelaPaga(codigoParcela))
            {
                mensagem = "Esta parcela já foi Paga";
                return false;
            }

            // Bloqueia pular parcelas
            if (_parcelaDao.CountParcelasAnterioresAbertas(codigoEmprestimo, numeroParcela) > 0)
            {
                mensagem = "Existem parcelas anteriores em aberto. Efetue o pagamento das parcelas anteriores antes de pagar esta parcela.";
                return false;
            }

            // Cálculo para amortização parcial
            decimal valorPagoAtual = _parcelaDao.GetValorPago(codigoParcela);
            decimal novoTotal = valorPagoAtual + valorInformado;

            if (novoTotal > valorParcela)
            {
                mensagem = "O valor informado não pode ser maior que o valor da parcela.";
                return false;
            }

            // Se pagamento parcial
            if (novoTotal < valorParcela)
            {
                if (_parcelaDao.UpdateValorPagoPartial(codigoParcela, valorPagoAtual, novoTotal, valorParcela) == 0)
                {
                    mensagem = ParcelaAlterada;
                    return false;
                }
            }
            else
            {
                // Quitação: marca parcela como paga
                int linhas = _parcelaDao.MarkParcelaPaga(codigoParcela, valorPagoAtual, novoTotal, valorParcela);
                if (linhas == 0)
                {
                    mensagem = ParcelaAlterada;
                    return false;
                }

                // Regra de negócio: se não existem mais parcelas abertas, quita o empréstimo
                if (_parcelaDao.CountParcelasAbertas(codigoEmprestimo) == 0)
                {
                    _emprestimoDao.QuitarEmprestimo(codigoEmprestimo);
                }
            }

            return true;
        }

        // Informa se a parcela está em atraso e qual é a data de referência (último cálculo ou vencimento)
        public bool EstaEmAtraso(ParcelaDTO parcela, out DateTime referencia)
        {
            referencia = CalculadoraParcela.ObterReferencia(parcela);
            return CalculadoraParcela.EstaEmAtraso(parcela, DateTime.Today);
        }

        // Aplica um período de juros e avança a data de controle. Retorna true se atualizou.
        public bool RecalcularJuros(ParcelaDTO parcela)
        {
            decimal novoValor = CalculadoraParcela.CalcularValorComJuros(parcela);
            DateTime novaDataUltimoCalculo = CalculadoraParcela.AvancarReferencia(parcela);

            if (_parcelaDao.UpdateParcelaValorJuros(parcela, novoValor, novaDataUltimoCalculo) == 0)
                throw new ErroOperacaoException(ParcelaAlterada);

            return true;
        }

        // Adiciona observações (apenas encaminha para o DAO)
        public void AdicionarObservacoes(int codigoParcela, string observacoes)
        {
            _parcelaDao.AddObservacoes(codigoParcela, observacoes);
        }
    }
}