# Instalar num PC para testar (guia único)

> **Idioma:** guia em português. Versão inglesa completa: [INSTALL-NEW-PC.en.md](INSTALL-NEW-PC.en.md).

> **TL;DR (EN):** No one-click installer. To run this app you need Windows 10/11, the .NET 10 SDK (`global.json`, 10.0.404), SQL Server Express/Developer + SSMS/`sqlcmd`, and your own Syncfusion 35.2.x key (plus Google Maps/SMTP keys for those features). Create the DB with the single snapshot script, set secrets per project (or as env vars for a local IIS deploy), then run API+UI (Development) or publish to IIS with the included script (no GitHub runner/Actions required). GitHub Secrets, user-secrets, licences and databases are **not** copied by a clone; the CD never touches SQL.

Este é o guia para **instalar a aplicação num PC (Windows 10 ou 11) e testá-la**, passo a passo. Foi escrito para quem chega ao repositório pela primeira vez (por exemplo via GitHub/LinkedIn) e não conhece o projeto.

> **Antes de começar (importante):** hoje **não existe instalador** (MSI/EXE) nem pacote pronto de “um clique”. A app **pode ser publicada/instalada**, mas exige alguma configuração técnica: instalar IIS/SQL Server/.NET 10, criar a base de dados e indicar as suas próprias chaves/licenças. Não é preciso Visual Studio nem saber programar; é preciso seguir os passos abaixo com atenção. Se procura só “descarregar e clicar para instalar”, este projeto ainda não oferece esse formato.

O caminho recomendado para testar é **Development/Kestrel** (§1–§6). Para colocar a correr no IIS do seu PC (sem GitHub Actions) siga a §7.

## 0. O que o `git clone` não traz

| Item | Por quem é criado |
|---|---|
| GitHub Secrets (`PM_API_KEY`, Syncfusion, JWT, e-mail, …) | Cada pessoa, nas *Settings* do seu repo/fork |
| user-secrets da API e da UI | Cada pessoa, com `dotnet user-secrets set --project ...` |
| Base de dados e os seus dados | Cada pessoa, manualmente (não há EF migrations ativas) |
| Certificado HTTPS de desenvolvimento | Cada PC, com `dotnet dev-certs https --trust` |
| Licenças Syncfusion | Cada pessoa, com a sua própria conta Syncfusion (licença Community ou comercial) |
| IIS, app pools, logins SQL e segredos de deploy | Cada servidor; o CD publica ficheiros, não instala nem configura o IIS |

> O `ApiKey` na linha de `ApplicationSettings` da BD é um valor sanitizado **genérico**. O cabeçalho `ApiKey` exigido pelo `ApiKeyMiddleware` vem dos **user-secrets/Secrets** e tem de ser igual na API e na UI — ver §4 e §3.

## 1. Pré-requisitos

| Software | Development (recomendado) | IIS/CD (opcional) |
|---|---|---|
| **.NET 10 SDK** | Obrigatório — `global.json` fixa `10.0.404` (`rollForward: latestPatch`). `dotnet --version` | O runner instala o SDK a partir do `global.json` |
| **SQL Server Express ou Developer** | Obrigatório; instância local, qualquer nome. O projeto foi desenvolvido com `SQLEXPRESS` | Opcional; a BD de Produção pode estar noutra máquina |
| **SSMS** ou `sqlcmd` | Obrigatório para criar a BD e correr os scripts | `sqlcmd` no servidor, se a migração for manual |
| **Certificado HTTPS dev** | `dotnet dev-certs https --trust` | Não aplicável (o CD usa certificado no `LocalMachine\My`) |
| **Conta Syncfusion própria** | Chave **35.2.x com todas as edições**, para UI **e** API — [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) | Dois GitHub Secrets, idealmente com o mesmo valor |
| **SMTP** | Não necessário em Development — o e-mail fica no log e a confirmação usa o link da página | `PM_EMAIL_*` nos Secrets (obrigatório em IIS/CD) |
| **Git** / **GitHub CLI (`gh`)** | Obrigatório / recomendado | `gh` para disparar o CD |
| **IIS + .NET 10 Hosting Bundle (ANCM)** | Não necessário | Só para alojar no IIS (Produção/local). Instalar o **.NET 10** Hosting Bundle (a app é `net10.0`; o bundle .NET 11 **não** substitui o 10, mas podem coexistir). [Página .NET 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) → Windows → **Hosting Bundle** ([download direto 10.0.16](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer)). Windows 10/11: executar o `.exe` como admin → no fim `iisreset`. Ativar o IIS antes em `optionalfeatures` (Serviços de Informação Internet). O script não instala IIS/Bundle. |
| **Runner self-hosted Windows** | Não necessário | Registado **neste repo/fork** com o label `iis-propertymanager`; `shell: powershell` (não `pwsh`) |

Notas:

- Em Development a UI não contacta nenhum servidor SMTP: o `IEmailSender` de Development escreve a mensagem no log e a página de confirmação mostra o link. Em Production o envio é real.
- Em SQL Server **Express**, `BACKUP DATABASE ... WITH COMPRESSION` falha com `Msg 1844` — usar backup sem compactação.
- As portas de Development são `5001/5000` (API) e `7181/5152` (UI). As portas `4300` (API) e `4310` (UI) pertencem ao IIS; não as usar em Development. Assim os dois ambientes podem coexistir no mesmo PC.
- Se o PC tiver o Visual Studio com as DLLs bloqueadas, um `dotnet build` pode falhar com MSB3027; não é problema de código — fechar o VS ou usar outro `OutputPath`.

## 2. Clonar o repositório

```powershell
git clone https://github.com/fauxtix/PropertyManagerFL.git
cd PropertyManagerFL
dotnet --version          # tem de ser 10.0.x
dotnet restore PropertyManagerFL.sln
```

Se for trabalhar num **fork**, ajustar todos os comandos `gh --repo fauxtix/PropertyManagerFL` para `--repo <o-seu-utilizador>/PropertyManagerFL` e registar o runner e os Secrets **no fork**. O `BaseUrl` de Development já aponta para `https://localhost:5001/api`; só o alterar se mudar as portas.

## 3. Base de dados

**Regra rápida:** acabaste de fazer `git clone` (a BD `PropertyManagerDB` ainda não existe)? → faz **só 3.1**. Já tinhas uma `PropertyManagerDB` de uma versão anterior da app? → faz **só 3.2**. Nunca os dois.

Em caso de dúvida, correr este diagnóstico antes de decidir:

```sql
-- 1) A BD existe neste SQL Server?
SELECT name FROM sys.databases WHERE name = 'PropertyManagerDB';

-- 2) Se existir, já tem tabelas/colunas da aplicação?
USE [PropertyManagerDB];
SELECT OBJECT_ID(N'dbo.Arrendamentos', N'U')                AS TemApp,      -- NULL = BD vazia
       COL_LENGTH('dbo.Proprietarios', 'IBAN')              AS TemIBAN,     -- NULL = falta MarketFields
       COL_LENGTH('dbo.ApplicationSettings', 'MarketProfile') AS TemMarket;   -- NULL = falta MarketFields
```

- Sem linha no passo 1, ou `TemApp` = `NULL` → BD nova/vazia: correr **3.1** (snapshot).
- `TemApp` não nulo → já é uma instalação anterior: fazer backup e correr **3.2** (migrações). Se for uma BD de teste sem dados que interessem, pode largar-se e usar **3.1**.

> “BD de versão anterior” significa apenas: já existe uma `PropertyManagerDB` criada por uma instalação mais antiga desta app (esquema sem `HistoricoArrendamentos`, `TaxaIRS` ou `MarketFields`, por exemplo), possivelmente com dados teus. **Não** se refere a nenhum `.bak`, nem a uma BD de 2024, nem a uma BD de demonstração — não é preciso restaurar nada.

> **Importante (nome da BD e instância SQL):** o script abaixo cria a BD com o nome `PropertyManagerDB` na instância que indicar. Para **testar em Development** (§4–§6) é exatamente isso. Para **colocar no IIS/Produção no seu PC** (§7), a app lê a ligação em `PropertyManagerFL.Api/appsettings.Production.json` e `PropertyManagerFL.UI/appsettings.Production.json` (`ConnectionStrings:PMConnection`), que por defeito apontam para `DESKTOP-SLIMNUD\SQLEXPRESS` / `PropertyManagerDB_Production`. **Antes de publicar para IIS**, alinhe nestes dois ficheiros o `Data Source` (instância SQL real desse PC, p.ex. `.\SQLEXPRESS`) e o `Initial Catalog` (nome da BD que criou). Forma simples: correr o script como está (cria `PropertyManagerDB`) e alterar nos dois ficheiros para `Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;...`. Não edite o snapshot gerado.

### 3.1 Clone novo — correr **só** este script (1 comando)

O snapshot `SqlData_Script/PropertyManagerDB.sql` cria a BD `PropertyManagerDB` (se não existir), cria o schema `[Identity]` e instala o esquema completo + dados de referência. **Tem de ser corrido numa BD nova/vazia** (falha logo com erro explícito se detetar tabelas da aplicação já existentes):

```powershell
sqlcmd -S .\SQLEXPRESS -E -i SqlData_Script\PropertyManagerDB.sql -b
```

> Não é preciso correr mais nada. Os ficheiros de `PropertyManagerFL.Infrastructure/Database/` **não** fazem parte da instalação de um clone (as suas alterações já estão dentro deste snapshot). Os 3 avisos `maximum key length for a clustered index is 900 bytes` (`PK_UserLogins/UserRoles/UserTokens`) são esperados no esquema Identity — não são erros. O ficheiro está em **UTF-16 LE** (formato nativo do SMO): preserva os acentos e não provoca o `Msg 102` da linha 1.

### 3.2 Só para quem já tinha uma BD de uma versão anterior

Se a `PropertyManagerDB` já existe (instalação antiga, com dados), **não** correr o snapshot. Fazer backup e aplicar uma vez as migrações idempotentes de `PropertyManagerFL.Infrastructure/Database/` (`EndLeaseAndArchiving.sql`, `TaxaIRSAndNetValues.sql`, `MarketFields.sql`, `RentUpdateReferenceYear.sql`, `FractionAlienation.sql`, `LitigationModule.sql`, `LitigationDossierFixes.sql`, `FixOwnerUpdateProcedure.sql`, e opcionalmente `DevelopmentInitializeLoggingFix.sql`) — ver [DATABASE.md](DATABASE.md), secção 4.

### 3.3 Verificar

```sql
SELECT (SELECT COUNT(*) FROM sys.tables  WHERE is_ms_shipped=0) AS Tabelas,      -- 85
       (SELECT COUNT(*) FROM sys.views   WHERE is_ms_shipped=0) AS Vistas,       -- 6
       (SELECT COUNT(*) FROM sys.objects WHERE type IN ('FN','IF','TF') AND is_ms_shipped=0) AS Funcoes, -- 2
       (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped=0) AS Procedures; -- 327
SELECT TaxaIRS FROM dbo.ApplicationSettings;  -- 25 (percentagem)
```

> As contagens são as do snapshot verificado; o cabeçalho do próprio `SqlData_Script/PropertyManagerDB.sql` indica as migrações incluídas. Se o número de procedures diferir ligeiramente, confirmar o cabeçalho em vez de editar o script gerado.

### 3.4 Valores sanitizados do snapshot

A linha de `dbo.ApplicationSettings` traz *placeholders*. Ajustar apenas o necessário para o teste local (substituir os caminhos pelos seus; não usar estes valores em Produção):

```sql
UPDATE dbo.ApplicationSettings
SET ApiKey = N'<valor-local-a-escolher>',
    BackupBaseDados = N'C:\Backups\PropertyManagerFL\Backups\BaseDados',
    BackupOutrosFicheiros = N'C:\Backups\PropertyManagerFL\Backups\Ficheiros'
WHERE Id = 1;
```

- O campo `TaxaIRS` vem com `25` (25%); ajustar em **Admin → Definições** se a taxa for diferente. Valores antigos em fração (`0.25`) são convertidos para `25` pela migração idempotente `TaxaIRSAndNetValues.sql`.
- O `ApiKey` acima é um campo de configuração da aplicação; **não** é a chave do middleware. A chave do cabeçalho `ApiKey` é a dos user-secrets (§4) e tem de ser igual na API e na UI.
- Os campos SMTP da BD ficam `NULL`; a UI lê `EmailConfiguration` da configuração (Production: Secrets `PM_EMAIL_*`), não dessa linha.
- O snapshot inclui a conta `admin@propertymanager.pt`, mas a palavra-passe não é documentada e não deve ser reutilizada. Criar o seu próprio utilizador pelo UI (§5).
- O snapshot **não** contém imóveis, inquilinos, contratos nem notificações. Criar dados de teste com nomes fictícios.
- Se a BD já existir de uma versão anterior, **não** executar o snapshot: fazer backup e aplicar a migração idempotente `EndLeaseAndArchiving.sql` (ver [DATABASE.md](DATABASE.md), §4).

## 4. Segredos de Development

Os valores em `appsettings*.json` são placeholders. Cada projeto tem um `UserSecretsId` diferente, por isso **definir por projeto**:

### API

```powershell
dotnet user-secrets set --project PropertyManagerFL.Api "ConnectionStrings:PMConnection" "Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"
dotnet user-secrets set --project PropertyManagerFL.Api "ApiKey" "<api-key-local>"
dotnet user-secrets set --project PropertyManagerFL.Api "SyncfusionLicenseKey" "<chave-syncfusion>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Secret" "<segredo-com-32-caracteres-ou-mais>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Issuer" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Audience" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:ExpiraEmMinutos" "120"
```

`JWT:Secret` é validado no arranque (32+ caracteres, não pode começar por `<`). A connection string só é necessária se a sua instância diferir do `appsettings.Development.json`.

### UI

```powershell
dotnet user-secrets set --project PropertyManagerFL.UI "ApiKey" "<mesma-api-key-local>"
dotnet user-secrets set --project PropertyManagerFL.UI "SyncfusionLicenseKey" "<chave-syncfusion>"
dotnet user-secrets set --project PropertyManagerFL.UI "GoogleMaps:ApiKey" "<chave-google-maps>"
dotnet user-secrets set --project PropertyManagerFL.UI "ConnectionStrings:PMConnection" "Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False"
```

`ApiKey` da UI tem de ser **exatamente igual** ao da API. A Syncfusion deve ser a **mesma chave válida 35.2.x** nos dois projetos, com todas as edições. `GoogleMaps:ApiKey` só é necessária para os mapas (`/maps`, `/gmap`); sem ela o script do Google Maps não é carregado. Em Development **não** é preciso configurar `EmailConfiguration`: a secção base já existe no `appsettings.json` e o sender de Development não abre SMTP. Em Production, o envio real usa os Secrets `PM_EMAIL_*` (§7).

> Em `Production` os user-secrets **não** são carregados — ver §7 e [PRODUCTION.md](PRODUCTION.md).

## 5. Primeiro utilizador e primeiro login

Não existe nenhuma conta de login pronta a usar: os scripts SQL criam as tabelas de Identity (`dbo.AspNetUsers`, etc.), mas a conta `admin@propertymanager.pt` do snapshot não tem palavra-passe conhecida. O “primeiro utilizador” é a conta que **você** cria em `/Identity/Account/Register`; é a aplicação que a grava nessas tabelas, não os scripts da BD.

Em Development **não é preciso SMTP**: o registo usa o sender de Development, que escreve a mensagem (com o link) no log (`dbo.PMLogs`) em vez de a enviar, e a página **Register confirmation** mostra o link **Click here to confirm your account**. Em Production o envio é real e usa os Secrets `PM_EMAIL_*` (§7).

### 5.1 Registar e confirmar (Development)

1. Abrir `https://localhost:7181/` → **Registo** (ou `https://localhost:7181/Identity/Account/Register?returnUrl=%2F`).
2. Introduzir um e-mail e palavra-passe de teste (mínimo 6 caracteres) e submeter.
3. A página **Register confirmation** mostra o link **Click here to confirm your account**. Clicar nesse link.
4. Fazer login com o e-mail e a palavra-passe do passo 2.

Se o link expirar, atualizar a página de confirmação: um novo link é gerado. **Não** editar a BD para marcar `EmailConfirmed=1`: isso deixa o utilizador sem confirmação coerente. A conta `admin@propertymanager.pt` do snapshot serve apenas como referência; a palavra-passe não é conhecida — criar a sua.

Para enviar mensagens/cartas pela UI depois do login em Development, o envio também fica no log. Para envio real, usar Production com o SMTP configurado nos Secrets `PM_EMAIL_*`.

## 6. Arranque e smoke de Development

Em **dois terminais**, a partir da raiz do repositório:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.Api
```

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.UI
```

A API e a UI **têm de estar a correr ao mesmo tempo**. Verificação rápida:

```powershell
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <api-key-local>" https://localhost:5001/api/Imoveis/TableHasData
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <api-key-local>" https://localhost:5001/api/Notifications/alerts
curl.exe -k -s -H "ApiKey: <api-key-local>" https://localhost:5001/api/Templates/GetTemplatesFilenamesFromServer/pt-PT
curl.exe -k -s -o NUL -w '%{http_code}' -I https://localhost:7181/
```

Esperado: `200`, `200`, lista de ficheiros `.dotx` e `302` para `Identity/Account/Login`.

A app é de **um único utilizador** (o senhorio). Nas chamadas manuais com `curl`, a caixa de entrada e o contador de notificações exigem também o cabeçalho `X-User-Id` com o `Id` dessa conta (a UI envia-o automaticamente). Para o obter:

```sql
SELECT Id, Email FROM dbo.AspNetUsers;  -- devolve 1 linha (a sua conta)
```

```powershell
curl.exe -k -s -o NUL -w '%{http_code}' -H "ApiKey: <api-key-local>" -H "X-User-Id: <id>" https://localhost:5001/api/Notifications/unread-count
curl.exe -k -s -H "ApiKey: <api-key-local>" -H "X-User-Id: <id>" "https://localhost:5001/api/Notifications?take=1"
```

Esperado: `200` nos dois endpoints; sem `X-User-Id` devolvem `400` (requisito técnico do endpoint, não suporte multi-utilizador).

Depois do login, fazer um smoke não destrutivo: sino e caixa de entrada, criar um imóvel/fração/inquilino fictício, registar uma renda, gerar uma carta/PDF e carregar um ficheiro. Para testar **Terminar contrato** e **Arquivar**, criar registos descartáveis: o contrato ativo bloqueia o arquivamento e a dívida não bloqueia o fim do contrato (gera apenas alerta). Ao arrancar, a API cria os alertas pendentes para o único utilizador — não é preciso povoar notificações à mão. Numa carta de revogação emitida, usar **Registar resposta do inquilino** na edição do contrato e confirmar que o alerta «carta de revogação sem resposta» desaparece.

Inclua ainda no smoke: gerar uma carta/contrato e confirmar que o texto e os valores (moeda, decimais, mês/data) saem no idioma definido em **Admin → Definições**; criar um coeficiente de atualização e verificar que, em caso de erro, o toast apresenta o motivo e um ID de correlação que também aparece em `dbo.PMLogs`.

Mais detalhes: [LOCAL-SETUP.md](LOCAL-SETUP.md) e [DATABASE.md](DATABASE.md).

## 7. Opcional: alojar no IIS no PC (Windows 10 ou 11) — sem runner

> **Não tem runner / não quer GitHub Actions?** Não precisa. Pode colocar a app a correr no seu PC manualmente, com o script `./.github/scripts/deploy-iis.ps1` (recomendado). Não é preciso saber programar, mas é preciso seguir os passos com atenção. O runner/`gh workflow run` só é preciso para o CD automático (cenário avançado).

### 7.1 Instalar IIS + .NET 10 Hosting Bundle (Windows 10 ou 11)
1. **Ativar o IIS:** `Win+R` → escrever `optionalfeatures` → Enter → marcar **Serviços de Informação Internet (IIS)** (os predefinidos chegam; *Ferramentas de Gestão Web* e *Servidor Web*) → OK.
2. **Instalar o .NET 10 Hosting Bundle** (a app é `net10.0` — o bundle do **.NET 11 não substitui** o 10; podem coexistir lado a lado): abrir https://dotnet.microsoft.com/en-us/download/dotnet/10.0 → Windows → **Hosting Bundle** (recomendado 10.0.16: https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer). Executar o `.exe` como **Administrador**.
3. Abrir PowerShell como **Administrador** e correr `iisreset`. (O Hosting Bundle inclui o ASP.NET Core Module/ANCM; não é preciso URL Rewrite.)

### 7.2 Colocar a app a correr (sem runner) — recomendado
Antes de começar:
- A base de dados tem de existir (§3). O deploy **não** cria nem migra a BD.
- Vai precisar das suas próprias chaves/valores (Syncfusion, Google Maps, SMTP, etc.). São definidos **nesta sessão** do PowerShell — **não é preciso criar GitHub Secrets** (Secrets só para o CD automático).
- Na mesma máquina podem coexistir os SDKs/Hosting Bundles .NET 10 e .NET 11; esta app usa o .NET 10 (`global.json`).

**Onde e como correr:** na pasta do projeto (a que descarregou/clonou — a que contém `PropertyManagerFL.sln`), abra o **PowerShell como Administrador**. Execute **todos os passos na mesma janela** (não a feche: os valores só existem nessa sessão).

**Passo 1 — Alinhar a ligação à base de dados (antes de publicar)**
Edite estes dois ficheiros e confirme `ConnectionStrings:PMConnection` com a **instância SQL** e o **nome da BD** reais desse PC:
- `PropertyManagerFL.Api/appsettings.Production.json`
- `PropertyManagerFL.UI/appsettings.Production.json`

Exemplo (se usou o script da §3 tal como está, a BD chama-se `PropertyManagerDB`): `Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;...` (ajuste a instância se a sua não for `.\SQLEXPRESS`).

**Passo 2 — Publicar a API e a UI** (compila e gera os ficheiros prontos para o IIS em pastas temporárias). A primeira vez pode demorar alguns minutos:
```powershell
cd C:\caminho\para\PropertyManagerFL   # <- ajuste para a pasta onde está o projeto

$apiOut = Join-Path $env:TEMP 'PM-Api'
$uiOut  = Join-Path $env:TEMP 'PM-UI'
dotnet publish PropertyManagerFL.Api/PropertyManagerFL.Api.csproj -c Release -o $apiOut
dotnet publish PropertyManagerFL.UI/PropertyManagerFL.UI.csproj -c Release -o $uiOut
```

**Passo 3 — Definir os valores (substitua `<...>` pelos seus valores reais; não commitar):**
```powershell
$env:PM_API_KEY               = '<valor-escolhido-por-si>'          # tem de ser igual na API e na UI
$env:PM_SYNCFUSION_LICENSE     = '<a-sua-chave-syncfusion-35.2.x>'
$env:PM_SYNCFUSION_LICENSE_API = '<a-sua-chave-syncfusion-35.2.x>'  # pode ser a mesma
$env:PM_JWT_SECRET            = '<segredo-com-32-caracteres-ou-mais>'
$env:PM_JWT_ISSUER            = 'https://localhost:5001/'
$env:PM_JWT_AUDIENCE          = 'https://localhost:5001/'
$env:PM_JWT_EXPIRA_EM_MINUTOS = '120'
$env:PM_EMAIL_USERNAME = '<email>'; $env:PM_EMAIL_SMTPSERVER = '<smtp>'; $env:PM_EMAIL_PORT = '<porta>'; $env:PM_EMAIL_PASSWORD = '<password>'; $env:PM_EMAIL_FROM = '<email>'
$env:PM_GOOGLE_MAPS_KEY = '<a-sua-chave-google-maps>'
# Só para o script localizar pastas de backup e dar permissões (NÃO é a ligação que a app usa).
# Use a MESMA instância/BD que configurou no Passo 1:
$env:PM_PMCONNECTION = 'Server=.\SQLEXPRESS;Database=PropertyManagerDB;Trusted_Connection=True;TrustServerCertificate=True;'
```

**Passo 4 — Criar os sites no IIS e configurar** (usa as pastas do passo 2):
```powershell
powershell -ExecutionPolicy Bypass -File .\.github\scripts\deploy-iis.ps1 -ApiPublishDir $apiOut -UiPublishDir $uiOut
```
O script cria sites/pools/bindings, copia os ficheiros, aplica permissões nas pastas de runtime e escreve a configuração no `web.config`. Se algo faltar, mostra uma mensagem a indicar o quê.

**Resultado:** API em `http://localhost:4300` e UI em `https://localhost:4310`. Se os pools forem novos, dar login SQL + `db_owner` a `IIS APPPOOL\PropertyManagerApi` e `IIS APPPOOL\PropertyManagerFL` na BD (senão a app devolve erro 500) — ver [DATABASE.md](DATABASE.md).

> **Alternativa (mais técnica):** criar os sites manualmente no IIS e copiar as pastas publicadas; nesse caso tem de configurar os mesmos valores no `web.config` e dar as permissões de escrita às pastas — ver [PRODUCTION.md](PRODUCTION.md). O script do passo 3 faz tudo isto por si.

### 7.3 Alternativa: CD automático (só se quiser)
Requer um runner self-hosted registado **neste repo/fork** com o label `iis-propertymanager` (serviço como `SYSTEM`, Windows PowerShell) e os GitHub Secrets listados em [PRODUCTION.md](PRODUCTION.md). Ordem: **BD → deploy → verificação**. Disparar com `gh workflow run cd.yml --repo fauxtix/PropertyManagerFL --ref master`.

### 7.4 Verificar
Usar os comandos da secção 4 de [PRODUCTION.md](PRODUCTION.md): API `401` sem chave e `200` com chave, `unread-count`/inbox `200` com `X-User-Id`, `302` na UI, 5 modelos `.dotx`, bindings `HTTP://*:4300/` e `HTTPS://*:4310/`. Não executar fim de contrato/arquivamento em dados reais sem autorização e backup.

> Primeiro login em IIS/Produção: igual à §5, mas o envio de e-mail é real — configurar `PM_EMAIL_*` para um SMTP válido. A UI de Produção exige e-mail confirmado.

## 8. Checklist / problemas comuns

- [ ] `dotnet --version` → 10.0.x; `dotnet dev-certs https --trust`
- [ ] BD `PropertyManagerDB` criada **antes** dos scripts; contagens 79 / 6 / 2 / 297 e `TaxaIRS = 25`
- [ ] `ApiKey` igual na API e na UI; `JWT:Secret` com 32+ caracteres
- [ ] Chave Syncfusion 35.2.x válida nos dois projetos
- [ ] Chave Google Maps configurada (`GoogleMaps:ApiKey` em Development; `PM_GOOGLE_MAPS_KEY` em Production)
- [ ] Em Production, `PM_EMAIL_*` configurado com um SMTP real (Development não precisa)
- [ ] Utilizador registado **e** confirmado; login feito com sucesso
- [ ] API + UI a correr em simultâneo nas portas 5001 / 7181
- [ ] Smoke com `ApiKey` e `X-User-Id` concluído

| Sintoma | Causa provável | Correção |
|---|---|---|
| `401` na API | Falta o cabeçalho `ApiKey` ou valores diferentes | Confirmar os dois user-secrets; o header é `ApiKey`, não `X-ApiKey` |
| API não arranca: `JWT secret must be set...` | `JWT:Secret` ausente/curto/começa por `<` | Definir 32+ caracteres |
| UI não arranca: `Email configuration is missing or invalid` | Secção `EmailConfiguration` ausente | Restaurar a secção base do `appsettings.json` (em Development os valores não são usados) |
| Registo devolve `500` em Production | SMTP real inacessível ou sem AUTH | Confirmar os Secrets `PM_EMAIL_*` e o acesso ao servidor SMTP |
| Página de confirmação sem link | Página errada ou link expirado | Voltar a `/Identity/Account/Register` ou recarregar a confirmação |
| `/Notifications/unread-count` → `400` | Falta `X-User-Id` | Usar o `Id` de `dbo.AspNetUsers` (§6) |
| Aviso/ marca de água Syncfusion | Chave inválida, de outra versão ou só num projeto | [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) |
| `Failed to bind ... 4300` em Dev | Perfil Kestrel/BaseUrl com porta do IIS | Verificar 5001/5000 e 7181/5152 e `BaseUrl` de Development |
| Site IIS não arranca / 500.31 “framework not found” | Falta o **.NET 10** Hosting Bundle (o 11 não substitui o 10) | Instalar o Hosting Bundle .NET 10 ([link](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-10.0.16-windows-hosting-bundle-installer)) como admin e `iisreset` (§7.1) |
| `Login failed for user 'IIS APPPOOL\...'` | Pool novo sem login SQL | Executar `Login_*.sql` + `UsersAndSchemas.sql` e dar `db_owner` (§7.2 / [DATABASE.md](DATABASE.md)) |
| Deploy não arranca / não há runner | Runner não registado neste repo ou label errada | Registar com `iis-propertymanager` no repo/fork correto, ou usar o deploy manual §7.2 (sem runner) |

## Referências

- [DATABASE.md](DATABASE.md) — esquema, ordem dos scripts, migração de BDs existentes
- [LOCAL-SETUP.md](LOCAL-SETUP.md) — portas, segredos, temas/idiomas, resolução de problemas
- [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) — versão/edição da chave
- [PRODUCTION.md](PRODUCTION.md) — IIS, GitHub Secrets, verificação pós-deploy
- [Manual de utilização](../PropertyManagerFL.UI/docs/Help.md) — PT/EN/ES/FR, legível no GitHub sem instalar a app
- [Guia de operações](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) — PT, passos não óbvios do dia a dia
