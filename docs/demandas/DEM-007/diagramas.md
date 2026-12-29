# Diagramas — DEM-007

## Identificação

- Demanda: DEM-007
- Nome: Configuração do banco MeuCaixa em PostgreSQL
- Projeto: MeuCaixa / MeuCaixa.API
- Data: 2026-12-29
- Fonte: código em `Intranet/Api/`

Os diagramas descrevem a persistência atual. Regras de título, crédito e autenticação permanecem as da DEM-005 e da DEM-006. A conexão com PostgreSQL não foi exercitada nesta máquina.

## 1. Arquitetura da persistência atual

```mermaid
flowchart TB
  Front[MeuCaixa.APP]
  Swagger[Swagger / cliente HTTP]

  subgraph api [MeuCaixa.API]
    Program[Program.cs]
    DI[ServicesExtensao.AdicionarApplicationServices]
    Ctx[MeuCaixaContexto]
    Demo[DemonstracaoService]
    Repo[RepositorioGenerico]
    Svc[Servicos de aplicacao]
  end

  Cfg[appsettings.json ConnectionStrings MeuCaixa]
  Pg[(PostgreSQL localhost:5432 MeuCaixa)]

  Front --> api
  Swagger --> api
  Program --> DI
  Program --> Demo
  DI -->|UseNpgsql| Ctx
  Cfg --> DI
  Cfg --> Ctx
  Demo --> Ctx
  Svc --> Repo
  Repo --> Ctx
  Ctx -->|Npgsql| Pg
```

O Front-end continua falando só com a API. A troca de banco fica atrás do `DbContext`.

## 2. Resolução da connection string

```mermaid
flowchart TD
  Start[Pedido de conexao] --> DiPath{DbContext criado pela DI?}
  DiPath -->|Sim| ReadDi[ServicesExtensao le GetConnectionString MeuCaixa]
  DiPath -->|Nao, OnConfiguring| ReadCfg[MeuCaixaContexto le appsettings.json]
  ReadDi --> HasDi{String presente?}
  ReadCfg --> HasCfg{String presente?}
  HasDi -->|Sim| UseDi[Usa a string de appsettings]
  HasDi -->|Nao| FallDi[Fallback localhost:5432 MeuCaixa postgres]
  HasCfg -->|Sim| UseCfg[Usa a string lida]
  HasCfg -->|Nao| FallCfg[Fallback localhost:5432 MeuCaixa postgres]
  UseDi --> Npgsql[UseNpgsql]
  FallDi --> Npgsql
  UseCfg --> Npgsql
  FallCfg --> Npgsql
```

Nos dois ramos o código atual chama `UseNpgsql`. O fallback é a mesma string gravada em `appsettings.json`.

## 3. Subida da API e criação do banco

```mermaid
sequenceDiagram
  participant Host as Program.cs
  participant Demo as DemonstracaoService
  participant Ctx as MeuCaixaContexto
  participant Pg as PostgreSQL MeuCaixa
  participant Carga as CargaInicial
  participant Fluxo as FluxoCaixaService

  Host->>Demo: InicializarAsync()
  Demo->>Ctx: EnsureCreatedAsync()
  Ctx->>Pg: cria schema se o banco ainda nao existir
  Demo->>Ctx: Usuarios.AnyAsync()
  alt nenhum usuario
    Demo->>Carga: Aplicar()
    Demo->>Ctx: SaveChangesAsync()
  end
  Demo->>Fluxo: GarantirPrevistos()
  Host->>Host: publica controllers em localhost:5088
```

Este é o fluxo do código. Nesta demanda o PostgreSQL não estava disponível, então a sequência não foi observada em execução. Sem o servidor, `InicializarAsync` falha antes de a API escutar.

## 4. Restauração da demonstração

```mermaid
sequenceDiagram
  participant Admin as Administrador autenticado
  participant Api as DemonstracaoController
  participant Demo as DemonstracaoService
  participant Carga as CargaInicial
  participant Ctx as MeuCaixaContexto
  participant Pg as PostgreSQL MeuCaixa

  Admin->>Api: POST /api/Demonstracao/restaurar
  Api->>Demo: RestaurarAsync()
  Demo->>Demo: exige perfil Administrador
  Demo->>Carga: Limpar()
  Carga->>Ctx: RemoveRange das tabelas
  Demo->>Carga: Aplicar()
  Demo->>Ctx: SaveChangesAsync()
  Ctx->>Pg: grava a massa
  Demo->>Demo: GarantirPrevistos()
```

A restauração continua a mesma da DEM-005. O destino da gravação passa a ser o PostgreSQL configurado.

## 5. Componentes alterados nesta demanda

```mermaid
flowchart LR
  subgraph alterados [Arquivos da troca]
    Json[appsettings.json]
    Csproj[MeuCaixa.Infra.csproj]
    Ext[ServicesExtensao.cs]
    Ctx[MeuCaixaContexto.cs]
    Readme[MeuCaixa.APP README.md]
  end

  subgraph mantidos [Mantidos]
    Modelo[OnModelCreating]
    Demo[DemonstracaoService]
    Seed[CargaInicial]
    Prog[Program.cs]
    Front[Comportamento do Front-end]
    Daf[DAF.Api]
  end

  Json --> Ext
  Json --> Ctx
  Csproj --> Ext
  Csproj --> Ctx
```

## 6. Modelo lógico resumido

O modelo não mudou com o provider. O diagrama abaixo registra as tabelas que `EnsureCreated` deve criar no PostgreSQL quando o servidor estiver disponível.

```mermaid
erDiagram
  PERFIL ||--o{ USUARIO : PerfilId
  CLIENTE ||--o{ TITULO : "PessoaId receber"
  FORNECEDOR ||--o{ TITULO : "PessoaId pagar"
  TITULO ||--o{ LIQUIDACAO : possui
  TITULO ||--o{ HISTORICO : registra
  MOVIMENTACAO ||--o{ HISTORICO : registra
  CONTA_FINANCEIRA ||--o{ LIQUIDACAO : ContaFinanceiraId
  CONTA_FINANCEIRA ||--o{ MOVIMENTACAO : ContaFinanceiraId
  TITULO ||--o{ MOVIMENTACAO : TituloId

  PERFIL {
    string Id
    string Nome
  }
  USUARIO {
    string Id
    string Login
    string Email
    string PerfilId
  }
  TITULO {
    string Id
    string Tipo
    string PessoaId
    decimal SaldoAberto
  }
  LIQUIDACAO {
    string Id
    string TituloId
    decimal Valor
  }
  MOVIMENTACAO {
    string Id
    string Natureza
    decimal Valor
  }
```

O vínculo de título com cliente ou fornecedor continua no campo `PessoaId`, sem FK no modelo EF. A criação efetiva dessas tabelas no PostgreSQL ainda não foi conferida nesta máquina.
