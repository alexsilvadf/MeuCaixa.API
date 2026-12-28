# Diagramas — DEM-005

## Identificação

- Demanda: DEM-005
- Nome: Backend MeuCaixa.API
- Projeto: MeuCaixa / MeuCaixa.API
- Data: 2026-12-28
- Fonte: código em `Intranet/Api/`

Os diagramas descrevem o Back-end entregue. O Front-end Angular permanece fora desta API.

## 1. Arquitetura em camadas

```mermaid
flowchart TB
  Cliente[Cliente HTTP / Swagger]

  subgraph service [MeuCaixa.Service]
    MW[ErrorHandlerMiddleware]
    JWT[JWT Bearer]
    Ctrl[Controllers api/controller]
    Token[TokenService]
    AuthUser[UsuarioAutenticadoService]
  end

  subgraph application [MeuCaixa.Application]
    Auth[AutenticacaoService]
    Cad[CadastroService]
    Tit[TituloService]
    Cred[CreditoService]
    Dash[DashboardService]
    Fluxo[FluxoCaixaService]
    Rel[RelatorioService]
    Demo[DemonstracaoService]
    Status[TituloStatusService]
    Saldo[ContaSaldoService]
    Hash[SenhaHasher]
    Json[JsonResponse]
  end

  subgraph core [MeuCaixa.Core]
    Ent[Entidades e enums]
    VM[ViewModels]
    IRepo[IRepositorioGenerico]
  end

  subgraph infra [MeuCaixa.Infra]
    Ctx[MeuCaixaContexto]
    Repo[RepositorioGenerico]
    Seed[CargaInicial]
  end

  DB[(SQL Server LocalDB MeuCaixa)]

  Cliente --> MW
  MW --> JWT
  JWT --> Ctrl
  Ctrl --> Auth
  Ctrl --> Cad
  Ctrl --> Tit
  Ctrl --> Cred
  Ctrl --> Dash
  Ctrl --> Fluxo
  Ctrl --> Rel
  Ctrl --> Demo
  Auth --> Hash
  Auth --> Token
  Tit --> Status
  Tit --> Cred
  Cad --> Saldo
  Dash --> Saldo
  Rel --> Cred
  Rel --> Saldo
  Auth --> IRepo
  Cad --> IRepo
  Tit --> IRepo
  Demo --> Ctx
  Demo --> Seed
  IRepo --> Repo
  Repo --> Ctx
  Seed --> Ctx
  Ctx --> DB
  Ctrl --> Json
```

`MeuCaixa.Application` referencia `MeuCaixa.Infra`. `DemonstracaoService` usa `MeuCaixaContexto` sem passar pelo repositório genérico.

## 2. Fluxo de login

```mermaid
sequenceDiagram
  actor C as Cliente HTTP
  participant A as AutenticacaoController
  participant S as AutenticacaoService
  participant H as SenhaHasher
  participant T as TokenService
  participant R as Repositorio

  C->>A: POST /api/Autenticacao/autenticar
  A->>S: Autenticar(request)
  alt Identificador ou senha vazios
    S-->>C: 400 Informe o usuário ou e-mail e a senha.
  else Identificador informado
    S->>R: usuário ativo por login ou e-mail
    R-->>S: usuário ou nulo
    S->>H: Verificar(hash, senha)
    alt Usuário ausente, inativo ou senha inválida
      S-->>C: 401 Usuário ou senha inválidos.
    else Senha válida
      S->>R: perfil do usuário
      alt Perfil ausente ou inativo
        S-->>C: 401 Perfil de acesso inativo.
      else Perfil ativo
        S->>T: Gerar(sessao, manterConectado)
        T-->>S: JWT
        S-->>A: LoginResponse com token
        A-->>C: 200 JsonResponse codeResponse 1
      end
    end
  end
```

Chamadas seguintes enviam `Authorization: Bearer`. Sem token válido, o JWT Bearer responde 401 antes do controller.

## 3. Fluxo de liquidação

```mermaid
flowchart TD
  A["POST /api/ContasReceber/id/liquidar ou ContasPagar"] --> B{Título existe?}
  B -->|Não| C[400 Título não encontrado]
  B -->|Sim| D{Cancelado?}
  D -->|Sim| E[400 Título cancelado não pode ser liquidado]
  D -->|Não| F{SaldoAberto <= 0?}
  F -->|Sim| G[400 Este título já está liquidado]
  F -->|Não| H{Conta e forma informadas?}
  H -->|Não| I[400 Selecione a conta financeira / forma]
  H -->|Sim| J{Valores negativos?}
  J -->|Sim| K[400 Não são permitidos valores negativos]
  J -->|Não| L[Soma desconto, juros e multa ao título]
  L --> M{Valor <= 0?}
  M -->|Sim| N[400 Informe um valor maior que zero]
  M -->|Não| O{Valor > saldo após ajuste?}
  O -->|Sim| P[400 Valor superior ao saldo devedor]
  O -->|Não| Q[Grava liquidação e histórico]
  Q --> R[Atualiza saldoAberto]
  R --> S[Gera movimentação realizada]
  S --> T[Atualiza ou remove previsão]
  T --> U[200 título com status calculado]
```

Recebimento parcial mantém saldo em aberto. Quando o saldo chega a zero, o status calculado passa a Recebido ou Pago. A conferência do Gerente registrou `cr-05` de 1280,00 para 1000,00.

## 4. Modelo de dados resumido

```mermaid
erDiagram
  PERFIL ||--o{ USUARIO : possui
  CLIENTE ||--o{ TITULO : "PessoaId receber"
  FORNECEDOR ||--o{ TITULO : "PessoaId pagar"
  TITULO ||--o{ LIQUIDACAO : possui
  TITULO ||--o{ HISTORICO : registra
  MOVIMENTACAO ||--o{ HISTORICO : registra
  CONTA_FINANCEIRA ||--o{ LIQUIDACAO : "ContaFinanceiraId"
  CONTA_FINANCEIRA ||--o{ MOVIMENTACAO : "ContaFinanceiraId"
  TITULO ||--o{ MOVIMENTACAO : "TituloId"
  CATEGORIA ||--o{ TITULO : "CategoriaId"
  CENTRO_CUSTO ||--o{ TITULO : "CentroCustoId"

  PERFIL {
    string Id
    string Nome
    string PermissoesJson
    string Situacao
  }
  USUARIO {
    string Id
    string Login
    string Email
    string SenhaHash
    string PerfilId
  }
  CLIENTE {
    string Id
    string Nome
    decimal LimiteCredito
    int PrazoPadraoDias
    string Situacao
  }
  TITULO {
    string Id
    string Tipo
    string PessoaId
    decimal ValorTotal
    decimal SaldoAberto
    bool Cancelado
    date DataVencimento
  }
  LIQUIDACAO {
    string Id
    string TituloId
    decimal Valor
    string ContaFinanceiraId
  }
  MOVIMENTACAO {
    string Id
    string Natureza
    string Tipo
    string TituloId
    string ContaFinanceiraId
    decimal Valor
  }
```

O vínculo de título com cliente ou fornecedor é o campo `PessoaId`, sem FK no modelo EF. Status do título não é coluna: `TituloStatusService` calcula na consulta. Tabelas auxiliares `Categorias`, `CentrosCusto`, `FormasPagamento`, `FormasRecebimento`, `TiposDocumento` e `CondicoesPagamento` existem no mesmo banco.
