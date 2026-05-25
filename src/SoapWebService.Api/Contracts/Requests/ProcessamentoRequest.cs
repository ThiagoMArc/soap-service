using System.Runtime.Serialization;

namespace SoapWebService.Api.Contracts.Requests;

/// <summary>
/// Representa a mensagem de requisição SOAP recebida do cliente.
///
/// TODO: Preencher os campos abaixo conforme o contrato WSDL recebido.
///
/// ATENÇÃO:
/// - O Namespace DEVE ser idêntico ao definido no WSDL
/// - Os nomes (Name) DEVEM espelhar exatamente o contrato
/// - A ordem (Order) deve seguir a sequência definida no WSDL
/// </summary>
[DataContract(Namespace = "http://TODO-substituir-pelo-namespace-do-contrato")]
public class ProcessamentoRequest
{
    // TODO: Substituir pelos campos reais do contrato WSDL
    // Exemplo de campo obrigatório:
    // [DataMember(Name = "NomeDoCampoNoContrato", Order = 1, IsRequired = true)]
    // public string Campo1 { get; set; } = string.Empty;

    // Exemplo de campo opcional:
    // [DataMember(Name = "NomeDoCampoNoContrato", Order = 2, IsRequired = false)]
    // public string? Campo2 { get; set; }

    // Atenção: datas e números frequentemente chegam como string no SOAP
    // [DataMember(Name = "DataProcessamento", Order = 3, IsRequired = true)]
    // public string DataProcessamento { get; set; } = string.Empty;
}
