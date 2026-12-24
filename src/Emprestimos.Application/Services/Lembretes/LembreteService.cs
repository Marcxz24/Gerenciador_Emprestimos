using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;

namespace Emprestimos.Application.Services
{
    public class LembreteService
    {
        private readonly ILembreteDAO _lembreteDao;

        public LembreteService(ILembreteDAO lembreteDao)
        {
            _lembreteDao = lembreteDao;
        }

        public List<LembreteDTO> ListarLembretes(int codigoFuncionarioLogado) => _lembreteDao.ListarLembretes(codigoFuncionarioLogado);

        public void CriarLembrete(LembreteDTO dto) => _lembreteDao.CriarLembrete(dto);

        public void EditarLembrete(LembreteDTO dto) => _lembreteDao.EditarLembrete(dto);

        public void EditarLembrete(int codigoLembrete, string tituloAtualizado, string descricaoAtualizado) => _lembreteDao.EditarLembrete(codigoLembrete, tituloAtualizado, descricaoAtualizado);

        public void ExcluirLembrete(int codigoLembrete) => _lembreteDao.ExcluirLembrete(codigoLembrete);
    }
}
