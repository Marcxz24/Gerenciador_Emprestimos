using Microsoft.Extensions.DependencyInjection;

namespace Gerenciador_de_Emprestimos
{
    /// <summary>
    /// Ponto único de onde as telas obtêm os serviços registrados no Program.cs.
    /// </summary>
    internal static class Servicos
    {
        private static IServiceProvider? _provedor;

        public static void Configurar(IServiceProvider provedor) => _provedor = provedor;

        public static T Obter<T>() where T : notnull
        {
            if (_provedor == null)
                throw new InvalidOperationException("Os serviços ainda não foram configurados no Program.cs.");

            return _provedor.GetRequiredService<T>();
        }
    }
}
