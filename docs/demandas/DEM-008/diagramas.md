# Diagramas — DEM-008

## Identificação

- Demanda: DEM-008
- Nome: Correção da publicação da MeuCaixa.API no Render
- Projeto: MeuCaixa / MeuCaixa.API
- Data: 2026-12-29
- Fonte: `Dockerfile`, `.dockerignore`, `Program.cs`, `ConnectionStringResolver.cs`, `ServicesExtensao.cs` e `MeuCaixaContexto.cs`

Os diagramas descrevem o código atual do working tree. A imagem Docker não foi gerada. A API não foi iniciada com `PORT`. O Render ainda não recebeu estas alterações.

## 1. Situação da publicação

```mermaid
flowchart LR
  Local[Working tree local DEM-008]
  GitHub[GitHub origin/master]
  Render[Servico Docker do Render]

  Local -->|ainda sem commit e push| GitHub
  GitHub -->|commit 77f3071 sem Dockerfile| Render
  Render -->|build falhou| Erro[open Dockerfile: no such file or directory]
```

O `Dockerfile` existe no disco local. O commit publicado ainda não o contém. Não há deploy bem-sucedido desta correção.

## 2. Build multi-stage previsto

```mermaid
flowchart TB
  Ctx[Contexto da raiz MeuCaixa.API]
  Ignore[.dockerignore]
  Sdk[sdk:10.0 estagio build]
  Restore[dotnet restore MeuCaixa.Service]
  Publish[dotnet publish MeuCaixa.Service Release]
  Runtime[aspnet:10.0 estagio final]
  Entry[dotnet MeuCaixa.Service.dll]

  Ctx --> Ignore
  Ignore --> Sdk
  Sdk --> Restore
  Restore --> Publish
  Publish --> Runtime
  Runtime --> Entry
```

O `.dockerignore` retira `bin`, `obj`, `docs` e `Teste` do contexto. Este fluxo está no `Dockerfile`. A imagem não foi construída nesta máquina.

## 3. Subida da API com e sem `PORT`

```mermaid
flowchart TD
  Start[Program.cs inicia]
  ReadPort{PORT definida e nao vazia?}
  UseUrls[UseUrls http://0.0.0.0:PORT]
  LocalUrl[Nao chama UseUrls]
  Launch[launchSettings local http://localhost:5088]
  Services[Registra DI JWT Swagger CORS controllers]
  Init[InicializarAsync]
  Env{Development?}
  Swagger[Publica Swagger]
  Pipeline[CORS erro autenticacao controllers]
  Run[app.Run]

  Start --> ReadPort
  ReadPort -->|Sim| UseUrls
  ReadPort -->|Nao| LocalUrl
  LocalUrl --> Launch
  UseUrls --> Services
  Launch --> Services
  Services --> Init
  Init --> Env
  Env -->|Sim| Swagger
  Env -->|Nao, Production na imagem| Pipeline
  Swagger --> Pipeline
  Pipeline --> Run
```

Na imagem, o `Dockerfile` define `ASPNETCORE_ENVIRONMENT=Production`, então o Swagger não sobe. A escuta efetiva com `PORT` não foi observada em execução.

## 4. Resolução da connection string

```mermaid
flowchart TD
  Start[ConnectionStringResolver.Resolver]
  EnvCs{ConnectionStrings__MeuCaixa preenchida?}
  EnvUrl{DATABASE_URL preenchida?}
  Cfg{GetConnectionString MeuCaixa preenchida?}
  Fallback[LocalFallback localhost postgres]
  Norm[Normalizar]
  IsUrl{Comeca com postgres:// ou postgresql://?}
  Convert[Converter para Host Port Database Username Password sslmode]
  Npgsql[UseNpgsql]

  Start --> EnvCs
  EnvCs -->|Sim| Norm
  EnvCs -->|Nao| EnvUrl
  EnvUrl -->|Sim| Norm
  EnvUrl -->|Nao| Cfg
  Cfg -->|Sim| Norm
  Cfg -->|Nao| Fallback
  Fallback --> Npgsql
  Norm --> IsUrl
  IsUrl -->|Sim| Convert
  IsUrl -->|Nao| Npgsql
  Convert --> Npgsql
```

`ServicesExtensao` e `MeuCaixaContexto.OnConfiguring` chamam o mesmo resolvedor. A conversão de URL não foi exercitada contra o Render.

## 5. CORS com origem local e publicada

```mermaid
flowchart TD
  Lista[Origens localhost:4200 https://localhost:4200 127.0.0.1:4200]
  Read{FRONTEND_ORIGIN preenchida?}
  Add[Apara e remove barra final]
  Dist[Distinct ignore case]
  Policy[Politica AllowFrontend]

  Lista --> Read
  Read -->|Sim| Add
  Read -->|Nao| Dist
  Add --> Dist
  Dist --> Policy
```

O Front-end local continua autorizado sem variável extra. O Front-end publicado só entra se `FRONTEND_ORIGIN` estiver definida no ambiente da API.

## 6. Sequência prevista no Render, ainda não executada

```mermaid
sequenceDiagram
  participant Dev as Working tree local
  participant Gh as GitHub MeuCaixa.API
  participant Rd as Render Docker
  participant Img as Imagem aspnet:10.0
  participant Api as MeuCaixa.Service
  participant Pg as PostgreSQL

  Note over Dev,Gh: commit e push ainda nao feitos
  Dev--xGh: Dockerfile permanece so no disco local
  Gh->>Rd: clone do commit 77f3071
  Rd--xRd: Dockerfile ausente
  Note over Rd,Pg: passos abaixo descrevem o codigo, nao um deploy realizado
  Rd->>Img: build do Dockerfile da raiz
  Img->>Api: inicia MeuCaixa.Service.dll com PORT
  Api->>Api: escuta 0.0.0.0 na PORT
  Api->>Pg: InicializarAsync com connection string de ambiente
```

A sequência real observada até aqui termina na falha do Render por `Dockerfile` ausente. Os passos de build da imagem, subida com `PORT` e inicialização no PostgreSQL do Render não foram executados.

## 7. Componentes alterados nesta demanda

```mermaid
flowchart LR
  subgraph novos [Criados]
    Docker[Dockerfile]
    Ignore[.dockerignore]
    Resolver[ConnectionStringResolver.cs]
  end

  subgraph alterados [Modificados]
    Prog[Program.cs]
    Ext[ServicesExtensao.cs]
    Ctx[MeuCaixaContexto.cs]
  end

  subgraph mantidos [Mantidos]
    Json[appsettings.json]
    Launch[launchSettings.json]
    Demo[DemonstracaoService]
    Modelo[OnModelCreating]
    Front[MeuCaixa.APP]
    Daf[DAF.Api]
  end

  Docker --> Prog
  Prog --> Ext
  Ext --> Resolver
  Ctx --> Resolver
  Json --> Resolver
```

## 8. Inicialização do banco na subida

O modelo de dados não mudou. O diagrama registra que a API publicada continua chamando a mesma inicialização da DEM-007, agora com a connection string resolvida pelo ambiente.

```mermaid
sequenceDiagram
  participant Host as Program.cs
  participant Di as ServicesExtensao
  participant Res as ConnectionStringResolver
  participant Demo as DemonstracaoService
  participant Ctx as MeuCaixaContexto
  participant Pg as PostgreSQL configurado

  Host->>Di: AdicionarApplicationServices
  Di->>Res: Resolver(configuration)
  Res-->>Di: connection string Npgsql
  Di->>Ctx: UseNpgsql
  Host->>Demo: InicializarAsync()
  Demo->>Ctx: EnsureCreatedAsync()
  Ctx->>Pg: cria schema se o banco ainda nao existir
  Demo->>Ctx: Usuarios.AnyAsync()
  alt nenhum usuario
    Demo->>Ctx: CargaInicial.Aplicar e SaveChanges
  end
  Demo->>Demo: GarantirPrevistos()
  Host->>Host: app.Run na porta efetiva
```

Sem PostgreSQL acessível, `InicializarAsync` falha antes de a API atender. No Render, esse banco ainda não foi criado nesta demanda.
