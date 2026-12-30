using Emprestimos.Infrastructure.Services;
using Xunit;

namespace Emprestimos.Tests
{
    public class LocalizarMysqldumpTests : IDisposable
    {
        private readonly string pasta = Directory.CreateTempSubdirectory().FullName;

        public void Dispose() => Directory.Delete(pasta, true);

        private string Instalar(string versao)
        {
            string bin = Path.Combine(pasta, "MySQL Server " + versao, "bin");
            Directory.CreateDirectory(bin);
            string caminho = Path.Combine(bin, "mysqldump.exe");
            File.WriteAllText(caminho, "");
            return caminho;
        }

        [Fact]
        public void CaminhoConfiguradoTemPrioridade()
        {
            string configurado = Instalar("5.7");
            Instalar("8.0");

            Assert.Equal(configurado, BackUpService.LocalizarMysqldump(configurado, pasta));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(@"C:\nao\existe\mysqldump.exe")]
        public void SemCaminhoValidoUsaVersaoMaisNova(string? configurado)
        {
            Instalar("5.7");
            Instalar("9.7");
            string maisNova = Instalar("26.10");

            Assert.Equal(maisNova, BackUpService.LocalizarMysqldump(configurado, pasta));
        }

        [Fact]
        public void SemMySqlInstaladoRetornaNulo()
        {
            Assert.Null(BackUpService.LocalizarMysqldump("", pasta));
            Assert.Null(BackUpService.LocalizarMysqldump("", Path.Combine(pasta, "inexistente")));
        }
    }
}
