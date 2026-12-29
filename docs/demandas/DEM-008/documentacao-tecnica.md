# Documentação técnica — DEM-008

## Identificação

- Demanda: DEM-008
- Nome: Correção da publicação da MeuCaixa.API no Render
- Projeto: MeuCaixa / MeuCaixa.API
- Data da documentação: 2026-12-29
- Fonte principal: `Dockerfile`, `.dockerignore`, `Program.cs`, `ConnectionStringResolver.cs`, `ServicesExtensao.cs`, `MeuCaixaContexto.cs`, `appsettings.json` e `launchSettings.json`

Não há procedures, views, functions SQL, migrations nem alteração de modelo. A DEM-008 não cria endpoint novo.

## Stack relevante para esta demanda

| Item | Valor no código atual |
|---|---|
| TargetFramework | `net10.0` |
| Projeto publicado | `MeuCaixa.Service` |
| SDK local conferido | .NET 10.0.401 |
| Provider PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 em `MeuCaixa.Infra` |
| EF Core | `Microsoft.EntityFrameworkCore` 10.0.1 em `MeuCaixa.Core` |
| Imagens Docker declaradas | `mcr.microsoft.com/dotnet/sdk:10.0` e `mcr.microsoft.com/dotnet/aspnet:10.0` |
| Docker nesta máquina | Comando `docker` ausente |

## Organização

A divisão Service / Application / Core / Infra / Teste permanece. A DEM-008 acrescenta artefatos de container na raiz e um resolvedor de connection string em Infra.

Arquivos conferidos no working tree contra o HEAD `77f3071`:

| Arquivo | Situação |
|---|---|
| `Dockerfile` | Criado, não rastreado |
| `.dockerignore` | Criado, não rastreado |
| `Intranet/Api/MeuCaixa.Infra/Data/ConnectionStringResolver.cs` | Criado, não rastreado |
| `Intranet/Api/MeuCaixa.Service/Program.cs` | Modificado: `PORT` e CORS |
| `Intranet/Api/MeuCaixa.Service/Extensao/ServicesExtensao.cs` | Modificado: passa a usar o resolvedor |
| `Intranet/Api/MeuCaixa.Infra/Data/MeuCaixaContexto.cs` | Modificado: `OnConfiguring` passa a usar o resolvedor |

Arquivos pedidos como inalterados e conferidos:

| Arquivo | Situação |
|---|---|
| `Intranet/Api/MeuCaixa.Service/appsettings.json` | Connection string local mantida |
| `Intranet/Api/MeuCaixa.Service/Properties/launchSettings.json` | `applicationUrl` continua `http://localhost:5088` |
| `C:\Repositório\DAF.Api` | Working tree limpa |

`OnModelCreating`, controllers, JWT e `DemonstracaoService.InicializarAsync` não entram no diff desta demanda.

## Dockerfile

O arquivo está na raiz de `MeuCaixa.API` e usa `# syntax=docker/dockerfile:1`.

### Estágio `build`

1. `FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build`
2. `WORKDIR /src`
3. Copia os quatro `.csproj` para preservar cache de restore:
   - `Intranet/Api/MeuCaixa.Core/MeuCaixa.Core.csproj`
   - `Intranet/Api/MeuCaixa.Infra/MeuCaixa.Infra.csproj`
   - `Intranet/Api/MeuCaixa.Application/MeuCaixa.Application.csproj`
   - `Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj`
4. `RUN dotnet restore Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj`
5. `COPY Intranet/Api/ Intranet/Api/`
6. `RUN dotnet publish Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj -c Release -o /app/publish --no-restore`

O restore e o publish apontam para `MeuCaixa.Service`. As referências de projeto puxam Application, Core e Infra. A solution `MeuCaixa.sln` e o projeto `Teste` não entram no publish.

### Estágio `final`

1. `FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final`
2. `WORKDIR /app`
3. `COPY --from=build /app/publish .`
4. `ENV ASPNETCORE_ENVIRONMENT=Production`
5. `EXPOSE 8080`
6. `ENTRYPOINT ["dotnet", "MeuCaixa.Service.dll"]`

O `Dockerfile` não define `PORT` nem `ASPNETCORE_URLS`. A escuta em `0.0.0.0` depende de `Program.cs` ler `PORT` em tempo de execução.

Com `ASPNETCORE_ENVIRONMENT=Production`, o bloco `if (app.Environment.IsDevelopment())` de `Program.cs` não publica Swagger.

O build da imagem **não foi executado**. Não há evidência de que o restore, o publish ou o entrypoint funcionem dentro do Docker.

## `.dockerignore`

O arquivo exclui do contexto:

- metadados Git e de IDE: `.git`, `.gitignore`, `.vs`, `.vscode`, `.idea`
- saídas de compilação: `bin`, `obj`, `TestResults`
- arquivos de usuário: `*.user`, `*.suo`, `*.userosscache`, `*.sln.docstates`
- configuração local: `appsettings.*.local.json`
- `node_modules`
- documentação e testes: `**/*.md`, `docs`, `Teste`

`bin` e `obj` ficam de fora, como a demanda pediu. `appsettings.json` não está na lista de exclusão e segue no publish do projeto web.

## Porta e `Program.cs`

Trecho atual:

```csharp
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
```

Comportamento:

- A leitura é só da variável de ambiente `PORT`. Não há fallback para configuration.
- Valor em branco é tratado como ausência.
- O esquema usado é `http`, não `https`. No Render, o TLS costuma terminar no proxy do serviço; o código atual não configura forwarded headers.
- Sem `PORT`, `UseUrls` não é chamado. O perfil local continua em `launchSettings.json`:

```json
"applicationUrl": "http://localhost:5088"
```

`launchSettings.json` não entra na imagem publicada da mesma forma que no `dotnet run` local. A demanda pede 5088 no comportamento local sem `PORT`; isso está preservado no perfil de desenvolvimento.

Não há validação de que `PORT` seja um inteiro.

## CORS

`Program.cs` monta a lista:

- `http://localhost:4200`
- `https://localhost:4200`
- `http://127.0.0.1:4200`

Em seguida lê `FRONTEND_ORIGIN` da variável de ambiente ou de `builder.Configuration["FRONTEND_ORIGIN"]`. Se houver valor, adiciona `Trim()` e `TrimEnd('/')`. A política `AllowFrontend` usa `WithOrigins` com a lista distinta, `AllowAnyHeader` e `AllowAnyMethod`.

O pipeline continua chamando `app.UseCors("AllowFrontend")`.

`FRONTEND_ORIGIN` não aceita vários valores separados por vírgula. Um único texto é tratado como uma origem.

## Connection string

### `ConnectionStringResolver`

Classe estática em `MeuCaixa.Infra.Data`.

`Resolver(IConfiguration? configuration = null)`:

1. `Environment.GetEnvironmentVariable("ConnectionStrings__MeuCaixa")`
2. `Environment.GetEnvironmentVariable("DATABASE_URL")`
3. `configuration?.GetConnectionString("MeuCaixa")`
4. `LocalFallback` = `Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres`

Cada valor escolhido passa por `Normalizar`. Se o texto, depois de `Trim()`, começar com `postgres://` ou `postgresql://`, a URL é convertida. Caso contrário, o texto aparado é devolvido como connection string Npgsql.

### Conversão de URL

`ConverterUrlPostgres`:

1. Troca o esquema `postgres://` ou `postgresql://` por `http://` para reutilizar `Uri`.
2. Separa `UserInfo` em usuário e senha, com `Uri.UnescapeDataString`.
3. Lê o database de `AbsolutePath`, sem a barra inicial.
4. Usa porta `5432` quando `uri.IsDefaultPort`; senão usa `uri.Port`. Como o esquema temporário é `http`, a porta padrão original sem número cai em `IsDefaultPort` e vira `5432`. Uma URL explícita com porta `80` seria tratada como porta padrão HTTP e convertida para `5432`. Esse caso extremo não foi exercitado.
5. Preenche `NpgsqlConnectionStringBuilder` com `Host`, `Port`, `Database`, `Username` e `Password`.
6. `AplicarParametrosDaUrl` lê a query e aplica somente `sslmode`.

Mapeamento de `sslmode`:

| Valor na URL | `SslMode` |
|---|---|
| `disable` | `Disable` |
| `allow` | `Allow` |
| `prefer` | `Prefer` |
| `require` | `Require` |
| `verify-ca` | `VerifyCA` |
| `verify-full` | `VerifyFull` |
| outro | mantém o valor atual do builder |

A conversão **não foi executada** contra uma URL real do Render.

### Pontos de uso

`ServicesExtensao.AdicionarApplicationServices`:

```csharp
var connectionString = ConnectionStringResolver.Resolver(configuration);
options.UseNpgsql(connectionString);
```

Esse é o caminho da API em execução, porque `Program.cs` chama `AdicionarApplicationServices`. Com as opções já configuradas, `MeuCaixaContexto.OnConfiguring` retorna sem reconfigurar.

`MeuCaixaContexto.OnConfiguring`:

1. Se `options.IsConfigured`, retorna.
2. Monta `ConfigurationBuilder` com `appsettings.json` e `appsettings.Development.json` opcionais.
3. Chama `ConnectionStringResolver.Resolver(configuration)`.
4. Chama `options.UseNpgsql(connectionString)`.

Os fallbacks literais que existiam nos dois arquivos foram substituídos pelo resolvedor. O fallback local agora vive em `ConnectionStringResolver.LocalFallback`.

`appsettings.json` continua com:

```text
Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres
```

`appsettings.Development.json` contém apenas logging.

No ASP.NET Core, a variável `ConnectionStrings__MeuCaixa` também alimentaria `GetConnectionString("MeuCaixa")`. O resolvedor lê essa variável antes de `DATABASE_URL`, então a ordem da demanda fica explícita mesmo quando a configuration já teria o valor.

Se nenhuma variável de produção for definida, a API publicada usaria a string local de `appsettings.json` e tentaria `localhost:5432` dentro do container. Por isso o ambiente do Render precisa receber `ConnectionStrings__MeuCaixa` ou `DATABASE_URL`. Essa configuração ainda não foi feita nesta demanda.

## Inicialização

`Program.cs` continua:

1. Tratar `PORT`.
2. Registrar serviços, JWT, Swagger, CORS e controllers.
3. Criar escopo e chamar `IDemonstracaoService.InicializarAsync()`.
4. Publicar Swagger só em Development.
5. Montar CORS, middleware de erro, autenticação, autorização e controllers.
6. Executar `app.Run()`.

`DemonstracaoService.InicializarAsync` permanece:

1. `EnsureCreatedAsync()`
2. Se não houver usuários, `CargaInicial.Aplicar`
3. `GarantirPrevistos()`

Não há pasta `Migrations`. No Render, a criação do schema depende de o PostgreSQL configurado estar acessível. Criar esse banco está fora de escopo.

## Front-end

O Front-end não foi alterado nesta demanda. `MeuCaixa.APP` continua com `apiUrl` padrão `http://localhost:5088` em `public/config.json` e `src/environments/environment.ts`. Publicar o Front-end está fora de escopo.

Para o Front-end publicado consumir a API publicada, o ambiente da API precisará de `FRONTEND_ORIGIN` com a origem pública, e o Front-end precisará apontar para a URL pública da API. Essa combinação não foi configurada nem testada.

## JWT e HTTPS

`AdicionarJwt` continua lendo a seção `jwt` de `appsettings.json`. A DEM-008 não criou variável de ambiente para a chave. A chave local de desenvolvimento permanece no repositório.

Não há `UseHttpsRedirection` nem `UseForwardedHeaders` no código conferido. Com `PORT`, a API escuta HTTP em `0.0.0.0`.

## DAF.Api

A demanda exige que `C:\Repositório\DAF.Api` permaneça sem alteração. Nesta conferência o repositório Git do DAF está com working tree limpa e último commit `779c6415a4280e8488c226f7bf8b215a793eee39` em 2026-12-16.

## Compilação e artefatos

O Gerente registrou `dotnet build MeuCaixa.sln` com êxito e 0 erros. Este analista não reexecutou o build.

O desenvolvedor registrou SDK .NET 10.0.401 e avisos `NU1902`/`NU1903` em `System.Security.Cryptography.Pkcs` e `CS8620` em `RepositorioGenerico.cs`. Nesta conferência, `dotnet --version` devolveu `10.0.401`. Os avisos não foram recontados.

A porta 5088 estava livre: não havia listener no momento desta documentação. A API não foi iniciada.

## Docker

Evidência de ambiente:

- `Get-Command docker` não encontrou o comando nesta conferência.
- O Gerente registrou que Docker não está instalado e que a imagem não foi gerada.
- O desenvolvedor registrou que `docker` não é reconhecido e que o build da imagem não foi executado.

Este analista não instalou Docker e não tentou `docker build`.

## Git e Render

Conferência local em `C:\Projetos\MeuCaixa\MeuCaixa.API`:

| Item | Valor |
|---|---|
| Branch | `master` |
| HEAD | `77f3071f33ae2910bed9482f22a534efd699c12c` |
| `origin/master` | o mesmo hash |
| Mensagem | `integrando ao backend` |
| Remoto | `https://github.com/alexsilvadf/MeuCaixa.API.git` |
| `Dockerfile` no HEAD | ausente |
| Working tree | alterações da DEM-008 ainda não commitadas |

A demanda cita o commit `77f3071f39ae2910bed9482f22a534efd699c12e`. O repositório atual aponta para `77f3071f33ae2910bed9482f22a534efd699c12c`. Os dois começam por `77f3071`. O hash completo da demanda não foi encontrado como HEAD.

O Render só verá o `Dockerfile` depois de commit e push. Esta documentação **não** registra deploy bem-sucedido.

## Como subir localmente, depois desta alteração

Sem `PORT`, o procedimento local permanece:

```powershell
cd C:\Projetos\MeuCaixa\MeuCaixa.API
dotnet build MeuCaixa.sln
dotnet run --project Intranet\Api\MeuCaixa.Service\MeuCaixa.Service.csproj --launch-profile MeuCaixa.Service
```

- URL: `http://localhost:5088`
- Swagger: `http://localhost:5088/swagger`
- Login: `admin` / `admin123` ou `operador` / `operador123`

Esses comandos descrevem o código atual. A subida **não foi executada** nesta demanda. A API local ainda depende de PostgreSQL acessível, como na DEM-007.

## Como a imagem seria construída, quando houver Docker

Procedimento compatível com o `Dockerfile` atual, **não executado**:

```powershell
cd C:\Projetos\MeuCaixa\MeuCaixa.API
docker build -t meucaixa-api .
```

No Render, o serviço Docker deve usar o `Dockerfile` da raiz. A porta publicada deve acompanhar `PORT`. A connection string e `FRONTEND_ORIGIN` devem ser variáveis do serviço, não valores novos no repositório.

## Testes automatizados

O projeto `Teste/MeuCaixa.Teste` não ganhou casos para `ConnectionStringResolver`, `PORT` ou CORS. A demanda pedia compilação da API. Não há registro de `dotnet test` nesta demanda.

## Decisões técnicas observadas

- `Dockerfile` multi-stage na raiz, com imagens oficiais .NET 10
- Publish só de `MeuCaixa.Service`
- `.dockerignore` para reduzir o contexto e omitir `bin`/`obj`
- `PORT` lida em `Program.cs` com `UseUrls` em `0.0.0.0`
- Resolvedor único de connection string usado pela DI e pelo `OnConfiguring`
- Conversão de URL PostgreSQL para Npgsql, inclusive `sslmode`
- Fallback e `appsettings.json` locais preservados
- CORS local preservado, com uma origem extra por `FRONTEND_ORIGIN`
- `ASPNETCORE_ENVIRONMENT=Production` na imagem
- Sem commit, sem push, sem criação de banco no Render e sem publicação do Front-end

## Rastreabilidade técnica

| Requisito | Implementação | Arquivos |
|---|---|---|
| `Dockerfile` na raiz | Multi-stage .NET 10 | `Dockerfile` |
| Publicar `MeuCaixa.Service` | `dotnet publish` e `MeuCaixa.Service.dll` | `Dockerfile` |
| `.dockerignore` | Exclusão de `bin`, `obj` e arquivos locais | `.dockerignore` |
| Escutar `PORT` em `0.0.0.0` | `UseUrls` | `Program.cs` |
| Manter 5088 sem `PORT` | Perfil local inalterado | `launchSettings.json`, `Program.cs` |
| Connection string por ambiente | `ConnectionStrings__MeuCaixa` e `DATABASE_URL` | `ConnectionStringResolver.cs` |
| Converter URL PostgreSQL | `ConverterUrlPostgres` | `ConnectionStringResolver.cs` |
| Usar o resolvedor nos dois pontos | `Resolver` + `UseNpgsql` | `ServicesExtensao.cs`, `MeuCaixaContexto.cs` |
| Manter connection string local | `appsettings.json` inalterado | `appsettings.json` |
| CORS local e origem configurável | Lista local + `FRONTEND_ORIGIN` | `Program.cs` |
| Compilar a API | Build conferido pelo Gerente | `MeuCaixa.sln` |
| DAF.Api intacto | Git limpo | `C:\Repositório\DAF.Api` |
| Não commitar nem enviar | Working tree suja, remoto ainda em `77f3071` | repositório `MeuCaixa.API` |

## Limitações técnicas

- Imagem Docker não gerada
- Subida com `PORT` não exercitada
- Conversão de `DATABASE_URL` não exercitada
- `EXPOSE 8080` não substitui a porta de `PORT`
- Sem `PORT` dentro da imagem, o código não força 5088
- `FRONTEND_ORIGIN` aceita uma origem
- Conversão de URL ignora query params diferentes de `sslmode`
- Sem forwarded headers
- JWT de desenvolvimento permanece em `appsettings.json`
- `InicializarAsync` na subida impede a API de atender se o banco estiver inacessível
- Sem banco PostgreSQL no Render
- Sem commit e push; o Render continua no commit sem `Dockerfile`
- Hash completo citado na demanda diverge do HEAD atual
- Documentação histórica da DEM-005, DEM-006 e DEM-007 ainda descreve CORS só local e URL só `5088`; esses arquivos não foram reescritos

## Relação com a documentação anterior

A persistência continua PostgreSQL, como na DEM-007. A URL local continua `http://localhost:5088` quando `PORT` não está definida. Esta pasta DEM-008 é a referência da preparação para o Render: `Dockerfile`, porta de ambiente, connection string de ambiente e CORS configurável. Os documentos anteriores descrevem o estado da época em que foram escritos.
