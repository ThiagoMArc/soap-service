using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SoapWebService.Application.Interfaces;
using SoapWebService.Application.UseCases.ProcessarDados;

namespace SoapWebService.Application;

/// <summary>
/// Extension method para registro dos serviços da camada Application.
/// Centraliza o registro de todos os Use Cases e Validators em um único lugar.
///
/// Uso no Program.cs:
///   builder.Services.AddApplication();
/// </summary>
public static class ApplicationExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication()
        {
            // Registra automaticamente todos os validators do assembly Application.
            // Qualquer classe que herdar de AbstractValidator<T> será registrada
            // sem necessidade de registro manual um a um.
            services.AddValidatorsFromAssembly(
                typeof(ApplicationExtensions).Assembly,
                lifetime: ServiceLifetime.Scoped);

            // Use Cases
            services.AddScoped<IProcessarDadosUseCase, ProcessarDadosUseCase>();

            // TODO: Registrar novos Use Cases aqui conforme forem criados

            return services;
        }
    }
}
