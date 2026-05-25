using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SoapWebService.Api.Services;
using SoapWebService.Application;
using SoapWebService.Infrastructure;
using Microsoft.Extensions.Hosting;

// ─────────────────────────────────────────────
// CONFIGURAÇÃO INICIAL DO SERILOG
// ─────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando aplicação SoapWebService...");

    var builder = WebApplication.CreateBuilder(args);

    // ─────────────────────────────────────────────
    // SERILOG
    // ─────────────────────────────────────────────
    builder.Host.UseSerilog((context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .WriteTo.Console());

    // ─────────────────────────────────────────────
    // CAMADAS DA APLICAÇÃO
    // Api não conhece detalhes de EF Core, Npgsql ou Use Cases concretos.
    // Cada camada cuida do seu próprio registro.
    // ─────────────────────────────────────────────
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

    // ─────────────────────────────────────────────
    // SERVIÇO SOAP
    // ─────────────────────────────────────────────
    builder.Services.AddScoped<ProcessamentoSoapService>();
    builder.Services.AddServiceModelServices();
    builder.Services.AddServiceModelMetadata();

    // ─────────────────────────────────────────────
    // BUILD
    // ─────────────────────────────────────────────
    var app = builder.Build();

    // ─────────────────────────────────────────────
    // MIGRATIONS AUTOMÁTICAS EM DESENVOLVIMENTO
    // Em produção, prefira rodar migrations manualmente
    // ─────────────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<SoapWebService.Infrastructure.Data.AppDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    // ─────────────────────────────────────────────
    // PIPELINE
    // ─────────────────────────────────────────────
    app.UseSerilogRequestLogging();

    // ─────────────────────────────────────────────
    // ENDPOINT SOAP
    // ─────────────────────────────────────────────
    var endpointPath = builder.Configuration["SoapService:Endpoint"]
        ?? "/ProcessamentoService.svc";

    app.UseServiceModel(serviceBuilder =>
    {
        serviceBuilder.AddService<ProcessamentoSoapService>(serviceOptions =>
        {
            serviceOptions.DebugBehavior.IncludeExceptionDetailInFaults =
                app.Environment.IsDevelopment();
        });

        serviceBuilder.AddServiceEndpoint<ProcessamentoSoapService, IProcessamentoSoapService>(
            new BasicHttpBinding(),
            endpointPath);
    });

    // WSDL disponível em: /ProcessamentoService.svc?wsdl
    var metadataBehavior = app.Services.GetRequiredService<ServiceMetadataBehavior>();
    metadataBehavior.HttpGetEnabled = true;

    Log.Information("Endpoint SOAP: {Endpoint}", endpointPath);
    Log.Information("WSDL: {Endpoint}?wsdl", endpointPath);

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplicação encerrada inesperadamente");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
