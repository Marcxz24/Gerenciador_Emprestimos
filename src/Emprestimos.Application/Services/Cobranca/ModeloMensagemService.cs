using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Data;

namespace Emprestimos.Application.Services
{
    public class ModeloMensagemService
    {
        private readonly IModeloMensagemDAO _modeloMensagemDao;

        public ModeloMensagemService(IModeloMensagemDAO modeloMensagemDao)
        {
            _modeloMensagemDao = modeloMensagemDao;
        }

        public int codigoModeloMensagem => _modeloMensagemDao.codigoModeloMensagem;

        public void CadastrarModeloMensagem(string descricao, string mensagem, string situacao) => _modeloMensagemDao.CadastrarModeloMensagem(descricao, mensagem, situacao);

        public void EditarModeloMensagem(int codigoModeloMsg, string descricao, string mensagem, string situacao) => _modeloMensagemDao.EditarModeloMensagem(codigoModeloMsg, descricao, mensagem, situacao);

        public DataTable ListarTodosOsModelos(int? codigo, string descricao, string situacao) => _modeloMensagemDao.ListarTodosOsModelos(codigo, descricao, situacao);

        public ModeloMensagemDTO SelecionarModeloMensagemPorCodigo(int codigoModeloMsg) => _modeloMensagemDao.SelecionarModeloMensagemPorCodigo(codigoModeloMsg);
    }
}
