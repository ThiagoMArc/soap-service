using FluentValidation;

namespace SoapWebService.Application.UseCases.ProcessarDados;

/// <summary>
/// Validador do input do Use Case usando FluentValidation.
///
/// Responsabilidade: Garantir que os dados recebidos do contrato SOAP
/// estão corretos antes de qualquer regra de negócio ser executada.
///
/// Benefícios do FluentValidation:
/// - Validações expressivas e legíveis
/// - Fácil de testar isoladamente
/// - Mensagens de erro centralizadas
/// - Encadeamento de regras (RuleFor().NotEmpty().MaximumLength()...)
///
/// TODO: Adicionar regras conforme os campos reais do ProcessarDadosInput.
/// </summary>
public class ProcessarDadosInputValidator : AbstractValidator<ProcessarDadosInput>
{
    public ProcessarDadosInputValidator()
    {
        // CorrelationId é sempre obrigatório (gerado internamente)
        RuleFor(x => x.CorrelationId)
            .NotEmpty()
            .WithMessage("CorrelationId é obrigatório.");

        // TODO: Adicionar regras para os campos reais após receber o contrato
        //
        // Exemplos de validações comuns:
        //
        // Campo obrigatório com tamanho máximo:
        // RuleFor(x => x.ClienteId)
        //     .NotEmpty()
        //         .WithMessage("ClienteId é obrigatório.")
        //     .MaximumLength(50)
        //         .WithMessage("ClienteId deve ter no máximo 50 caracteres.");
        //
        // Campo numérico com valor mínimo:
        // RuleFor(x => x.Valor)
        //     .GreaterThan(0)
        //         .WithMessage("Valor deve ser maior que zero.");
        //
        // Data não pode ser futura:
        // RuleFor(x => x.DataReferencia)
        //     .NotEmpty()
        //         .WithMessage("DataReferencia é obrigatória.")
        //     .LessThanOrEqualTo(DateTime.UtcNow)
        //         .WithMessage("DataReferencia não pode ser uma data futura.");
        //
        // Campo com valor em lista permitida (equivalente a enum):
        // RuleFor(x => x.TipoOperacao)
        //     .IsInEnum()
        //         .WithMessage("TipoOperacao inválido.");
        //
        // Validação condicional (só valida campo B se campo A tiver valor):
        // When(x => x.TipoOperacao == TipoOperacao.Credito, () =>
        // {
        //     RuleFor(x => x.NumeroCartao)
        //         .NotEmpty()
        //             .WithMessage("NumeroCartao é obrigatório para operações de crédito.");
        // });
    }
}
