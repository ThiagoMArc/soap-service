using SoapWebService.Domain.Entities;

namespace SoapWebService.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato do repositório da entidade principal.
///
/// Interface definida no Domain (contrato).
/// Implementação na Infrastructure (EF Core).
/// Isso garante Dependency Inversion: Domain não depende de infra.
///
/// TODO: Renomear e adicionar métodos conforme necessidades do domínio.
/// </summary>
public interface IEntidadeRepository
{
    Task<Entidade?> BuscarPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task SalvarAsync(Entidade entidade, CancellationToken cancellationToken = default);

    // TODO: Adicionar métodos conforme necessidades
    // Task<IEnumerable<Entidade>> ListarPorClienteAsync(string clienteId);
    // Task AtualizarAsync(Entidade entidade);
    // Task<bool> ExisteAsync(Guid id);
}
