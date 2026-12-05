using InstaFakeAnalyzer.Data;
using InstaFakeAnalyzer.Models;
using InstaFakeAnalyzer.Services;
using InstaFakeAnalyzer.Services.Analyzers;
using InstaFakeAnalyzer.Services.Interfaces;
using InstaFakeAnalyzerClient.Utils;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var databaseProvider = builder.Configuration["DatabaseProvider"] ?? "Postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    switch (databaseProvider.ToLowerInvariant())
    {
        case "sqlite":
            options.UseSqlite(connectionString);
            break;

        case "mysql":
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            break;

        case "postgres":
        case "postgresql":
        default:
            options.UseNpgsql(connectionString);
            break;
    }
});

builder.Services.AddControllers();
builder.Services.AddSingleton<InstagramMessageDeduplicator>();
builder.Services.AddSingleton<InstagramMessageQueue>();
builder.Services.AddHostedService(serviceProvider =>
    serviceProvider.GetRequiredService<InstagramMessageQueue>());

builder.Services.AddHttpClient("InstagramInternalApi", client =>
{
    var apiUrl = builder.Configuration["ApiUrl"] ?? builder.Configuration["Urls:ApiUrl"];
    if (string.IsNullOrWhiteSpace(apiUrl))
        apiUrl = "http://localhost:5170/api/";
    client.BaseAddress = new Uri(apiUrl.Trim().TrimEnd('/') + "/", UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(90);
});
builder.Services.AddHttpClient("InstagramGraphApi", client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);
});

builder.Services.AddHttpClient<DeepSeekAnalyzer>(client =>
{
    var baseUrl = builder.Configuration["AI:DeepSeek:BaseUrl"] ?? builder.Configuration["DEEPSEEK_BASE_URL"];
    if (!string.IsNullOrWhiteSpace(baseUrl)) client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddHttpClient<GeminiAnalyzer>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(20);
});
builder.Services.AddHttpClient<IClaimResearcher, BraveSearchClaimResearcher>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton<ConfiguracaoIAStore>();

builder.Services.AddScoped<INoticiaAnalyzer>(serviceProvider =>
{
    var providerNames = serviceProvider
     .GetRequiredService<ConfiguracaoIAStore>()
     .ObterOrdem();

    var providers = providerNames.Select(name => name.ToUpperInvariant() switch
    {
        "DEEPSEEK" => (Name: name, Analyzer: (INoticiaAnalyzer)serviceProvider.GetRequiredService<DeepSeekAnalyzer>()),
        "GEMINI" => (Name: name, Analyzer: (INoticiaAnalyzer)serviceProvider.GetRequiredService<GeminiAnalyzer>()),
        _ => throw new InvalidOperationException(
            $"Provedor de IA '{name}' não reconhecido. Use 'DeepSeek' ou 'Gemini'.")
    });

    return new FailoverNoticiaAnalyzer(
        providers,
        serviceProvider.GetRequiredService<ILogger<FailoverNoticiaAnalyzer>>(),
        serviceProvider.GetRequiredService<IClaimResearcher>());
});

builder.Services.AddScoped<NoticiasService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (db.Database.IsSqlite())
        NoticiasSqliteUpgrade.Aplicar(db);

    if (!db.Usuario.Any(usuario => usuario.NomeUsuario == "admin"))
    {
        var senhaInicial = builder.Configuration["ADMIN_INITIAL_PASSWORD"];
        if (string.IsNullOrWhiteSpace(senhaInicial) &&
            builder.Configuration.GetValue<bool>("PROMPT_ADMIN_INITIAL_PASSWORD") &&
            !Console.IsInputRedirected)
        {
            senhaInicial = LerSenhaInicial();
        }

        if (string.IsNullOrWhiteSpace(senhaInicial))
        {
            app.Logger.LogWarning("Conta admin ausente. Configure ADMIN_INITIAL_PASSWORD para criá-la na próxima inicialização.");
        }
        else
        {
            db.Usuario.Add(new Usuario
            {
                Nome = "Administrador",
                NomeUsuario = "admin",
                Senha = MD5.Md5Hash(senhaInicial),
                DataCadastro = DateTime.UtcNow,
                tipoUsuario = Usuario.TipoUsuario.Administrador,
                snAtivo = true
            });
            db.SaveChanges();
            app.Logger.LogInformation("Conta inicial admin criada.");
        }
    }
}

app.UseCors("AllowAll");
app.MapControllers();

app.Run();

static string LerSenhaInicial()
{
    Console.Write("Senha inicial do admin (Enter vazio para pular): ");
    var senha = new System.Text.StringBuilder();
    while (true)
    {
        var tecla = Console.ReadKey(intercept: true);
        if (tecla.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            return senha.ToString();
        }

        if (tecla.Key == ConsoleKey.Backspace && senha.Length > 0)
            senha.Length--;
        else if (!char.IsControl(tecla.KeyChar))
            senha.Append(tecla.KeyChar);
    }
}
