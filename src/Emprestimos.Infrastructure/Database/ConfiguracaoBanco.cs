using Emprestimos.Application.Exceptions;
using MySql.Data.MySqlClient;
using System.Text.Json;

namespace Emprestimos.Infrastructure.Database
{
    /// <summary>
    /// Dados de acesso ao banco, lidos do arquivo conexao.json que fica ao lado do executável.
    /// Cada máquina da rede tem o seu arquivo, apontando para o PC onde o MySQL está instalado.
    /// </summary>
    public class ConfiguracaoBanco
    {
        public const string NomeArquivo = "conexao.json";

        // Os comandos SQL do sistema usam este nome de banco
        public const string NomeBanco = "emprestimosbd";

        public string Servidor { get; set; } = "";
        public uint Porta { get; set; } = 3306;
        public string Usuario { get; set; } = "";
        public string Senha { get; set; } = "";

        // Opcional: caminho do mysqldump.exe, usado no backup. Vazio: o sistema procura o MySQL instalado
        public string? CaminhoMysqldump { get; set; }

        public static ConfiguracaoBanco Carregar()
        {
            string caminho = Path.Combine(AppContext.BaseDirectory, NomeArquivo);

            if (!File.Exists(caminho))
                throw new ErroOperacaoException($"Arquivo de configuração do banco não encontrado:\n{caminho}\n\nCopie o conexao.exemplo.json com o nome {NomeArquivo} e preencha com os dados do servidor.");

            ConfiguracaoBanco? configuracao;

            try
            {
                var opcoes = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };

                configuracao = JsonSerializer.Deserialize<ConfiguracaoBanco>(File.ReadAllText(caminho), opcoes);
            }
            catch (JsonException ex)
            {
                throw new ErroOperacaoException($"O arquivo {NomeArquivo} está com erro na linha {ex.LineNumber + 1}.\n\nConfira as aspas e as vírgulas.", ex);
            }

            if (configuracao == null || string.IsNullOrWhiteSpace(configuracao.Servidor) || string.IsNullOrWhiteSpace(configuracao.Usuario))
                throw new ErroOperacaoException($"Preencha o servidor e o usuário no arquivo {NomeArquivo}.");

            return configuracao;
        }

        public string MontarStringConexao()
        {
            return new MySqlConnectionStringBuilder
            {
                Server = Servidor,
                Port = Porta,
                UserID = Usuario,
                Password = Senha,
                Database = NomeBanco,
                ConnectionTimeout = 5
            }.ConnectionString;
        }
    }
}
