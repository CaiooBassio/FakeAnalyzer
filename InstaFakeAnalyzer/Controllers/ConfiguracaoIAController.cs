using System.Security.Cryptography;
using System.Text;
using InstaFakeAnalyzer.Services;
using Microsoft.AspNetCore.Mvc;

namespace InstaFakeAnalyzer.Controllers;

[ApiController]
[Route("api/configuracao-ia")]
public class ConfiguracaoIAController : ControllerBase
{
    private readonly ConfiguracaoIAStore _store;
    private readonly IConfiguration _configuration;

    public ConfiguracaoIAController(
        ConfiguracaoIAStore store, IConfiguration configuration)
    {
        _store = store;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Obter()
    {
        var ordem = _store.ObterOrdem();
        return Ok(new OrdemIA(ordem[0], ordem.ElementAtOrDefault(1)));
    }

    [HttpPut]
    public IActionResult Salvar([FromBody] OrdemIA escolha)
    {
        var esperada = _configuration["AI_CONFIG_KEY"];
        var recebida = Request.Headers["X-AI-Config-Key"].ToString();

        if (string.IsNullOrWhiteSpace(esperada) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(esperada),
                Encoding.UTF8.GetBytes(recebida)))
        {
            return Unauthorized();
        }

        var principal = Normalizar(escolha.ProvedorPrincipal);
        var reserva = Normalizar(escolha.ProvedorReserva);

        if (principal is null ||
            (!string.IsNullOrWhiteSpace(escolha.ProvedorReserva) && reserva is null) ||
            principal == reserva)
        {
            return BadRequest("Escolha Gemini ou DeepSeek e use uma reserva diferente da principal.");
        }

        _store.Salvar(new OrdemIA(principal, reserva));
        return NoContent();
    }

    private static string? Normalizar(string? nome) =>
        nome?.Trim().ToUpperInvariant() switch
        {
            "GEMINI" => "Gemini",
            "DEEPSEEK" => "DeepSeek",
            _ => null
        };
}