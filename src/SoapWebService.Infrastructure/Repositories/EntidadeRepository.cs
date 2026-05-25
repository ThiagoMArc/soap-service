using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SoapWebService.Domain.Entities;
using SoapWebService.Domain.Interfaces.Repositories;
using SoapWebService.Infrastructure.Data;

namespace SoapWebService.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório usando Entity Framework Core + PostgreSQL.
/// TODO: Implementar métodos conforme necessidades do domínio.
/// </summary>
public class EntidadeRepository : IEntidadeRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<EntidadeRepository> _logger;

    public EntidadeRepository(AppDbContext context, ILogger<EntidadeRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Entidade?> BuscarPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Entidades
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task SalvarAsync(
        Entidade entidade,
        CancellationToken cancellationToken = default)
    {
        await _context.Entidades.AddAsync(entidade, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Entidade persistida com sucesso | Id: {Id}",
            entidade.Id);
    }

    // TODO: Implementar métodos adicionais conforme interface
}
