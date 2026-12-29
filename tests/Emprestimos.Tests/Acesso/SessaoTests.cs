using Emprestimos.Application.Interfaces;
using Emprestimos.Application.Security;

namespace Emprestimos.Tests
{
    public class SessaoTests
    {
        private class PrivilegiosFalsos : IControleAcessoDAO
        {
            public List<string> ObterFormulariosPermitidos(int codigoFuncionario) => new() { "frmNovosEmprestimos" };
        }

        [Fact]
        public void Encerrar_limpa_o_funcionario_e_os_privilegios()
        {
            Sessao.CodigoFuncionarioLogado = 5;
            Sessao.NomeFuncionarioLogado = "maria";
            ControleAcesso.CarregarPrivilegios(5, new PrivilegiosFalsos());

            Assert.True(Sessao.Ativa);
            Assert.True(ControleAcesso.PodeAcessar("frmNovosEmprestimos"));

            Sessao.Encerrar();

            Assert.False(Sessao.Ativa);
            Assert.Equal(0, Sessao.CodigoFuncionarioLogado);
            Assert.Equal("", Sessao.NomeFuncionarioLogado);
            Assert.False(ControleAcesso.PodeAcessar("frmNovosEmprestimos"));
        }
    }
}
