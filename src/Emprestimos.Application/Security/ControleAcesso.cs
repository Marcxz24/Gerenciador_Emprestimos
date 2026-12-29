using Emprestimos.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emprestimos.Application.Security
{
    // Classe estática para controle de acesso baseado em privilégios de tela
    public static class ControleAcesso
    {
        // lista estatica para armazenar as telas que são permitidas ao funcionário logado
        private static List<string> _telasPermitidas = new List<string>();

        // Método para carregar os privilégios de acesso do funcionário.
        public static void CarregarPrivilegios(int CodigoFuncionario, IControleAcessoDAO controleAcessoDao)
        {
            // Limpa a lista de telas permitidas antes de carregar os privileégios.
            _telasPermitidas.Clear();

            _telasPermitidas.AddRange(controleAcessoDao.ObterFormulariosPermitidos(CodigoFuncionario));
        }

        // Método para remover todos os privilégios carregados, usado ao encerrar a sessão
        public static void LimparPrivilegios() => _telasPermitidas.Clear();

        // Método para verificar se o funcionário tem acesso a uma tela específica, comparando o nome da tela com a lista de telas permitidas
        public static bool PodeAcessar(string formName)
        {
            // Verifica se o nome da tela está presente na lista de telas permitidas para o funcionário logado
            return _telasPermitidas.Contains(formName);
        }
    }
}
