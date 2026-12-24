using Emprestimos.Application.Exceptions;
using Emprestimos.Application.Interfaces;
using MySql.Data.MySqlClient;

namespace Emprestimos.Infrastructure.Database
{
    // Verifica se o servidor do banco está acessível e traduz a falha para o usuário.
    public class TesteConexaoService : ITesteConexaoService
    {
        public bool Testar(out string mensagem)
        {
            mensagem = "";

            try
            {
                ConexaoBancoDeDados.RecarregarConfiguracao();

                using (ConexaoBancoDeDados.Conectar())
                {
                    return true;
                }
            }
            catch (ErroOperacaoException ex)
            {
                Serilog.Log.Error(ex, "Erro na configuração do banco de dados.");
                mensagem = ex.Message;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Falha ao conectar no banco de dados.");
                mensagem = Traduzir(ex);
            }

            return false;
        }

        private static string Traduzir(Exception ex)
        {
            string servidor = $"{ConexaoBancoDeDados.Configuracao.Servidor}:{ConexaoBancoDeDados.Configuracao.Porta}";

            // O código do MySQL pode estar na exceção interna
            for (Exception? atual = ex; atual != null; atual = atual.InnerException)
            {
                switch ((atual as MySqlException)?.Number)
                {
                    case 1045:
                        return $"O servidor {servidor} recusou o usuário ou a senha.\n\nConfira o arquivo {ConfiguracaoBanco.NomeArquivo}.";
                    case 1044:
                    case 1049:
                        return $"O banco de dados não existe no servidor {servidor} ou o usuário não tem acesso a ele.";
                    case 1130:
                        return $"O MySQL em {servidor} não permite acesso a partir desta máquina.\n\nConfira o usuário de rede criado no servidor.";
                }
            }

            return $"Não foi possível conectar ao servidor {servidor}.\n\nVerifique se o PC servidor está ligado, se o MySQL está em execução e se a rede está funcionando.";
        }
    }
}
