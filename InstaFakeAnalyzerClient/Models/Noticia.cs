namespace InstaFakeAnalyzerClient.Models
{
    public class Noticia
    {
        public Guid? Id { get; set; }
        public string? Conteudo { get; set; }
        public string? Justificativa { get; set; }
        public bool? snFalsa { get; set; }
        public bool? snAnalizada { get; set; }
        public DateTime? DataCadastro { get; set; }
    }
}