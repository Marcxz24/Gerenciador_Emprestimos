using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Services
{
    public class FuncionarioService
    {
        private readonly IFuncionarioDAO _funcionarioDao;

        public FuncionarioService(IFuncionarioDAO funcionarioDao)
        {
            _funcionarioDao = funcionarioDao;
        }

        public bool CadastrarFuncionario(FuncionarioDTO funcionario) => _funcionarioDao.CadastrarFuncionario(funcionario);

        public bool EditarCadastroFuncionario(FuncionarioDTO funcionario) => _funcionarioDao.EditarCadastroFuncionario(funcionario);

        public void AtualizarSenhaFuncionario(int codigo, string novaSenhaHash) => _funcionarioDao.AtualizarSenhaFuncionario(codigo, novaSenhaHash);

        public bool CpfJaCadastrado(string cpf) => _funcionarioDao.CpfJaCadastrado(cpf);

        public FuncionarioDTO SelecionarFuncionarioPorCodigo(int CodigoFuncionario) => _funcionarioDao.SelecionarFuncionarioPorCodigo(CodigoFuncionario);

        public DataTable ListarFuncionarios(FuncionarioDTO funcionarioDTO) => _funcionarioDao.ListarFuncionarios(funcionarioDTO);
    }
}
