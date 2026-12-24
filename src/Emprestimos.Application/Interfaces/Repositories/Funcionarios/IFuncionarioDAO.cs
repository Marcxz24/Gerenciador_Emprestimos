using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IFuncionarioDAO
    {
        bool CadastrarFuncionario(FuncionarioDTO funcionario);
        bool EditarCadastroFuncionario(FuncionarioDTO funcionario);
        void AtualizarSenhaFuncionario(int codigo, string novaSenhaHash);
        bool CpfJaCadastrado(string cpf);
        FuncionarioDTO SelecionarFuncionarioPorCodigo(int CodigoFuncionario);
        DataTable ListarFuncionarios(FuncionarioDTO funcionarioDTO);
    }
}
