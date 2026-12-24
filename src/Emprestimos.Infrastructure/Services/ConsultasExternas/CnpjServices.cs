using Emprestimos.Application.Interfaces;
using Emprestimos.Domain.Models;
using System.Text.Json;

namespace Emprestimos.Infrastructure.Services
{
    public class CnpjServices : ICnpjService
    {
        private static readonly HttpClient cliente = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        public async Task<EmpresaDTO> ConsultarCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                throw new ArgumentException(
                    "Informe um CNPJ.",
                    nameof(cnpj)
                );

            string cnpjLimpo = new string(
                cnpj.Where(char.IsDigit).ToArray()
            );

            if (cnpjLimpo.Length != 14)
                throw new ArgumentException(
                    "O CNPJ deve conter 14 dígitos."
                );

            try
            {
                string url =
                    $"https://brasilapi.com.br/api/cnpj/v1/{cnpjLimpo}";

                using HttpResponseMessage response =
                    await cliente.GetAsync(url);

                string json =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Serilog.Log.Warning(
                        "BrasilAPI retornou HTTP {StatusCode} para o CNPJ {Cnpj}. Resposta: {Resposta}",
                        (int)response.StatusCode,
                        cnpjLimpo,
                        json
                    );

                    throw new HttpRequestException(
                        $"Falha na consulta do CNPJ. " +
                        $"HTTP {(int)response.StatusCode} " +
                        $"({response.StatusCode})."
                    );
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,

                    // Necessário somente se o DTO usar campos públicos
                    // em vez de propriedades públicas.
                    IncludeFields = true
                };

                EmpresaDTO? empresa =
                    JsonSerializer.Deserialize<EmpresaDTO>(
                        json,
                        options
                    );

                if (empresa == null)
                {
                    throw new InvalidOperationException(
                        "A BrasilAPI retornou um objeto nulo."
                    );
                }

                if (string.IsNullOrWhiteSpace(empresa.cnpj))
                {
                    throw new InvalidOperationException(
                        "O JSON foi recebido, mas o CNPJ não foi mapeado para o DTO."
                    );
                }

                Serilog.Log.Information(
                    "CNPJ {Cnpj} consultado com sucesso. Razão social preenchida: {RazaoSocialPreenchida}",
                    cnpjLimpo,
                    !string.IsNullOrWhiteSpace(empresa.razao_social)
                );

                return empresa;
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (TaskCanceledException)
            {
                throw;
            }
            catch (JsonException ex)
            {
                Serilog.Log.Error(
                    ex,
                    "Erro ao converter o JSON da BrasilAPI para EmpresaDTO. CNPJ: {Cnpj}",
                    cnpjLimpo
                );

                throw new InvalidOperationException(
                    "A resposta da BrasilAPI não corresponde ao formato esperado.",
                    ex
                );
            }
        }
    }
}