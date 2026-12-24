using Emprestimos.Domain.Models;

namespace Emprestimos.Application.Interfaces
{
    public interface ILembreteDAO
    {
        List<LembreteDTO> ListarLembretes(int codigoFuncionarioLogado);
        void CriarLembrete(LembreteDTO dto);
        void EditarLembrete(LembreteDTO dto);
        void EditarLembrete(int codigoLembrete, string tituloAtualizado, string descricaoAtualizado);
        void ExcluirLembrete(int codigoLembrete);
    }
}
