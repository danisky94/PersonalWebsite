using EternalPhoto.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EternalPhoto.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Galeria> Galerias => Set<Galeria>();
    public DbSet<Foto> Fotos => Set<Foto>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Testemunho> Testemunhos => Set<Testemunho>();
    public DbSet<PacotePreco> PacotesPreco => Set<PacotePreco>();
    public DbSet<ConfiguracaoSite> ConfiguracoesSite => Set<ConfiguracaoSite>();
    public DbSet<MensagemContacto> MensagensContacto => Set<MensagemContacto>();
    public DbSet<UtilizadorAdmin> UtilizadoresAdmin => Set<UtilizadorAdmin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Galeria>(e =>
        {
            e.HasIndex(g => g.Slug).IsUnique();
            e.Property(g => g.Tipo).HasConversion<string>();
        });

        modelBuilder.Entity<BlogPost>(e =>
        {
            e.HasIndex(b => b.Slug).IsUnique();
            e.Property(b => b.Tags).HasColumnType("text[]");
        });

        modelBuilder.Entity<PacotePreco>(e =>
        {
            e.Property(p => p.Inclui).HasColumnType("text[]");
            e.Property(p => p.Preco).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Reserva>(e =>
        {
            e.Property(r => r.Estado).HasConversion<string>();
        });

        modelBuilder.Entity<ConfiguracaoSite>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<UtilizadorAdmin>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
        });
    }
}
