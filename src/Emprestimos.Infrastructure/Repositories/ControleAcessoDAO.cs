using Emprestimos.Application.Interfaces;
using Emprestimos.Infrastructure.Database;
using MySql.Data.MySqlClient;

namespace Emprestimos.Infrastructure.Repositories
{
    /// <summary>
    /// DAO que consulta os formulários liberados para um funcionário.
    /// </summary>
    public class ControleAcessoDAO : IControleAcessoDAO
    {
        public List<string> ObterFormulariosPermitidos(int codigoFuncionario)
        {
            var telasPermitidas = new List<string>();

            // Seleciona as telas que o funcionário pode acessar, 1 pode acessar, 0 não pode acessar
            string sql = @"SELECT ts.form_name FROM funcionario_tela_privilegio fp
                            INNER JOIN telas_sistema ts ON ts.codigo = fp.codigo_tela
                            WHERE fp.codigo_funcionario = @codigo_funcionario
	                            AND fp.pode_acessar = 1";

            // Conecta ao banco de dados e executa a consulta para obter as telas permitidas para o funcionário logado
            using (var conexao = ConexaoBancoDeDados.Conectar())
            // Cria um comando SQL para selecionar as telas permitidas para o funcionário logado
            using (var comando = new MySqlCommand(sql, conexao))
            {
                // Adiciona o parâmetro do código do funcionário para a consulta SQL
                comando.Parameters.AddWithValue("@codigo_funcionario", codigoFuncionario);

                // Executa a consulta e lê os resultados para preencher a lista de telas permitidas
                using (var reader = comando.ExecuteReader())
                {
                    // Enquanto houver registros retornados pela consulta, adiciona o nome da tela à lista de telas permitidas
                    while (reader.Read())
                    {
                        telasPermitidas.Add(reader.GetString("form_name"));
                    }
                }
            }

            return telasPermitidas;
        }
    }
}
