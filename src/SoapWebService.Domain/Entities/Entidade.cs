namespace SoapWebService.Domain.Entities;

/// <summary>
/// Entidade principal do domínio.
///
/// TODO: Renomear para refletir o conceito de negócio real.
/// TODO: Adicionar propriedades e comportamentos conforme o domínio.
///
/// Regras para entidades de domínio:
/// - Construtores garantem que o objeto nasce em estado válido
/// - Comportamentos de negócio ficam aqui, não nos Use Cases
/// - Sem dependências de infraestrutura (EF, HTTP, etc.)
/// </summary>
public class Entidade
{
    public Guid Id { get; private set; }

    // TODO: Adicionar propriedades conforme o domínio
    // public string ClienteId { get; private set; } = string.Empty;
    // public decimal Valor { get; private set; }
    // public DateTime DataCriacao { get; private set; }

    public Entidade()
    {
        Id = Guid.NewGuid();
        // TODO: Inicializar propriedades e validar estado inicial
    }

    // TODO: Adicionar comportamentos do domínio
    // public void Aprovar() { ... }
    // public void Cancelar(string motivo) { ... }
}
