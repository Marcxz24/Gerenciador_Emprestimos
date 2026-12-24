namespace Emprestimos.Application.Interfaces
{
    public interface IPrivilegioAcaoDAO
    {
        Dictionary<string, bool> BuscarPrivilegios(int codigoFuncionario);
    }
}
