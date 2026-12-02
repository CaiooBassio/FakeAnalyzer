using InstaFakeAnalyzer.Models;
using Microsoft.EntityFrameworkCore;

namespace InstaFakeAnalyzer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Noticia> Noticia { get; set; }
    public DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var schema = Database.ProviderName == "Microsoft.EntityFrameworkCore.SqlServer"
            ? "dbo"
            : null;

        modelBuilder.Entity<Noticia>(entity =>
        {
            entity.ToTable("Noticia", schema);
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Id).HasColumnName("noticia_id").ValueGeneratedNever();
            entity.Property(n => n.Titulo).HasColumnName("titulo").HasMaxLength(255).IsRequired();
            entity.Property(n => n.Conteudo).HasColumnName("texto").IsRequired();
            entity.Property(n => n.Imagem).HasColumnName("imagem").HasMaxLength(500);
            entity.Property(n => n.CategoriaId).HasColumnName("categoria_id");
            entity.Property(n => n.HashConteudo).HasColumnName("hash_conteudo").HasMaxLength(500);
            entity.Property(n => n.CadastradoPor).HasColumnName("cadastrado_por");
            entity.Property(n => n.Visualizacoes).HasColumnName("visualizacoes").IsRequired();
            entity.Property(n => n.VerdadeiroIa).HasColumnName("verdadeiro_ia");
            entity.Property(n => n.Justificativa).HasColumnName("justificativa");
            entity.Property(n => n.ModeloIa).HasColumnName("modelo_ia").HasMaxLength(100);
            entity.Property(n => n.ConfiancaIa).HasColumnName("confianca_ia");
            entity.Property(n => n.DataClassificacaoIa).HasColumnName("data_classificacao_ia");
            entity.Property(n => n.VerdadeiroFinal).HasColumnName("verdadeiro_final");
            entity.Property(n => n.Verificado).HasColumnName("verificado").IsRequired();
            entity.Property(n => n.VerificadoPor).HasColumnName("verificado_por");
            entity.Property(n => n.DataVerificacao).HasColumnName("data_verificacao");
            entity.Property(n => n.Embedding).HasColumnName("embedding");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario", schema);
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).HasColumnName("usuario_id").ValueGeneratedNever();
            entity.Property(u => u.Nome).HasColumnName("nome_completo").HasMaxLength(200).IsRequired();
            entity.Property(u => u.NomeUsuario).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(u => u.Senha).HasColumnName("senha").HasMaxLength(500).IsRequired();
            entity.Property(u => u.FotoPerfil).HasColumnName("foto_perfil").HasMaxLength(500);
            entity.Property(u => u.UfId).HasColumnName("uf_id");
            entity.Property(u => u.tipoUsuario).HasColumnName("tipo_usuario")
                .HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(u => u.ScoreContribuidor).HasColumnName("score_contribuidor").IsRequired();
            entity.Property(u => u.snAtivo).HasColumnName("ativo").IsRequired();
            entity.Property(u => u.DataCadastro).HasColumnName("data_cadastro").IsRequired();
            entity.Property(u => u.DataAtualizacao).HasColumnName("data_atualizacao");
        });
    }
}