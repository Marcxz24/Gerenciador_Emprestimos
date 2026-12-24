using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Security;

namespace Emprestimos.Application.Services
{
    public class LoginService
    {
        private readonly ILoginDAO _loginDao;
        private readonly IControleAcessoDAO _controleAcessoDao;

        public LoginService(ILoginDAO loginDao, IControleAcessoDAO controleAcessoDao)
        {
            _loginDao = loginDao;
            _controleAcessoDao = controleAcessoDao;
        }

        public bool LoginUsuario(string Username, string Passowrd, out int CodigoFuncionario) => _loginDao.LoginUsuario(Username, Passowrd, out CodigoFuncionario);

        public string ObterUsernamePorCodigo(int codigoFuncionario) => _loginDao.ObterUsernamePorCodigo(codigoFuncionario);

        public bool ValidarUsuarioInativo(string usermame) => _loginDao.ValidarUsuarioInativo(usermame);

        // Carrega na sessão as telas liberadas para o funcionário logado
        public void CarregarPrivilegios(int codigoFuncionario) => ControleAcesso.CarregarPrivilegios(codigoFuncionario, _controleAcessoDao);
    }
}
