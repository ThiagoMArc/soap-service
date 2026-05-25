using SoapWebService.Application.UseCases.ProcessarDados;

namespace SoapWebService.Application.Interfaces;

/// <summary>
/// Contrato do Use Case responsável por processar os dados recebidos via SOAP.
/// </summary>
public interface IProcessarDadosUseCase
{
    Task<ProcessarDadosOutput> ExecutarAsync(ProcessarDadosInput input);
}
