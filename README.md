# SoapWebService - Esqueleto da Aplicação

## Visão Geral da Arquitetura

```
SOAP Request
     │
     ▼
┌──────────────────────────────┐
│      SoapWebService.Api      │  Contrato SOAP, endpoint, mapeamento contrato→interno
└─────────────┬────────────────┘
              │
              ▼
┌──────────────────────────────┐
│  SoapWebService.Application  │  Use Cases, regras de negócio, orquestração
└─────────────┬────────────────┘
              │
              ▼
┌──────────────────────────────┐
│    SoapWebService.Domain     │  Entidades, interfaces de repositório (zero dependências externas)
└─────────────┬────────────────┘
              │
              ▼
┌──────────────────────────────┐
│ SoapWebService.Infrastructure│  EF Core + Npgsql, repositórios, banco PostgreSQL
└──────────────────────────────┘
```

## Dependências entre projetos

```
Api → Application → Domain ← Infrastructure
```

- **Api** conhece: Application + Infrastructure (apenas para registrar serviços via DI)
- **Application** conhece: Domain
- **Infrastructure** conhece: Domain
- **Domain** não conhece ninguém

## Registro de serviços (Program.cs)

```csharp
builder.Services.AddApplication();                        // Use Cases
builder.Services.AddInfrastructure(builder.Configuration); // EF Core + Repositórios
```

Cada camada cuida do seu próprio registro. Api não conhece detalhes de EF Core ou Npgsql.

## Checklist de preenchimento (após receber o contrato WSDL)

### Api
- [ ] `Contracts/Requests/ProcessamentoRequest.cs` — campos do contrato + namespace correto
- [ ] `Contracts/Responses/ProcessamentoResponse.cs` — campos da resposta + namespace correto
- [ ] `Services/IProcessamentoSoapService.cs` — namespace + nome da operação
- [ ] `Services/ProcessamentoSoapService.cs` — mapeamento Request→Input e Output→Response

### Application
- [ ] `UseCases/ProcessarDados/ProcessarDadosInput.cs` — campos internos
- [ ] `UseCases/ProcessarDados/ProcessarDadosOutput.cs` — campos de retorno
- [ ] `UseCases/ProcessarDados/ProcessarDadosUseCase.cs` — validações + regras de negócio
- [ ] `ApplicationExtensions.cs` — registrar novos Use Cases

### Domain
- [ ] `Entities/Entidade.cs` — renomear + propriedades + comportamentos
- [ ] `Interfaces/Repositories/IEntidadeRepository.cs` — renomear + métodos necessários

### Infrastructure
- [ ] `Data/Configurations/EntidadeConfiguration.cs` — tabela + colunas em snake_case
- [ ] `Repositories/EntidadeRepository.cs` — implementar métodos
- [ ] `InfrastructureExtensions.cs` — registrar novos repositórios
- [ ] `appsettings.json` — connection string real do PostgreSQL

## Comandos úteis

```bash
# Restaurar pacotes
dotnet restore

# Build
dotnet build

# Criar migration inicial
dotnet ef migrations add InitialCreate \
  --project src/SoapWebService.Infrastructure \
  --startup-project src/SoapWebService.Api

# Aplicar migrations
dotnet ef database update \
  --project src/SoapWebService.Infrastructure \
  --startup-project src/SoapWebService.Api

# Rodar a aplicação
dotnet run --project src/SoapWebService.Api

# WSDL disponível em (após rodar):
# http://localhost:5000/ProcessamentoService.svc?wsdl
```

## Packages

| Pacote | Camada | Finalidade |
|--------|--------|-----------|
| CoreWCF.Http | Api | Suporte a SOAP |
| CoreWCF.Primitives | Api | Primitivos CoreWCF |
| Serilog.AspNetCore | Api | Logging estruturado |
| Microsoft.Extensions.Logging.Abstractions | Application | Interface ILogger |
| Npgsql.EntityFrameworkCore.PostgreSQL | Infrastructure | EF Core + PostgreSQL |
| Microsoft.EntityFrameworkCore.Tools | Infrastructure | CLI de migrations |
