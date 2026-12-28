# Documentação funcional — DEM-005

## Identificação

- Demanda: DEM-005
- Nome: Backend MeuCaixa.API
- Projeto: MeuCaixa / MeuCaixa.API
- Caminho: `C:\Projetos\MeuCaixa\MeuCaixa.API`
- Data da documentação: 2026-12-28
- Fonte principal: código em `Intranet/Api/` e `Teste/`
- Requisitos de origem: `comunicacao/DEM-005/demanda.md`
- Relatório de implementação: `comunicacao/DEM-005/entrega-desenvolvedor.md`
- Verificação do Gerente: conferências registradas em `comunicacao/DEM-005/status.md`
- Front-end de referência, somente leitura: `C:\Projetos\MeuCaixa\MeuCaixa.APP`

Esta documentação descreve o comportamento implementado no Back-end. Itens pedidos e ausentes ou diferentes no código estão na seção de divergências.

## Resumo funcional

### Objetivo

Disponibilizar uma API REST em .NET 10 que persista e opere o mesmo domínio já demonstrado no Front-end da DEM-004: autenticação, cadastros, contas a receber, contas a pagar, crédito, fluxo de caixa, dashboard e relatórios.

### Problema tratado nesta etapa

Substituir a persistência local do Front-end por um Back-end com banco relacional, regras de negócio no servidor e autenticação JWT. A troca do mock Angular por HTTP ficou fora desta demanda.

### Comportamento implementado

A API escuta em `http://localhost:5088`. O login devolve um token JWT. As demais rotas exigem o cabeçalho `Authorization: Bearer`. Os dados ficam no SQL Server LocalDB, banco `MeuCaixa`. Na subida, se o banco ainda não existir, ele é criado; se não houver usuários, a carga da demonstração é gravada. O Administrador pode restaurar essa massa.

O Front-end Angular permanece com mock e `localStorage`. Esta API ainda não é consumida pela aplicação web.

## Atores

| Ator | Como o código o reconhece | O que pode fazer |
|---|---|---|
| Visitante | Sem token | Somente `POST /api/Autenticacao/autenticar` |
| Usuário autenticado | JWT válido | Cadastros financeiros, títulos, crédito, dashboard, fluxo de caixa e relatórios |
| Administrador | Claim `perfilNome` igual a `Administrador`, ou permissão `*` no token | Tudo o que o autenticado faz, mais CRUD de usuários e perfis, restauração da demonstração e autorização de venda acima do crédito |
| Operador | Perfil `Operador` da carga inicial | Rotas autenticadas, sem gestão de usuários/perfis e sem restauração |

Usuários inativos não autenticam. Perfil ausente ou inativo também impede o login.

Credenciais da carga inicial:

- Administrador: `admin` ou `admin@meucaixa.local` / `admin123` (Ana Administradora)
- Operador: `operador` ou `operador@meucaixa.local` / `operador123` (Carlos Operador)

As senhas são gravadas com hash PBKDF2. A API de login aceita usuário ou e-mail, sem diferenciar maiúsculas.

## Contexto de utilização

1. O cliente HTTP autentica com usuário ou e-mail e senha e recebe o token.
2. Com o token, consulta o dashboard do mês corrente.
3. Mantém cadastros e lança títulos.
4. Recebe ou paga, no total ou em parte, informando a conta financeira.
5. Consulta crédito do cliente, fluxo de caixa e relatórios.
6. O Administrador restaura a demonstração quando quiser voltar à massa original.

## Módulos e fluxos

### 1. Autenticação

**Endpoint:** `POST /api/Autenticacao/autenticar`  
**Acesso:** anônimo

O corpo aceita `identificador`, `usuario` ou `email`, além de `senha` e `manterConectado`. O serviço usa o primeiro identificador preenchido, nesta ordem: `identificador`, `usuario`, `email`.

**Fluxo principal**

1. O identificador e a senha são obrigatórios.
2. O sistema localiza usuário ativo cujo login ou e-mail coincide com o identificador.
3. A senha é conferida contra o hash armazenado.
4. O perfil precisa existir e estar Ativo.
5. A resposta devolve token, identificação do usuário, perfil, permissões e o indicador `manterConectado`.

**Validade do token**

- Sem `manterConectado`: 86400 segundos (1 dia)
- Com `manterConectado`: 604800 segundos (7 dias)

**Fluxos alternativos e erros**

- Identificador ou senha vazios: HTTP 400, “Informe o usuário ou e-mail e a senha.”
- Usuário inexistente, inativo ou senha incorreta: HTTP 401, “Usuário ou senha inválidos.”
- Perfil ausente ou inativo: HTTP 401, “Perfil de acesso inativo.”
- Rota autenticada sem token ou com token inválido: HTTP 401, resposta padrão do JWT Bearer.

As permissões do perfil entram no token e na resposta do login. Os endpoints de negócio, fora de usuários, perfis e restauração, exigem apenas JWT válido. O método `TemPermissao` existe e não é chamado pelos controllers.

### 2. Cadastro de clientes

**Controller:** `api/Clientes`

| Método | Rota | Resultado |
|---|---|---|
| GET | `/api/Clientes` | Lista ordenada por nome |
| GET | `/api/Clientes/{id}` | Cliente |
| GET | `/api/Clientes/{id}/credito` | Crédito calculado |
| GET | `/api/Clientes/{id}/titulos` | Títulos a receber do cliente |
| POST | `/api/Clientes` | Inclusão |
| PUT | `/api/Clientes/{id}` | Alteração |
| DELETE | `/api/Clientes/{id}` | Exclusão |

Campos: nome ou razão social, CPF/CNPJ, tipo de pessoa, telefone, WhatsApp, e-mail, CEP, endereço, número, complemento, bairro, cidade, estado, observações, situação, limite de crédito e prazo padrão em dias.

Nome e CPF/CNPJ são obrigatórios. Limite e prazo não podem ser negativos. Não há validação de dígitos ou máscara do documento. Cliente com título a receber vinculado não pode ser excluído.

O prazo padrão é gravado e devolvido no crédito. O vencimento do título não é preenchido a partir desse prazo.

### 3. Cadastro de fornecedores

**Controller:** `api/Fornecedores`

CRUD equivalente ao de clientes, com `GET /api/Fornecedores/{id}/titulos` para os títulos a pagar. Nome e CPF/CNPJ são obrigatórios. Fornecedor com título a pagar vinculado não pode ser excluído. O lançamento de conta a pagar exige que o fornecedor exista; a situação Inativo do fornecedor não é recusada nesse lançamento.

### 4. Contas financeiras

**Controller:** `api/ContasFinanceiras`

CRUD com saldo atual calculado na consulta: saldo inicial + entradas realizadas − saídas realizadas da conta.

O nome é obrigatório. Saldo inicial negativo é recusado. Conta com movimentação vinculada não pode ser excluída. A liquidação exige o identificador da conta; o serviço não confere se a conta existe nem se está Ativa.

### 5. Cadastros auxiliares

Controllers: `Categorias`, `CentrosCusto`, `FormasPagamento`, `FormasRecebimento`, `TiposDocumento`, `CondicoesPagamento`.

Cada um oferece listar, incluir (`POST`), alterar (`PUT {id}`) e excluir (`DELETE {id}`). Não há `GET {id}`.

Categorias têm tipo Receita, Despesa ou Ambos. Centros de custo têm código. Condições de pagamento têm quantidade de parcelas e intervalo em dias. Parcelas devem ser maiores que zero e o intervalo não pode ser negativo. O nome é obrigatório.

A exclusão remove o registro sem verificar se algum título ainda o referencia.

### 6. Usuários e perfis

**Controllers:** `api/Usuarios` e `api/Perfis`  
**Acesso:** JWT e perfil Administrador. Operador recebe HTTP 400, “Acesso restrito ao Administrador.”

Usuários: nome, usuário, e-mail, senha, perfil e situação. Na edição, senha em branco mantém o hash atual. Login e e-mail não podem repetir. O usuário `usr-admin` não pode ser excluído. A listagem não devolve senha nem hash.

Perfis: nome, descrição, situação e lista de permissões. Não é possível excluir perfil vinculado a usuário.

### 7. Contas a receber

**Controller:** `api/ContasReceber`

| Método | Rota | Resultado |
|---|---|---|
| GET | `/api/ContasReceber` | Lista ordenada por vencimento |
| GET | `/api/ContasReceber/{id}` | Título com liquidações, histórico e status calculado |
| GET | `/api/ContasReceber/pessoa/{pessoaId}` | Títulos do cliente |
| POST | `/api/ContasReceber` | Cadastro; pode gerar várias parcelas |
| PUT | `/api/ContasReceber/{id}` | Edição |
| DELETE | `/api/ContasReceber/{id}` | Exclusão |
| POST | `/api/ContasReceber/{id}/liquidar` | Recebimento total ou parcial |
| POST | `/api/ContasReceber/{id}/cancelar` | Cancelamento |
| POST | `/api/ContasReceber/{id}/parcelar` | Parcelamento manual |
| POST | `/api/ContasReceber/{id}/duplicar` | Duplicação |

Campos do título: cliente, descrição, número do documento, tipo de documento, emissão, vencimento, valor original, desconto, juros, multa, forma de recebimento, categoria, centro de custo, observações, condição de pagamento e `autorizacaoCredito`.

O valor total é calculado: `valor original − desconto + juros + multa`.

**Condição de pagamento no cadastro novo**

- Sem condição, ou condição com uma parcela e intervalo 0: um título, vencimento informado.
- Condição com uma parcela e intervalo maior que zero: um título, vencimento = data informada + intervalo.
- Condição com duas ou mais parcelas: um título por parcela. A primeira vence na data informada; as seguintes avançam o intervalo. Descrição e documento recebem sufixo `(i/n)` e `-i`.
- A edição não reaplica a condição nem desloca o vencimento por essa regra.
- No parcelamento, desconto, juros e multa do formulário não são rateados: cada parcela nasce com esses campos zerados e com `valorOriginal` igual à fração do valor total. A última parcela absorve o arredondamento.

**Status**

O status não é gravado. É calculado na consulta, nesta ordem:

1. Cancelado, se `cancelado` for verdadeiro
2. Recebido, se o saldo em aberto for menor ou igual a zero
3. Vencido, se a data de vencimento for anterior à data atual
4. Parcialmente recebido, se houver liquidação e ainda houver saldo
5. Pendente, nos demais casos

Um título parcialmente recebido e já vencido aparece como Vencido.

**Recebimento**

O corpo informa data, valor, desconto, juros, multa, conta financeira, forma e observações. Desconto, juros e multa da liquidação somam-se aos do título e o total é recalculado. O valor não pode superar o saldo após esse ajuste. Cada liquidação gera movimentação realizada de entrada e atualiza a previsão pelo saldo restante.

A conferência do Gerente registrou o recebimento parcial de `cr-05`: saldo de 1280,00 para 1000,00, status `Parcialmente recebido`. Recebimento acima do saldo devolveu HTTP 400.

**Venda a prazo**

O cadastro e a edição de conta a receber validam o crédito. Se o valor total ultrapassar o disponível, a gravação é recusada, salvo quando `autorizacaoCredito` for verdadeiro e o usuário do token for Administrador. Cliente inativo não recebe venda a prazo. A duplicação revalida o crédito e não aceita autorização.

A conferência do Gerente registrou venda de R$ 5.000,00 para `cli-10` com HTTP 400 e cliente inativo `cli-15` com HTTP 400.

### 8. Contas a pagar

**Controller:** `api/ContasPagar`

As mesmas operações de contas a receber, com fornecedor no lugar do cliente e forma de pagamento no lugar da forma de recebimento. Status: Pendente, Parcialmente pago, Pago, Vencido e Cancelado.

Pagamento total ou parcial gera saída realizada e atualiza o saldo da conta. Não há validação de crédito de fornecedor.

### 9. Crédito do cliente

**Endpoints:** `GET /api/Credito/{clienteId}` e `GET /api/Clientes/{id}/credito`

- Utilizado: soma do saldo em aberto dos títulos a receber não cancelados do cliente
- Disponível: limite − utilizado
- Situação:
  - Inadimplente, se existir título a receber com status Vencido
  - Bloqueado, se o disponível for menor ou igual a zero
  - Atenção, se o utilizado for pelo menos 80% do limite
  - Regular, nos demais casos

A venda a prazo é bloqueada pela comparação valor × disponível, não pelo rótulo da situação. Cliente Inadimplente ainda pode ter disponível positivo.

Na carga inicial, `cli-10` (Pedro Almeida) tem limite R$ 1.200,00 e o título vencido `cr-04` de R$ 640,00, o que deixa disponível R$ 560,00. Boutique Elegance (`cli-13`) tem limite R$ 3.000,00 e título `cr-13` de R$ 2.760,00, situação Atenção pela regra dos 80%.

### 10. Dashboard

**Endpoint:** `GET /api/Dashboard?inicio=&fim=`

Sem datas, o período é o mês corrente.

| Indicador | Cálculo no código |
|---|---|
| Saldo disponível | Soma do saldo atual das contas financeiras Ativas |
| Contas a receber do dia | Soma do saldo em aberto dos títulos a receber em aberto com vencimento hoje |
| Contas a pagar do dia | Soma do saldo em aberto dos títulos a pagar em aberto com vencimento hoje |
| Vencidas a receber | Soma do saldo dos títulos a receber com status Vencido |
| Vencidas a pagar | Soma do saldo dos títulos a pagar com status Vencido |
| Recebimentos do período | Entradas realizadas com data no período |
| Pagamentos do período | Saídas realizadas com data no período |
| Saldo projetado | Saldo disponível + receber em aberto com vencimento no período − pagar em aberto com vencimento no período |

A resposta também traz séries de receitas e despesas por mês, evolução do fluxo, distribuição de títulos por status, títulos a receber e a pagar do dia, até 8 próximos vencimentos, até 6 últimos recebimentos e até 6 últimos pagamentos.

A conferência do Gerente, após restauração, registrou saldo disponível 50000,00.

### 11. Fluxo de caixa

**Endpoint:** `GET /api/FluxoCaixa?visao=mensal&referencia=&inicio=&fim=`

Visões: `diario`, `semanal`, `mensal` (padrão) e `periodo`. A semana começa na segunda-feira.

- Saldo inicial = soma dos saldos iniciais de todas as contas + realizado anterior ao período
- Saldo final = saldo inicial + entradas realizadas − saídas realizadas
- Previstos = saldo em aberto dos títulos em aberto com vencimento no período
- Saldo projetado = saldo final + recebimentos previstos − pagamentos previstos

Ao consultar, a API grava movimentações previstas faltantes para títulos em aberto. Essa consulta pode alterar o banco.

### 12. Relatórios

**Endpoint:** `GET /api/Relatorios/{id}` com filtros de query: `inicio`, `fim`, `clienteId`, `fornecedorId`, `status`, `categoriaId`, `centroCustoId`, `contaFinanceiraId`, `formaId`.

Sem datas, o período padrão vai de um ano antes até um ano depois da data atual.

| Id | Relatório |
|---|---|
| `receber` | Contas a receber |
| `pagar` | Contas a pagar |
| `vencidos` | Títulos vencidos |
| `recebidos` | Títulos recebidos |
| `pagos` | Títulos pagos |
| `fluxo` | Fluxo de caixa |
| `extrato` | Extrato financeiro |
| `credito` | Posição de crédito dos clientes |
| `inadimplencia` | Inadimplência por cliente |
| `categorias` | Receitas e despesas por categoria |
| `contas` | Movimentações por conta financeira |

A API devolve título, colunas, linhas, totais e, em inadimplência e movimentações por conta, subtotais. Exportação Excel, PDF e impressão não existem neste Back-end.

Identificador desconhecido: HTTP 400, “Relatório não encontrado.”

A conferência do Gerente registrou os 11 relatórios com HTTP 200 e o relatório `receber` com 20 linhas.

### 13. Restaurar demonstração

**Endpoint:** `POST /api/Demonstracao/restaurar`

Somente Administrador. A operação apaga a massa atual, recria a carga a partir da data do sistema e gera as previsões faltantes. Operador recebe HTTP 400, “Somente o Administrador pode restaurar a demonstração.”

A conferência do Gerente registrou restauração pelo Operador com HTTP 400, restauração pelo Administrador com HTTP 200 e `cr-05` de volta a 1280,00.

## Regras de negócio identificadas no código

| Nº | Regra | Como o código aplica |
|---|---|---|
| 1 | Todo lançamento financeiro possui identificação única | Títulos, liquidações, históricos e movimentações novos recebem GUID. A carga inicial usa ids fixos (`cr-01`, `cp-01`, `mov-01`) |
| 2 | Um título pode ser parcelado | No cadastro novo, condição com 2 ou mais parcelas gera vários títulos. No detalhe, parcelar substitui um título em aberto e sem liquidação por N parcelas |
| 3 | Recebimento ou pagamento parcial atualiza o saldo em aberto | `saldoAberto = valorTotal ajustado − liquidações anteriores − valor atual` |
| 4 | Títulos vencidos são identificados pela data atual | Status Vencido quando há saldo, o título não está cancelado e o vencimento é anterior a hoje |
| 5 | Títulos cancelados não compõem valores pendentes | Cancelar marca `cancelado`, zera o saldo e remove a previsão |
| 6 | Saldo de caixa considera só o realizado | Saldo da conta e saldo final do fluxo usam movimentações `Realizado` |
| 7 | Fluxo projetado considera o previsto | Saldo projetado soma recebimentos previstos e subtrai pagamentos previstos do período |
| 8 | Crédito disponível acompanha títulos em aberto | Utilizado = soma dos saldos em aberto do cliente; disponível = limite − utilizado |
| 9 | Recebimento não pode superar o saldo devedor | “O valor informado é superior ao saldo devedor do título.” |
| 10 | Pagamento não pode superar o saldo devedor | Mesma validação da liquidação |
| 11 | Valores negativos são recusados | Título, liquidação, limite, prazo e saldo inicial |
| 12 | Título liquidado não pode ser excluído | “Não é permitido excluir títulos liquidados.” Liquidado também não pode ser editado nem cancelado |
| 13 | Movimentações e títulos possuem histórico | Cadastro, edição, liquidação, cancelamento, duplicação, parcelas, movimentação realizada e previsão |
| 14 | Entradas inválidas são recusadas com mensagem clara | `MeuCaixaException` vira HTTP 400 com a mensagem no `JsonResponse` |
| 15 | Venda a prazo acima do crédito é bloqueada, salvo autorização administrativa | Recusa, ou aceite se `autorizacaoCredito` e o token for de Administrador |
| 16 | Condição com uma parcela e intervalo maior que zero desloca o vencimento | `parcelas == 1 ? intervaloDias : (i - 1) * intervaloDias` |
| 17 | Cliente inativo não recebe venda a prazo | “Cliente inativo não pode receber venda a prazo.” |

Regras adicionais encontradas no código:

- Valor original do título deve ser maior que zero.
- Valor da liquidação deve ser maior que zero.
- Valor total do título não pode ficar negativo nem menor que o já liquidado.
- Título cancelado não pode ser editado nem liquidado.
- Só título em aberto e sem liquidação pode ser parcelado.
- Parcelamento manual exige ao menos 2 parcelas e intervalo de pelo menos 1 dia.
- A edição de título não regenera parcelas nem reaplica a condição.
- Cliente ou fornecedor com título vinculado não pode ser excluído.
- Conta financeira com movimentação não pode ser excluída.
- Duplicar título a receber revalida o crédito e não aceita autorização.
- Liquidação exige conta financeira e forma preenchidas.
- Usuários, perfis e restauração exigem Administrador.
- O usuário `usr-admin` não pode ser excluído.

## Validações e mensagens

As mensagens abaixo são as lançadas por `MeuCaixaException`. O middleware as devolve em HTTP 400, salvo as duas de autenticação, que saem em HTTP 401.

### Login

- “Informe o usuário ou e-mail e a senha.” (400)
- “Usuário ou senha inválidos.” (401)
- “Perfil de acesso inativo.” (401)

### Títulos

- “Selecione o cliente ou fornecedor.”
- “Informe a descrição.”
- “Informe o número do documento.”
- “Preencha tipo de documento, forma, categoria e centro de custo.”
- “Informe as datas de emissão e vencimento.”
- “Não são permitidos valores negativos.”
- “O valor original deve ser maior que zero.”
- “O valor total não pode ser negativo.”
- “Títulos liquidados não podem ser editados.”
- “Títulos cancelados não podem ser editados.”
- “O valor total não pode ser menor que o valor já liquidado.”
- “Título não encontrado.”
- “Cliente não encontrado.”
- “Fornecedor não encontrado.”
- “Somente títulos em aberto e sem liquidação podem ser parcelados.”
- “Informe ao menos 2 parcelas.”
- “O intervalo entre parcelas deve ser de pelo menos 1 dia.”
- “Títulos liquidados não podem ser cancelados.”
- “Não é permitido excluir títulos liquidados.”
- “Título cancelado não pode ser liquidado.”
- “Este título já está liquidado.”
- “Selecione a conta financeira.”
- “Selecione a forma de recebimento.” / “Selecione a forma de pagamento.”
- “Informe um valor maior que zero.”
- “O valor informado é superior ao saldo devedor do título.”
- “A venda ultrapassa o crédito disponível de R$ …”
- “Cliente inativo não pode receber venda a prazo.”
- “A autorização de crédito acima do limite é restrita ao Administrador.”

### Cadastros

- “Informe o nome ou razão social.”
- “Informe o CPF/CNPJ.”
- “Limite de crédito e prazo não podem ser negativos.”
- “Não é possível excluir cliente com títulos vinculados.”
- “Não é possível excluir fornecedor com títulos vinculados.”
- “Informe o nome da conta.”
- “O saldo inicial não pode ser negativo.”
- “Não é possível excluir conta com movimentações.”
- “Conta financeira não encontrada.”
- “Informe o nome do cadastro.”
- “Parcelas deve ser maior que zero e o intervalo não pode ser negativo.”
- “Preencha nome, usuário e e-mail.”
- “Informe a senha do novo usuário.”
- “Já existe usuário com este login ou e-mail.”
- “Perfil informado não encontrado.”
- “O usuário administrador padrão não pode ser excluído.”
- “Informe o nome do perfil.”
- “Não é possível excluir perfil vinculado a usuários.”
- “Acesso restrito ao Administrador.”
- “Usuário não encontrado.” / “Perfil não encontrado.” / “Categoria não encontrada.” e equivalentes dos demais cadastros auxiliares

### Operação

- “Somente o Administrador pode restaurar a demonstração.”
- “Relatório não encontrado.”

Mensagens de sucesso devolvidas em alguns `POST`/`PUT`/`DELETE`: “Cliente salvo com sucesso.”, “Título salvo com sucesso.”, “Liquidação registrada com sucesso.”, “Demonstração restaurada com sucesso.” e equivalentes.

## Persistência na visão do consumidor

- Na primeira subida, o banco `MeuCaixa` é criado e a carga inicial é gravada se não houver usuários.
- Cadastros, títulos, liquidações e movimentações permanecem no LocalDB entre reinícios da API.
- Se o banco já tiver usuários, a subida não recria a massa; apenas completa previsões faltantes.
- Restaurar demonstração substitui toda a massa pela carga original da data atual.

## Massa de dados da demonstração

A carga inicial contém:

- 2 usuários e 2 perfis
- 15 clientes, sendo Hotel Vista Alegre (`cli-15`) Inativo
- 10 fornecedores
- 5 contas financeiras: Caixa, Banco do Brasil, Caixa Econômica, Nubank e Itaú Reserva
- 10 categorias e 5 centros de custo
- 5 formas de pagamento, 5 formas de recebimento, 6 tipos de documento e 5 condições de pagamento
- 20 contas a receber e 10 contas a pagar
- 15 movimentações da semente; em seguida a API gera as previsões faltantes dos títulos em aberto

Situações presentes na carga, relativas à data atual do sistema:

- A receber vencidos: NF-1001, NF-1002, NF-1003, NF-1004
- A receber com vencimento hoje: NF-1005 (`cr-05`) e NF-1006
- A receber futuros: NF-1007 a NF-1013 e as parcelas NF-1018-1 e NF-1018-2
- Parcialmente recebido no prazo: NF-1014
- Parcial com vencimento anterior: NF-1015 (status calculado Vencido)
- Recebidos: NF-1016 (`cr-16`) e NF-1017
- Cancelado: NF-1020
- A pagar vencidos: ENE-221 e FRE-55
- A pagar com vencimento hoje: ALG-12
- A pagar parcial: NF-F-340
- Pagos: HON-12 e LIM-07
- Cancelado: MAN-03

A conferência do Gerente registrou 15 clientes, 20 títulos a receber e 10 a pagar.

## Rastreabilidade dos critérios de aceite

| Critério | Classificação | Evidência |
|---|---|---|
| 1. A solução compila em .NET 10 | Implementado | Gerente: `dotnet build` com êxito, `net10.0` |
| 2. A API sobe e o Swagger abre | Implementado | Gerente: Swagger HTTP 200 em `http://localhost:5088/swagger` |
| 3. Login `admin` / `admin123` devolve token | Implementado | Gerente: HTTP 200, JWT, perfil Administrador |
| 4. Login inválido é recusado | Implementado | Gerente: HTTP 401 |
| 5. GET autenticado de clientes devolve a carga inicial | Implementado | Gerente: 15 clientes; GET sem token 401 |
| 6. Liquidação parcial, crédito e exclusão de liquidado no Back-end | Implementado | Gerente: `cr-05` 1280→1000; recebimento acima do saldo 400; crédito `cli-10` 400; `cli-15` 400; exclusão `cr-16` 400 |
| 7. DAF.Api permanece sem alteração | Conferido pelo Gerente | Arquivos do DAF anteriores a esta demanda |
| 8. MeuCaixa.APP permanece sem alteração | Conferido pelo Gerente | Arquivos do Front-end da DEM-004 |

## Divergências, limitações e itens parciais

Classificação em relação à demanda DEM-005 e ao domínio da DEM-004.

### Implementado com observação

- Os 11 relatórios existem e devolvem resultado tabular. Exportação Excel/PDF/impressão permanece no Front-end.
- A autorização de crédito acima do limite usa o perfil do token e o campo `autorizacaoCredito`. Não há endpoint separado para validar credencial de outro administrador.
- Restaurar demonstração existe e funciona para Administrador. Operador recebe HTTP 400, não 403.
- CORS libera `http://localhost:4200`, `https://localhost:4200` e `http://127.0.0.1:4200`.
- O período padrão dos relatórios é de um ano antes a um ano depois. A tela da DEM-004 usava 60 dias antes e 60 dias depois.
- Cadastros auxiliares têm listar, incluir, alterar e excluir. Não há obter por id.

### Parcial

- Permissões do perfil são gravadas, devolvidas no login e copiadas para o JWT. Os endpoints de negócio não consultam essa lista. Qualquer usuário autenticado acessa clientes, títulos, dashboard, fluxo e relatórios. Usuários, perfis e restauração exigem Administrador.
- Não há classes de validator. As validações estão nos serviços de aplicação.
- `MeuCaixa.Application` referencia `MeuCaixa.Infra`. `DemonstracaoService` usa `MeuCaixaContexto` diretamente.
- A liquidação exige o id da conta e da forma, sem conferir existência ou situação Ativa.
- O lançamento de título confere se cliente ou fornecedor existe. Não confere se tipo de documento, forma, categoria e centro de custo existem ou estão Ativos. Fornecedor inativo não é recusado na conta a pagar.
- Filtros de relatório: cada relatório aplica só parte dos filtros, no mesmo recorte da DEM-004.
- Extrato financeiro inicia o saldo em zero quando nenhuma conta é selecionada.

### Limitações desta etapa

- Front-end ainda não integrado. O Angular continua com mock/`localStorage`.
- Persistência em SQL Server LocalDB, adequada ao desenvolvimento local.
- JWT de desenvolvimento em `appsettings.json`. A chave deve ser trocada antes de qualquer publicação.
- Perfil de execução em HTTP, sem HTTPS neste `launchSettings`.
- Swagger habilitado somente em ambiente Development.
- Aviso NuGet NU1903/NU1902 em `System.Security.Cryptography.Pkcs` 9.0.4, dependência transitiva do EF Core SQL Server 10.0.1. Não impediu compilação nem execução, segundo o Gerente.
- CPF/CNPJ obrigatório, sem validação de formato.
- Prazo padrão do cliente gravado e devolvido; não altera o vencimento do título.
- Duplicação de título a receber acima do crédito é recusada, sem autorização.
- Não há migrations EF. O banco é criado com `EnsureCreated`.

### Fora do código, conforme o escopo

- Integração do Angular com a API.
- Gateway, SOAP, FastReport e Oracle.

## Testes registrados

Esta documentação não reexecutou a API. O código foi a referência principal. Os registros abaixo vêm do Gerente e do desenvolvedor.

### Gerente

- Build .NET 10 com êxito; 8 testes xUnit aprovados.
- API em `http://localhost:5088`; Swagger 200.
- Login `admin` / `admin123` devolve JWT; login inválido 401; GET clientes sem token 401; 15 clientes, 20 títulos a receber, 10 a pagar.
- Liquidação parcial `cr-05`: 1280 → 1000; recebimento acima do saldo 400; venda acima do crédito `cli-10` 400; cliente inativo 400; exclusão de `cr-16` liquidado 400.
- 11 relatórios HTTP 200; dashboard saldo 50000,00 após restauração.
- Restauração só Administrador.
- DAF.Api e MeuCaixa.APP não foram alterados nesta demanda.

### Desenvolvedor

Além dos itens depois conferidos pelo Gerente: login por e-mail, login do operador, restauração devolvendo `cr-05` a 1280,00, `dotnet test` com 8 aprovados. O desenvolvedor registrou dashboard com saldo 50280,00 antes da restauração feita nos testes; o Gerente registrou 50000,00 após restaurar.

### Testes automatizados no código

- `TituloStatusServiceTests`: título vencido, cancelado fora dos pendentes, liquidação parcial.
- `RegrasParcelamentoTests`: cinco casos da fórmula de deslocamento. O teste reproduz a expressão; não chama `TituloService`.

## Pendências para o Gerente

- Confirmar se a ausência de checagem das permissões de módulo nos endpoints, além de JWT e do perfil Administrador, é aceitável nesta etapa.
- Confirmar se cadastros auxiliares sem `GET {id}` atendem o CRUD pedido.
- Autorização administrativa de crédito, pagamento parcial/final, parcelamento, duplicação e cancelamento não têm evidência completa de teste do Gerente, embora as regras estejam no código.
- A integração do Front-end permanece para demanda posterior.
