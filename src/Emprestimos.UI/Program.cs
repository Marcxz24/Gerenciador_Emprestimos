using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Services;
using Emprestimos.Infrastructure.Database;
using Emprestimos.Infrastructure.Repositories;
using Emprestimos.Infrastructure.Services;
using Gerenciador_de_Emprestimos.Utils;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Gerenciador_de_Emprestimos
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Log.Logger = new LoggerConfiguration().MinimumLevel.Error().WriteTo.File("Log/Log_Error.txt").CreateLogger();

            try
            {
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Servicos.Configurar(RegistrarServicos());

                if (!BancoDisponivel())
                    return;

                Application.Run(new frmTelaIncial());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Ocorreu uma falha crítica na inicialização do sistema.");
                Funcoes.MensagemErro("Erro crítico detectado. Contate o Suporte: 38991334465\n\nVerifique os logs na pasta do sistema.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        // Testa o acesso ao banco antes de abrir o sistema. O usuário pode corrigir e tentar de novo.
        private static bool BancoDisponivel()
        {
            var teste = Servicos.Obter<ITesteConexaoService>();

            while (!teste.Testar(out string mensagem))
            {
                var resposta = MessageBox.Show(mensagem, "Banco de dados indisponível", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                if (resposta != DialogResult.Retry)
                    return false;
            }

            return true;
        }

        // Liga as interfaces às implementações. Transient: cada tela recebe sua própria instância.
        private static ServiceProvider RegistrarServicos()
        {
            var servicos = new ServiceCollection();

            // Acesso ao banco de dados
            servicos.AddTransient<IClienteDAO, ClienteDAO>();
            servicos.AddTransient<IControleAcessoDAO, ControleAcessoDAO>();
            servicos.AddTransient<IEmprestimoDAO, EmprestimoDAO>();
            servicos.AddTransient<IEmprestimosConsultaDAO, EmprestimosConsultaDAO>();
            servicos.AddTransient<IEstornoPagamentoDAO, EstornoPagamentoDAO>();
            servicos.AddTransient<IFuncionarioDAO, FuncionarioDAO>();
            servicos.AddTransient<ILembreteDAO, LembreteDAO>();
            servicos.AddTransient<ILoginDAO, LoginDAO>();
            servicos.AddTransient<IModeloMensagemDAO, ModeloMensagemDAO>();
            servicos.AddTransient<IPagamentoParcelaConsultaDAO, PagamentoParcelaConsultaDAO>();
            servicos.AddTransient<IParcelaConsultaDAO, ParcelaConsultaDAO>();
            servicos.AddTransient<IParcelaDAO, ParcelaDAO>();
            servicos.AddTransient<IPrivilegioAcaoDAO, PrivilegioAcaoDAO>();
            servicos.AddTransient<IPrivilegioDAO, PrivilegioDAO>();

            // Serviços externos
            servicos.AddTransient<IBackupService, BackUpService>();
            servicos.AddTransient<ICepService, CepService>();
            servicos.AddTransient<ICnpjService, CnpjServices>();
            servicos.AddTransient<IGeradorRelatorio, GeradorRelatorio>();
            servicos.AddTransient<ISuporteService, SupportService>();
            servicos.AddTransient<ITesteConexaoService, TesteConexaoService>();
            servicos.AddTransient<IWhatsAppService, WhatsAppService>();

            // Casos de uso
            servicos.AddTransient<ClienteService>();
            servicos.AddTransient<ConsultaService>();
            servicos.AddTransient<EmprestimoServices>();
            servicos.AddTransient<EstornoPagamentoService>();
            servicos.AddTransient<FuncionarioPrivilegioService>();
            servicos.AddTransient<FuncionarioService>();
            servicos.AddTransient<LembreteService>();
            servicos.AddTransient<LoginService>();
            servicos.AddTransient<ModeloMensagemService>();
            servicos.AddTransient<ParcelaService>();

            return servicos.BuildServiceProvider();
        }
    }
}