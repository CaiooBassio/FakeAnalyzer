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
        var noticia = modelBuilder.Entity<Noticia>();
        noticia.ToTable("Noticia");
        noticia.Property(n => n.Titulo).IsRequired();
        noticia.Property(n => n.Conteudo).IsRequired();
        noticia.Property(n => n.HashConteudo).HasMaxLength(32);
        noticia.Property(n => n.ModeloIa).HasMaxLength(50);
        noticia.Property(n => n.ConfiancaIa).HasPrecision(4, 3);
        noticia.Property(n => n.Visualizacoes).HasDefaultValue(0);
        noticia.Property(n => n.Verificado).HasDefaultValue(false);
    }
}
