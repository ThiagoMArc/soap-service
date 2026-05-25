namespace SoapWebService.Application.UseCases.ProcessarDados;

/// <summary>
/// Modelo interno de saída do Use Case.
/// Representa o resultado do processamento antes de ser mapeado para a resposta SOAP.
///
/// TODO: Adicionar campos de retorno conforme as regras de negócio.
/// </summary>
public class ProcessarDadosOutput
{
    public bool Sucesso { get; private set; }
    public string Mensagem { get; private set; } = string.Empty;

    // TODO: Adicionar campos de retorno conforme necessidade
    // public string Protocolo { get; private set; } = string.Empty;

    public static ProcessarDadosOutput ComSucesso(string mensagem = "Processado com sucesso") =>
        new() { Sucesso = true, Mensagem = mensagem };

    public static ProcessarDadosOutput ComFalha(string mensagem) =>
        new() { Sucesso = false, Mensagem = mensagem };
}
