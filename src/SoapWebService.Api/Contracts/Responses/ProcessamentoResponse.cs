using System.Runtime.Serialization;

namespace SoapWebService.Api.Contracts.Responses;

/// <summary>
/// Representa a mensagem de resposta SOAP enviada ao cliente.
///
/// TODO: Preencher os campos conforme o contrato WSDL recebido.
/// </summary>
[DataContract(Namespace = "http://TODO-substituir-pelo-namespace-do-contrato")]
public class ProcessamentoResponse
{
    // TODO: Substituir pelos campos reais da resposta no contrato WSDL
    // [DataMember(Name = "Status", Order = 1)]
    // public string Status { get; set; } = string.Empty;

    // [DataMember(Name = "Protocolo", Order = 2)]
    // public string Protocolo { get; set; } = string.Empty;

    // [DataMember(Name = "Mensagem", Order = 3)]
    // public string Mensagem { get; set; } = string.Empty;
}
