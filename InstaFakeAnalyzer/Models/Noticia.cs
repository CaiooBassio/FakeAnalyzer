using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InstaFakeAnalyzer.Models;

public class Noticia
{
    public Guid Id { get; set; }
    public string? Titulo { get; set; }
    public string? Conteudo { get; set; }
    public string? Justificativa { get; set; }

    [JsonIgnore]
    public bool? VerdadeiroIa { get; set; }

    [JsonIgnore]
    public DateTime? DataClassificacaoIa { get; set; }

    [JsonIgnore]
    public bool? VerdadeiroFinal { get; set; }

    [JsonIgnore]
    public bool Verificado { get; set; }

    [JsonIgnore]
    public string? Imagem { get; set; }

    [JsonIgnore]
    public Guid? CategoriaId { get; set; }

    [JsonIgnore]
    public string? HashConteudo { get; set; }

    [JsonIgnore]
    public Guid? CadastradoPor { get; set; }

    [JsonIgnore]
    public int Visualizacoes { get; set; }

    [JsonIgnore]
    public string? ModeloIa { get; set; }

    [JsonIgnore]
    public decimal? ConfiancaIa { get; set; }

    [JsonIgnore]
    public Guid? VerificadoPor { get; set; }

    [JsonIgnore]
    public DateTime? DataVerificacao { get; set; }

    [JsonIgnore]
    public string? Embedding { get; set; }

    [NotMapped]
    public bool? snFalsa
    {
        get => VerdadeiroFinal.HasValue
            ? !VerdadeiroFinal.Value
            : VerdadeiroIa.HasValue ? !VerdadeiroIa.Value : null;
        set => VerdadeiroIa = value.HasValue ? !value.Value : null;
    }

    [NotMapped]
    public bool? snAnalizada
    {
        get => Verificado || DataClassificacaoIa.HasValue;
        set
        {
            if (value == true)
                DataClassificacaoIa ??= DateTime.UtcNow;
            else if (value == false)
                DataClassificacaoIa = null;
        }
    }
}
