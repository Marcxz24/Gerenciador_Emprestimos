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
        private const string CaminhoPadrao = @"C:\Program Files\MySQL\MySQL Server 5.7\bin\mysqldump.exe";

        public bool RealizarBackup(string caminhoDestino)
        {
            try
            {
                ConfiguracaoBanco configuracao = ConexaoBancoDeDados.Configuracao;
                string caminhoDump = string.IsNullOrWhiteSpace(configuracao.CaminhoMysqldump) ? CaminhoPadrao : configuracao.CaminhoMysqldump;

                if (!File.Exists(caminhoDump))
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
