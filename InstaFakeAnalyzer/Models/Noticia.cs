namespace InstaFakeAnalyzer.Models;

using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class Noticia
{
    [Column("noticia_id")]
    public int? Id { get; set; }
    [Column("titulo")]
    public string? Titulo { get; set; }
    [Column("texto")]
    public string? Conteudo { get; set; }
    [Column("justificativa")]
    public string? Justificativa { get; set; }

    [JsonIgnore, Column("verdadeiro_ia")]
    public bool? VerdadeiroIa { get; set; }
    [JsonIgnore, Column("verdadeiro_final")]
    public bool? VerdadeiroFinal { get; set; }
    [JsonIgnore, Column("verificado")]
    public bool Verificado { get; set; }
    [JsonIgnore, Column("data_classificacao_ia")]
    public DateTime? DataClassificacaoIa { get; set; }
    [JsonIgnore, Column("data_verificacao")]
    public DateTime? DataVerificacao { get; set; }
    [JsonIgnore, Column("imagem")]
    public string? Imagem { get; set; }
    [JsonIgnore, Column("categoria_id")]
    public int? CategoriaId { get; set; }
    [JsonIgnore, Column("hash_conteudo")]
    public string? HashConteudo { get; set; }
    [JsonIgnore, Column("cadastrado_por")]
    public int? CadastradoPor { get; set; }
    [JsonIgnore, Column("visualizacoes")]
    public int Visualizacoes { get; set; }
    [JsonIgnore, Column("modelo_ia")]
    public string? ModeloIa { get; set; }
    [JsonIgnore, Column("confianca_ia")]
    public decimal? ConfiancaIa { get; set; }
    [JsonIgnore, Column("verificado_por")]
    public int? VerificadoPor { get; set; }
    [JsonIgnore, Column("embedding")]
    public string? Embedding { get; set; }

    [NotMapped]
    public bool? snFalsa
    {
        get => (VerdadeiroFinal ?? VerdadeiroIa) is { } verdadeiro ? !verdadeiro : null;
        set => VerdadeiroFinal = value.HasValue ? !value.Value : null;
    }

    [NotMapped]
    public bool? snAnalizada
    {
        get => Verificado;
        set => Verificado = value == true;
    }

    [NotMapped]
    public DateTime? DataCadastro => DataClassificacaoIa;
}
