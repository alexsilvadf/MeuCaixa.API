# Documentação funcional — DEM-007

## Identificação

- Demanda: DEM-007
- Nome: Configuração do banco MeuCaixa em PostgreSQL
- Projeto: MeuCaixa / MeuCaixa.API
- Caminho: `C:\Projetos\MeuCaixa\MeuCaixa.API`
- Data da documentação: 2026-12-29
- Fonte principal: código em `Intranet/Api/` e `README.md` do Front-end
- Requisitos de origem: `comunicacao/DEM-007/demanda.md`
- Relatório de implementação: `comunicacao/DEM-007/entrega-desenvolvedor.md`
- Verificação do Gerente: conferências registradas em `comunicacao/DEM-007/status.md`
- Front-end de referência: `C:\Projetos\MeuCaixa\MeuCaixa.APP`

Esta documentação descreve a persistência atual da API. As regras de negócio, os endpoints e as telas permanecem os da DEM-005 e da DEM-006. A documentação histórica dessas demandas continua descrevendo o estado da época em que foram escritas. O local principal da troca de banco é esta pasta DEM-007.

## Resumo funcional

### Objetivo

Passar a persistência da API MeuCaixa de SQL Server LocalDB para PostgreSQL, mantendo o modelo, as regras de negócio, o .NET 10 e a criação automática do banco na subida.

### Problema tratado nesta etapa

A API gravava o banco `MeuCaixa` no LocalDB. A demanda pede que a configuração ativa aponte para PostgreSQL local, com o provider EF Core correspondente.

### Comportamento implementado

A API continua escutando em `http://localhost:5088`. Login, JWT, cadastros, títulos, crédito, dashboard, fluxo de caixa, relatórios e restauração da demonstração seguem o comportamento já documentado.

O que mudou para quem opera o sistema:

- A connection string ativa aponta para PostgreSQL em `localhost:5432`, banco `MeuCaixa`, usuário `postgres`.
- Na subida, a API ainda chama `EnsureCreated`. Se o banco PostgreSQL estiver acessível e ainda não existir, o schema é criado a partir do modelo atual.
- Se não houver usuários, a carga da demonstração é gravada. Se já houver usuários, a subida só completa previsões faltantes.
- O Administrador continua podendo restaurar a demonstração.
- O `README.md` do Front-end passou a listar PostgreSQL como pré-requisito.

Nesta máquina o PostgreSQL não está instalado. A conexão, a criação do schema e a carga da demonstração **não foram exercitadas**. Sem o servidor em `localhost:5432`, a API não consegue concluir a inicialização, porque `Program.cs` chama `InicializarAsync` antes de publicar os endpoints.

Os dados já gravados no LocalDB não foram migrados. Esse item está fora de escopo.

## Atores

| Ator | Relação com esta demanda |
|---|---|
| Operador da API / desenvolvedor local | Precisa de PostgreSQL acessível com a connection string configurada para subir a API |
| Usuário autenticado do MeuCaixa | Continua usando as mesmas telas e rotas; a troca de banco não altera o contrato HTTP |
| Administrador | Continua restaurando a demonstração; a restauração grava no banco configurado |
| Front-end Angular | Consome a API em `http://localhost:5088`; o README passou a citar PostgreSQL |

Credenciais de demonstração da aplicação, inalteradas:

- Administrador: `admin` / `admin123`
- Operador: `operador` / `operador123`

Credenciais locais do banco, conforme a demanda e o código:

- Usuário: `postgres`
- Senha: `postgres`
- Banco: `MeuCaixa`

## Contexto de utilização

1. Disponibilizar PostgreSQL em `localhost:5432` com banco `MeuCaixa` (ou deixar o `EnsureCreated` criar o schema, quando o servidor aceitar a criação).
2. Subir a API na porta `5088`.
3. Na primeira subida com banco vazio, a carga da demonstração é gravada.
4. Subir o Front-end e autenticar com as credenciais de demonstração.
5. Operar cadastros, títulos e consultas como nas demandas anteriores.

Enquanto o PostgreSQL local não estiver disponível, os passos 2 a 5 não podem ser comprovados nesta máquina.

## Fluxo principal

### Subida da API com PostgreSQL disponível

1. A API lê a connection string `MeuCaixa` em `appsettings.json`.
2. O `DbContext` é configurado com `UseNpgsql`.
3. `DemonstracaoService.InicializarAsync` chama `EnsureCreatedAsync`.
4. Se não houver usuários, `CargaInicial.Aplicar` grava a massa da demonstração.
5. `GarantirPrevistos` completa previsões faltantes.
6. A API publica os controllers em `http://localhost:5088`.

Este fluxo está no código. A execução contra PostgreSQL não foi observada nesta demanda.

### Uso após a subida

O consumidor HTTP autentica e opera o domínio como na DEM-005 e na DEM-006. A troca de provider não altera rotas, payloads nem regras de título, crédito ou liquidação.

## Fluxos alternativos

### Connection string ausente

Se `GetConnectionString("MeuCaixa")` não devolver valor, `ServicesExtensao` e `MeuCaixaContexto.OnConfiguring` usam o fallback:

`Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres`

`appsettings.Development.json` não redefine a connection string. Em Development vale a string de `appsettings.json`.

### Banco já populado

Se `Usuarios` já tiver registros, a subida não reaplica a carga. Apenas `GarantirPrevistos` é executado.

### Restauração da demonstração

`POST /api/Demonstracao/restaurar` continua restrito ao Administrador. `CargaInicial.Limpar` remove as tabelas na ordem de dependência e `CargaInicial.Aplicar` regrava a massa. A persistência passa a ser o PostgreSQL configurado.

## Fluxo de erro

### PostgreSQL indisponível

O código não trata a ausência do servidor com mensagem de negócio própria. `InicializarAsync` ocorre na subida, antes do pipeline HTTP. Sem conexão, a inicialização falha e a API não chega a atender login nem Swagger.

Essa falha é o comportamento esperado do código atual. Ela **não foi reproduzida** nesta documentação: o Gerente registrou que a API não foi iniciada e que a porta 5088 permaneceu livre.

### Falha depois que a API já está no ar

Exceções de persistência em requisições seguem `ErrorHandlerMiddleware`: erro que não é `MeuCaixaException` devolve HTTP 500 e `JsonResponse` com a mensagem da exceção interna, quando houver.

## Regras de negócio

A DEM-007 não altera regras de negócio. Permanecem as regras da DEM-005 e da DEM-006, inclusive crédito, liquidação, status de título e autorização administrativa.

Regras de persistência observadas no código atual:

1. O banco lógico continua se chamando `MeuCaixa`.
2. O schema continua sendo criado por `EnsureCreated`, sem migrations.
3. A carga inicial só ocorre quando não há usuários.
4. A restauração substitui a massa inteira.
5. Identificadores continuam strings; o modelo EF não ganhou tipos específicos de PostgreSQL.
6. Login e e-mail de usuário continuam com índice único.
7. Valores monetários continuam com precisão 18,2.

## Campos e informações utilizados

| Item | Valor atual |
|---|---|
| Host | `localhost` |
| Porta | `5432` |
| Database | `MeuCaixa` |
| Username | `postgres` |
| Password | `postgres` |
| Provider | Npgsql / EF Core |
| URL da API | `http://localhost:5088` |

## Validações

Não há validação nova de connection string, usuário ou senha do banco. A API usa o valor configurado ou o fallback local.

A demanda pede connection string com usuário `postgres` e senha `postgres`. O código atual contém exatamente essa string nos três pontos: `appsettings.json`, fallback de `ServicesExtensao` e fallback de `MeuCaixaContexto`.

## Mensagens

A troca de banco não introduziu mensagens novas de tela ou de API. Mensagens de login, crédito, liquidação e restauração permanecem as já documentadas.

## Resultados esperados

| Resultado | Situação nesta documentação |
|---|---|
| Configuração ativa em PostgreSQL | Comprovado no código |
| Provider SQL Server removido do projeto | Comprovado nos `.cs`, `.csproj` e `.json` da API |
| Compilação sem erro | Conferido pelo Gerente; este analista não reexecutou o build |
| API sobe e cria o banco PostgreSQL | Não comprovado; PostgreSQL ausente nesta máquina |
| Carga da demonstração no PostgreSQL | Não comprovado |
| Front-end autentica contra a API com o novo banco | Não comprovado nesta demanda |
| DAF.Api sem alteração | Conferido pelo Gerente; working tree Git do DAF está limpa e o último commit é de 2026-12-16 |

## Persistência na visão do consumidor

- A API depende de PostgreSQL para iniciar.
- Cadastros, títulos, liquidações e movimentações passam a persistir no PostgreSQL configurado, quando o servidor estiver disponível.
- Reiniciar a API não recria a massa se já houver usuários.
- Restaurar demonstração substitui a massa no banco atual.
- O LocalDB deixa de ser o destino da connection string ativa.
- Dados antigos do LocalDB não são copiados automaticamente.

## Rastreabilidade dos critérios de aceite

| Critério | Classificação | Evidência |
|---|---|---|
| 1. Não resta `UseSqlServer` nem o pacote `Microsoft.EntityFrameworkCore.SqlServer` no projeto | Implementado | Busca nos `.cs`, `.csproj` e `.json` da API sem ocorrência; `MeuCaixa.Infra.csproj` referencia `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.0 |
| 2. A connection string ativa aponta para PostgreSQL | Implementado | `appsettings.json` e os dois fallbacks usam `Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres` |
| 3. `dotnet build` da solution conclui sem erro | Implementado segundo o Gerente | `status.md`: build com êxito e 0 erros. Este analista não reexecutou o comando |
| 4. `C:\Repositório\DAF.Api` permanece sem alteração | Conferido pelo Gerente | Working tree Git limpa; último commit em 2026-12-16 |

Requisitos adicionais da demanda:

| Requisito | Classificação | Evidência |
|---|---|---|
| Alterar somente MeuCaixa.API, com ressalva do README | Implementado com observação | Código da API e `README.md` do APP; o working tree do APP contém outras alterações anteriores da DEM-006 |
| Manter .NET 10 e o modelo atual | Implementado | Projetos em `net10.0`; `OnModelCreating` permanece o mesmo no diff da DEM-007 |
| `UseNpgsql` nos dois pontos de configuração | Implementado | `MeuCaixaContexto.cs` e `ServicesExtensao.cs` |
| Manter `EnsureCreated` e a carga da demonstração | Implementado no código | `DemonstracaoService.InicializarAsync` inalterado |
| Não deixar processo na porta 5088 | Conferido pelo Gerente | API não foi iniciada |
| Não instalar PostgreSQL; registrar pendência se inacessível | Observado | Gerente: porta 5432 sem listener; conexão não testada |
| Não migrar dados do LocalDB | Fora de escopo, respeitado | Nenhum script de migração de dados |

## Divergências, limitações e itens parciais

### Implementado com observação

- O README do Front-end lista `PostgreSQL` sem host, porta, banco ou usuário. A demanda autorizava atualizar texto que citasse LocalDB.
- A senha local `postgres` está em `appsettings.json`, conforme a connection string pedida. É credencial de desenvolvimento local.
- A documentação histórica da DEM-005 e da DEM-006 ainda cita SQL Server LocalDB. Por orientação desta etapa, esses arquivos não foram reescritos.

### Não comprovado em execução

- Conexão com PostgreSQL.
- `EnsureCreated` contra PostgreSQL.
- Carga e restauração da demonstração no PostgreSQL.
- Login e telas do Front-end depois da troca de banco.

### Fora de escopo, permanece pendente de ambiente ou de demanda futura

- Servidor PostgreSQL local em `localhost:5432`.
- Migração dos dados já gravados no LocalDB.
- Publicação da API.

### Observação de working tree

O repositório da API tem um único commit (`first commit`, 2026-12-28) ainda com LocalDB. Além dos quatro arquivos da DEM-007, o working tree contém alterações da DEM-006 em `IServices.cs`, `AutenticacaoService.cs`, `TituloService.cs` e `ViewModels.cs`. Essas alterações não fazem parte da troca de banco.

## Pendências

- Disponibilizar PostgreSQL local com a connection string configurada e então validar subida, `EnsureCreated`, carga e login.
- Decidir se a documentação histórica da DEM-005 e da DEM-006 deve receber nota apontando a persistência atual em PostgreSQL.
- Dados do LocalDB continuam sem migração.
