namespace Emprestimos.Application.Interfaces
{
    public interface IPrivilegioDAO
    {
        List<int> ObterTelasPermitidas(int codigoFuncionario);
        bool ExistePrivilegio(int codigoFuncionario, int codigoTela);
        void InserirPrivilegios(int codigoFuncionario, int codigoTela, bool podeAcessar);
        void AtualizarPrivilegios(int codigoFuncionario, int codigoTela, bool podeAcessar);
    }
}
