namespace Emprestimos.Application.Interfaces
{
    public interface ILoginDAO
    {
        bool LoginUsuario(string Username, string Passowrd, out int CodigoFuncionario);
        string ObterUsernamePorCodigo(int codigoFuncionario);
        bool ValidarUsuarioInativo(string usermame);
    }
}
