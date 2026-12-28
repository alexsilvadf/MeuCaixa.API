# Documentação técnica — DEM-005

## Identificação

- Demanda: DEM-005
- Nome: Backend MeuCaixa.API
- Projeto: MeuCaixa / MeuCaixa.API
- Data da documentação: 2026-12-28
- Fonte principal: código em `Intranet/Api/`, `Teste/`, `MeuCaixa.sln` e arquivos `.csproj`

Não há procedures, views, functions SQL, Gateway, SOAP, FastReport nem integração Oracle.

## Stack entregue

| Item | Valor no código |
|---|---|
| TargetFramework | `net10.0` em todos os projetos |
| ASP.NET Core | SDK Web, controllers |
| EF Core | `Microsoft.EntityFrameworkCore` 10.0.1 |
| EF Core SQL Server | `Microsoft.EntityFrameworkCore.SqlServer` 10.0.1 |
| JWT | `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.1 |
| Swagger | `Swashbuckle.AspNetCore` 9.0.6 |
| Testes | xUnit 2.9.3, `Microsoft.NET.Test.Sdk` 17.14.1, `Microsoft.AspNetCore.Mvc.Testing` 10.0.1, EF InMemory 10.0.1 |

SDK conferido pelo Gerente: 10.0.401. Aviso NU1903/NU1902 em `System.Security.Cryptography.Pkcs` 9.0.4, dependência transitiva do EF Core SQL Server 10.0.1.

## Organização

```text
MeuCaixa.API/
├── MeuCaixa.sln
├── Intranet/Api/
│   ├── MeuCaixa.Service/          API, controllers, middleware, JWT, Swagger, DI
│   ├── MeuCaixa.Application/      serviços, interfaces, mapper, JsonResponse
│   ├── MeuCaixa.Core/             entidades, enums, interfaces, view models, exceção
│   └── MeuCaixa.Infra/            DbContext, repositório genérico, carga inicial
├── Teste/MeuCaixa.Teste/
└── docs/demandas/DEM-005/
```

Referências de projeto:

- Service → Application, Core, Infra
- Application → Core, Infra
- Infra → Core
- Teste → Application, Core, Service

A demanda pedia a divisão Service / Application / Core / Infra / Teste. Essa divisão existe. Application referencia Infra, e `DemonstracaoService` usa `MeuCaixaContexto` diretamente.

Não há pasta de validators. Não há migrations.

## Inicialização

Arquivo: `Intranet/Api/MeuCaixa.Service/Program.cs`.

1. `AdicionarApplicationServices` registra DbContext, repositório genérico e serviços.
2. `AdicionarJwt` configura Bearer com chave, issuer, audience e validação de tempo.
3. Swagger com esquema Bearer.
4. CORS da política `AllowFrontend`.
5. Controllers com `AuthorizeFilter` global, JSON camelCase e omissão de nulos.
6. Na subida, `IDemonstracaoService.InicializarAsync()` executa `EnsureCreated`, carga se não houver usuários e `GarantirPrevistos`.
7. Pipeline: Swagger só em Development, CORS, `ErrorHandlerMiddleware`, autenticação, autorização, controllers.

`InvalidModelStateResponseFactory` devolve HTTP 400 com um array das mensagens de modelo, fora do formato `JsonResponse<T>`.

## Configuração

`appsettings.json`:

- Connection string `MeuCaixa`: `Server=(localdb)\MSSQLLocalDB;Database=MeuCaixa;Trusted_Connection=True;TrustServerCertificate=True`
- JWT: chave de desenvolvimento, issuer `MeuCaixa.API`, audience `MeuCaixa.APP`, `Seconds` 86400, `RememberSeconds` 604800

`launchSettings.json`: perfil `MeuCaixa.Service`, URL `http://localhost:5088`, ambiente Development, abre `/swagger`.

CORS em `Program.cs`:

- `http://localhost:4200`
- `https://localhost:4200`
- `http://127.0.0.1:4200`

Cabeçalhos e métodos livres nessas origens.

## Autenticação e JWT

`AutenticacaoController` é o único com `[AllowAnonymous]`.

`AutenticacaoService.Autenticar`:

- Normaliza o identificador em minúsculas
- Busca usuário Ativo por login ou e-mail
- Confere senha com `SenhaHasher.Verificar`
- Exige perfil Ativo
- Gera token em `TokenService.Gerar`

`SenhaHasher`: PBKDF2 SHA256, 100000 iterações, salt 16 bytes, hash 32 bytes, formato `pbkdf2$iteracoes$salt$hash`.

Claims do token: `sub`, `NameIdentifier`, `Name`, `login`, `Email`, `perfilId`, `perfilNome` e uma claim `permissao` por item.

`UsuarioAutenticadoService.IsAdministrador` é verdadeiro quando `perfilNome` é `Administrador` (sem diferenciar maiúsculas) ou quando as permissões contêm `*`.

Validação JWT: issuer, audience, chave simétrica, lifetime, `ClockSkew` de 1 minuto.

## JsonResponse e middleware

`JsonResponse<T>`:

- `codeResponse`: 1 sucesso, 2 erro, 3 erro desconhecido, 4 sessão expirada
- `data`
- `message`
- `interromperSeErro`

`ApiControllerBase.OkData` devolve sucesso com `codeResponse = 1`.

`ErrorHandlerMiddleware`:

- `MeuCaixaException` com “Usuário ou senha inválidos” ou “Perfil de acesso inativo”: HTTP 401, `codeResponse = 2`
- Demais `MeuCaixaException`: HTTP 400, `codeResponse = 2`
- Outras exceções: HTTP 500, `codeResponse = 3`
- JSON camelCase com `message`

Requisição sem token é recusada pelo middleware JWT, antes do controller.

## Controllers e endpoints

Todos os controllers usam `[Route("api/[controller]")]`. Nomes reais das rotas:

### AutenticacaoController

- `POST /api/Autenticacao/autenticar`

### ClientesController

- `GET /api/Clientes`
- `GET /api/Clientes/{id}`
- `GET /api/Clientes/{id}/credito`
- `GET /api/Clientes/{id}/titulos`
- `POST /api/Clientes`
- `PUT /api/Clientes/{id}`
- `DELETE /api/Clientes/{id}`

### FornecedoresController

- `GET /api/Fornecedores`
- `GET /api/Fornecedores/{id}`
- `GET /api/Fornecedores/{id}/titulos`
- `POST /api/Fornecedores`
- `PUT /api/Fornecedores/{id}`
- `DELETE /api/Fornecedores/{id}`

### ContasFinanceirasController

- `GET /api/ContasFinanceiras`
- `GET /api/ContasFinanceiras/{id}`
- `POST /api/ContasFinanceiras`
- `PUT /api/ContasFinanceiras/{id}`
- `DELETE /api/ContasFinanceiras/{id}`

### UsuariosController e PerfisController

CRUD completo com GET lista, GET `{id}`, POST, PUT `{id}` e DELETE `{id}`. O serviço exige Administrador.

### Cadastros auxiliares

`Categorias`, `CentrosCusto`, `FormasPagamento`, `FormasRecebimento`, `TiposDocumento`, `CondicoesPagamento`:

- `GET /api/{controller}`
- `POST /api/{controller}`
- `PUT /api/{controller}/{id}`
- `DELETE /api/{controller}/{id}`

### ContasReceberController e ContasPagarController

Herdam `TitulosControllerBase`:

- `GET /api/ContasReceber` e `/api/ContasPagar`
- `GET .../{id}`
- `GET .../pessoa/{pessoaId}`
- `POST ...`
- `PUT .../{id}`
- `DELETE .../{id}`
- `POST .../{id}/liquidar`
- `POST .../{id}/cancelar`
- `POST .../{id}/parcelar`
- `POST .../{id}/duplicar`

### CreditoController

- `GET /api/Credito/{clienteId}`

### DashboardController

- `GET /api/Dashboard?inicio=&fim=`

### FluxoCaixaController

- `GET /api/FluxoCaixa?visao=mensal&referencia=&inicio=&fim=`

### RelatoriosController

- `GET /api/Relatorios/{id}` com filtros de query

Ids aceitos: `receber`, `pagar`, `vencidos`, `recebidos`, `pagos`, `fluxo`, `extrato`, `credito`, `inadimplencia`, `categorias`, `contas`.

### DemonstracaoController

- `POST /api/Demonstracao/restaurar`

## Serviços de aplicação

| Serviço | Responsabilidade |
|---|---|
| `AutenticacaoService` | Login, hash e emissão do token |
| `CadastroService` | CRUD de clientes, fornecedores, contas, usuários, perfis e auxiliares |
| `TituloService` | Listagem, gravação, parcelas, duplicação, cancelamento, exclusão e liquidação |
| `TituloStatusService` | Status calculado, título aberto/liquidado, valor total e valor liquidado |
| `CreditoService` | Crédito do cliente e validação de venda a prazo |
| `ContaSaldoService` | Saldo atual por conta e saldo disponível das contas ativas |
| `DashboardService` | Indicadores, séries e listagens rápidas |
| `FluxoCaixaService` | Período por visão, resumo do fluxo e previsões faltantes |
| `RelatorioService` | Geração dos 11 relatórios |
| `DemonstracaoService` | Inicialização do banco e restauração |
| `SenhaHasher` | PBKDF2 |
| `TokenService` | JWT |
| `UsuarioAutenticadoService` | Claims do request |
| `DominioMapper` | Entidade ↔ view model |
| `Dinheiro` | Arredondamento, datas ISO, GUID, formatação pt-BR |

Interfaces em `MeuCaixa.Application/Interface/IServices.cs`. `TituloStatusService` e `ContaSaldoService` são registrados como classes concretas.

## Regras técnicas dos títulos

`TituloService.Salvar`:

1. Valida campos obrigatórios e valores.
2. Calcula `valorTotal`.
3. Confere existência do cliente ou fornecedor.
4. Em receber, chama `CreditoService.ValidarVendaPrazo`. Sem permissão e sem `autorizacaoCredito`, lança a mensagem da validação. Com `autorizacaoCredito` e usuário que não é Administrador: “A autorização de crédito acima do limite é restrita ao Administrador.”
5. Na edição, impede título liquidado ou cancelado e impede total menor que o já liquidado.
6. No cadastro novo, lê a condição de pagamento. Sem condição, gera 1 título.
7. Cada título novo recebe histórico e movimentação prevista.
8. Na edição, atualiza o título existente e não reaplica a condição.

`GerarParcelasInterno`:

- `parcelas == 1`: vencimento informado + `intervaloDias`
- `parcelas > 1`: vencimento informado + `(i - 1) * intervaloDias`

`Parcelar` exige título sem liquidação e não cancelado, quantidade ≥ 2 e intervalo ≥ 1. Remove o título original, recria N títulos e força `autorizacaoCredito = true`.

`Duplicar` cria título novo, documento com sufixo `-C`, emissão hoje, sem liquidações, saldo igual ao valor total. Em receber, valida crédito sem aceitar autorização.

`Liquidar`:

1. Recusa cancelado, já liquidado, conta ou forma ausente, valores negativos e valor ≤ 0.
2. Soma desconto, juros e multa da liquidação aos do título e recalcula o total.
3. Recusa valor maior que o saldo após o ajuste.
4. Grava a liquidação, atualiza saldo, histórico, movimentação realizada e previsão.

A liquidação não consulta a existência da conta financeira.

`Cancelar` impede liquidado, zera saldo, marca cancelado e remove previstos.

`Excluir` impede liquidado, remove o título, liquidações, históricos e movimentações com o mesmo `tituloId`.

Identificadores novos: `Guid.NewGuid().ToString()`. Datas de negócio: `DateOnly`, serializadas como `yyyy-MM-dd`. `Dinheiro.ParseIso` também aceita `dd/MM/yyyy`.

## Crédito

`CreditoService.Calcular` considera títulos a receber em aberto do cliente, inclusive vencidos.

`ValidarVendaPrazo`:

- Cliente inexistente: recusa
- Cliente inativo: “Cliente inativo não pode receber venda a prazo.”
- Na edição, devolve ao disponível o saldo em aberto do próprio título
- Recusa quando o valor é maior que o disponível ajustado, com mensagem formatada em real

## Saldos, dashboard e fluxo

Saldo atual da conta = `saldoInicial` + entradas realizadas − saídas realizadas daquela conta. O saldo disponível do dashboard soma só contas Ativas.

Saldo projetado do dashboard = saldo disponível + receber em aberto no período − pagar em aberto no período.

Recebimentos e pagamentos do dashboard somam movimentações realizadas no período, inclusive ajustes.

`FluxoCaixaService.PeriodoPorVisao`: diário, semanal (segunda a domingo), mensal, ou início/fim informados. Visão desconhecida cai no ramo de período.

Ao consultar o fluxo, `GarantirPrevistos` grava previsões faltantes. A inicialização e a restauração também chamam esse método.

## Relatórios

`RelatorioService.Gerar` normaliza o período padrão para hoje − 1 ano até hoje + 1 ano.

Aplicação de filtros, igual ao recorte da DEM-004:

| Relatório | Filtros efetivos |
|---|---|
| Contas a receber | vencimento no período, cliente, status, categoria, centro de custo, forma |
| Contas a pagar | vencimento no período, fornecedor, status, categoria, centro de custo, forma |
| Títulos vencidos | mesmos filtros de títulos, depois status Vencido; junta receber e pagar |
| Títulos recebidos / pagos | títulos liquidados; linhas pelas liquidações no período; conta e forma da liquidação |
| Fluxo de caixa | data da movimentação no período, conta, categoria |
| Extrato financeiro | movimentações realizadas no período, conta, categoria |
| Posição de crédito | cliente |
| Inadimplência | cliente e vencimento no período, só receber vencido |
| Receitas e despesas por categoria | movimentações realizadas no período, conta, categoria |
| Movimentações por conta | data no período, conta, categoria; inclui previsto e realizado |

## Persistência

`MeuCaixaContexto` expõe os `DbSet` e mapeia as tabelas em `OnModelCreating`. Valores monetários usam precisão 18,2. Login e e-mail de usuário têm índice único. Título tem índices em `Tipo` e `PessoaId`. Liquidações e históricos de título têm exclusão em cascata. Históricos de movimentação também.

`RepositorioGenerico<T>` implementa `IRepositorioGenerico<T>`: adicionar, editar, deletar, `IQueryable`, `SelecionarTodos` e `SalvarAsync`.

Não há Fluent API de chave estrangeira entre título e cliente/fornecedor. O vínculo é o campo `PessoaId`.

### Tabelas

| Tabela | Entidade | Observação |
|---|---|---|
| Perfis | `Perfil` | `PermissoesJson` |
| Usuarios | `Usuario` | `SenhaHash`; FK para Perfis |
| Clientes | `Cliente` | limite e prazo |
| Fornecedores | `Fornecedor` | |
| ContasFinanceiras | `ContaFinanceira` | saldo inicial |
| Categorias | `Categoria` | |
| CentrosCusto | `CentroCusto` | |
| FormasPagamento | `FormaPagamento` | |
| FormasRecebimento | `FormaRecebimento` | |
| TiposDocumento | `TipoDocumento` | |
| CondicoesPagamento | `CondicaoPagamento` | parcelas e intervalo |
| Titulos | `Titulo` | receber e pagar no mesmo conjunto, campo `Tipo` |
| Liquidacoes | `Liquidacao` | FK `TituloId` |
| Historicos | `HistoricoItem` | `TituloId` ou `MovimentacaoId` |
| Movimentacoes | `Movimentacao` | realizado ou previsto |

Status do título não é coluna. É calculado por `TituloStatusService`.

### Carga inicial

`CargaInicial.Aplicar` reproduz a massa da DEM-004, com senhas já convertidas por hash. Datas de vencimento e liquidação são deslocamentos sobre `DateTime.Today`.

`CargaInicial.Limpar` remove todas as tabelas na ordem de dependência e grava.

`DemonstracaoService.InicializarAsync`:

1. `EnsureCreatedAsync`
2. Se não houver usuários, aplica a carga
3. `GarantirPrevistos`

A carga grava 15 movimentações, das quais 4 são previsões. Os demais títulos em aberto recebem previsão em `GarantirPrevistos`.

## Injeção de dependência

`ServicesExtensao.AdicionarApplicationServices` registra:

- `MeuCaixaContexto` com SQL Server
- `IRepositorioGenerico<>` → `RepositorioGenerico<>`
- serviços de aplicação e JWT listados acima
- `IHttpContextAccessor`

Fallback da connection string, se ausente no configuration: a mesma string LocalDB de `appsettings.json`.

## Testes

Projeto `Teste/MeuCaixa.Teste`.

| Arquivo | Casos |
|---|---|
| `TituloStatusServiceTests.cs` | 3 fatos: vencido, cancelado, parcial |
| `RegrasParcelamentoTests.cs` | 5 casos da fórmula de deslocamento |

O Gerente registrou `dotnet test` com 8 aprovados e 0 falhas. Os testes de parcelamento não instanciam `TituloService`; repetem a expressão `parcelas == 1 ? intervalo : (indice - 1) * intervalo`.

O projeto de teste referencia `MeuCaixa.Service` e inclui `Microsoft.AspNetCore.Mvc.Testing` e EF InMemory. Os dois arquivos de teste atuais não sobem a API nem usam banco.

## Como subir a API

```powershell
sqllocaldb start MSSQLLocalDB
cd C:\Projetos\MeuCaixa\MeuCaixa.API
dotnet build MeuCaixa.sln
dotnet run --project Intranet\Api\MeuCaixa.Service\MeuCaixa.Service.csproj --launch-profile MeuCaixa.Service
```

- URL: `http://localhost:5088`
- Swagger: `http://localhost:5088/swagger`
- Login: `admin` / `admin123` ou `operador` / `operador123`

O Gerente conferiu a API nesse endereço, com Swagger HTTP 200.

## Dependências NuGet relevantes

Service: JwtBearer 10.0.1, EF Design 10.0.1, Swashbuckle 9.0.6.  
Core: EF Core 10.0.1.  
Infra: EF SQL Server 10.0.1, Configuration.Json 10.0.0.  
Teste: xUnit, Test SDK, Mvc.Testing, EF InMemory, coverlet.

Aviso registrado pelo Gerente e pelo desenvolvedor: NU1903/NU1902 de `System.Security.Cryptography.Pkcs` 9.0.4.

## Decisões técnicas observadas

- Organização em camadas no estilo da referência DAF, sem copiar SOAP, Gateway ou FastReport
- Controllers finos; regra nos serviços de aplicação
- Um único conjunto `Titulos` para receber e pagar
- Status derivado, para acompanhar a data atual sem regravar títulos
- `EnsureCreated` em vez de migrations
- JSON camelCase
- JWT HMAC SHA256
- Senha com PBKDF2
- CORS restrito às origens 4200

## Rastreabilidade técnica

| Requisito | Implementação | Arquivos |
|---|---|---|
| Login JWT | Autenticação e token | `AutenticacaoController.cs`, `AutenticacaoService.cs`, `TokenService.cs` |
| Cadastros | CRUD | `CadastroService.cs`, controllers de cadastro |
| Títulos | CRUD, liquidação, parcelas | `TituloService.cs`, `TitulosControllers.cs` |
| Crédito | Cálculo e bloqueio | `CreditoService.cs`, `CreditoController` |
| Dashboard | Indicadores | `DashboardService.cs` |
| Fluxo de caixa | Realizado e previsto | `FluxoCaixaService.cs` |
| Relatórios | 11 ids | `RelatorioService.cs` |
| Persistência LocalDB | EF Core | `MeuCaixaContexto.cs`, `appsettings.json` |
| Carga inicial | EnsureCreated + seed | `CargaInicial.cs`, `DemonstracaoService.cs` |
| Restaurar demonstração | Recria semente, só Administrador | `DemonstracaoController`, `DemonstracaoService.cs` |
| JsonResponse e erro | Envelope e middleware | `JsonResponse.cs`, `ErrorHandlerMiddleware.cs` |

## Limitações técnicas

- Sem migrations
- Sem validators
- Application depende de Infra
- Permissões de módulo não aplicadas nos endpoints
- Liquidação não valida existência da conta
- Swagger só em Development
- HTTP sem HTTPS no perfil local
- Chave JWT de desenvolvimento em `appsettings.json`
- Consulta de fluxo pode gravar previsões
- Testes automatizados cobrem status e a fórmula de parcelas; não cobrem HTTP nem persistência
- Aviso NuGet Pkcs 9.0.4
