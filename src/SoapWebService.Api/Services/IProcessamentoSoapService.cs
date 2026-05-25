using CoreWCF;
using SoapWebService.Api.Contracts.Requests;
using SoapWebService.Api.Contracts.Responses;

namespace SoapWebService.Api.Services;

/// <summary>
/// Define o contrato do serviço SOAP exposto ao cliente.
/// TODO: Ajustar Namespace e nome da operação conforme o WSDL.
/// </summary>
[ServiceContract(Namespace = "http://TODO-substituir-pelo-namespace-do-contrato")]
public interface IProcessamentoSoapService
{
    /// <summary>
    /// TODO: Renomear conforme o nome da operação no WSDL.
    /// </summary>
    [OperationContract]
    Task<ProcessamentoResponse> ProcessarAsync(ProcessamentoRequest request);
}
