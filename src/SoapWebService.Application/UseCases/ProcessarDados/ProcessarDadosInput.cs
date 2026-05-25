namespace SoapWebService.Application.UseCases.ProcessarDados;

/// <summary>
/// Modelo interno de entrada do Use Case.
/// Representa os dados já mapeados do contrato SOAP para o modelo interno.
/// Esta classe não conhece nada sobre SOAP.
///
/// TODO: Adicionar campos após receber e mapear o contrato WSDL.
/// </summary>
public class ProcessarDadosInput
{
    /// <summary>
    /// Identificador único para rastreabilidade entre camadas.
    /// </summary>
    public string CorrelationId { get; init; } = string.Empty;

    // TODO: Adicionar campos internos mapeados do contrato SOAP
    // public string ClienteId { get; init; } = string.Empty;
    // public decimal Valor { get; init; }
    // public DateTime DataReferencia { get; init; }
}
