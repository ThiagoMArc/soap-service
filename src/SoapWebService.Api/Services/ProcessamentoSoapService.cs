using CoreWCF;
using SoapWebService.Api.Contracts.Requests;
using SoapWebService.Api.Contracts.Responses;
using SoapWebService.Application.Interfaces;
using SoapWebService.Application.UseCases.ProcessarDados;

namespace SoapWebService.Api.Services;

/// <summary>
/// Implementação do serviço SOAP.
///
/// Responsabilidades:
/// 1. Receber a requisição SOAP (DataContract)
/// 2. Mapear contrato SOAP → modelo interno (Input)
/// 3. Delegar processamento para a camada de Application
/// 4. Mapear resultado → resposta SOAP
///
/// Esta classe NÃO contém regras de negócio.
/// </summary>
public class ProcessamentoSoapService : IProcessamentoSoapService
{
    private readonly IProcessarDadosUseCase _processarDadosUseCase;
    private readonly ILogger<ProcessamentoSoapService> _logger;

    public ProcessamentoSoapService(
        IProcessarDadosUseCase processarDadosUseCase,
        ILogger<ProcessamentoSoapService> logger)
    {
        _processarDadosUseCase = processarDadosUseCase;
        _logger = logger;
    }

    public async Task<ProcessamentoResponse> ProcessarAsync(ProcessamentoRequest request)
    {
        var correlationId = Guid.NewGuid().ToString();

        _logger.LogInformation(
            "Requisição SOAP recebida | CorrelationId: {CorrelationId}",
            correlationId);

        try
        {
            // TODO: Mapear campos do contrato SOAP para o Input do Use Case
            var input = new ProcessarDadosInput
            {
                CorrelationId = correlationId
                // TODO: preencher demais campos após receber o contrato
                // Ex: ClienteId = request.CodigoCliente,
                //     Valor = decimal.Parse(request.Valor),
            };

            var output = await _processarDadosUseCase.ExecutarAsync(input);

            _logger.LogInformation(
                "Requisição processada | CorrelationId: {CorrelationId} | Sucesso: {Sucesso}",
                correlationId,
                output.Sucesso);

            // TODO: Mapear Output para resposta SOAP
            return new ProcessamentoResponse
            {
                // TODO: preencher campos da resposta após receber o contrato
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Erro ao processar requisição SOAP | CorrelationId: {CorrelationId}",
                correlationId);

            throw new FaultException(
                $"Erro interno ao processar requisição. CorrelationId: {correlationId}");
        }
    }
}
