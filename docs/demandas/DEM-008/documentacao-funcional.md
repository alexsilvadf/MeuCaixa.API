# Documentação funcional — DEM-008

## Identificação

- Demanda: DEM-008
- Nome: Correção da publicação da MeuCaixa.API no Render
- Projeto: MeuCaixa / MeuCaixa.API
- Caminho: `C:\Projetos\MeuCaixa\MeuCaixa.API`
- Data da documentação: 2026-12-29
- Fonte principal: código atual em `Dockerfile`, `.dockerignore`, `Program.cs`, `ConnectionStringResolver.cs`, `ServicesExtensao.cs` e `MeuCaixaContexto.cs`
- Requisitos de origem: `comunicacao/DEM-008/demanda.md`
- Relatório de implementação: `comunicacao/DEM-008/entrega-desenvolvedor.md`
- Verificação do Gerente: conferências registradas em `comunicacao/DEM-008/status.md`
- Repositório publicado: `https://github.com/alexsilvadf/MeuCaixa.API`

Esta documentação descreve a preparação da API para o serviço Docker do Render. Regras de negócio, endpoints e telas permanecem os das demandas anteriores. O Render **não** publicou esta correção: as alterações estão só no working tree local, e o commit visível no GitHub continua sem `Dockerfile`.

## Resumo funcional

### Objetivo

Fazer o build Docker do Render encontrar um `Dockerfile` na raiz do repositório e permitir que a API suba como serviço web, escutando a porta informada pelo ambiente e lendo a connection string e a origem do Front-end por variável.

### Problema tratado nesta etapa

O serviço no Render está configurado como Docker. O commit publicado `77f3071` não contém `Dockerfile`. O build falhou com:

```text
failed to solve: failed to read dockerfile: open Dockerfile: no such file or directory
```

A API local também escutava só `http://localhost:5088`, lia a connection string apenas de `appsettings.json` e aceitava CORS somente nas origens locais do Front-end.

### Comportamento implementado

No working tree atual:

- Existe `Dockerfile` na raiz de `MeuCaixa.API`. O arquivo publica `MeuCaixa.Service` com imagens oficiais .NET 10.
- Existe `.dockerignore`, que deixa de enviar `bin`, `obj`, `docs`, `Teste` e arquivos locais para o contexto do build.
- Se a variável `PORT` existir, `Program.cs` chama `UseUrls` e a API escuta `http://0.0.0.0:{PORT}`.
- Sem `PORT`, o código não altera as URLs. No desenvolvimento local, `launchSettings.json` continua usando `http://localhost:5088`.
- A connection string pode vir de `ConnectionStrings__MeuCaixa` ou de `DATABASE_URL`. URLs `postgres://` ou `postgresql://` são convertidas para o formato Npgsql.
- A connection string local permanece em `appsettings.json`. Nenhuma senha de produção foi gravada no repositório.
- CORS continua aceitando o Front-end local. Se `FRONTEND_ORIGIN` estiver definida, essa origem também entra na política.
- `InicializarAsync` continua criando o banco e a carga de demonstração na subida.

O que **não** ocorreu nesta demanda:

- A imagem Docker não foi gerada. O comando `docker` não está disponível nesta máquina.
- A API não foi iniciada com `PORT`.
- Não houve commit nem push.
- O Render continua vendo o commit `77f3071` sem `Dockerfile`.
- O banco PostgreSQL no Render não foi criado. Isso está fora de escopo.
- O Front-end não foi publicado. Isso está fora de escopo.

## Atores

| Ator | Relação com esta demanda |
|---|---|
| Operador da API / desenvolvedor local | Continua subindo a API em `http://localhost:5088` sem definir `PORT` |
| Serviço web do Render | Precisa encontrar o `Dockerfile` na raiz depois do push; injeta `PORT` e, se configuradas, as variáveis de banco e de origem |
| Front-end local | Continua nas origens `localhost:4200` e `127.0.0.1:4200` |
| Front-end publicado | Só será aceito pelo CORS se `FRONTEND_ORIGIN` estiver definida no ambiente da API |
| Usuário autenticado do MeuCaixa | Continua usando as mesmas rotas e regras; esta demanda não altera o contrato HTTP de negócio |
| Administrador | Continua restaurando a demonstração no banco configurado |

Credenciais de demonstração da aplicação, inalteradas:

- Administrador: `admin` / `admin123`
- Operador: `operador` / `operador123`

Credenciais locais do banco, mantidas para desenvolvimento:

- Usuário: `postgres`
- Senha: `postgres`
- Banco: `MeuCaixa`

## Contexto de utilização

### Desenvolvimento local, comportamento preservado

1. Subir a API sem `PORT`.
2. A API usa `http://localhost:5088`.
3. A connection string vem de `appsettings.json`, salvo se uma variável de ambiente estiver definida.
4. O Front-end local em `http://localhost:4200` continua autorizado pelo CORS.

### Publicação no Render, ainda não realizada

1. Commit e push das alterações para `https://github.com/alexsilvadf/MeuCaixa.API`. Sem esse passo, o Render continua no commit `77f3071`.
2. O serviço Docker do Render precisa encontrar o `Dockerfile` na raiz.
3. No ambiente do serviço, informar `ConnectionStrings__MeuCaixa` ou `DATABASE_URL`.
4. Se o Front-end publicado for usado, informar `FRONTEND_ORIGIN` com a origem pública desse Front-end.
5. O Render injeta `PORT`. A API deve escutar `0.0.0.0` nessa porta.
6. Na subida, `InicializarAsync` tenta criar o schema e a carga no PostgreSQL configurado.

Os passos 1 a 6 **não foram executados** nesta demanda. Criar o banco no Render está fora de escopo.

## Fluxo principal

### Build Docker previsto pelo `Dockerfile`

1. O estágio `build` usa `mcr.microsoft.com/dotnet/sdk:10.0`.
2. Copia os `.csproj` de Core, Infra, Application e Service e executa `dotnet restore` de `MeuCaixa.Service`.
3. Copia `Intranet/Api/` e publica `MeuCaixa.Service` em Release para `/app/publish`.
4. O estágio `final` usa `mcr.microsoft.com/dotnet/aspnet:10.0`.
5. Copia a publicação, define `ASPNETCORE_ENVIRONMENT=Production` e inicia `dotnet MeuCaixa.Service.dll`.

Este fluxo está no arquivo. A imagem **não foi construída** nesta máquina.

### Subida com `PORT`

1. `Program.cs` lê `PORT`.
2. Se o valor não estiver vazio, a API chama `UseUrls("http://0.0.0.0:{PORT}")`.
3. Os serviços, JWT, Swagger, CORS e controllers são registrados.
4. `InicializarAsync` cria o banco se necessário e aplica a carga quando não há usuários.
5. Em Production, Swagger não é publicado.
6. A API executa `app.Run()` na porta definida.

Este fluxo está no código. A subida com `PORT` **não foi observada** em execução.

### Subida local sem `PORT`

1. `PORT` está ausente ou em branco.
2. `Program.cs` não chama `UseUrls`.
3. O perfil `MeuCaixa.Service` de `launchSettings.json` mantém `http://localhost:5088`.
4. CORS aceita as três origens locais. `FRONTEND_ORIGIN` só entra se estiver definida.

## Fluxos alternativos

### Connection string por ambiente

`ConnectionStringResolver.Resolver` usa o primeiro valor não vazio nesta ordem:

1. Variável de ambiente `ConnectionStrings__MeuCaixa`
2. Variável de ambiente `DATABASE_URL`
3. `ConnectionStrings:MeuCaixa` da configuration, em desenvolvimento o `appsettings.json`
4. Fallback local `Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres`

Se o valor começar com `postgres://` ou `postgresql://`, o resolvedor converte para `Host`, `Port`, `Database`, `Username`, `Password` e, quando informado, `sslmode`.

### CORS com Front-end publicado

1. A política `AllowFrontend` começa com as origens locais.
2. `FRONTEND_ORIGIN` é lida da variável de ambiente ou da configuration.
3. Se o valor não estiver vazio, a origem é aparada, a barra final é removida e a origem entra na lista.
4. Origens repetidas são descartadas sem diferenciar maiúsculas e minúsculas.

A demanda pede uma origem configurável. O código aceita um único valor em `FRONTEND_ORIGIN`, não uma lista separada por vírgula.

### Banco já populado

Se `Usuarios` já tiver registros, a subida não reaplica a carga. Apenas `GarantirPrevistos` é executado. Esse comportamento é o mesmo da DEM-007.

## Fluxo de erro

### `Dockerfile` ausente no commit publicado

O Render ainda clona o commit `77f3071`. Nesse commit não há `Dockerfile`. O erro original permanece enquanto as alterações não forem commitadas e enviadas.

### Docker indisponível nesta máquina

O Gerente e o desenvolvedor registraram que `docker` não é reconhecido. Nesta conferência o comando também não foi encontrado. Sem Docker, o build da imagem não pode ser comprovado localmente.

### PostgreSQL inacessível na subida

`Program.cs` chama `InicializarAsync` antes de publicar os endpoints. Sem banco acessível, a inicialização falha e a API não chega a atender login. No Render, isso ocorre se a connection string de produção não estiver configurada ou se o banco ainda não existir. A criação do banco no Render está fora de escopo. Essa falha **não foi reproduzida** nesta documentação: a API não foi iniciada.

### `PORT` inválida

O código não valida se `PORT` é numérica. O valor é interpolado em `http://0.0.0.0:{PORT}`. Uma porta inválida falharia na subida do host. Esse caso não foi exercitado.

### URL PostgreSQL malformada

Se `DATABASE_URL` ou `ConnectionStrings__MeuCaixa` começar com `postgres://` ou `postgresql://` e não for uma URI válida, `ConverterUrlPostgres` lança exceção na resolução da connection string, ainda na configuração do `DbContext`. Não há mensagem de negócio própria para esse caso.

## Regras de negócio

A DEM-008 não altera regras de negócio. Permanecem as regras da DEM-005, da DEM-006 e da DEM-007, inclusive crédito, liquidação, status de título e autorização administrativa.

Regras de publicação e configuração observadas no código atual:

1. O `Dockerfile` da raiz é o artefato esperado pelo build Docker do Render.
2. A imagem publica somente `MeuCaixa.Service`.
3. Com `PORT`, a escuta é HTTP em todas as interfaces, na porta informada.
4. Sem `PORT`, o desenvolvimento local permanece em `5088` pelo `launchSettings.json`.
5. A senha de produção não entra no repositório; o ambiente deve fornecê-la.
6. A connection string local de desenvolvimento permanece em `appsettings.json`.
7. CORS local permanece. A origem publicada entra só quando `FRONTEND_ORIGIN` está definida.
8. Na subida, o schema continua sendo criado por `EnsureCreated`, sem migrations.
9. Em Production, definido pelo `Dockerfile`, o Swagger não é publicado.

## Campos e informações utilizados

| Item | Valor atual |
|---|---|
| Projeto publicado | `Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj` |
| TargetFramework | `net10.0` |
| Imagem de build | `mcr.microsoft.com/dotnet/sdk:10.0` |
| Imagem de runtime | `mcr.microsoft.com/dotnet/aspnet:10.0` |
| Entrypoint | `dotnet MeuCaixa.Service.dll` |
| Ambiente na imagem | `ASPNETCORE_ENVIRONMENT=Production` |
| Porta documentada no `Dockerfile` | `EXPOSE 8080` |
| Porta efetiva no Render | valor de `PORT`, escuta `0.0.0.0` |
| Porta local sem `PORT` | `5088` |
| Variável de conexão preferencial | `ConnectionStrings__MeuCaixa` |
| Variável alternativa de conexão | `DATABASE_URL` |
| Connection string local | `Host=localhost;Port=5432;Database=MeuCaixa;Username=postgres;Password=postgres` |
| Origem extra de CORS | `FRONTEND_ORIGIN` |
| Origens locais de CORS | `http://localhost:4200`, `https://localhost:4200`, `http://127.0.0.1:4200` |

## Validações

- `PORT` só é usada quando não está em branco. Não há validação de faixa ou de tipo numérico.
- `FRONTEND_ORIGIN` só é adicionada quando não está em branco. O código apara espaços e remove barra final. Não valida se o valor é uma URL absoluta.
- A connection string de ambiente só é usada quando não está em branco.
- A conversão de URL PostgreSQL reconhece apenas os prefixos `postgres://` e `postgresql://`.
- Na conversão, somente o parâmetro de query `sslmode` é aplicado. Outros parâmetros da URL são ignorados.
- Valores de `sslmode` reconhecidos: `disable`, `allow`, `prefer`, `require`, `verify-ca`, `verify-full`. Valor desconhecido mantém o `SslMode` já presente no builder.
- Não há validação nova de usuário, senha ou host do banco além do uso do valor resolvido.

## Mensagens

A DEM-008 não introduziu mensagens novas de tela ou de API. O erro original do Render (`open Dockerfile: no such file or directory`) descreve o commit ainda publicado, não o working tree atual.

Falhas de banco na subida continuam sem mensagem de negócio própria, porque `InicializarAsync` ocorre antes do pipeline HTTP.

## Resultados esperados

| Resultado | Situação nesta documentação |
|---|---|
| `Dockerfile` na raiz de `MeuCaixa.API` | Comprovado no working tree. Ausente no commit `77f3071` |
| `Dockerfile` publica `MeuCaixa.Service` | Comprovado no arquivo. Imagem não gerada |
| Com `PORT`, a API escuta `0.0.0.0` | Comprovado no código. Subida com `PORT` não executada |
| Sem `PORT`, desenvolvimento local em `5088` | Comprovado em `launchSettings.json` e na ausência de `UseUrls` quando `PORT` falta |
| Connection string por ambiente | Comprovado no código |
| Conversão de `postgres://` e `postgresql://` | Comprovado no código. Conversão não exercitada em execução |
| Senha de produção fora do repositório | Comprovado: `appsettings.json` mantém só a senha local de desenvolvimento |
| CORS local mantido e `FRONTEND_ORIGIN` aceita | Comprovado no código |
| `dotnet build` sem erro | Conferido pelo Gerente; este analista não reexecutou o build |
| DAF.Api sem alteração | Conferido: working tree limpa; último commit em 2026-12-16 |
| Imagem Docker gerada | Não comprovado; Docker ausente nesta máquina |
| API publicada no Render | Não ocorreu. Sem commit e push, o Render continua no commit sem `Dockerfile` |
| Banco PostgreSQL no Render | Fora de escopo; não criado nesta demanda |
| Front-end publicado | Fora de escopo |

## Persistência e publicação na visão do operador

- Localmente, a API continua dependendo de PostgreSQL em `localhost:5432`, salvo variáveis de ambiente.
- No Render, a API dependerá da connection string de ambiente e de um PostgreSQL acessível. Esse banco ainda não faz parte desta entrega.
- Reiniciar a API não recria a massa se já houver usuários.
- Restaurar demonstração substitui a massa no banco atual.
- O Swagger local continua disponível em Development. Na imagem, o ambiente é Production e o Swagger não sobe.
- O Front-end local ainda aponta para `http://localhost:5088`. Publicar o Front-end está fora de escopo.

## Rastreabilidade dos critérios de aceite

| Critério | Classificação | Evidência |
|---|---|---|
| 1. Existe `Dockerfile` na raiz de `MeuCaixa.API` | Implementado no working tree | Arquivo `C:\Projetos\MeuCaixa\MeuCaixa.API\Dockerfile`. `git ls-tree HEAD` não lista o arquivo |
| 2. O `Dockerfile` publica `MeuCaixa.Service` | Implementado no arquivo | `dotnet publish Intranet/Api/MeuCaixa.Service/MeuCaixa.Service.csproj` e `ENTRYPOINT ["dotnet", "MeuCaixa.Service.dll"]` |
| 3. Com `PORT` definido, a API escuta essa porta em `0.0.0.0` | Implementado no código; não exercitado | `Program.cs` linhas 8 a 12: `UseUrls($"http://0.0.0.0:{port}")` |
| 4. A connection string de produção pode ser informada por ambiente | Implementado no código | `ConnectionStringResolver` lê `ConnectionStrings__MeuCaixa` e `DATABASE_URL` |
| 5. `dotnet build` conclui sem erro | Implementado segundo o Gerente | `status.md`: build com êxito e 0 erros. Este analista não reexecutou o comando |
| 6. `C:\Repositório\DAF.Api` permanece sem alteração | Conferido | Working tree Git limpa; último commit em 2026-12-16 |

Requisitos adicionais da demanda:

| Requisito | Classificação | Evidência |
|---|---|---|
| Alterar somente `MeuCaixa.API` | Implementado no working tree da API | Arquivos novos e modificados estão nesse repositório |
| Não alterar `C:\Repositório\DAF.Api` | Conferido | Git do DAF limpo |
| Criar `.dockerignore` para `bin`, `obj` e arquivos locais | Implementado | `.dockerignore` exclui `bin`, `obj`, `.vs`, `.vscode`, `docs`, `Teste` e outros |
| Imagem com SDK/runtime .NET 10 | Implementado no arquivo | `sdk:10.0` e `aspnet:10.0` |
| Sem `PORT`, manter 5088 no desenvolvimento local | Implementado | `launchSettings.json` inalterado; `UseUrls` só ocorre com `PORT` |
| Converter `DATABASE_URL` `postgres://` ou `postgresql://` | Implementado no código | `EhUrlPostgres` e `ConverterUrlPostgres` |
| Não gravar senha de produção no repositório | Implementado | Só a senha local `postgres` permanece em `appsettings.json` e no fallback |
| Manter a connection string local | Implementado | `appsettings.json` inalterado |
| CORS local e origem configurável | Implementado | Origens locais mantidas; `FRONTEND_ORIGIN` é acrescentada |
| Compilar a API | Conferido pelo Gerente | `status.md` |
| Não fazer commit nem push | Observado | `git status`: três arquivos modificados e três não rastreados; `master` alinhada a `origin/master` em `77f3071` |
| Não deixar a API ocupando a porta 5088 | Conferido nesta documentação | Nenhum listener na porta 5088 |

## Divergências, limitações e itens parciais

### Implementado com observação

- O `Dockerfile` declara `EXPOSE 8080`. A porta efetiva no Render vem de `PORT` e de `UseUrls`. `EXPOSE` documenta a porta; o processo escuta o valor de `PORT`.
- Sem `PORT`, o código não força `5088`. A porta 5088 vale no perfil local de `launchSettings.json`. Dentro da imagem, sem `PORT`, o runtime ASP.NET da imagem oficial pode usar a porta padrão do próprio container. O Render injeta `PORT`; esse cenário de imagem sem `PORT` não foi exercitado.
- `FRONTEND_ORIGIN` aceita um único valor. Uma lista de origens publicadas exigiria outro formato.
- A conversão de URL aplica só `sslmode`. Parâmetros extras da URL do provedor são ignorados.
- A chave JWT continua em `appsettings.json`. A demanda não pediu variável de ambiente para JWT. Em Production, a API usará essa chave se o ambiente não a sobrescrever por configuration.
- A demanda registra o commit `77f3071f39ae2910bed9482f22a534efd699c12e`. O HEAD local e `origin/master` conferidos nesta documentação são `77f3071f33ae2910bed9482f22a534efd699c12c`. O prefixo curto `77f3071` coincide; o hash completo da demanda não coincide com o repositório atual.
- O `.dockerignore` exclui `docs` e `**/*.md`. A documentação desta demanda não entra na imagem.

### Não comprovado em execução

- Build da imagem Docker.
- Subida do container.
- Escuta efetiva em `0.0.0.0` com `PORT`.
- Conversão real de `DATABASE_URL`.
- CORS com `FRONTEND_ORIGIN`.
- `InicializarAsync` contra um PostgreSQL do Render.
- Qualquer deploy bem-sucedido no Render.

### Fora de escopo, permanece pendente de ambiente ou de demanda futura

- Commit e push, salvo pedido posterior do usuário.
- Criar o banco PostgreSQL no Render.
- Publicar o Front-end.
- Configurar no serviço do Render as variáveis `ConnectionStrings__MeuCaixa` ou `DATABASE_URL` e, se necessário, `FRONTEND_ORIGIN`.

### Observação de working tree

O repositório da API está em `master`, alinhado a `origin/master`, no commit `77f3071f33ae2910bed9482f22a534efd699c12c` (`integrando ao backend`, 2026-12-29). As alterações da DEM-008 ainda não foram commitadas:

- modificados: `Program.cs`, `ServicesExtensao.cs`, `MeuCaixaContexto.cs`
- não rastreados: `Dockerfile`, `.dockerignore`, `ConnectionStringResolver.cs`

## Pendências

- Commit e push para o Render deixar de ver o commit sem `Dockerfile`.
- Gerar a imagem em um ambiente com Docker instalado.
- No serviço do Render, configurar a connection string de produção e, se o Front-end publicado for usado, `FRONTEND_ORIGIN`.
- Criar o banco PostgreSQL no Render permanece fora de escopo.
- Publicar o Front-end permanece fora de escopo.
- Confirmar o hash completo do commit citado na demanda, porque o valor registrado não coincide com o HEAD atual.
- Validar subida com `PORT`, CORS publicado e `InicializarAsync` depois que o ambiente do Render existir.
