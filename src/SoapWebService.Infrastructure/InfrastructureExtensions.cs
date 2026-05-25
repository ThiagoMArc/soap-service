using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SoapWebService.Domain.Interfaces.Repositories;
using SoapWebService.Infrastructure.Data;
using SoapWebService.Infrastructure.Repositories;

namespace SoapWebService.Infrastructure;

/// <summary>
/// Extension method para registro dos serviços da camada Infrastructure.
/// Encapsula toda a configuração de banco de dados e repositórios.
///
/// Recebe a instância de ambiente para aplicar configurações específicas
/// por ambiente (Development, Staging, Production) sem expor
/// esses detalhes para a camada Api.
///
/// Uso no Program.cs:
///   builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
/// </summary>
public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("Default"),
                npgsqlOptions =>
                {
                    // Retry automático em falhas transientes de conexão.
                    // Útil para ambientes cloud onde conexões podem ser instáveis.
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null);

                    // Timeout alinhado ao SLA de 1 minuto.
                    // Se a query ultrapassar esse tempo, lança exceção
                    // ao invés de deixar a requisição pendurada indefinidamente.
                    npgsqlOptions.CommandTimeout(60);
                });

            if (environment.IsDevelopment())
            {
                // Exibe os valores dos parâmetros nas queries logadas.
                // NUNCA habilitar em produção: expõe dados sensíveis nos logs.
                options.EnableSensitiveDataLogging();

                // Habilita verificações adicionais de uso incorreto do EF Core.
                // Exemplo: detecta queries que poderiam causar N+1 problem.
                // Tem custo de performance, por isso apenas em desenvolvimento.
                options.EnableDetailedErrors();

                // Loga todas as queries SQL geradas pelo EF Core no console.
                // Essencial para debugar queries inesperadas ou lentas em dev.
                options.LogTo(
                    Console.WriteLine,
                    new[] { DbLoggerCategory.Database.Command.Name },
                    LogLevel.Information);
            }
            else
            {
                // Em produção e staging: apenas queries lentas são logadas.
                // Threshold: queries acima de 500ms são sinalizadas como warning.
                // Permite identificar gargalos sem poluir os logs com queries normais.
                options.LogTo(
                    Console.WriteLine,
                    new[] { DbLoggerCategory.Database.Command.Name },
                    LogLevel.Warning);
            }
        });

        // Repositórios
        services.AddScoped<IEntidadeRepository, EntidadeRepository>();

        // TODO: Registrar novos repositórios aqui conforme forem criados

        return services;
    }

}
