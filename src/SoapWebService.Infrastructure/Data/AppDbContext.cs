using Microsoft.EntityFrameworkCore;
using SoapWebService.Domain.Entities;

namespace SoapWebService.Infrastructure.Data;

/// <summary>
/// Contexto principal do Entity Framework Core.
/// TODO: Adicionar DbSets para cada entidade do domínio.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Entidade> Entidades => Set<Entidade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica automaticamente todas as configurações IEntityTypeConfiguration<T>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
