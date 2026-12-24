namespace Emprestimos.Application.Interfaces
{
    public interface IBackupService
    {
        bool RealizarBackup(string caminhoDestino);
    }
}
