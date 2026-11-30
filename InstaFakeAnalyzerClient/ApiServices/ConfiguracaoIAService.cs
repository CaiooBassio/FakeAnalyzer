using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace InstaFakeAnalyzerClient.ApiServices
{
    public class ConfiguracaoIAService
    {
        private const string Rota = "configuracao-ia";

        private readonly HttpClient _httpClient;

        public ConfiguracaoIAService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(string Principal, string? Reserva)> ObterAsync()
        {
            using var resposta = await _httpClient.GetAsync(Rota);
            resposta.EnsureSuccessStatusCode();

            ConfiguracaoIA? configuracao;

            try
            {
                configuracao = await resposta.Content
                    .ReadFromJsonAsync<ConfiguracaoIA>();
            }
            catch (JsonException ex)
            {
                throw new HttpRequestException(
                    "A API retornou uma configuração de IA inválida.", ex);
            }

            if (configuracao is null ||
                string.IsNullOrWhiteSpace(configuracao.ProvedorPrincipal))
            {
                throw new HttpRequestException(
                    "A API não retornou o provedor principal.");
            }

            return (configuracao.ProvedorPrincipal, configuracao.ProvedorReserva);
        }

        public async Task SalvarAsync(string principal, string? reserva)
        {
            var configuracao = new ConfiguracaoIA
            {
                ProvedorPrincipal = principal,
                ProvedorReserva = reserva
            };

            using var resposta = await _httpClient.PutAsJsonAsync(Rota, configuracao);
            resposta.EnsureSuccessStatusCode();
        }

        private sealed class ConfiguracaoIA
        {
            public string ProvedorPrincipal { get; set; } = "";
            public string? ProvedorReserva { get; set; }
        }
    }
}