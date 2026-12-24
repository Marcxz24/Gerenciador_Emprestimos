using MySql.Data.MySqlClient;

namespace Emprestimos.Infrastructure.Database
{
    // Classe responsável pela conexão com o Banco de Dados.
    public class ConexaoBancoDeDados
    {
        private static ConfiguracaoBanco? configuracao;

        // Dados do conexao.json, lidos uma vez e mantidos em memória.
        public static ConfiguracaoBanco Configuracao => configuracao ??= ConfiguracaoBanco.Carregar();

        // Descarta os dados em memória para que o conexao.json seja lido novamente.
        public static void RecarregarConfiguracao() => configuracao = null;

        // Método estatico publico para abrir a conexão com o Banco de Dados.
        public static MySqlConnection Conectar()
        {
            // Váriavel conexao recebe uma nova MySQL Connection
            MySqlConnection conexao = new MySqlConnection(Configuracao.MontarStringConexao());

            // Abre a conexão.
            conexao.Open();

            // retorna a conexão.
            return conexao;
        }
    }
}
