# Base de dados — instalação (SQL Server)

> **Idioma:** guia em português; o resumo em inglês (`TL;DR`) está abaixo. A versão inglesa completa existe apenas para o [guia de instalação](INSTALL-NEW-PC.en.md).

> Para um PC novo, seguir o guia linear [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md); este ficheiro é a referência detalhada dos scripts SQL.

> **TL;DR (EN):** Install **SQL Server Express** (free, allowed in production with limits) or **Developer** (free, development/test only), plus SSMS or `sqlcmd`. Fresh install: run the generated all-in-one `SqlData_Script/PropertyManagerDB.sql` (it creates `PropertyManagerDB` if missing, but must be run on a **new/empty** database — it fails fast if core application tables already exist). The full script includes the complete schema plus the idempotent migrations (EndLease/archiving, TaxaIRS/net values, MarketFields, dev logging fix, rent-update reference year, litigation module, accounting export and valuation history); it creates the `[Identity]` schema itself and contains **no operational/sample data**. The 3 `PK_UserLogins/UserRoles/UserTokens` “maximum key length 900 bytes” messages are expected Identity-schema warnings, not errors. Existing Dev/test databases need the idempotent migrations described in section 4 (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `AccountingExportAndReports.sql`, `FixOwnerUpdateProcedure.sql`, and optionally `DevelopmentInitializeLoggingFix.sql`) plus, possibly, the one-time `SuggestedAction` upgrade below. Production is created/updated outside CD by whoever administers SQL Server — for a local deploy, that is you — always with a backup. The CD publishes the apps only; it never runs SQL. See the [local setup](LOCAL-SETUP.md) and [Syncfusion licences](SYNCFUSION-LICENSES.md) guides.

## Índice

- [1. Pré-requisitos](#1-pré-requisitos)
- [2. Ficheiros disponíveis](#2-ficheiros-disponíveis)
- [3. Instalação de uma BD nova (snapshot)](#3-instalação-de-uma-bd-nova-snapshot)
- [4. Atenção: os scripts não são idempotentes](#4-atenção-os-scripts-não-são-idempotentes)
  - [Atualizar BD Dev/test — fim de contrato](#atualizar-uma-base-de-dados-devtest-já-existente-fim-de-contrato)
  - [Atualizar BD Dev/test — IRS e valor líquido](#atualizar-uma-base-de-dados-devtest-já-criada-irs-e-valor-líquido)
  - [Atualizar BD Dev/test — campos do contrato](#atualizar-uma-base-de-dados-devtest-já-criada-campos-do-contrato)
  - [Atualizar BD Dev/test — ano de referência](#atualizar-uma-base-de-dados-devtest-já-criada-ano-de-referência-do-aumento-de-renda)
  - [Litígios](#litígios)
- [5. Verificação](#5-verificação)
- [6. Dados iniciais, idiomas e modelos de cartas](#6-dados-iniciais-idiomas-e-modelos-de-cartas)
- [7. Próximo passo](#7-próximo-passo)

---

## 1. Pré-requisitos

| Ferramenta | Para que serve | Notas |
|---|---|---|
| **SQL Server Express** | Base de dados local — desenvolvimento e produção pequena | Gratuito; 10 GB por BD, 1 GB de RAM, 4 cores; sem SQL Agent (agendar backups fora do SQL Server) |
| **SQL Server Developer** | Apenas desenvolvimento/teste | Gratuito; **não usar em produção** |
| **SSMS** (SQL Server Management Studio) | Criar a BD e executar os scripts | Gratuito |
| `sqlcmd` | Executar scripts por linha de comando | Vem com o SSMS ou com as *Microsoft Command Line Utilities* |

Downloads: [SQL Server (Express/Developer)](https://www.microsoft.com/pt-pt/sql-server/sql-server-downloads) · [SSMS](https://aka.ms/ssmsfullsetup).

O projeto foi desenvolvido com uma instância `SQLEXPRESS`, mas serve qualquer instância local. As *connection strings* checked-in apontam para `DESKTOP-SLIMNUD\SQLEXPRESS` — **têm de ser sobrepostas** com a sua instância (ver [LOCAL-SETUP.md](LOCAL-SETUP.md)).

> As migrações EF estão desativadas (`Api/Configuration/DataBaseConfig.cs`). A criação/atualização da base de dados é feita por scripts SQL (manual, não pelo CD).

Resumo para quem faz `clone` (uma pergunta decide tudo: **a BD `PropertyManagerDB` já existe neste SQL Server?**):

| Situação | O que fazer |
|---|---|
| **Não** existe (clone novo / PC novo) | Correr **só** o snapshot `SqlData_Script/PropertyManagerDB.sql` (secção 3). É 1 comando; os ficheiros de `Infrastructure/Database/` não são necessários |
| **Já** existe (a app já estava instalada numa versão anterior, com dados) | **Não** correr o snapshot. Fazer backup e aplicar uma vez as migrações idempotentes da secção 4 |
| Deploy IIS/Produção | O CD publica só a aplicação; a BD é criada/atualizada pelo administrador do SQL Server, fora do CD |

> Nota: o snapshot cria `PropertyManagerDB` se faltar e falha cedo se detetar tabelas da aplicação já existentes (proteção contra corrida em BD não vazia). Os scripts de login IIS usam `master`.

## 2. Ficheiros disponíveis

### `PropertyManagerFL.Infrastructure/Database/`

| Ficheiro | Conteúdo |
|---|---|
| `UsersAndSchemas.sql` | Schema `[Identity]`, users `IIS APPPOOL\*`, permissão `db_owner` (só para IIS; ver secção 3) |
| `Login_App.sql` | Login `IIS APPPOOL\PropertyManagerFL` (executado em `master`) |
| `Login_Api.sql` | Login `IIS APPPOOL\PropertyManagerAPI` (executado em `master`) |
| `EndLeaseAndArchiving.sql` | **Migração idempotente** para bases de dados Dev/test já existentes: arquivamento de inquilino/fiador, `ID_Arrendamento` nos movimentos de renda, `HistoricoArrendamentos`, `usp_Arrendamentos_EndLease`, `usp_Inquilinos_Archive` e `usp_Fiadores_Archive` |
| `TaxaIRSAndNetValues.sql` | **Migração idempotente**: `TaxaIRS` em `ApplicationSettings` (percentagem, default 25) e em `ProcessamentoRendas` (com `ValorLiquido`), backfill dos meses processados e atualização das procedures de configuração, processamento de rendas, IRS e resumo de frações |
| `MarketFields.sql` | **Migração idempotente**: `Proprietarios.IBAN`, `Fracoes.DataEmissaoCertificadoEnergetico`, `ApplicationSettings.MesesCaucao` (default 1), `ApplicationSettings.ValidadeCertificadoEnergeticoEmAnos` (default 10) e `ApplicationSettings.MarketProfile` (default `PT`) — usados no contrato e no perfil de mercado |
| `FixOwnerUpdateProcedure.sql` | **Migração idempotente** (`CREATE OR ALTER`): corrige `usp_Proprietarios_Update`, que não tinha `WHERE [Id] = @Id` e sobrescrevia todas as linhas de `Proprietarios` ao gravar o Proprietário |
| `RentUpdateReferenceYear.sql` | **Migração idempotente**: `HistoricoAtualizacaoRendas.ReferenceYear` (ano do coeficiente aplicado, com *backfill* por `YEAR(DateProcessed)`) e atualização das procedures de inserção/consulta de aumentos de renda, para que "já atualizado" seja verificado por ano de referência |
| `AccountingExportAndReports.sql` | **Migração idempotente**: tabelas `ContabilidadeExportPerfis`, `ContabilidadeExportMapeamentos`, `ContabilidadeExportLotes` e `FracoesAvaliacoes`, respetivos índices e perfil de exportação `Padrão` (mapeamentos vazios). Não altera tabelas nem dados existentes |
| `DevelopmentInitializeLoggingFix.sql` | **Opcional, apenas Dev/test**: corrige `usp_Development_initializeRentPaymentTables` para não apagar `dbo.PMLogs` ao reiniciar os dados de pagamentos |

> Os ficheiros de migração (`EndLeaseAndArchiving`, `TaxaIRSAndNetValues`, `MarketFields`, `RentUpdateReferenceYear`, `FractionAlienation`, `LitigationModule`, `LitigationDossierFixes`, `AccountingExportAndReports`, `DevelopmentInitializeLoggingFix`, `FixOwnerUpdateProcedure`) **não são passos da instalação fresca**: as suas alterações já estão incluídas no snapshot. Ficam porque o snapshot é um `CREATE` completo (não idempotente) e não pode ser reaplicado a uma BD com dados; servem para atualizar BDs Dev/test já existentes (e Produção, com backup e autorização) sem recriar a BD. `UsersAndSchemas.sql`/`Login_*.sql` são apenas para IIS.

### `SqlData_Script/PropertyManagerDB.sql`

Script completo **gerado** do snapshot limpo de 2026-11-25 mais as migrações idempotentes (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `DevelopmentInitializeLoggingFix.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`), o módulo de litígios (`FractionDisputes` + Fase A + `LitigationModule.sql` + `LitigationDossierFixes.sql`) e o bloco `AccountingExportAndReports.sql` (exportação contabilística e histórico de avaliações). Cria a BD `PropertyManagerDB` se não existir, cria o schema `[Identity]`, 89 tabelas, 2 funções, 6 vistas e 327 procedures de utilizador, e carrega **apenas** os dados de referência/configuração: distritos, concelhos, população, tabelas de *lookup*, roles, a conta `admin@propertymanager.pt`, a linha de `ApplicationSettings` (com `TaxaIRS = 25`, `MesesCaucao = 1`, `ValidadeCertificadoEnergeticoEmAnos = 10`, `MarketProfile = PT`), as 7 categorias de litígio por omissão (`LitigioCategorias`) e o perfil de exportação contabilística `Padrão` (sem mapeamentos).

Se a BD já contiver tabelas da aplicação, o script falha logo com erro explícito (não corre em BD não vazia). Os 3 avisos `maximum key length for a clustered index is 900 bytes` (`PK_UserLogins/UserRoles/UserTokens`) são esperados no esquema Identity.

**Não contém dados operacionais nem dados de exemplo** — imóveis, fracções, inquilinos, arrendamentos, recibos, documentos, mensagens, notificações e logs ficam vazios. Criar dados de teste é da responsabilidade de quem faz o clone, com nomes fictícios; nunca reutilizar dados reais de inquilinos.

Valores sanitizados no `INSERT` de `ApplicationSettings`: `ApiKey` e os dois caminhos de backup são *placeholders* (`REPLACE_WITH_...`) e os campos de identidade SMTP ficam `NULL`. Substituir pelos valores reais antes de usar a aplicação — exemplo para um teste local:

```sql
UPDATE dbo.ApplicationSettings
SET ApiKey = N'<valor-local-a-escolher>',
    BackupBaseDados = N'C:\Backups\PropertyManagerFL\Backups\BaseDados',
    BackupOutrosFicheiros = N'C:\Backups\PropertyManagerFL\Backups\Ficheiros'
WHERE Id = 1;
```

> Este `ApiKey` da BD **não** é o cabeçalho verificado pelo `ApiKeyMiddleware` — esse vem dos user-secrets (Development) ou dos GitHub Secrets (Production) e tem de ser igual na API e na UI. Os campos SMTP da BD ficam `NULL`; a UI lê `EmailConfiguration` da configuração. A conta `admin@propertymanager.pt` é genérica e a palavra-passe não é documentada: **não a reutilizar**; registar um utilizador próprio pela UI (com e-mail confirmado — ver [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md), §5).

**Não é um passo adicional**: é o único caminho de instalação fresca. A pasta `SqlData_Script` contém apenas este ficheiro — os antigos `Sps_Arrendamentos.sql` e `RentsDB.db.sql` foram removidos. O snapshot inclui `HistoricoArrendamentos`, `ID_Arrendamento`, `usp_Arrendamentos_EndLease`, `usp_Inquilinos_Archive`, `usp_Fiadores_Archive`, `TaxaIRS`/`ValorLiquido`, a versão corrigida de `usp_Development_initializeRentPaymentTables`, as colunas do `MarketFields`, o ano de referência dos aumentos de renda (`HistoricoAtualizacaoRendas.ReferenceYear`), o módulo de litígios (`Disputas`, `DisputaPassos`, `LitigioCategorias`, `DisputaAcoes`, `DisputaDocumentos`, procedures `usp_Disputas_*`/`usp_LitigioCategorias_*`/`usp_DisputaAcoes_*`/`usp_DisputaDocumentos_*` e leituras `usp_Fracoes_*` atualizadas) e as tabelas de exportação contabilística/avaliações (`ContabilidadeExportPerfis`, `ContabilidadeExportMapeamentos`, `ContabilidadeExportLotes`, `FracoesAvaliacoes`). Não editar à mão — regenerar a partir de uma BD limpa com SMO sempre que o esquema/procedures mudarem.

> **Não usar para criar ou atualizar Produção.** Aqui, “responsável da infraestrutura/DBA” significa simplesmente quem administra o SQL Server desse ambiente — num deploy no teu PC, és tu. O `cd.yml` publica API/UI e **não corre SQL**. Em `PropertyManagerDB_Production`, fazer backup e aplicar apenas as migrações necessárias da secção 4, com autorização; nunca os scripts completos.

## 3. Instalação de uma BD nova (snapshot)

1. Executar o script completo (cria `PropertyManagerDB` se não existir, cria o schema `[Identity]` e instala esquema + dados de referência):

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -i SqlData_Script\PropertyManagerDB.sql -b
   ```

   > Tem de ser uma BD nova/vazia: se já existirem tabelas da aplicação, o script pára com erro explícito. Para repetir do zero, largar e recriar a BD.

2. **Apenas se for usar IIS**: executar `Login_App.sql` e `Login_Api.sql` com a base de dados `master` selecionada (criam os logins Windows dos app pools) e depois `UsersAndSchemas.sql` na `PropertyManagerDB`. O `CREATE SCHEMA [Identity]` do `UsersAndSchemas.sql` já foi criado pelo snapshot — ignorar esse erro (ou remover a linha). Em desenvolvimento **sem IIS**, ignorar os `CREATE USER [IIS APPPOOL\...]` se as contas dos pools não existirem; a aplicação liga-se com a sua conta Windows através de `Integrated Security`. O nome `PropertyManagerAPI` (maiúsculas) é equivalente ao pool `PropertyManagerApi` — os nomes Windows não são sensíveis a maiúsculas/minúsculas.

3. Verificar com as queries da secção 5.

> ℹ️ `SqlData_Script/PropertyManagerDB.sql` é um *snapshot* gerado e **não deve ser editado à mão**. Inclui o snapshot limpo anterior + migrações idempotentes (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `DevelopmentInitializeLoggingFix.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`, `LitigationModule.sql`, `LitigationDossierFixes.sql`) e o módulo de litígios, e foi verificado num BD vazio (contagens de objetos e todas as 85 tabelas). Foi ajustado para (a) criar a BD se faltar, (b) falhar cedo em BD não vazia, (c) usar UTF-16 LE com BOM (formato nativo do SMO), que preserva os acentos e evita o `Msg 102` da linha 1, e (d) incluir `HistoricoAtualizacaoRendas.ReferenceYear`, as procedures de aumentos de renda atualizadas e os litígios. A próxima regeneração SMO deve manter estes pontos. Após futuras alterações de esquema/procedures, tem de ser regenerado novamente. Numa BD já existente, use a migração idempotente da secção 4 — nunca o snapshot.

## 4. Atenção: os scripts não são idempotentes

`PropertyManagerDB.sql` contém dezenas de `CREATE TABLE` e `CREATE PROCEDURE` sem verificação de existência. Voltá-los a executar numa base de dados já populada provoca erros de "objeto já existe" e pode deixar a BD num estado intermédio.

- Usar **sempre numa base de dados nova/vazia**.
- Para repetir a instalação, largar e recriar a base de dados.
- O snapshot não é idempotente; para BDs existentes use apenas as migrações da secção 4.

### Atualizar uma base de dados Dev/test já existente (fim de contrato)

`EndLeaseAndArchiving.sql` é **idempotente** e deve ser executado uma vez em cada base de dados Dev/test antes de usar a página de arrendamentos com a nova opção “Terminar contrato”:

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB `
  -i PropertyManagerFL.Infrastructure\Database\EndLeaseAndArchiving.sql -b
```

O script:
- cria/repara os defaults de `Inquilinos.Ativo` e `Fiadores.Ativo` (`1`) e preenche valores `NULL`;
- adiciona `ID_Arrendamento` a `Recebimentos` e `RecebimentosTemp`, com *backfill* pelo contrato mais recente da mesma fração/inquilino;
- cria `HistoricoArrendamentos`;
- substitui as procedures de inserção de renda, inserção/alteração de inquilino e fiador, listas de disponíveis e verificação de fração livre;
- cria `usp_Arrendamentos_EndLease`, que termina o contrato, liberta a fração, arquiva inquilino/fiador (apenas se não tiver outro contrato ativo), grava o histórico e calcula a dívida — tudo numa transação com `TRY/CATCH`/`ROLLBACK`;
- cria `usp_Inquilinos_Archive` e `usp_Fiadores_Archive` para o botão **Arquivar**: `Ativo=0`, nota com a data da decisão e bloqueio quando existe contrato ativo. Nunca apagam registos.

Instalações frescas já incluem estas alterações no snapshot; **não executar a migração após uma instalação fresca**. Em `PropertyManagerDB_Production`, só executar com autorização e backup prévio: o “responsável” é quem administra o SQL Server (num deploy local, o próprio utilizador). O CD não aplica esta migração.

### Atualizar uma base de dados Dev/test já criada (IRS e valor líquido)

Para usar o campo **Taxa de IRS (%)** em Definições e os cartões **Valor líquido / IRS retido**, aplicar a migração idempotente (após backup):

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB `
  -i PropertyManagerFL.Infrastructure\Database\TaxaIRSAndNetValues.sql -b
```

O script:
- adiciona `ApplicationSettings.TaxaIRS` (percentagem, default `25`) e converte valores antigos em fração (`0.25` → `25`);
- adiciona `ProcessamentoRendas.TaxaIRS` e `ProcessamentoRendas.ValorLiquido`, com backfill dos meses já processados usando `25%` (a taxa antiga não estava gravada);
- recria `usp_AppOtherSettings_Update`, `usp_Recebimentos_ProcessamentoRendas_Insert`, `usp_Recebimentos_MonthlyRentsProcessed`, `usp_Despesas_CalculateIRS` e `usp_Fracoes_Resumo`.

`DevelopmentInitializeLoggingFix.sql` é **opcional e só para Dev/test**: substitui `usp_Development_initializeRentPaymentTables` para que o reset dos dados de pagamentos deixe de apagar `dbo.PMLogs`. Sem esta correção, os IDs de correlação usados no diagnóstico de erros desaparecem ao reinicializar as tabelas. Instalações frescas já incluem a versão corrigida no snapshot; em Produção não executar nenhum destes scripts sem autorização e backup.

### Atualizar uma base de dados Dev/test já criada (campos do contrato)

Para que o contrato gerado deixe de usar dados fixos (`NIB`, caução = renda, validade do certificado = hoje), aplicar a migração idempotente (após backup), **antes** de arrancar a aplicação com o código novo:

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB `
  -i PropertyManagerFL.Infrastructure\Database\MarketFields.sql -b
```

O script:
- adiciona `Proprietarios.IBAN` (o contrato passa a usar o IBAN real do senhorio, em vez do NIB fixo);
- adiciona `Fracoes.DataEmissaoCertificadoEnergetico` (a validade no contrato passa a ser emissão + anos configurados);
- adiciona `ApplicationSettings.MesesCaucao` (default `1`; a caução no contrato passa a ser `renda × meses`);
- adiciona `ApplicationSettings.ValidadeCertificadoEnergeticoEmAnos` (default `10`);
- adiciona `ApplicationSettings.MarketProfile` (default `PT`): fora de `PT`, o menu esconde as calculadoras IMI/VPT (específicas de Portugal).

Os novos campos são editáveis em **Proprietários** (IBAN), **Fração** (data do certificado) e **Definições** (meses de caução e validade do certificado). O CD não aplica este script: em Produção, só com autorização e backup prévio.

### Atualizar uma base de dados Dev/test já criada (ano de referência do aumento de renda)

Para que os aumentos de renda guardem o **ano do coeficiente aplicado** e o aviso "já atualizado" passe a ser verificado por esse ano (e não pela data em que o aumento foi processado), aplicar a migração idempotente (após backup), **antes** de arrancar a aplicação com o código novo:

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB `
  -i PropertyManagerFL.Infrastructure\Database\RentUpdateReferenceYear.sql -b
```

O script:
- adiciona `HistoricoAtualizacaoRendas.ReferenceYear` e preenche as linhas existentes com `YEAR(DateProcessed)`;
- atualiza `usp_Inquilinos_InsertRentUpdate` (passa a receber `@ReferenceYear`) e `usp_Inquilinos_CheckForPriorRentUpdates` (filtra por `ReferenceYear` em vez do ano de `DateProcessed`);
- atualiza `usp_Inquilinos_GetAllRentUpdates` e `usp_Inquilinos_GetRentUpdates_ByTenantId` para devolverem `ReferenceYear`.

Instalações frescas já incluem estas alterações no snapshot; o CD não aplica este script.

### Litígios

O módulo de litígios está **incluído no snapshot** `SqlData_Script/PropertyManagerDB.sql` e existe também a migração idempotente **`LitigationModule.sql`** para BDs já existentes que ainda não têm o módulo. Inclui as tabelas `Disputas`, `DisputaPassos`, `LitigioCategorias` (7 categorias por omissão), `DisputaAcoes` e `DisputaDocumentos`, as procedures `usp_Disputas_*`, `usp_DisputaPassos_*`, `usp_LitigioCategorias_*`, `usp_DisputaAcoes_*`, `usp_DisputaDocumentos_*` e as leituras `usp_Fracoes_*` atualizadas (bloqueio da fração apenas por dossier aberto do inquilino/contrato atual).

- Os ficheiros de documentos anexados ficam em `PropertyManagerFL.UI/wwwroot/uploads/litigios/{disputaId}/` (não é preciso criar pastas à mão).
- Numa BD Dev/test ou de Produção existente que **não tenha** o módulo de litígios (categorias em falta), aplicar com backup e autorização, por esta ordem:
  1. `FractionAlienation.sql` (cria `dbo.Alienacoes`; os leitores de `usp_Fracoes_*` do módulo de litígios referenciam essa tabela);
  2. `LitigationModule.sql` (cria tabelas, seed das 7 categorias, procedures e leitores de frações com `EmLitigio`).

  ```powershell
  sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB -i PropertyManagerFL.Infrastructure\Database\FractionAlienation.sql -b
  sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB -i PropertyManagerFL.Infrastructure\Database\LitigationModule.sql -b
  ```
- O CD não aplica SQL.

Numa BD que já tenha o módulo de litígios (criada com uma versão anterior do snapshot), aplicar a correção idempotente que atualiza `usp_Disputas_Update` (persistir a fração editada do dossier) e as procedures `usp_DisputaAcoes_*` (devolver `PassoAnulado` e validar que o acontecimento associado pertence ao mesmo dossier e não está anulado):

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB `
  -i PropertyManagerFL.Infrastructure\Database\LitigationDossierFixes.sql -b
```

O script só altera as procedures `usp_Disputas_Update` (aceita `@Id_Fracao` e valida a fração/arrendamento), `usp_DisputaAcoes_GetByDisputa`, `usp_DisputaAcoes_Insert` e `usp_DisputaAcoes_Update` (validação do acontecimento associado); pode ser executado mais de uma vez e não apaga dados. Instalações frescas já incluem as procedures corrigidas no snapshot. Em Produção, só com autorização e backup prévio.

### Exportação contabilística e histórico de avaliações

As tabelas de exportação contabilística e de avaliações por fração estão **incluídas no snapshot** `SqlData_Script/PropertyManagerDB.sql` e existe também a migração idempotente **`AccountingExportAndReports.sql`** para BDs já existentes. A migração só cria objetos novos e o perfil `Padrão`; não altera nem apaga dados existentes.

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB -f 65001 `
  -i PropertyManagerFL.Infrastructure\Database\AccountingExportAndReports.sql -b
```

Cria `ContabilidadeExportPerfis`, `ContabilidadeExportMapeamentos`, `ContabilidadeExportLotes` e `FracoesAvaliacoes`, os respetivos índices e o perfil de exportação `Padrão` (com mapeamentos vazios; o utilizador define as contas destino na página **Exportação para contabilidade**). O CD não aplica SQL; em Produção, só com autorização e backup prévio.

### Gravação do Proprietário (`usp_Proprietarios_Update`)

A gravação da ficha do **Proprietário** usa `usp_Proprietarios_Update`. A definição antiga não tinha `WHERE [Id] = @Id`, pelo que atualizar o senhorio sobrescrevia todas as linhas de `Proprietarios`. Aplicar a correção idempotente (`CREATE OR ALTER`) nas BDs já existentes, após backup:

```powershell
sqlcmd -S .\SQLEXPRESS -E -d PropertyManagerDB -f 65001 `
  -i PropertyManagerFL.Infrastructure\Database\FixOwnerUpdateProcedure.sql -b
```

Em `PropertyManagerDB_Production`, usar o mesmo comando com `-d PropertyManagerDB_Production`, sempre após backup. Verificar com:

```sql
SELECT CASE WHEN CHARINDEX('WHERE [Id] = @Id', OBJECT_DEFINITION(OBJECT_ID('dbo.usp_Proprietarios_Update'))) > 0
            THEN 'OK' ELSE 'DESATUALIZADA' END AS usp_Proprietarios_Update;
```

O script só altera a procedure `usp_Proprietarios_Update`; pode ser executado mais de uma vez e não apaga dados. Instalações frescas já incluem a versão corrigida no snapshot. O CD não aplica SQL.

## 5. Verificação

Depois da instalação, executar na `PropertyManagerDB`:

```sql
SELECT (SELECT COUNT(*) FROM sys.tables  WHERE is_ms_shipped=0) AS Tabelas,      -- 89
       (SELECT COUNT(*) FROM sys.views   WHERE is_ms_shipped=0) AS Vistas,       -- 6
       (SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN','IF','TF') AND is_ms_shipped=0) AS Funcoes, -- 2
       (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped=0) AS Procedures, -- 327
       (SELECT COUNT(*) FROM sys.schemas WHERE name = 'Identity') AS SchemaIdentity;

SELECT name FROM sys.procedures
WHERE name LIKE 'usp_Notifications_%' ORDER BY name;   -- esperadas: 8

SELECT name FROM sys.procedures
WHERE name IN ('usp_Arrendamentos_EndLease','usp_Inquilinos_Archive','usp_Fiadores_Archive')
ORDER BY name;                                        -- esperadas: 3

SELECT name FROM sys.tables WHERE name = 'HistoricoArrendamentos';
SELECT COL_LENGTH('dbo.Recebimentos','ID_Arrendamento')     AS RecebimentosID,
       COL_LENGTH('dbo.RecebimentosTemp','ID_Arrendamento') AS RecebimentosTempID; -- 4 e 4

-- MarketFields (não nulos após a instalação fresca)
SELECT COL_LENGTH('dbo.Proprietarios','IBAN')                              AS IBAN,          -- 68
       COL_LENGTH('dbo.Fracoes','DataEmissaoCertificadoEnergetico')        AS DataCertificado, -- 8
       COL_LENGTH('dbo.ApplicationSettings','MesesCaucao')                 AS MesesCaucao,   -- 1
       COL_LENGTH('dbo.ApplicationSettings','ValidadeCertificadoEnergeticoEmAnos') AS Anos, -- 1
       COL_LENGTH('dbo.ApplicationSettings','MarketProfile')               AS MarketProfile; -- 20

-- Proprietário (a procedure de atualização tem de filtrar por Id)
SELECT CASE WHEN CHARINDEX('WHERE [Id] = @Id', OBJECT_DEFINITION(OBJECT_ID('dbo.usp_Proprietarios_Update'))) > 0
            THEN 'OK' ELSE 'DESATUALIZADA' END AS usp_Proprietarios_Update;

-- Aumentos de renda (ano de referência do coeficiente)
SELECT COL_LENGTH('dbo.HistoricoAtualizacaoRendas','ReferenceYear') AS ReferenceYear; -- 4

-- Litígios (Fase A)
SELECT OBJECT_ID('dbo.LitigioCategorias') AS Categorias,
       OBJECT_ID('dbo.DisputaAcoes') AS Acoes,
       OBJECT_ID('dbo.DisputaDocumentos') AS Documentos; -- 3 não nulos
SELECT COUNT(*) AS CategoriasLitigio FROM dbo.LitigioCategorias; -- 7 (seed)
SELECT COL_LENGTH('dbo.Disputas','Referencia') AS Referencia,   -- 40
       COL_LENGTH('dbo.DisputaPassos','Tipo') AS PassoTipo;     -- 1

-- Exportação contabilística e avaliações
SELECT OBJECT_ID('dbo.ContabilidadeExportPerfis') AS Perfis,
       OBJECT_ID('dbo.ContabilidadeExportMapeamentos') AS Mapeamentos,
       OBJECT_ID('dbo.ContabilidadeExportLotes') AS Lotes,
       OBJECT_ID('dbo.FracoesAvaliacoes') AS Avaliacoes; -- 4 não nulos
SELECT COUNT(*) AS PerfisExportacao FROM dbo.ContabilidadeExportPerfis; -- 1 (Padrão)

SELECT COUNT(*) AS Notificacoes FROM dbo.Notifications; -- 0 numa BD nova
```

Resultado esperado para as procedures de notificações:

`usp_Notifications_Insert`, `usp_Notifications_GetForUser`, `usp_Notifications_GetUnreadCount`, `usp_Notifications_MarkRead`, `usp_Notifications_MarkAllRead`, `usp_Notifications_MarkSeen`, `usp_Notifications_PurgeOld`, `usp_Notifications_ExistsRecent`.

### O que muda para quem usa a aplicação

O sino e a página `/notifications` mostram, além do texto do aviso, uma **sugestão de ação** (`SuggestedAction`): por exemplo, abrir a ficha do inquilino, registar um pagamento ou gerar a carta correspondente. Os alertas operacionais agora incluem:

- **rendas em atraso** com valor em falta;
- **falta de carta de aviso** para rendas em atraso;
- **renda a vencer** nos próximos dias;
- **carta de revogação sem resposta** após o prazo configurado;
- **contrato marcado como emitido sem documento gerado**;
- **contrato terminado com rendas em dívida**.

Estas regras são calculadas no servidor; não é preciso configurar nada para as ver. Os textos dos alertas são apresentados no idioma da interface.

### Alertas como tarefas e povoamento inicial

Cada aviso é uma tarefa: `ReadAt` passa a significar **concluído em** (`IsCompleted`), não "lido". Abrir o aviso não altera esse estado; o botão **Concluir/Reabrir** é que o altera. Um aviso concluído não é recriado pelos refreshes seguintes.

Ao arrancar, a API executa `SeedAlertsForAllUsersAsync` para o único utilizador registado em `dbo.AspNetUsers`, pelo que uma base nova fica com os alertas pendentes desde o primeiro minuto. A operação é idempotente (não duplica avisos). Também está disponível `POST /api/Notifications/alerts/refresh-all` (protegido pela ApiKey).

Ao atualizar uma BD que já continha notificações com o significado antigo de "lida", essas linhas **não devem** ser interpretadas como concluídas. Faça primeiro um backup e limpe a caixa de entrada uma única vez, deixando o arranque da API gerar os alertas pendentes:

```sql
-- apenas após backup e com a aplicação parada
DELETE FROM dbo.Notifications;
```

Não é necessária nenhuma alteração de *stored procedures* nem de colunas para esta mudança.

O registo da resposta do inquilino à carta de revogação — botão **Registar resposta do inquilino** na edição do contrato — grava `RespostaCartaRevogacao = 1` e `DataRespostaCartaRevogacao` em `dbo.Arrendamentos`. Tal como acima, **não requer migração**: as colunas já existem.

### Atualização de uma BD já criada (coluna `SuggestedAction`)

As notificações passam a guardar também uma **sugestão de ação** para o utilizador. Bases criadas com o script completo já a têm; em bases criadas antes desta alteração, executar apenas:

```sql
IF COL_LENGTH(N'dbo.Notifications', N'SuggestedAction') IS NULL
    ALTER TABLE [dbo].[Notifications] ADD [SuggestedAction] nvarchar(1024) NULL;
GO
```

Depois voltar a executar **apenas** `usp_Notifications_Insert` e `usp_Notifications_GetForUser` (estão no script completo `SqlData_Script/PropertyManagerDB.sql`). Não é necessário recriar a base de dados.

Se usar IIS, confirmar também:

```sql
SELECT name FROM sys.server_principals WHERE name LIKE 'IIS APPPOOL\%';
SELECT name FROM sys.database_principals WHERE name LIKE 'IIS APPPOOL\%';
```

## 6. Dados iniciais, idiomas e modelos de cartas

- As tabelas de *lookup* vêm preenchidas em português. Para usar outra língua, adaptar os dados diretamente na BD (ou no `INSERT` correspondente do snapshot) — ver a secção de localização no README.
- O script completo não inclui dados operacionais nem de demonstração. Cada utilizador deve criar os seus próprios dados de teste (imóveis, inquilinos, rendas, etc.) com nomes fictícios. Nunca copiar dados reais de inquilinos para um ambiente partilhado.
- Os modelos de cartas (`.dotx`) estão em `PropertyManagerFL.Api/Reports/Docs`. Cada país pode ter regras/modelos diferentes; traduzir o texto com Winword, preservando os *placeholders* dos campos variáveis.
- Cada uma das 5 famílias de documentos tem 4 versões: sufixos `_Portugues`, `_Ingles`, `_Frances` e `_Espanhol`. `ApplicationSettings.DefaultLanguage` escolhe o sufixo usado na geração **e** a cultura de formatação dos valores (moeda, decimais, mês e data), pelo que o corpo e os números saem no mesmo idioma. Ao editar modelos, alterar o ficheiro do idioma pretendido.
- A taxa de IRS é configuração da aplicação (`ApplicationSettings.TaxaIRS`, percentagem), não um dado de *lookup*; o valor predefinido no snapshot é `25`.
- Não alterar ficheiros gerados (`*.Designer.cs`, `TableAdapters.Designer.cs`, `ScheduleData.cs`).

## 7. Próximo passo

Com a base de dados criada, seguir [LOCAL-SETUP.md](LOCAL-SETUP.md) para configurar as *connection strings*, os segredos locais e arrancar a API e a UI.
