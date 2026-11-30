using System.Text.Json;

namespace InstaFakeAnalyzer.Services;

public sealed record OrdemIA(string ProvedorPrincipal, string? ProvedorReserva);

public sealed class ConfiguracaoIAStore
{
    private readonly object _lock = new();
    private readonly string _arquivo;
    private readonly string[] _ordemPadrao;
    private OrdemIA? _ordemSalva;

    public ConfiguracaoIAStore(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _arquivo = Path.Combine(
            environment.ContentRootPath, "configuracao-ia.local.json");

        var reservas = configuration.GetSection("AI:FallbackProviders")
            .Get<string[]>() ?? Array.Empty<string>();

        _ordemPadrao = new[] { configuration["AI:Provider"] ?? "DeepSeek" }
            .Concat(reservas)
            .Select(nome => nome.Trim())
            .Where(nome => nome.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (File.Exists(_arquivo))
        {
            _ordemSalva = JsonSerializer.Deserialize<OrdemIA>(
                File.ReadAllText(_arquivo));
        }
    }

    public string[] ObterOrdem()
    {
        lock (_lock)
        {
            if (_ordemSalva is not { } ordem)
                return _ordemPadrao.ToArray();

            return ordem.ProvedorReserva is { } reserva
                ? new[] { ordem.ProvedorPrincipal, reserva }
                : new[] { ordem.ProvedorPrincipal };
        }
    }

    public void Salvar(OrdemIA ordem)
    {
        lock (_lock)
        {
            var temporario = _arquivo + ".tmp";
            File.WriteAllText(temporario, JsonSerializer.Serialize(ordem));
            File.Move(temporario, _arquivo, overwrite: true);
            _ordemSalva = ordem;
        }
    }
}