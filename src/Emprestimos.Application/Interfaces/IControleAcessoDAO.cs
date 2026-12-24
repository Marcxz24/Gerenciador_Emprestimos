namespace Emprestimos.Application.Interfaces
{
    public interface IControleAcessoDAO
    {
        List<string> ObterFormulariosPermitidos(int codigoFuncionario);
    }
}
