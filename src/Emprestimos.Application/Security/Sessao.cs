using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emprestimos.Application.Security
{
    public static class Sessao
    {
        public static int CodigoFuncionarioLogado { get; set; }
        public static string NomeFuncionarioLogado { get; set; }

        // Indica se há um funcionário logado
        public static bool Ativa => CodigoFuncionarioLogado > 0;

        // Limpa o funcionário e os privilégios, para que nada do usuário anterior continue liberado
        public static void Encerrar()
        {
            CodigoFuncionarioLogado = 0;
            NomeFuncionarioLogado = "";
            ControleAcesso.LimparPrivilegios();
        }
    }
}
