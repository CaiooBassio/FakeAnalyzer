using System.Text.Json.Serialization;

namespace InstaFakeAnalyzer.Models;

public class Usuario
{
    public enum TipoUsuario
    {
        Administrador = 1,
        Verificador = 2,
        Comum = 3
    }

    public Guid Id { get; set; }
    public string? Nome { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public TipoUsuario? tipoUsuario { get; set; }
    public bool? snAtivo { get; set; } = true;

    [JsonIgnore]
    public string? FotoPerfil { get; set; }

    [JsonIgnore]
    public Guid? UfId { get; set; }

    [JsonIgnore]
    public int ScoreContribuidor { get; set; }

    [JsonIgnore]
    public DateTime? DataAtualizacao { get; set; }
}
