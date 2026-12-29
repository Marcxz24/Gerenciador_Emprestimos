using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Services;
using Emprestimos.Domain.Validacoes;
using Emprestimos.Domain.Models;
using Gerenciador_de_Emprestimos.Navegacao;
using Gerenciador_de_Emprestimos.Utils;
using Microsoft.VisualBasic.Logging;
using Serilog;
using System.Threading.Tasks;

namespace Gerenciador_de_Emprestimos
{
    public partial class frmCadastroCliente : Form, ITelaComEdicao
    {
        // Usado pelo navegador para confirmar a saída quando há dados não salvos
        private bool _emEdicao;
        bool ITelaComEdicao.EdicaoEmAndamento => _emEdicao;

        ClienteService cliente = Servicos.Obter<ClienteService>();

        // Varável privada booleana utilizada para verificar se irá Ediatr o Cliente.
        private bool _EditarCadastro;

        public frmCadastroCliente()
        {
            InitializeComponent();
            txtNumeroResidencia.KeyPress += Funcoes.SomenteNumeros_KeyPress;
            MaskedTxtCpfCnpjCliente.KeyPress += Funcoes.SomenteNumeros_KeyPress;
        }

        // Método responsável por controlar o estado visual e a interatividade dos componentes da tela.
        private void GerenciarBotoesCampos(bool OcultarBotoes, bool ManifestarBotoes, bool LimparCampos)
        {
            _emEdicao = ManifestarBotoes;

            // Habilita ou desabilita a edição dos campos de seleção e texto.
            // Para campos de texto, usamos 'ReadOnly' para permitir a seleção/cópia sem alteração.
            comboBoxSituacaoCadastral.Enabled = ManifestarBotoes;
            txtNomeCliente.ReadOnly = !ManifestarBotoes;
            MaskedTxtCpfCnpjCliente.ReadOnly = !ManifestarBotoes;
            btnRadioMasculino.Enabled = ManifestarBotoes;
            btnRadioFeminino.Enabled = ManifestarBotoes;
            btnRadioGeneroOutros.Enabled = ManifestarBotoes;
            comboBoxEstadoCivil.Enabled = ManifestarBotoes;
            txtCidadeCliente.ReadOnly = !ManifestarBotoes;
            comboBoxEstadoUF.Enabled = ManifestarBotoes;
            txtEnderecoCliente.ReadOnly = !ManifestarBotoes;
            txtBairroCliente.ReadOnly = !ManifestarBotoes;
            txtNumeroResidencia.ReadOnly = !ManifestarBotoes;
            MaskedTxtCepCliente.ReadOnly = !ManifestarBotoes;
            MaskedTxtCelularCliente.ReadOnly = !ManifestarBotoes;
            txtEmailCliente.ReadOnly = !ManifestarBotoes;
            txtObservacoes.ReadOnly = !ManifestarBotoes;

            // Se o parâmetro LimparCampos for verdadeiro, redefine todos os controles para o estado inicial/vazio.
            if (LimparCampos)
            {
                comboBoxSituacaoCadastral.SelectedIndex = -1; // Remove seleção dos ComboBox
                txtNomeCliente.Clear();
                MaskedTxtCpfCnpjCliente.Clear();
                btnRadioMasculino.Checked = false;
                btnRadioFeminino.Checked = false;
                btnRadioGeneroOutros.Checked = false;
                comboBoxEstadoCivil.SelectedIndex = -1;
                txtCidadeCliente.Clear();
                comboBoxEstadoUF.SelectedIndex = -1;
                txtEnderecoCliente.Clear();
                txtBairroCliente.Clear();
                txtNumeroResidencia.Clear();
                MaskedTxtCepCliente.Clear();
                MaskedTxtCelularCliente.Clear();
                txtEmailCliente.Clear();
                txtObservacoes.Clear();
                txtCodigoCliente.Clear();
                picFotoCliente.Image = Properties.Resources.avatar;
            }

            // Controla a visibilidade dos botões principais de navegação e ação.
            // Inverte o valor de OcultarBotoes para definir se devem aparecer ou sumir.
            btnImagemCliente.Visible = OcultarBotoes;
            btnRemoverImagem.Visible = OcultarBotoes;
            btnNovoCadastro.Visible = !OcultarBotoes;
            btnEditarCadastro.Visible = !OcultarBotoes;
            btnPesquisarCliente.Visible = !OcultarBotoes;
            btnFecharForm.Visible = !OcultarBotoes;
        }

        // Botão novo cadastro, que ao ser clicado fica oculto, listando apenas o botão de salvar.
        private void btnNovoCadastro_Click(object sender, EventArgs e)
        {
            // Editar cadastro recebe false.
            _EditarCadastro = false; // Variavel global para edição de cadastro recebe false, que não será editado.

            // Chama o método responsável por gerenciar os botões, desbloqueando os campos, limpando e ocultando os botões.
            GerenciarBotoesCampos(OcultarBotoes: true, ManifestarBotoes: true, LimparCampos: true);
        }

        // Botão Cancelar Cadastro. Se for clicado limpa todos os campos, bloqueia os campos, e exibe novamente os botões.
        private void btnCancelarCadastro_Click(object sender, EventArgs e)
        {
            GerenciarBotoesCampos(OcultarBotoes: false, ManifestarBotoes: false, LimparCampos: true);
        }

        // Botão para salvar o Cadastro do cliente.
        private void btnSalvarCadastroCliente_Click(object sender, EventArgs e)
        {
            try
            {
                // Chama o método responsável pelas validações dos campos.
                if (validacoesCampos() == true)
                {
                    // Se ele achar um campo vazio, encerra o método.
                    return;
                }

                SalvarCadastro(); // Executa o Método responsável por Salvar os Dados, UPDATE ou INSERT.

                // Chama o método responsável por gerenciar os campos e botões.
                GerenciarBotoesCampos(OcultarBotoes: false, ManifestarBotoes: false, LimparCampos: false);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erro ao clicar no botão Salvar Cadastro no formulário de Clientes.");
                Funcoes.MensagemErro("Ocorreu um Erro ao Salvar Cadastro! Solicite o Suporte.");
            }
        }

        // Evento do Botão de editar cadastro de cliente.
        private void btnEditarCadastro_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoCliente.Text))
            {
                Funcoes.MensagemWarning("Selecione um Cliente para poder Editar.");
                return;
            }

            // Variável Global recebe o valor true.
            _EditarCadastro = true;

            // Chama o método responsável por gerenciar os campos do formulário.
            GerenciarBotoesCampos(OcultarBotoes: true, ManifestarBotoes: true, LimparCampos: false);
        }

        // Método privado para editar o cadastro dde cliente.
        private void EditarCadastro()
        {
            try
            {
                ClienteDTO cliente = new ClienteDTO
                {
                    nome_cliente = txtNomeCliente.Text,
                    cpf_cnpj = MaskedTxtCpfCnpjCliente.Text.Replace(".", "").Replace("-", "").Trim(),

                    // Lógica simplificada para o Gênero
                    genero = btnRadioMasculino.Checked ? "MASCULINO" :
                     (btnRadioFeminino.Checked ? "FEMININO" :
                     (btnRadioGeneroOutros.Checked ? "OUTROS" : null)),

                    estado_civil = comboBoxEstadoCivil.Text,
                    endereco = txtEnderecoCliente.Text,
                    bairro = txtBairroCliente.Text,
                    cidade = txtCidadeCliente.Text,
                    uf = comboBoxEstadoUF.Text,
                    cep = MaskedTxtCepCliente.Text,
                    celular = MaskedTxtCelularCliente.Text,
                    email = txtEmailCliente.Text,
                    observacoes = txtObservacoes.Text,
                    situacao_cadastral = comboBoxSituacaoCadastral.Text,
                    imagem = Funcoes.ConverterImagemParaByte(picFotoCliente.Image)
                };

                int.TryParse(txtCodigoCliente.Text, out int codCliente);
                cliente.codigo = codCliente;

                int.TryParse(txtNumeroResidencia.Text, out int numCasa);
                cliente.numero_residencia = numCasa;

                ClienteService clienteService = Servicos.Obter<ClienteService>();

                // Chama o Método da classe responsável por realizar o UPDATE diretamente no Banco de Dados.
                clienteService.EditarCliente(cliente);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erro ao executar o método EditarCadastro no formulário de Clientes.");
                throw;
            }
        }

        // Método privado responsável por Cadastrar um Novo cliente.
        private void InserirCadastro()
        {
            try
            {
                ClienteDTO cliente = new ClienteDTO
                {
                    nome_cliente = txtNomeCliente.Text,
                    cpf_cnpj = MaskedTxtCpfCnpjCliente.Text.Replace(".", "").Replace("-", "").Trim(),

                    // Lógica simplificada para o Gênero
                    genero = btnRadioMasculino.Checked ? "MASCULINO" :
                     (btnRadioFeminino.Checked ? "FEMININO" :
                     (btnRadioGeneroOutros.Checked ? "OUTROS" : null)),

                    estado_civil = comboBoxEstadoCivil.Text,
                    endereco = txtEnderecoCliente.Text,
                    bairro = txtBairroCliente.Text,
                    cidade = txtCidadeCliente.Text,
                    uf = comboBoxEstadoUF.Text,
                    cep = MaskedTxtCepCliente.Text,
                    celular = MaskedTxtCelularCliente.Text,
                    email = txtEmailCliente.Text,
                    observacoes = txtObservacoes.Text,
                    situacao_cadastral = comboBoxSituacaoCadastral.Text,
                    imagem = Funcoes.ConverterImagemParaByte(picFotoCliente.Image)
                };

                int.TryParse(txtNumeroResidencia.Text, out int numCasa);
                cliente.numero_residencia = numCasa;

                ClienteService clienteService = Servicos.Obter<ClienteService>();

                bool temErro = clienteService.cadastrarCliente(cliente);

                if (!temErro)
                    txtCodigoCliente.Text = clienteService.CodigoCliente.ToString();
                else
                    Funcoes.MensagemWarning("Não foi possível cadastrar. Verifique se o CPF/CNPJ já existe.");

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erro ao executar o método InserirCadastro no formulário de Clientes.");
                throw;
            }
        }

        // Método responsável por Informar qual será o processo, EDITAR ou INSERIR.
        private void SalvarCadastro()
        {
            // Se _EditarCadastro for True, ele irá chamar o méotodo de editar
            if (_EditarCadastro)
            {
                EditarCadastro();
            }
            // Senão, ele irá realizar o Método de inserção.
            else
            {
                InserirCadastro();
            }
        }

        // Método Boleano responsável por realizar as validações dos campos obrigatórios.
        /// <summary>
        /// True = Existe Erro e bloqueia a passagem para o proximo método.
        /// False = Não Existe Erro e libera a passagem para o proximo método.
        /// </summary>
        private bool validacoesCampos()
        {
            try
            {
                // Se Combo Box Estiver Vazio, encerra o método neste trecho.
                if (string.IsNullOrEmpty(comboBoxSituacaoCadastral.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Situação Cadastral");

                    comboBoxSituacaoCadastral.Focus();

                    return true;
                }

                // Se o Text Box referente ao nome do cliente estiver Vazio, encerra o Método neste Trecho.
                if (string.IsNullOrWhiteSpace(txtNomeCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Nome do Cliente");

                    txtNomeCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o Masked Text Box Estiver vazio, mostra a mensagem e encerra o método.
                if (string.IsNullOrWhiteSpace(MaskedTxtCpfCnpjCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: CPF / CNPJ");

                    MaskedTxtCpfCnpjCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                if (_EditarCadastro == false)
                {
                    // Chama ó Método da classe Cliente passando o valor digitado no Masked Text Box referente ao CPF e CNPJ, se já existir, encerra.
                    if (cliente.CpfJaCadastrado(MaskedTxtCpfCnpjCliente.Text))
                    {
                        Funcoes.MensagemWarning("Já Existe um Cliente com este CPF Cadastrado");
                        return true; // Existe Erro e bloqueia a passagem para o proximo método.
                    }
                }
                else
                {
                    int codigoCliente = Convert.ToInt32(txtCodigoCliente.Text);

                    // Chama ó Método da classe Cliente passando o valor digitado no Masked Text Box referente ao CPF e CNPJ, se já existir e for diferente do cliente que está sendo editado, encerra.
                    if (cliente.CpfDeClienteCadastrado(codigoCliente, MaskedTxtCpfCnpjCliente.Text))
                    {
                        Funcoes.MensagemWarning("Já Existe um Cliente com este CPF Cadastrado");
                        return true; // Existe Erro e bloqueia a passagem para o proximo método.
                    }
                }


                // Chama a classe responsável por validar se o CPF está valido, realizando o calculo para validar CPF.
                if (ValidacaoCpf.ValidarCpf(MaskedTxtCpfCnpjCliente.Text) == false)
                {
                    Funcoes.MensagemWarning("CPF inválido, favor informar um CPF valido.");

                    MaskedTxtCpfCnpjCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o Radio Button Masculino, Feminino ou Outros estiver desmarcado, encerra o método neste trecho.
                if (btnRadioMasculino.Checked == false && btnRadioFeminino.Checked == false && btnRadioGeneroOutros.Checked == false)
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Marque um dos Botões!\n\nCampo: Genêro");

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o endereço do ciente estiver vazio ou com espaços em branco, encerra o método neste trecho.
                if (string.IsNullOrWhiteSpace(txtEnderecoCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Endereço do Cliente");

                    txtEnderecoCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o bairro do cliente estiver vazio ou com espaços em branco, encerra o método neste trecho.
                if (string.IsNullOrWhiteSpace(txtBairroCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Bairro");

                    txtBairroCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se a cidade do cliente vazio ou com espaços em branco, encerra o método neste trecho.
                if (string.IsNullOrWhiteSpace(txtCidadeCliente.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Cidade");

                    txtCidadeCliente.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o Combo Box referente aos Estados estiver vazio ou com espaços em branco, encerra o método neste trecho.
                if (string.IsNullOrWhiteSpace(comboBoxEstadoUF.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: UF");

                    comboBoxEstadoUF.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                // Se o número da residencia estiver vazio ou com espaços em branco, encerra o método neste trecho.
                if (string.IsNullOrWhiteSpace(txtNumeroResidencia.Text))
                {
                    Funcoes.MensagemWarning("Campo Obrigatório Vazio, por favor Preencha!\n\nCampo: Número da Residência");

                    txtNumeroResidencia.Focus();

                    return true; // Existe Erro e bloqueia a passagem para o proximo método.
                }

                return false; // Se chegou até aqui não existe erro e pode passar para os proximos métodos.
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Erro durante a execução das validações de campos.");
                return true;
            }
        }

        // Evento do botão responsável por abrir o formulário de selecionar cliente.
        private void btnPesquisarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                // Instância um novo frmSelecionarCliente para poder mostrar o Formulário responsável por Selecionar Cliente.
                using (var formSelecionarCliente = new frmSelecionarCliente())
                {
                    // Mostra o formulário de selecionar cliente ao ser clicado no botão de selecionar cliente.
                    if (formSelecionarCliente.ShowDialog() == DialogResult.OK)
                    {
                        // variavel cliente recebe o cliente selecionado do form selecionar cliente.
                        var cliente = formSelecionarCliente.ClienteSelecionado;

                        string documentoLimpo = cliente.cpf_cnpj.Replace(".", "").Replace("-", "").Replace("/", "").Trim();

                        // Validação para bloquear selecionar CNPJ no cadastro de Pessoas físicas.
                        if (documentoLimpo.Length == 14)
                        {
                            Funcoes.MensagemWarning("Este cliente é uma Pessoa Jurídica (CNPJ).\nUse a tela de Cadastro de Pessoas Jurídicas para selecioná-lo.");
                            return; // Interrompe o preenchimento e sai do método
                        }

                        /// ----- Os códigos Abaixo estão recebendo os valores que foram selecionados no form selecionar cliente listado no DataGrid.
                        // Text Box recebe o código do cliente. 
                        txtCodigoCliente.Text = cliente.codigo.ToString();
                        // Text Box Nome do cliente recebe o nome do cliente.
                        txtNomeCliente.Text = cliente.nome_cliente;

                        // Masked Text Box CPF/CNPJ recebe o valor do CPF do cliente selecionado.
                        MaskedTxtCpfCnpjCliente.Text = cliente.cpf_cnpj;

                        // Marca o Radio Button Masculino se o genero do cliente for igual a Masculino.
                        btnRadioMasculino.Checked = cliente.genero == "Masculino";
                        // Marca o Radio Button Feminino se o genero do cliente for igual a Feminino.
                        btnRadioFeminino.Checked = cliente.genero == "Feminino";
                        // Marca o Radio Button Outros se o genero do cliente for igual a Outros.
                        btnRadioGeneroOutros.Checked = cliente.genero == "Outros";

                        // o Combo Box estado Civil recebe o valor listado no estado civil.
                        comboBoxEstadoCivil.SelectedItem = cliente.estado_civil;
                        // o Text Box Recebe o valor listado no endereço.
                        txtEnderecoCliente.Text = cliente.endereco;
                        // o Text Box Bairro recebe o valor do bairro.
                        txtBairroCliente.Text = cliente.bairro;
                        // o Text Box Cidade recebe o valor do Cidade.
                        txtCidadeCliente.Text = cliente.cidade;
                        // o Combo Box UF recebe o valor do UF.
                        comboBoxEstadoUF.Text = cliente.uf;
                        // o Text Box Numero Residencia recebe o valor do Numero Residencia.
                        txtNumeroResidencia.Text = cliente.numero_residencia.ToString();
                        // o Masked Text Box CEP recebe o valor do CEP.
                        MaskedTxtCepCliente.Text = cliente.cep;
                        // o Masked Box Celular recebe o valor do Celular.
                        MaskedTxtCelularCliente.Text = cliente.celular;
                        // o Text Box Email recebe o valor do Email.
                        txtEmailCliente.Text = cliente.email;
                        // o Text Box Observacoes recebe o valor do Observacoes.
                        txtObservacoes.Text = cliente.observacoes;
                        // o Combo Box Situação Cadastral recebe o valor do Situação Cadastral.
                        comboBoxSituacaoCadastral.Text = cliente.situacao_cadastral;

                        if (cliente.imagem != null && cliente.imagem.Length > 0)
                        {
                            try
                            {
                                using (var ms = new System.IO.MemoryStream(cliente.imagem))
                                {
                                    picFotoCliente.Image = Image.FromStream(ms);
                                }
                            }
                            catch (Exception ex)
                            {
                                Serilog.Log.Error("Não foi possível carregar a imagem do cliente: " + ex);
                                picFotoCliente.Image = null;
                            }
                        }
                        else
                        {
                            picFotoCliente.Image = null; // caso não haja imagem no banco de dados.
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Ocorreu um erro ao Selecionar o Cliente");
                Funcoes.MensagemErro("Erro ao carregar dados do cliente.");
            }
        }

        // Evento Click do botão para fechar o formulário.
        private void btnFecharForm_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Text Box Nome cliente recebe a função de deixar a primeira letra maiúscula.
        private void txtNomeCliente_TextChanged(object sender, EventArgs e)
        {
            Funcoes.PrimeiraLetraMaiuscula(txtNomeCliente);
        }

        // Text Box Endereço recebe a função de deixar a primeira letra maiúscula.
        private void txtEnderecoCliente_TextChanged(object sender, EventArgs e)
        {
            Funcoes.PrimeiraLetraMaiuscula(txtEnderecoCliente);
        }

        // Text Box Bairro recebe a função de deixar a primeira letra maiúscula.
        private void txtBairroCliente_TextChanged(object sender, EventArgs e)
        {
            Funcoes.PrimeiraLetraMaiuscula(txtBairroCliente);
        }

        // Text Box Cidade recebe a função de deixar a primeira letra maiúscula.
        private void txtCidadeCliente_TextChanged(object sender, EventArgs e)
        {
            Funcoes.PrimeiraLetraMaiuscula(txtCidadeCliente);
        }

        private async void MaskedTxtCepCliente_Leave(object sender, EventArgs e)
        {
            // A tela está sendo fechada: não faz a consulta
            if (Navegador.EstaFechando(this))
                return;

            string cep = MaskedTxtCepCliente.Text.Replace("-", "").Replace(".", "").Trim();

            if (cep.Length == 8)
            {
                try
                {
                    ICepService buscaCep = Servicos.Obter<ICepService>();

                    var endereco = await buscaCep.ConsultarCep(cep);

                    // O usuário saiu da tela enquanto a consulta era feita
                    if (Navegador.EstaFechando(this))
                        return;

                    if (endereco != null)
                    {
                        txtEnderecoCliente.Text = endereco.logradouro;
                        txtBairroCliente.Text = endereco.bairro;
                        txtCidadeCliente.Text = endereco.localidade;
                        comboBoxEstadoUF.Text = endereco.uf;

                        txtNumeroResidencia.Focus();
                    }
                    else
                    {
                        Funcoes.MensagemWarning("CEP não encontrado. Verifique o CEP e tente novamente.");
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, "Erro ao consultar CEP no serviço de CEP.");
                    if (!Navegador.EstaFechando(this))
                        Funcoes.MensagemErro("Erro ao consultar CEP. Verifique o CEP e tente novamente.");
                }
            }
        }

        private void btnImagemCliente_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                ofd.Title = "Selecione a foto do cliente";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Exibe a imagem no PictureBox da sua tela
                    picFotoCliente.Image = Image.FromFile(ofd.FileName);

                    // Ajusta a imagem para caber no quadro sem distorcer
                    picFotoCliente.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnRemoverImagem_Click(object sender, EventArgs e)
        {
            picFotoCliente.Image = Properties.Resources.avatar;
        }
    }
}