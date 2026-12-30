using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Exceptions;
using Emprestimos.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emprestimos.Infrastructure.Services
{
    public class BackUpService : IBackupService
    {
        // Usa o caminho do conexao.json. Se estiver vazio ou não existir, procura a versão mais nova do MySQL instalada.
        public static string? LocalizarMysqldump(string? caminhoConfigurado, string pastaMySql)
        {
            if (!string.IsNullOrWhiteSpace(caminhoConfigurado) && File.Exists(caminhoConfigurado))
                return caminhoConfigurado;

            if (!Directory.Exists(pastaMySql))
                return null;

            const string prefixo = "MySQL Server ";

            return Directory.GetDirectories(pastaMySql, prefixo + "*")
                .Select(pasta => new
                {
                    Caminho = Path.Combine(pasta, "bin", "mysqldump.exe"),
                    Versao = Version.TryParse(Path.GetFileName(pasta).Substring(prefixo.Length), out Version? versao) ? versao : new Version(0, 0)
                })
                .Where(item => File.Exists(item.Caminho))
                .OrderByDescending(item => item.Versao)
                .Select(item => item.Caminho)
                .FirstOrDefault();
        }

        public bool RealizarBackup(string caminhoDestino)
        {
            try
            {
                ConfiguracaoBanco configuracao = ConexaoBancoDeDados.Configuracao;
                string pastaMySql = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "MySQL");
                string? caminhoDump = LocalizarMysqldump(configuracao.CaminhoMysqldump, pastaMySql);

                if (caminhoDump == null)
                    throw new ErroOperacaoException("O programa de backup do MySQL não foi encontrado nesta máquina.\n\nFaça o backup no PC servidor, onde o MySQL está instalado.");

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = caminhoDump,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardError = true
                };

                psi.ArgumentList.Add($"--host={configuracao.Servidor}");
                psi.ArgumentList.Add($"--port={configuracao.Porta}");
                psi.ArgumentList.Add($"--user={configuracao.Usuario}");
                psi.ArgumentList.Add("--no-tablespaces"); // dispensa permissão de administrador
                psi.ArgumentList.Add("--set-gtid-purged=OFF"); // permite restaurar sem permissão de administrador
                psi.ArgumentList.Add($"--result-file={caminhoDestino}");
                psi.ArgumentList.Add(ConfiguracaoBanco.NomeBanco);

                // A senha vai por variável de ambiente para não aparecer na lista de processos
                psi.Environment["MYSQL_PWD"] = configuracao.Senha;

                using (Process processo = Process.Start(psi))
                {
                    string erros = processo.StandardError.ReadToEnd();
                    processo.WaitForExit();

                    if (processo.ExitCode != 0)
                        Serilog.Log.Error("O mysqldump terminou com erro: " + erros);

                    return processo.ExitCode == 0;
                }
            }
            catch (ErroOperacaoException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error("Erro no BackupService: " + ex.Message);
                throw new ErroOperacaoException("Erro no BackupService: " + ex.Message, ex);
            }
        }
    }
}
