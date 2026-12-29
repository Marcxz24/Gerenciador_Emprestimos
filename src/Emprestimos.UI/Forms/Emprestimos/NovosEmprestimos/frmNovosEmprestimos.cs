using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Services;
using Emprestimos.Domain.Models;
using Gerenciador_de_Emprestimos.Navegacao;
using Gerenciador_de_Emprestimos.Utils;
using System.Globalization;

namespace Gerenciador_de_Emprestimos
{
    public partial class frmNovosEmprestimos : Form, ITelaComEdicao
    {
        // Usado pelo navegador para confirmar a saída quando há dados não salvos
        bool ITelaComEdicao.EdicaoEmAndamento => _dto.Codigo == 0 && txtBoxValorEmprestado.Text.Trim() != "";

        // Camadas da Arquitetura v1.6.1
        private EmprestimoServices _service = Servicos.Obter<EmprestimoServices>();
        private EmprestimoDTO _dto = new EmprestimoDTO(); // DTO que manterá o estado da tela

        public frmNovosEmprestimos()
        {
            InitializeComponent();

            // --- RESTRIÇÕES DE TECLADO ---
            // Aplica as funções utilitárias para garantir que cada campo aceite apenas o tipo de dado correto
            txtBoxCodigoCliente.KeyPress += Funcoes.SomenteNumeros_KeyPress;
            txtBoxTaxaJuros.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxValorEmprestado.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxValorJuros.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxQuantidadeParcela.KeyPress += Funcoes.SomenteNumeros_KeyPress;
            txtBoxValorParcela.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            maskTxtCpfCnpjCliente.KeyPress += Funcoes.SomenteNumeros_KeyPress;
        }

        // --- MÉTODO: Centraliza todas as regras que impedem um empréstimo inválido ---
        private bool ValidacoesEmprestimo()
        {
            try
            {
                // 1. Verificação de Campos Vazios
                if (string.IsNullOrEmpty(txtBoxNomeCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Nome do Cliente");
                    return true;
                }

                if (string.IsNullOrEmpty(maskTxtCpfCnpjCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: CPF do Cliente");
                    return true;
                }

                if (string.IsNullOrEmpty(txtBoxValorEmprestado.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Valor Emprestado");
                    return true;
                }

                if (string.IsNullOrEmpty(txtBoxTaxaJuros.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Percentual dos Juros");
                    return true;
                }

                if (string.IsNullOrEmpty(txtBoxQuantidadeParcela.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Quantidade das Parcelas");
                    return true;
                }

                // 2. Proteção contra erro matemático (Divisão por zero)
                if (txtBoxQuantidadeParcela.Text == "0")
                {
                    Funcoes.MensagemErro("Tentativa de Divisão por Zero!\n\nSe o cliente não parcelou, informe 1 no campo da Parcela.");
                    return true;
                }

                // 3. Validação de Data de Pagamento
                DateOnly dataPagamento;

                if (!maskTxtDataPagamento.MaskCompleted)
                {
                    Funcoes.MensagemWarning("Preecha a Data completa!");
                    return true;
                }

                // Tenta converter o texto da máscara para uma data real brasileira
                if (!DateOnly.TryParseExact(maskTxtDataPagamento.Text, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"), DateTimeStyles.None, out dataPagamento))
                {
                    Funcoes.MensagemWarning("Data de Pagamento Inválida!\n\npreencha no formato dd/MM/yyyy");
                    return true;
                }

                // Regra de retroatividade (Não aceita datas muito antigas ou passadas)
                if (_service.DataAnteriorAoMinimo(dataPagamento))
                {
                    Funcoes.MensagemErro("Data de Emprestimo inválida! Por favor Preencha uma Data Válida!");
                    return true;
                }

                if (_service.DataRetroativa(dataPagamento))
                {
                    Funcoes.MensagemWarning("A Data do Empréstimo não pode ser Menor que a Data Atual!\n\nPor favor, verifique a Data do Empréstimo.");
                    return true;
                }

                // Validação para verificar se o tipo de emprestimo está selecionado.
                if (cmbBoxTipoJuros.SelectedIndex == -1)
                {
                    Funcoes.MensagemWarning("Selecione o tipo de emprestimo antes de realizar o calculo ou salvar.");
                    return true;
                }

                // 4. Regras de Negócio no Banco de Dados
                // Cliente com empréstimo ativo ou inativo no cadastro não pode receber outro
                if (!_service.ClientePodeReceberEmprestimo(txtBoxCodigoCliente.Text, out string mensagemCliente))
                {
                    Funcoes.MensagemWarning(mensagemCliente);
                    return true;
                }

                return false; // Se passar por tudo, retorna falso (não há erros)
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro durante as validações do empréstimo.\n\nDetalhes: " + ex.Message);
                Funcoes.MensagemErro("Não foi possível acessar o banco de dados. Verifique a conexão com o servidor.\n\nDetalhes: " + ex.Message);
                return true; // Retorna true para indicar que houve um erro
            }
        }

        // --- MÉTODO: Abre a busca de clientes e popula os campos com o retorno ---
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (var frmSelecionarCliente = new frmSelecionarCliente())
            {
                if (frmSelecionarCliente.ShowDialog() == DialogResult.OK)
                {
                    var cliente = frmSelecionarCliente.ClienteSelecionado;

                    txtBoxCodigoCliente.Text = cliente.codigo.ToString();
                    txtBoxNomeCliente.Text = cliente.nome_cliente;
                    maskTxtCpfCnpjCliente.Text = cliente.cpf_cnpj.ToString();
                    ComboBoxSituacaoCadastral.Text = cliente.situacao_cadastral;
                }
            }
        }

        // --- MÉTODO: Limpa todos os campos do formulário (Reset) ---
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtBoxCodigoCliente.Clear();
            txtBoxNomeCliente.Clear();
            maskTxtCpfCnpjCliente.Clear();
            txtBoxTaxaJuros.Clear();
            txtBoxValorEmprestado.Clear();
            txtBoxValorEmpresto.Clear();
            txtBoxValorJuros.Clear();
            maskTxtDataPagamento.Clear();
            txtBoxTotalPagar.Clear();
            txtBoxQuantidadeParcela.Clear();
            txtBoxValorParcela.Clear();
            ComboBoxSituacaoCadastral.Text = "";
        }

        // --- MÉTODO: Finaliza e grava o empréstimo no banco ---
        private void btnGerarEmprestimos_Click(object sender, EventArgs e)
        {
            if (ValidacoesEmprestimo()) return;

            // Garante que o cálculo mais recente esteja no DTO
            btnCalcularEmprestimo_Click(sender, e);

            // Adiciona as informações de identificação e datas
            _dto.CodigoCliente = int.Parse(txtBoxCodigoCliente.Text);
            _dto.DataVencimentoInicial = DateOnly.ParseExact(maskTxtDataPagamento.Text, "dd/MM/yyyy");

            // Lógica das Observações (Mantendo a sua regra)
            var resultadoObs = MessageBox.Show("Deseja informar uma Observação?", "Observações", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultadoObs == DialogResult.Yes)
            {
                using (var frmObersvacoes = new frmObservacoesEmprestimos())
                {
                    frmObersvacoes.ShowDialog();
                    _dto.ObservacoesEmprestimos = frmObersvacoes.AdquirirDadosObservacoes(null);
                }
            }

            // O serviço define status e data de emissão e grava o empréstimo com as parcelas
            try
            {
                if (_service.GerarEmprestimo(_dto))
                {
                    Funcoes.MensagemInformation($"Empréstimo n° {_dto.Codigo} gerado com sucesso!");
                }
            }
            catch (ErroOperacaoException ex)
            {
                Funcoes.MensagemErro(ex.Message);
            }
        }

        // --- MÉTODO: Realiza os cálculos financeiros em memória e exibe nos campos ---
        private void btnCalcularEmprestimo_Click(object sender, EventArgs e)
        {
            if (ValidacoesEmprestimo()) return;

            try
            {
                // 1. Alimenta o DTO com os dados atuais da tela
                _dto.ValorEmprestado = decimal.Parse(txtBoxValorEmprestado.Text);
                _dto.ValorJurosPercentual = decimal.Parse(txtBoxTaxaJuros.Text);
                _dto.QuantidadeParcela = int.Parse(txtBoxQuantidadeParcela.Text);
                _dto.TipoJuros = cmbBoxTipoJuros.Text;

                // 2. Chama o Service para processar os cálculos matemáticos
                if (!_service.CalcularEmprestimoCompleto(_dto, out string mensagemCalculo))
                    Funcoes.MensagemWarning(mensagemCalculo);

                // 3. Atualiza a tela com os resultados que o Service gravou no DTO
                txtBoxValorEmprestado.Text = _dto.ValorEmprestado.ToString("F2");
                txtBoxValorEmpresto.Text = _dto.ValorEmprestado.ToString("F2");
                txtBoxValorJuros.Text = _dto.ValorJurosMonetario.ToString("F2");
                txtBoxTotalPagar.Text = _dto.ValorTotal.ToString("F2");
                txtBoxValorParcela.Text = _dto.ValorParcela.ToString("F2");
            }
            catch (Exception ex) 
            {
                Funcoes.MensagemErro("Erro ao calcular: Verifique se os valores numéricos estão corretos.");
                Serilog.Log.Error(ex, "Erro no cálculo do empréstimo" + ex);
            }
        }
    }
}
