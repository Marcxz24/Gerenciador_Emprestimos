using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Interfaces
{
    public interface IModeloMensagemDAO
    {
        int codigoModeloMensagem { get; }

        void CadastrarModeloMensagem(string descricao, string mensagem, string situacao);
        void EditarModeloMensagem(int codigoModeloMsg, string descricao, string mensagem, string situacao);
        DataTable ListarTodosOsModelos(int? codigo, string descricao, string situacao);
        ModeloMensagemDTO SelecionarModeloMensagemPorCodigo(int codigoModeloMsg);
    }
}
