using FluentValidation;
using Microsoft.Extensions.Logging;
using SoapWebService.Application.Interfaces;
using SoapWebService.Domain.Interfaces.Repositories;

namespace SoapWebService.Application.UseCases.ProcessarDados;

/// <summary>
/// Orquestra o processamento dos dados recebidos via SOAP.
///
/// Responsabilidades:
/// - Validar dados de entrada via FluentValidation
/// - Aplicar regras de negócio
/// - Coordenar persistência via repositório
/// - Retornar resultado do processamento
///
/// Esta classe NÃO conhece SOAP, HTTP ou banco de dados diretamente.
/// </summary>
public class ProcessarDadosUseCase : IProcessarDadosUseCase
{
    private readonly IEntidadeRepository _entidadeRepository;
    private readonly IValidator<ProcessarDadosInput> _validator;
    private readonly ILogger<ProcessarDadosUseCase> _logger;

    public ProcessarDadosUseCase(
        IEntidadeRepository entidadeRepository,
        IValidator<ProcessarDadosInput> validator,
        ILogger<ProcessarDadosUseCase> logger)
    {
        _entidadeRepository = entidadeRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<ProcessarDadosOutput> ExecutarAsync(ProcessarDadosInput input)
    {
        _logger.LogInformation(
            "Iniciando processamento | CorrelationId: {CorrelationId}",
            input.CorrelationId);

        // PASSO 1: Validação via FluentValidation
        var validationResult = await _validator.ValidateAsync(input);
        if (!validationResult.IsValid)
        {
            // Agrupa todas as mensagens de erro em uma única string
            var erros = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));

            _logger.LogWarning(
                "Dados inválidos | CorrelationId: {CorrelationId} | Erros: {Erros}",
                input.CorrelationId,
                erros);

            return ProcessarDadosOutput.ComFalha(erros);
        }

        // PASSO 2: Regras de negócio
        // TODO: Implementar regras conforme requisitos
        // var entidade = await _entidadeRepository.BuscarPorIdAsync(...);
        // if (entidade is null)
        //     return ProcessarDadosOutput.ComFalha("Entidade não encontrada");

        // PASSO 3: Persistência
        // TODO: Criar entidade e persistir
        // var novaEntidade = new Entidade(...);
        // await _entidadeRepository.SalvarAsync(novaEntidade);

        _logger.LogInformation(
            "Processamento concluído | CorrelationId: {CorrelationId}",
            input.CorrelationId);

        return ProcessarDadosOutput.ComSucesso();
    }
}
