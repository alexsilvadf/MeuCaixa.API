# Documentação técnica — DEM-007

## Identificação

- Demanda: DEM-007
- Nome: Configuração do banco MeuCaixa em PostgreSQL
- Projeto: MeuCaixa / MeuCaixa.API
- Data da documentação: 2026-12-29
- Fonte principal: código em `Intranet/Api/`, artefatos de restore/build já presentes e `MeuCaixa.APP/README.md`

Não há procedures, views, functions SQL, migrations nem script de migração de dados do LocalDB.

## Stack relevante para esta demanda

| Item | Valor no código atual |
|---|---|
| TargetFramework | `net10.0` |
| EF Core | `Microsoft.EntityFrameworkCore` 10.0.1 em `MeuCaixa.Core` |
| EF Core Design | `Microsoft.EntityFrameworkCore.Design` 10.0.1 em `MeuCaixa.Service` |
| Provider PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 em `MeuCaixa.Infra` |
| Provider SQL Server | Ausente dos `.csproj` da API |
| Configuration.Json | `Microsoft.Extensions.Configuration.Json` 10.0.0 em `MeuCaixa.Infra` |
| Testes | Continuam com EF InMemory 10.0.1; os testes atuais não sobem PostgreSQL |

O `project.assets.json` de `MeuCaixa.Infra` referencia `Npgsql.EntityFrameworkCore.PostgreSQL/10.0.0` e não referencia `Microsoft.EntityFrameworkCore.SqlServer`. O `MeuCaixa.Service.deps.json` da saída Debug registra `Npgsql` 10.0.0 e o provider 10.0.0, este último dependente de `Microsoft.EntityFrameworkCore` 10.0.1. A pasta `bin\Debug\net10.0` da API contém `Npgsql.dll` e `Npgsql.EntityFrameworkCore.PostgreSQL.dll`. Não há DLL de SQL Server nessa pasta.

O desenvolvedor registrou a escolha da versão 10.0.0 por compatibilidade com EF Core 10.0.1. Os artefatos de restore confirmam o provider 10.0.0 ligado ao EF Core 10.0.1. Este analista não reavaliou o catálogo NuGet.

## Organização

A divisão Service / Application / Core / Infra / Teste permanece. A DEM-007 alterou persistência e configuração, sem criar projeto novo.

Arquivos da troca, conferidos no working tree:

| Arquivo | Alteração observada no diff contra o HEAD da API |
|---|---|
| `Intranet/Api/MeuCaixa.Infra/MeuCaixa.Infra.csproj` | `Microsoft.EntityFrameworkCore.SqlServer` 10.0.1 substituído por `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 |
| `Intranet/Api/MeuCaixa.Infra/Data/MeuCaixaContexto.cs` | Fallback LocalDB e `UseSqlServer` substituídos pelo fallback PostgreSQL e `UseNpgsql` |
| `Intranet/Api/MeuCaixa.Service/Extensao/ServicesExtensao.cs` | Mesma troca de fallback e de `UseSqlServer` para `UseNpgsql` |
| `Intranet/Api/MeuCaixa.Service/appsettings.json` | Connection string LocalDB substituída pela string PostgreSQL |
| `C:\Projetos\MeuCaixa\MeuCaixa.APP\README.md` | Pré-requisito atual: `PostgreSQL` |

`DemonstracaoService.cs`, `CargaInicial.cs`, `Program.cs` e `OnModelCreating` não entram no diff da troca de provider. `OnConfiguring` e o registro do `DbContext` são os únicos pontos de código C# alterados para o banco.

## Configuração

`appsettings.json`:

```text
Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres
```

`appsettings.Development.json` contém apenas logging. Não sobrescreve `ConnectionStrings`.

Fallback, se a connection string estiver ausente, nos dois pontos de configuração: a mesma string PostgreSQL.

JWT, CORS, Swagger e `launchSettings.json` permanecem como na DEM-005. A URL local continua `http://localhost:5088`.

## Os dois pontos de `UseNpgsql`

### Registro na injeção de dependência

`ServicesExtensao.AdicionarApplicationServices`:

1. Lê `configuration.GetConnectionString("MeuCaixa")`.
2. Se nulo, usa o fallback PostgreSQL.
3. Chama `options.UseNpgsql(connectionString)`.

Esse é o caminho usado pela API em execução, porque `Program.cs` chama `AdicionarApplicationServices`. Com as opções já configuradas, `MeuCaixaContexto.OnConfiguring` retorna sem reconfigurar.

### Fallback do `DbContext`

`MeuCaixaContexto.OnConfiguring`:

1. Se `options.IsConfigured`, retorna.
2. Monta `ConfigurationBuilder` com `appsettings.json` e `appsettings.Development.json` opcionais, a partir de `Directory.GetCurrentDirectory()`.
3. Lê a connection string `MeuCaixa` ou usa o fallback PostgreSQL.
4. Chama `options.UseNpgsql(connectionString)`.

Esse caminho cobre instanciação sem DI, por exemplo ferramentas que construam o contexto pelo construtor vazio.

Não resta `UseSqlServer` nos `.cs` da API.

## Inicialização e criação do schema

`Program.cs` continua:

1. Registrar serviços, JWT, Swagger, CORS e controllers.
2. Criar escopo e chamar `IDemonstracaoService.InicializarAsync()`.
3. Só depois montar o pipeline e executar `app.Run()`.

`DemonstracaoService.InicializarAsync`:

1. `await _contexto.Database.EnsureCreatedAsync()`
2. Se não houver usuários, `CargaInicial.Aplicar` e `SaveChangesAsync`
3. `_fluxo.GarantirPrevistos()`

Não há pasta `Migrations`. O schema esperado é o do modelo EF atual, gerado por `EnsureCreated` no provider ativo.

Como o PostgreSQL não está instalado nesta máquina, a criação efetiva das tabelas no PostgreSQL não foi observada.

## Modelo de dados

O modelo permanece o da DEM-005. Tabelas mapeadas em `MeuCaixaContexto`:

| Tabela | Entidade |
|---|---|
| Perfis | `Perfil` |
| Usuarios | `Usuario` |
| Clientes | `Cliente` |
| Fornecedores | `Fornecedor` |
| ContasFinanceiras | `ContaFinanceira` |
| Categorias | `Categoria` |
| CentrosCusto | `CentroCusto` |
| FormasPagamento | `FormaPagamento` |
| FormasRecebimento | `FormaRecebimento` |
| TiposDocumento | `TipoDocumento` |
| CondicoesPagamento | `CondicaoPagamento` |
| Titulos | `Titulo` |
| Liquidacoes | `Liquidacao` |
| Movimentacoes | `Movimentacao` |
| Historicos | `HistoricoItem` |

Continuam valendo: precisão 18,2 nos monetários, índice único de login e e-mail, índices de título em `Tipo` e `PessoaId`, cascata de liquidações e históricos. Não há Fluent API específica de PostgreSQL (`HasColumnType`, identity, `uuid`). Os identificadores seguem string com `HasMaxLength(64)`.

`CargaInicial.Limpar` remove históricos, liquidações, movimentações, títulos, usuários, perfis e cadastros, nessa ordem, e grava.

## Front-end

O comportamento Angular não foi alterado nesta demanda. O `README.md` atual lista:

- Node.js e npm
- .NET 10
- PostgreSQL
- API em `C:\Projetos\MeuCaixa\MeuCaixa.API`

O README não informa host, porta, banco, usuário nem senha do PostgreSQL.

O Git do APP ainda tem `README.md` modificado em relação ao HEAD, que descrevia mock e `localStorage`. Parte desse texto veio da DEM-006. O conteúdo atual cita PostgreSQL e não cita LocalDB.

## DAF.Api

A demanda exige que `C:\Repositório\DAF.Api` permaneça sem alteração. O Gerente conferiu isso. Neste levantamento, o repositório Git do DAF está com working tree limpa e último commit em 2026-12-16, anterior à DEM-007.

## Compilação e artefatos

O Gerente registrou `dotnet build MeuCaixa.sln` com êxito e 0 erros. Este analista não reexecutou o build.

O desenvolvedor registrou avisos `NU1902`/`NU1903` em `System.Security.Cryptography.Pkcs` e `CS8620` em `RepositorioGenerico.cs`. O `status.md` da conferência do Gerente não repete esses avisos. A pasta de saída da API consultada nesta documentação não lista `System.Security.Cryptography.Pkcs` no `MeuCaixa.Service.deps.json`.

A porta 5088 ficou livre porque a API não foi iniciada, conforme o Gerente.

## Conexão com PostgreSQL

Não houve teste de conexão. Evidência de ambiente registrada pelo Gerente e pelo desenvolvedor:

- PostgreSQL não instalado nesta máquina
- Sem serviço PostgreSQL
- Sem cliente `psql`
- Sem listener na porta 5432

Este analista não tentou conectar, não instalou o servidor e não iniciou a API.

## Como subir a API depois que o PostgreSQL existir

Pré-condição ainda pendente nesta máquina: servidor PostgreSQL em `localhost:5432` aceitando usuário `postgres` e senha `postgres`.

```powershell
cd C:\Projetos\MeuCaixa\MeuCaixa.API
dotnet build MeuCaixa.sln
dotnet run --project Intranet\Api\MeuCaixa.Service\MeuCaixa.Service.csproj --launch-profile MeuCaixa.Service
```

- URL: `http://localhost:5088`
- Swagger: `http://localhost:5088/swagger`
- Login: `admin` / `admin123` ou `operador` / `operador123`

Esses comandos descrevem o procedimento do código atual. A subida com PostgreSQL não foi executada nesta demanda.

## Testes automatizados

O projeto `Teste/MeuCaixa.Teste` permanece com xUnit e EF InMemory. A demanda pedia compilação da solution, não uma bateria nova contra PostgreSQL. O Gerente conferiu o build. Não há registro de `dotnet test` nesta demanda.

## Decisões técnicas observadas

- Troca pontual de provider e connection string, sem reescrever serviços de negócio
- Provider `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 com EF Core 10.0.1
- Fallback local repetido nos dois pontos de configuração
- `EnsureCreated` mantido no lugar de migrations
- Carga da demonstração mantida
- Sem migração dos dados do LocalDB
- Sem instalação de PostgreSQL nesta máquina

## Rastreabilidade técnica

| Requisito | Implementação | Arquivos |
|---|---|---|
| Substituir provider SQL Server | Pacote Npgsql EF Core 10.0.0 | `MeuCaixa.Infra.csproj` |
| Connection string PostgreSQL local | `ConnectionStrings:MeuCaixa` | `appsettings.json` |
| Fallback nas duas configurações | Mesma string e `UseNpgsql` | `ServicesExtensao.cs`, `MeuCaixaContexto.cs` |
| Manter modelo e .NET 10 | Sem mudança de entidades nesta demanda | `MeuCaixaContexto.OnModelCreating`, `.csproj` com `net10.0` |
| Manter EnsureCreated e carga | Inicialização inalterada | `Program.cs`, `DemonstracaoService.cs`, `CargaInicial.cs` |
| Atualizar README que citava LocalDB | Pré-requisito PostgreSQL | `MeuCaixa.APP/README.md` |
| Compilar a API | Build conferido pelo Gerente | `MeuCaixa.sln` |
| DAF.Api intacto | Conferência do Gerente e Git limpo | `C:\Repositório\DAF.Api` |

## Limitações técnicas

- Sem migrations; o schema depende de `EnsureCreated`
- Sem teste de conexão nesta máquina
- Sem validação de que o PostgreSQL cria as 15 tabelas com os nomes e índices do modelo
- Sem migração dos dados do LocalDB
- Connection string e senha locais em `appsettings.json`
- `InicializarAsync` na subida impede a API de atender se o banco estiver inacessível
- Documentação histórica da DEM-005 e da DEM-006 ainda descreve LocalDB
- Working tree da API mistura arquivos da DEM-006 ainda não commitados com os quatro arquivos da DEM-007

## Relação com a documentação anterior

A persistência atual da API é PostgreSQL. Os documentos em `docs/demandas/DEM-005/` descrevem o Back-end no momento daquela entrega, quando o destino era SQL Server LocalDB. Esta pasta DEM-007 é a referência da configuração vigente.
