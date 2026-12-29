using Emprestimos.Application.Services;
using Emprestimos.Domain.Models;
using Gerenciador_de_Emprestimos.Navegacao;
using Gerenciador_de_Emprestimos.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gerenciador_de_Emprestimos
{
    public partial class frmPagamentoEmprestimo : Form, ITelaComEdicao
    {
        // Usado pelo navegador para confirmar a saída quando há dados não salvos
        bool ITelaComEdicao.EdicaoEmAndamento => !txtBoxTotalPagar.ReadOnly && txtBoxTotalPagar.Text.Trim() != "";

        // Variáveis globais para persistir os dados da parcela selecionada via Grid
        public int codigoEmprestimo = 0;
        private int numeroParcela = 0;
        private int codigoParcela;
        private decimal valorParcela = 0;
        private string? observacoes;
        private ParcelaDTO parcelaAtual;

        public frmPagamentoEmprestimo()
        {
            InitializeComponent();

            // --- CONFIGURAÇÃO DE MÁSCARAS E VALIDAÇÕES ---
            // Garante que o usuário digite apenas caracteres válidos em campos numéricos e decimais
            txtBoxTotalPagar.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxCodigoEmprestimo.KeyPress += Funcoes.SomenteNumeros_KeyPress;
            txtBoxValorParcela.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxValorJuros.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
            txtBoxTotalPagar.KeyPress += Funcoes.SomenteNumerosComVirgula_KeyPress;
        }

        // --- PESQUISA DE PARCELAS ---
        private void btnLocalizarEmprestimo_Click(object sender, EventArgs e)
        {
            try
            {
                ConsultaService parcelaConsulta = Servicos.Obter<ConsultaService>();

                int codigoCliente = 0;
                int codigoEmprestimo = 0;
                decimal valorJuros = 0;
                decimal valorTotal = 0;
                decimal valorParcela = 0;

                // Captura e converte filtros dos campos de texto (se preenchidos)
                if (!string.IsNullOrWhiteSpace(txtBoxCodigoCliente.Text) && int.TryParse(txtBoxCodigoCliente.Text, out int codCliente))
                    codigoCliente = codCliente;

                if (!string.IsNullOrWhiteSpace(txtBoxCodigoEmprestimo.Text) && int.TryParse(txtBoxCodigoEmprestimo.Text, out int codEmprestimos))
                    codigoEmprestimo = codEmprestimos;

                if (!string.IsNullOrWhiteSpace(txtBoxValorJuros.Text) && decimal.TryParse(txtBoxValorJuros.Text, out decimal valueJuros))
                    valorJuros = valueJuros;

                if (!string.IsNullOrWhiteSpace(txtBoxValorTotal.Text) && decimal.TryParse(txtBoxValorTotal.Text, out decimal valueTotal))
                    valorTotal = valueTotal;

                if (!string.IsNullOrWhiteSpace(txtBoxValorParcela.Text) && decimal.TryParse(txtBoxValorParcela.Text, out decimal valueParcela))
                    valorParcela = valueParcela;

                // Executa a consulta e vincula o resultado ao DataGridView
                DataTable dateTable = parcelaConsulta.ConsultaClienteEmprestimo(codigoCliente, codigoEmprestimo, valorJuros, valorTotal, valorParcela);
                dataGridParcelasAbertas.DataSource = dateTable;

                // Renomeando os nomes que vêm da Query
                dataGridParcelasAbertas.Columns["codigo_cliente"].HeaderText = "Cód. Cliente";
                dataGridParcelasAbertas.Columns["nome_cliente"].HeaderText = "Cliente";
                dataGridParcelasAbertas.Columns["codigo_emprestimo"].HeaderText = "Cód. Emp.";
                dataGridParcelasAbertas.Columns["valor_contrato"].HeaderText = "Vlr. Contrato";
                dataGridParcelasAbertas.Columns["codigo_parcela"].HeaderText = "ID Parcela";
                dataGridParcelasAbertas.Columns["valor_juros"].HeaderText = "Juros";
                dataGridParcelasAbertas.Columns["numero_parcela"].HeaderText = "Nº Parc.";
                dataGridParcelasAbertas.Columns["valor_parcela"].HeaderText = "Valor Parc.";
                dataGridParcelasAbertas.Columns["valor_pago"].HeaderText = "Vlr. Pago";
                dataGridParcelasAbertas.Columns["status_parcela"].HeaderText = "Status";
                dataGridParcelasAbertas.Columns["data_vencimento"].HeaderText = "Vencimento";
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro ao pesquisar as Parcelas.\n\nDetalhes: " + ex.Message);
            }
        }

        // --- SELEÇÃO DE CLIENTE EXTERNA ---
        private void btnLocalizarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frmSelecionarCliente = new frmSelecionarCliente())
                {
                    if (frmSelecionarCliente.ShowDialog() == DialogResult.OK)
                    {
                        var cliente = frmSelecionarCliente.ClienteSelecionado;
                        txtBoxCodigoCliente.Text = cliente.codigo.ToString();
                        txtBoxCliente.Text = cliente.nome_cliente;
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro ao abrir a tela de seleção de Cliente.\n\nDetalhes: " + ex.Message);
            }
        }

        // --- REGRAS DE VALIDAÇÃO DO FORMULÁRIO ---
        private bool ValidacoesCampos()
        {
            try
            {
                // Impede processamento sem um cliente carregado
                if (string.IsNullOrEmpty(txtClienteNome.Text))
                {
                    Funcoes.MensagemWarning("Não é possivel realizar um pagamento sem um Cliente Selecionado!");
                    return true;
                }

                // Bloqueia tentativas de pagar parcelas que já estão com status 'PAGA' no Grid
                if (comboBoxParcelaStatus.Text == "PAGA")
                {
                    Funcoes.MensagemWarning("Não é possível Receber pagamento de uma Parcela já Paga!");
                    return true;
                }

                if (string.IsNullOrEmpty(txtBoxTotalPagar.Text))
                {
                    Funcoes.MensagemWarning("Campo obrigátorio vazio! Por favor preencha!\n\nCampo: Valor Pago");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro inesperado durante a Validação dos Campos de Pagamento.\n\nDetalhes: " + ex.Message);
                return true; // Retorna true indicando que houve erro na validação
            }
        }

        // --- RESET DA INTERFACE ---
        private void LimparTela()
        {
            txtBoxCodigoCliente.Clear();
            txtBoxCliente.Clear();
            txtBoxCodigoEmprestimo.Clear();
            txtBoxValorJuros.Clear();
            txtBoxValorTotal.Clear();
            txtBoxValorParcela.Clear();
            txtBoxTotalPagar.Clear();
            txtValorEmprestimo.Clear();
            txtBoxNumeroParcela.Clear();
            txtValorJuros.Clear();
            txtBoxParcela.Clear();
            txtClienteNome.Clear();
            comboBoxParcelaStatus.Text = "";
            txtCodigoEmprestimo.Clear();
            txtCodigoParcela.Clear();
            txtCodCliente.Clear();
            dataGridParcelasAbertas.DataSource = null;
        }

        private void btnLimparDadosTela_Click(object sender, EventArgs e) => LimparTela();

        // --- FLUXO DE PAGAMENTO: INÍCIO ---
        private void btnGerarPagamento_Click(object sender, EventArgs e)
        {
            // Prepara o modo de edição: habilita campos e troca visibilidade dos botões
            txtBoxTotalPagar.ReadOnly = false;
            btnGerarPagamento.Visible = false;
            btnSalvarPagamento.Visible = true;
            lblInserindoDados.Visible = true;
            btnCancelar.Visible = true;
        }

        // --- SELEÇÃO DE REGISTRO NO GRID ---
        private void dataGridParcelasAbertas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return; // Evita erro ao clicar no cabeçalho

                int SelectdCodigoParcela = Convert.ToInt32(dataGridParcelasAbertas.Rows[e.RowIndex].Cells["codigo_parcela"].Value);

                ParcelaService parcelaService = Servicos.Obter<ParcelaService>();
                ParcelaDTO parcela = parcelaService.GetParcela(SelectdCodigoParcela);

                if (parcela != null)
                {
                    if (parcelaService.EstaEmAtraso(parcela, out _))
                    {
                        var mensagemRecalculo = "A parcela selecionada está em atraso. Deseja recalcular os juros antes de prosseguir com o pagamento?\n\nO calculo do percentual (%) Será calculado em cima do valor da Parcela";
                        var resultado = MessageBox.Show(mensagemRecalculo, "Recalcular Juros", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (resultado == DialogResult.Yes)
                        {
                            bool atualizado = false;

                            try
                            {
                                // Recalcula os juros e persiste pela camada de aplicação
                                atualizado = parcelaService.RecalcularJuros(parcela);
                            }
                            catch (Exception ex)
                            {
                                Funcoes.MensagemErro("Erro ao Recalcular Juros: " + ex.Message);
                                Serilog.Log.Error("Erro ao Recalcular Juros da Parcela Código " + SelectdCodigoParcela + ": " + ex.Message);
                                return;
                            }

                            if (atualizado)
                            {
                                parcela = parcelaService.GetParcela(SelectdCodigoParcela);

                                var linhasAtualizarComJuros = dataGridParcelasAbertas.Rows[e.RowIndex];

                                if (dataGridParcelasAbertas.Columns["valor_parcela"] != null)
                                    linhasAtualizarComJuros.Cells["valor_parcela"].Value = parcela.ValorParcela.ToString("F2");

                                if (dataGridParcelasAbertas.Columns["status_parcela"] != null)
                                    linhasAtualizarComJuros.Cells["status_parcela"].Value = parcela.StatusParcela ?? "ATRASADA";

                                if (dataGridParcelasAbertas.Columns["data_ultimo_calculo_juros"] != null)
                                    linhasAtualizarComJuros.Cells["data_ultimo_calculo_juros"].Value = (parcela.DataUltimoCalculoJuros.HasValue ? parcela.DataUltimoCalculoJuros.Value.ToString("yyyy/MM/dd") : "");

                                // Atualiza os campos do formulário.
                                txtBoxParcela.Text = parcela.ValorParcela.ToString("F2");
                                txtValorJuros.Text = parcela.PercentualJuros.ToString("F2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro ao selecionar a parcela: " + ex.Message);
                return;
            }

            var linha = dataGridParcelasAbertas.Rows[e.RowIndex];

            // Mapeia os dados da linha para as variáveis e campos do formulário
            codigoParcela = Convert.ToInt32(linha.Cells["codigo_parcela"].Value);
            codigoEmprestimo = Convert.ToInt32(linha.Cells["codigo_emprestimo"].Value);
            numeroParcela = Convert.ToInt32(linha.Cells["numero_parcela"].Value);

            // Campos auxiliares para a Lista de Empréstimos.
            txtCodigoEmprestimo.Text = linha.Cells["codigo_emprestimo"].Value.ToString();
            txtCodigoParcela.Text = linha.Cells["codigo_parcela"].Value.ToString();
            txtCodCliente.Text = linha.Cells["codigo_cliente"].Value.ToString();

            txtValorEmprestimo.Text = linha.Cells["valor_contrato"].Value.ToString();
            comboBoxParcelaStatus.Text = linha.Cells["status_parcela"].Value.ToString();
            txtBoxNumeroParcela.Text = linha.Cells["numero_parcela"].Value.ToString();
            txtValorJuros.Text = linha.Cells["valor_juros"].Value.ToString();
            txtBoxParcela.Text = linha.Cells["valor_parcela"].Value.ToString();
            txtClienteNome.Text = linha.Cells["nome_cliente"].Value.ToString();
        }

        // --- FLUXO DE PAGAMENTO: SALVAMENTO ---
        private void btnSalvarPagamento_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidacoesCampos()) return;

                if (!int.TryParse(txtCodigoParcela.Text, out codigoParcela))
                {
                    return;
                }

                // Valida o valor pago digitado
                if (!decimal.TryParse(txtBoxTotalPagar.Text, out decimal valorPago))
                {
                    Funcoes.MensagemWarning("Valor inválido.");
                    return;
                }

                // Recupera o valor nominal da parcela para envio à classe de serviço
                if (decimal.TryParse(txtBoxParcela.Text, out decimal valueParcela))
                    valorParcela = valueParcela;
                else
                {
                    Funcoes.MensagemWarning("Não foi possivel localizar o valor da parcela!");
                    return;
                }

                if (int.TryParse(txtBoxNumeroParcela.Text, out int numParcelas))
                    numeroParcela = numParcelas;

                ParcelaService parcelaService = Servicos.Obter<ParcelaService>();

                // Pergunta se deseja adicionar observações
                string mensagemYesOrNo = "Você deseja informar uma Obersvação ao Emprestimo?";
                var resultado = MessageBox.Show(mensagemYesOrNo, "Observações", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    frmObservacoesEmprestimos frmObservacoes = new frmObservacoesEmprestimos();
                    frmObservacoes.ShowDialog();
                    observacoes = frmObservacoes.ObsercacoesEmprestimos;
                    parcelaService.AdicionarObservacoes(codigoParcela, observacoes);
                }

                if (!parcelaService.RealizarPagamento(codigoParcela, codigoEmprestimo, numeroParcela, valorPago, valorParcela, out string mensagem))
                {
                    Funcoes.MensagemWarning(mensagem);
                    return;
                }

                Funcoes.MensagemInformation("Pagamento realizado com sucesso!");

                // Retorna a interface ao estado de visualização original
                txtBoxTotalPagar.ReadOnly = true;
                btnSalvarPagamento.Visible = false;
                btnGerarPagamento.Visible = true;
                btnCancelar.Visible = false;
                lblInserindoDados.Visible = false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Ocorreu um erro inesperado ao tentar salvar o pagamento da parcela.\n\nDetalhes: " + ex.Message);
                Funcoes.MensagemErro("Não foi possível confirmar o pagamento. Busque a parcela novamente e confira o valor pago antes de repetir.\n\nDetalhes: " + ex.Message);
                return;
            }
        }

        // --- CANCELAR OPERAÇÃO ---
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparTela();
            txtBoxTotalPagar.ReadOnly = true;
            btnSalvarPagamento.Visible = false;
            btnGerarPagamento.Visible = true;
            btnCancelar.Visible = false;
            lblInserindoDados.Visible = false;
        }

        public void CarregarDadosParcela(int codigoEmprestimo)
        {
            EmprestimoServices emprestimoService = Servicos.Obter<EmprestimoServices>();

            var parcela = emprestimoService.BuscarMenorParcelaAberta(codigoEmprestimo);

            if (parcela != null)
            {
                AtualizarInterfaceParcela(parcela);

                this.parcelaAtual = parcela;
            }
        }

        private void VerificarERecalcularJuros(ParcelaDTO parcela)
        {
            // 1. Defesa: Se o objeto for nulo, não faz nada
            if (parcela == null) return;

            ParcelaService parcelaService = Servicos.Obter<ParcelaService>();

            // 2. Verifica se a referência (vencimento ou último cálculo) é anterior a hoje
            if (parcelaService.EstaEmAtraso(parcela, out DateTime referencia))
            {
                var mensagemRecalculo = $"A parcela selecionada está em atraso desde {referencia:dd/MM/yyyy}.\n\n" +
                                        "Deseja aplicar os juros e atualizar a data de controle?";

                var resultado = MessageBox.Show(mensagemRecalculo, "Recalcular Juros",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    try
                    {
                        // 3. Aplica os juros, avança a data de controle e grava no banco
                        if (parcelaService.RecalcularJuros(parcela))
                        {
                            // 4. REFRESH: Busca o objeto NOVO do banco para garantir que todas as
                            // propriedades (incluindo as que vêm com JOIN) estejam certas.
                            var parcelaAtualizada = parcelaService.GetParcela(parcela.Codigo);

                            if (parcelaAtualizada != null)
                            {
                                // 5. Atualiza a tela com os dados fresquinhos
                                AtualizarInterfaceParcela(parcelaAtualizada);

                                // Opcional: Se quiser que ele recalcule todos os dias de uma vez
                                // basta chamar o método novamente (recursividade):
                                // VerificarERecalcularJuros(parcelaAtualizada);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Serilog.Log.Error("Erro ao Recalcular Juros: " + ex.Message);
                        Funcoes.MensagemErro("Erro ao Recalcular Juros: " + ex.Message);
                    }
                }
            }
        }

        // Método auxiliar para preencher os TXTs (evita repetição de código)
        private void AtualizarInterfaceParcela(ParcelaDTO parcela)
        {
            txtCodigoEmprestimo.Text = parcela.CodigoEmprestimo.ToString();
            txtCodigoParcela.Text = parcela.Codigo.ToString();
            txtCodCliente.Text = parcela.CodigoCliente.ToString();
            txtBoxNumeroParcela.Text = parcela.NumeroParcela.ToString();
            txtValorEmprestimo.Text = parcela.ValorEmprestimo.ToString("F2");
            txtValorJuros.Text = parcela.PercentualJuros.ToString("F2"); // Ajustado para percentual
            comboBoxParcelaStatus.Text = parcela.StatusParcela ?? "ABERTA";
            txtBoxParcela.Text = parcela.ValorParcela.ToString("F2");
            txtClienteNome.Text = parcela.NomeCliente;
        }

        private void frmPagamentoEmprestimo_Shown(object sender, EventArgs e)
        {
            if (this.parcelaAtual != null)
            {
                VerificarERecalcularJuros(this.parcelaAtual);
            }
        }
    }
}
