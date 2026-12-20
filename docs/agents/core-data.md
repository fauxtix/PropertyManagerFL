# Core data — agent playbook

Properties, units, tenants, guarantors, owner and uploaded images. Read this before changing those
screens or their repositories.

## Model and invariants

- `Imovel` 1–N `Fracao` (`Fracao.Id_Imovel`). A unit is free/occupied through `Fracao.Situacao` and
  the active lease; do not infer occupancy from the tenant list alone.
- `Inquilino` belongs to a unit and has `Ativo`, `SaldoCorrente`, `SaldoPrevisto`, `IRSAnual`,
  `Vencimento`, `EstadoCivil`. Tenant lookups use `Ativo = 1 AND Data_Saida IS NULL`; do not filter
  only by `Ativo`.
- `Fiador` belongs to the tenant (`Fiador.IdInquilino`) and is optional in the lease
  (`ID_Fiador = 0`). Guarantor rules live in [contracts.md](contracts.md).
- Deleting a lease is a **hard delete** (`usp_arrendamentos_Delete`) that also frees the unit. To end
  a lease with history use `EndLease` instead — see [leases.md](leases.md). Never delete a lease,
  tenant or unit to "clean" data; ask first.
- Tenants/guarantors are never hard-deleted from the UI: **Arquivar** sets `Ativo = 0`, **Reativar**
  sets `Ativo = 1` (`usp_Inquilinos_Archive/Unarchive`, `usp_Fiadores_Archive/Unarchive`). The
  tenants grid defaults to **Ativos**; archived rows only appear under **Todos** and show the
  reactivate action. Do not reintroduce a delete confirmation for these actions.
- Fractions are never hard-deleted when removed from the portfolio: **Retirar do património**
  inserts into `Alienacoes`, sets `Fracoes.Ativa = 0` and leaves every other row (leases, receipts,
  documents, insurance, etc.) in place. `Alienacoes` is the source of truth; do not use a
  `SituacaoFracao` description or a `IN (4,6)` check. The UI shows **Vendida**, **Doada**,
  **Permutada** or **Transferida** according to the event type. Fractions outside the portfolio are read-only,
  there is no reactivation.
  The UI delete action is offered only for fractions with no history (`!IsAlienada && !HasHistory`;
  history = any lease, contract or receipt referencing the fraction). It hard-deletes the fraction and its
  images/insurance/condominium records. Use it only for mistaken entries; never delete a fraction with history.
  The Properties grid shows all properties and their patrimony status (**Ativo/Histórico**); unit occupancy/status
  is shown at the fraction level.
  `SituacaoFracao` keeps its original five rows and IDs (`1 Alugada`, `2 Livre`, `3 Reservada`,
  `4 Vendida`, `5 Em contencioso`): the admin blocks new/deleted rows, allows description edits,
  and all logic uses the stable IDs. `TipoRecebimento` keeps its stable IDs (`11 PAGAMENTO_RENDA`,
  `14 CAUCAO`, etc.) for the same reason.
- **Proprietário é o senhorio único** (o utilizador real da app): existe **um só** registo em
  `Proprietarios`, carregado via `GetFirstId()`/`Id = 1` (o formulário assume o primeiro registo e
  nunca deve criar um segundo). É a pessoa proprietária dos imóveis e o **remetente** de todas as
  cartas e o **primeiro outorgante** dos contratos — configurar os seus dados é o primeiro passo de
  uma instalação nova (`/ProprietarioPage`, com `/Proprietario` a redirecionar para lá). Os campos
  usados nos documentos são validados por `ProprietarioValidator`: `Nome`, `Morada` (máx. 60) e
  `CodPostal` são obrigatórios (bloco remetente) — o `CodPostal` é texto livre e o formato **não**
  é validado, para permitir incluir a localidade (ex.: `2870-348 Montijo`), que sai nas
  cartas/contratos tal como foi escrita (risco assumido pelo utilizador); `Naturalidade`, `NIF`,
  `Identificacao`, `ValidadeCC` e `ID_EstadoCivil` são obrigatórios para o contrato; `IBAN` é
  validado (formato + dígito de controlo) quando preenchido; `Contacto`/`eMail` têm limites de
  coluna. As mensagens do validador são chaves de recursos dos quatro `App*.resx` e são traduzidas
  na UI. «Gravar» valida e, se estiver tudo bem, mostra um diálogo de confirmação com o resumo dos
  dados (criação/alteração); só grava se o utilizador confirmar e, em caso de sucesso, regressa às
  Definições (`/admin/appsettings`) — tal como ao sair/descartar alterações (nunca à raiz `/`).
  `ArrendamentoRepository.RequirementsMet()` exige o remetente completo (nome, morada, código
  postal), não apenas a existência da linha.
- Images: `ImagemFracao` / `Fracao.Fotos`. Uploads go to the `uploads` folder through
  `ImagesController.Save`/`upload`, which use `SafePath` to keep the path inside the root. Keep that
  guard when adding upload endpoints.

## Validation and mapping

- FluentValidation validators live in `PropertyManagerFL.Application/Validator/`; the API and UI
  register them in their own `Configuration/*.cs` files.
- AutoMapper profiles exist in both `Api/Configuration/AutoMapperConfig.cs` and
  `UI/Configuration/AutoMapperConfig.cs`. Add a profile to both when the UI needs it.
- NIF/identity fields are plain strings; do not parse or reformat them, and do not assume they are
  numeric.

## Key files

- `PropertyManagerFL.Core/Entities/{Imovel,Fracao,Inquilino,Fiador,Proprietario,ImagemFracao}.cs`
- `PropertyManagerFL.Infrastructure/Repositories/{Imovel,Fracao,Inquilino,Fiador,Proprietario}Repository.cs`
- `PropertyManagerFL.Api/Controllers/{Imoveis,Fracoes,Inquilinos,Fiadores,Proprietarios,Images}Controller.cs`
- `PropertyManagerFL.UI/Pages/{Imoveis,Fracoes,Inquilinos,Proprietario}/*`
- `PropertyManagerFL.UI/Components/FileUploadComponent.razor`

## Verify

Build + tests, then create/edit one property, one unit, one tenant and one guarantor. Confirm the
unit status, the tenant list filter and the uploaded image still work. Do not use real tenant data in
tests.
