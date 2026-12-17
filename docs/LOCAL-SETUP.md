# Configuração local (.NET 10)

> **Idioma:** guia em português; o resumo em inglês (`TL;DR`) está abaixo. A versão inglesa completa existe apenas para o [guia de instalação](INSTALL-NEW-PC.en.md).

> Para instalar a aplicação num PC limpo, seguir primeiro o guia linear [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md) — este ficheiro é a referência detalhada de configuração, portas e resolução de problemas.

> **TL;DR (EN):** Prerequisites: .NET 10 SDK (`global.json`), SQL Server Express/Developer, SSMS/`sqlcmd`, your own Syncfusion keys ([SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md)), a Google Maps key and, for Production only, SMTP settings. **Install the schema with the snapshot `SqlData_Script/PropertyManagerDB.sql`** (it creates `PropertyManagerDB` if missing; must be a new/empty DB - see [DATABASE.md](DATABASE.md)). Set secrets **per project** with `dotnet user-secrets set --project ...`, set `ASPNETCORE_ENVIRONMENT=Development`, then run the API (`https://localhost:5001`) and the UI (`https://localhost:7181`) in two terminals. These are the original **Kestrel** ports and are **different from the IIS/Production ports (4300/4310)**, so both can run on the same machine. GitHub Secrets are **not** copied by a clone.

## 1. Pré-requisitos

- [ ] **.NET 10 SDK** — a versão está fixada em `global.json` (`10.0.404`, `rollForward: latestPatch`). Verificar com `dotnet --version`.
- [ ] **SQL Server Express ou Developer** com o esquema instalado pelo snapshot (BD `PropertyManagerDB`) - ver [DATABASE.md](DATABASE.md).
- [ ] **SSMS** ou `sqlcmd` para gerir a base de dados.
- [ ] **Certificado HTTPS de desenvolvimento**: `dotnet dev-certs https --trust`.
- [ ] **Conta Syncfusion e chaves próprias** para a UI e para a API — ver [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md).
- [ ] **SMTP** só é necessário em Production. Em Development o registo não envia e-mail real: a mensagem fica no log (`dbo.PMLogs`) e a confirmação usa o link mostrado na página.
- [ ] **Git** e, opcionalmente, **GitHub CLI (`gh`)**.

> Um `git clone` **não copia** os GitHub Secrets do repositório nem os user-secrets do mantenedor. Cada pessoa cria a sua BD manualmente e precisa das suas credenciais e licenças. O CD publica a aplicação, mas não cria nem atualiza a BD — ver [DATABASE.md](DATABASE.md) e [PRODUCTION.md](PRODUCTION.md).

## 2. Portas e configuração incluída

| Serviço | URL | Configuração |
|---|---|---|
| API (Development, Kestrel) | `https://localhost:5001;http://localhost:5000` | perfil `PM.WebApi` em `Properties/launchSettings.json` |
| UI (Development, Kestrel) | `https://localhost:7181;http://localhost:5152` | perfil da UI em `Properties/launchSettings.json` |
| API chamada pela UI (Development) | `https://localhost:5001/api` | `BaseUrl` em `appsettings.Development.json` |
| API (Production/IIS) | `http://localhost:4300` | binding HTTP do site `PropertyManagerFL.Api` |
| UI (Production/IIS) | `https://localhost:4310` | binding HTTPS do site `PropertyManagerFL.UI` |
| API chamada pela UI (Production) | `http://localhost:4300/api` | `BaseUrl` em `appsettings.Production.json` |

Os perfis **IIS Express** (`5010`/`44301` na API, `31859`/`44350` na UI) ficam em `iisSettings` e só são usados se selecionar "IIS Express" no Visual Studio. `dotnet run` e o arranque da solução usam os perfis Kestrel acima.

O `BaseUrl` já vem nos ficheiros de configuração e é usado pelos `ApiWrappers/*`, pelo cliente SignalR (`WrapperNotifications.HubUrl`) e pelo upload de ficheiros (`FileUploadComponent.razor`). Não precisa de o alterar, a menos que mude as portas.

> **Não use 4300/4310 em Development.** Essas portas pertencem ao IIS em Produção. Se o arranque falhar com `Failed to bind to address http://localhost:4300`, o perfil de launch ou o `BaseUrl` ficou desatualizado — verifique os ficheiros acima. A mensagem vem do Kestrel; o `4300` aparece porque a config de Dev estava com a porta do IIS, não porque o ambiente seja Production.

**A API e a UI têm de estar a correr ao mesmo tempo.**

## 3. Segredos locais (user-secrets)

Os valores em `appsettings*.json` são placeholders. Cada projeto tem um `UserSecretsId` diferente, por isso **tem de definir os valores por projeto**:

```powershell
dotnet user-secrets set --project PropertyManagerFL.Api "<chave>" "<valor>"
dotnet user-secrets set --project PropertyManagerFL.UI  "<chave>" "<valor>"
```

### API — `PropertyManagerFL.Api`

| Chave | Exemplo / nota |
|---|---|
| `ConnectionStrings:PMConnection` | `Data Source=.\SQLEXPRESS;Initial Catalog=PropertyManagerDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False` — usada pelo EF **e** pelo Serilog; só necessário se a sua instância diferir do valor em `appsettings.Development.json` |
| `ApiKey` | valor local à sua escolha; tem de ser **igual** ao da UI |
| `SyncfusionLicenseKey` | a sua chave Syncfusion da API — ver [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) |
| `JWT:Secret` | mínimo 32 caracteres, não pode começar por `<`; a API valida no arranque |
| `JWT:Issuer` | por exemplo `https://localhost:5001/` |
| `JWT:Audience` | por exemplo `https://localhost:5001/` |
| `JWT:ExpiraEmMinutos` | por exemplo `120` |

> `appsettings.Development.json` contém valores de exemplo no `JWT:Issuer`/`JWT:Audience` e um nome de máquina antigo na connection string. Os user-secrets sobrepõem-nos. Defina-os sempre.

Exemplo (substituir os valores entre `<...>`):

```powershell
dotnet user-secrets set --project PropertyManagerFL.Api "ConnectionStrings:PMConnection" "<connection-string-da-aplicacao>"
dotnet user-secrets set --project PropertyManagerFL.Api "ApiKey" "<api-key-local>"
dotnet user-secrets set --project PropertyManagerFL.Api "SyncfusionLicenseKey" "<chave-syncfusion-da-api>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Secret" "<segredo-com-32-caracteres-ou-mais>"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Issuer" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:Audience" "https://localhost:5001/"
dotnet user-secrets set --project PropertyManagerFL.Api "JWT:ExpiraEmMinutos" "120"
```

### UI — `PropertyManagerFL.UI`

| Chave | Exemplo / nota |
|---|---|
| `ApiKey` | **mesmo valor** da API; é o cabeçalho `ApiKey` que o `ApiKeyMiddleware` exige |
| `SyncfusionLicenseKey` | a sua chave Syncfusion da UI — pode ser igual à da API se a chave cobrir todas as edições |
| `GoogleMaps:ApiKey` | chave Google Maps; sem ela os mapas (`/maps`, `/gmap`) não carregam |
| `ConnectionStrings:PMConnection` | opcional; só se a instância SQL diferir do `appsettings.Development.json` |

```powershell
dotnet user-secrets set --project PropertyManagerFL.UI "ApiKey" "<mesma-api-key-local>"
dotnet user-secrets set --project PropertyManagerFL.UI "SyncfusionLicenseKey" "<chave-syncfusion-da-ui>"
dotnet user-secrets set --project PropertyManagerFL.UI "GoogleMaps:ApiKey" "<chave-google-maps>"
```

> O valor base de construção usado na calculadora VPT (`AppSettings:VPT:PrecoConstrucaoMetroQuadrado`) está no `appsettings.json` e pode ser atualizado sem alterar código quando a portaria mudar; por omissão é `603.00`.
>
> Os limites mínimos de IRS anual e vencimento usados na validação de inquilinos/fiadores estão em `AppSettings:TenantValidation:MinAnnualIRS` e `AppSettings:TenantValidation:MinMonthlyIncome` (por omissão, `15000.00` e `750.00`). São regras internas: revê-los anualmente e manter os mesmos valores na API e na UI.

Em Development a UI usa um `IEmailSender` que não abre SMTP: a mensagem fica no log e a confirmação usa o link da página. As chaves `EmailConfiguration:*` só são necessárias para envio real (Production, via `PM_EMAIL_*`).

> O Serilog está configurado em **código** para gravar na tabela `dbo.PMLogs` da **`PropertyManagerDB`**, usando `ConnectionStrings:PMConnection` (tanto na API como na UI). As secções `Serilog` dos `appsettings`/user-secrets são ignoradas; a tabela é criada automaticamente (`AutoCreateSqlTable = true`). A conta que executa a aplicação precisa de permissões de escrita na BD.

## 4. Arrancar a aplicação

Em **dois terminais**, a partir da raiz do repositório:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.Api
```

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project PropertyManagerFL.UI
```

Em `Production` os user-secrets **não** são carregados — ver [PRODUCTION.md](PRODUCTION.md).

### Verificação rápida

```powershell
# API protegida pelo cabeçalho ApiKey (não é X-ApiKey)
curl.exe -k -H "ApiKey: <api-key-local>" https://localhost:5001/api/Imoveis/TableHasData
curl.exe -k -H "ApiKey: <api-key-local>" https://localhost:5001/api/Notifications/alerts

# A app é de um único utilizador. A caixa de entrada/contador exigem também X-User-Id (a UI envia-o automaticamente);
# para um curl manual use o Id da sua conta: SELECT Id, Email FROM dbo.AspNetUsers; (devolve 1 linha)
curl.exe -k -H "ApiKey: <api-key-local>" -H "X-User-Id: <id-da-sua-conta>" https://localhost:5001/api/Notifications/unread-count
curl.exe -k -H "ApiKey: <api-key-local>" -H "X-User-Id: <id-da-sua-conta>" "https://localhost:5001/api/Notifications?take=1"

# Modelos de carta (devem devolver ficheiros .dotx, não uma lista vazia)
curl.exe -k -H "ApiKey: <api-key-local>" https://localhost:5001/api/Templates/GetTemplatesFilenamesFromServer/pt-PT

# UI deve redirecionar para a página de login
curl.exe -k -I https://localhost:7181/
```

Esperado: API `200` (com `true` no primeiro endpoint), `200`/`200` nos endpoints de notificações com `X-User-Id` e UI `302` para `Identity/Account/Login`. Sem `X-User-Id`, o contador e a caixa de entrada devolvem `400` (requisito técnico desse endpoint; a app é de um único utilizador) - o `ApiKey` não basta. O endpoint de modelos deve devolver nomes de ficheiros `.dotx`; uma lista vazia significa que a API não encontrou `Reports\Docs` no content root. Depois de autenticar, o sino de notificações aparece no layout e a caixa de entrada em `/notifications`: cada aviso pode incluir uma sugestão de ação e os alertas cobrem rendas em atraso, cartas em falta, rendas a vencer, cartas sem resposta, contratos sem documento e contratos terminados com rendas em dívida; os textos são apresentados no idioma da interface. A resposta do inquilino à carta de revogação pode ser registada na edição do contrato e fecha o alerta de cartas sem resposta.

Se a base de dados foi criada antes desta alteração, aplicar primeiro o pequeno `ALTER` da coluna `SuggestedAction` indicado em [DATABASE.md](DATABASE.md).

### Primeiro utilizador / primeiro login

Não existe conta pronta a usar: os scripts SQL criam as tabelas de Identity (`dbo.AspNetUsers`, etc.), mas a `admin@propertymanager.pt` do snapshot não tem palavra-passe documentada. O “primeiro utilizador” é a conta que **você** cria em `/Identity/Account/Register`; a aplicação grava-a nessas tabelas.

Em Development **não é preciso SMTP**: o registo usa um sender que escreve a mensagem (com o link) no log (`dbo.PMLogs`), e a página *Register confirmation* mostra o link **Click here to confirm your account**.

1. Abrir `/Identity/Account/Register` e criar a conta com um e-mail e palavra-passe à sua escolha.
2. Na página *Register confirmation*, clicar em **Click here to confirm your account**.
3. Fazer login com essas credenciais.

Em Production o envio é real e usa os Secrets `PM_EMAIL_*`. O passo a passo completo está em [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md), §5.

## 5. Idiomas, temas e documentos

- **Idiomas:** a UI suporta `en-US` (culture por omissão), `pt-PT`, `es` e `fr` (`Program.cs`, `UseRequestLocalization`). O idioma efetivo é `ApplicationSettings.DefaultLanguage` (gravado em **Admin → Definições**; o snapshot traz `en-US`) — não é o antigo `AppSettings:Language` do `appsettings.Development.json`. As traduções da interface estão em `PropertyManagerFL.UI/Resources/App.*.resx` e as dos componentes Syncfusion em `SfResources.*.resx`. A escolha fica também num cookie persistente (`.AspNetCore.Culture`, 1 ano) e, em cada pedido de página, o idioma é relido de `DefaultLanguage`; assim o arranque não depende do `Accept-Language` do browser e sobrevive a fechar/abrir o browser.
- **Dados de lookup:** as tabelas de *lookup* vêm preenchidas em português no snapshot. Para outro idioma, adaptar os dados na BD.
- **Temas:** existe um interruptor claro/escuro (`Components/ThemeToggle.razor`, `Services/ThemeStateService.cs`, `wwwroot/js/themeToggle.js`). O **dark** é o tema por omissão; a escolha fica em `localStorage`. Os estilos usam `wwwroot/css/theme-tokens.css` e os temas Syncfusion `bootstrap5.css` / `bootstrap5-dark.css` em `Pages/_Layout.cshtml`.
- **Cartas/contratos:** os modelos `.dotx` estão em `PropertyManagerFL.Api/Reports/Docs` e são essenciais em **Development e Production**. Existem 5 famílias (`ContratoArrendamento`, `CartaAtualizacaoRendas`, `CartaAtualizacaoRendasManual`, `RevogacaoContrato`, `AvisoRendasEmAtraso`) × 4 idiomas, com os sufixos `_Portugues`, `_Ingles`, `_Frances` e `_Espanhol`. A geração resolve o sufixo a partir de `DefaultLanguage` e formata os valores (moeda, decimais, mês e data) com a mesma cultura; os pedidos com nome sem sufixo continuam a funcionar por fallback para o ficheiro base, se ele existir. A API lê os modelos de `ContentRootPath/reports/docs`: em Dev são os ficheiros do projeto; em Prod são copiados para a publicação pela regra `CopyToOutputDirectory` no `PropertyManagerFL.Api.csproj` e verificados pelo CI/CD. Ao traduzir, editar o ficheiro sufixado do idioma e preservar os *placeholders* dos campos variáveis (por exemplo `«NomeInquilino»`).
- **Taxa de IRS:** em **Admin → Definições**, o campo **Taxa de IRS (%)** define a percentagem usada nos dashboards de despesas e no cálculo do valor líquido dos processamentos de rendas. O valor por omissão é `25` (25%); bases antigas que guardavam `0.25` são convertidas para `25` pela migração idempotente `TaxaIRSAndNetValues.sql`.
- **Manuais:** o [manual de utilização](../PropertyManagerFL.UI/docs/Help.md) (PT/EN/ES/FR) e o [guia de operações](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) (PT) também se leem no GitHub, sem arrancar a app; na aplicação abrem com `?` e com o ícone de livro na barra superior. A biblioteca de referência do senhorio é a página **Documentação** (`/documentos`), descrita na [secção 10.3 do manual](../PropertyManagerFL.UI/docs/Help.md#103-documentos).

## 6. Resolução de problemas

| Sintoma | Causa provável | O que fazer |
|---|---|---|
| API devolve `401` | Falta o cabeçalho `ApiKey` ou o valor difere da UI | Usar `ApiKey: <valor>`; confirmar o segredo nos dois projetos |
| API não arranca: `JWT secret must be set...` | Falta `JWT:Secret` ou começa por `<` | Definir um segredo com 32+ caracteres |
| UI não arranca: `Email configuration is missing or invalid` | Falta a secção `EmailConfiguration` no `appsettings.json` | Restaurar a secção base (em Development os valores não são usados) |
| Mensagem da Syncfusion | Chave ausente/inválida/errada para a versão | Ver [SYNCFUSION-LICENSES.md](SYNCFUSION-LICENSES.md) |
| Erro `Login failed for user ...` | A conta Windows/app pool não tem acesso ao SQL | Ver a secção de IIS em [DATABASE.md](DATABASE.md) e [PRODUCTION.md](PRODUCTION.md) |
| `dotnet dev-certs` / aviso de certificado | Certificado de desenvolvimento não confiável | `dotnet dev-certs https --clean` e depois `--trust` |
| `Failed to bind to address http://localhost:4300` em Dev | O `applicationUrl` do perfil Kestrel ficou com a porta do IIS | Confirmar `5001`/`5000` na API e `7181`/`5152` na UI, além do `BaseUrl` de Development |
| Porta ocupada | Outra aplicação está a usar 5001/5000/7181/5152 | Verificar com `netstat -ano | findstr :5001` |
| Editor de cartas mostra "sem modelos" | A API não encontrou `Reports\Docs` no content root | Confirmar os `.dotx` na pasta da API e o endpoint `GetTemplatesFilenamesFromServer` |
| `Template do documento não encontrado (<nome>)` | Falta o ficheiro sufixado para o idioma ativo | Confirmar os 20 `.dotx` em `Reports\Docs` e o nome resolvido no log da API (`MailMerge: cultura=...; template resolvido=...`) |
| Carta/contrato com texto e valores em idiomas diferentes | `DefaultLanguage` desatualizado ou ficheiro sufixado editado no idioma errado | Definir o idioma em **Admin → Definições** e editar o `.dotx` com o sufixo correspondente |
| App arranca em português apesar de outro idioma em **Admin → Definições** | Cookie `.AspNetCore.Culture` em falta (browser novo) ou de uma sessão antiga | O arranque já aplica `DefaultLanguage` e reescreve o cookie; confirmar o valor na BD e recarregar a página |
| Falha ao criar/editar coeficiente com `ID <...>` no toast | Validação (`Ano` 4 dígitos, `0 < Coeficiente <= 10`) ou erro SQL | O toast traz o motivo e o ID de correlação; procurar o mesmo ID em `dbo.PMLogs` (API e UI) |
| Documentos estáticos desapareceram após **Inicializar tabelas** | Versão antiga apagava todos os ficheiros das pastas de documentos | Agora só são removidos os ficheiros gerados com os prefixos `ActR_`, `Ctr_`, `OpoRC_` e `RenA_` |
| Registo devolve `500` em Production | SMTP real inacessível ou sem AUTH; `SendEmailAsync` falha antes da confirmação | Confirmar os Secrets `PM_EMAIL_*` e o acesso ao servidor SMTP (em Development não há envio real) |
| `/Notifications/unread-count` ou `/Notifications` devolvem `400` | Falta `X-User-Id` | Usar o `Id` de `dbo.AspNetUsers`; ver os exemplos de smoke acima |
| Não conseguir fazer login com `admin@propertymanager.pt` | Palavra-passe dessa conta do snapshot não é documentada | Registar e confirmar um utilizador próprio (ver secção anterior) |

## 7. Testes e deploy

- Testes: `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`.
- CI: `.github/workflows/ci.yml` (restore/build/test, sem BD).
- Deploy IIS: ver [PRODUCTION.md](PRODUCTION.md).
- Instalação completa num PC novo: [INSTALL-NEW-PC.md](INSTALL-NEW-PC.md).
