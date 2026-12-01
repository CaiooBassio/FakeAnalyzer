using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System;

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
            var chave = Environment.GetEnvironmentVariable("AI_CONFIG_KEY");
            if (string.IsNullOrWhiteSpace(chave))
            {
                throw new HttpRequestException(
                    "O Client não recebeu a variável AI_CONFIG_KEY.");
            }

            var configuracao = new ConfiguracaoIA
            {
                ProvedorPrincipal = principal,
                ProvedorReserva = reserva
            };

            using var requisicao = new HttpRequestMessage(HttpMethod.Put, Rota)
            {
                Content = JsonContent.Create(configuracao)
            };
            requisicao.Headers.Add("X-AI-Config-Key", chave);

            using var resposta = await _httpClient.SendAsync(requisicao);
            resposta.EnsureSuccessStatusCode();
        }

        private sealed class ConfiguracaoIA
        {
            public string ProvedorPrincipal { get; set; } = "";
            public string? ProvedorReserva { get; set; }
        }
    }
}
