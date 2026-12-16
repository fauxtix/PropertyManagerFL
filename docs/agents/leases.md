# Lease lifecycle — agent playbook

Read this before changing lease creation/editing, rent updates, coefficients, renewal or
termination. Monthly payments are in [rents.md](rents.md); contracts in [contracts.md](contracts.md).

## Lifecycle

- `Arrendamento` links one `Fracao`, one `Inquilino` and an optional `ID_Fiador`. It carries
  `Data_Inicio`/`Data_Fim`, `Prazo` (years), `Prazo_Meses`, `Valor_Renda`, `Ativo`,
  `RenovacaoAutomatica`, `LeiVigente`, `FormaPagamento`, `SaldoInicial`, the contract flags
  (`ContratoEmitido`, `DocumentoGerado`) and the letter flags.
- Creating/updating a lease posts the initial balance to the tenant current account
  (`usp_CC_Inquilinos_Insert`, note "Saldo à data (negativo)") and recalculates
  `usp_Inquilinos_UpdateSaldoCorrente`. Tenants with a guarantor also account for the guarantor
  security. Keep the transaction atomic.
- **Novo vs Existente** (`ArrendamentoNovo`, persisted on the lease): both insert through
  `usp_arrendamentos_Insert`. `true` generates the first rent receipt plus the deposit receipt and the
  "Pagamentos iniciais" current-account entry (tenant balance = paid total); `false` skips those and
  posts `SaldoInicial` as "Saldo à data (negativo)". "Existente" asks for the last payment date
  (the form only accepts the last ~3 months) to compute `SaldoInicial`. Keep both flows coherent:
  `Data_Fim`, `Data_Saida`, `Prazo` and `Prazo_Meses` derive from `PrazoContratoEmAnos` (the existing
  flow used to mix a 3-year end date with a 1-year term).
- **Ending a lease** must use `POST api/Arrendamentos/EndLease/{id}` with leave date, reason and
  notes. It frees the unit, archives tenant/guarantor, writes history and, when rent is outstanding,
  raises the `LeaseEndedWithDebt` notification. Do not use `DeleteArrendamento` to terminate.
- Leases of **fractions outside the portfolio** are history: read-only in the grid and blocked in
  `UpdateArrendamento`, `DeleteArrendamento` and the insertion of new leases. The removal itself is
  recorded in `Alienacoes`; the lease rows are never deleted.
- Automatic renewal is exposed by `RenovacaoAutomatica` (`usp_Arrendamentos_AutoRenewed`). Lease
  extension uses `ExtendLeaseTerm` (`GET api/Arrendamentos/ExtendLeaseTerm/{id}`), which extends
  active leases whose `Data_Fim` falls in the previous month. Verify the month arithmetic before
  changing it: `DateTime.Now.Month - 1` yields `0` in January.
- The first rent month is eligible because leases start on day 1; see [rents.md](rents.md).

## Rent updates and coefficients

- `CoeficienteAtualizacaoRendas` stores the yearly coefficient, legal diploma and publication date;
  `/updatecoefficients` manages it.
- `/updaterentvalue/{id}` lets the user pick the coefficient year (default: current year) and
  pre-fills `currentRent × coefficient` rounded to cents — never truncated to whole euros. The
  coefficient is stored as `float`, so normalise it first (`RentIncreaseCalculator.Apply`). Without
  a coefficient for the selected year it shows a warning and disables save — do not silently fall
  back to another year.
- The update history stores `ReferenceYear` (the coefficient year, not the processing date); the
  "already updated" check and the per-tenant update letter use that year, so a 2027 increase can be
  prepared in December 2026. Bulk `/updaterentsletter` keeps its own per-year control
  (`ProcessamentoAtualizacaoRendas.Ano`).
- `/updaterentsletter` issues the annual update letters, marks
  `EnvioCartaAtualizacaoRenda`/`DocumentoAtualizacaoGerado`, and registers the yearly processing so
  it is not repeated.
- `/saldocorrenteinquilino` compares the expected rent total with the last payment date; keep it
  read-only.

## Litigios (contencioso) - Fase A (dossier)

- `/litigios` is a **dossier per fração + inquilino** (not per lease). States: 1 Aberto,
  2 Em negociação, 3 Em tratamento, 4 Em fase judicial (open); 5 Resolvido, 6 Sem resolução
  (closed). Free transitions among 1..4; closing uses `Resolve` (state 5 or 6) and never reopens.
- D1: one open dossier per `ID_Fracao + Id_Inquilino`
  (`UX_Disputas_Fracao_Inquilino_Ativa`, filtered `Estado < 5`; `Id_Inquilino NULL` counts as a
  value). Several motives live in the same dossier; dossiers of other tenants/post-lease and
  closed history may coexist.
- D2: unit required; lease and tenant optional in the model (API/DB still accept dossiers
  without a lease; legacy rows exist). The current `Novo litígio` UI (product decision: events
  after a lease ends are not handled in the app) offers only active properties
  (`!ImovelVM.IsHistorical`) with at least one rented fraction, then the units of that property
  with `Situacao = 1` (Alugada); the tenant is informative and derived from the active lease
  (`Arrendamentos.Ativo = 1`). Fraction and lease combos stay editable for existing dossiers:
  changing the unit persists `ID_Fracao` (`usp_Disputas_Update`) and the attached lease must
  belong to the new unit.
- Creating/editing a dossier, events, actions, documents or states only writes the `Disputas*`
  tables: `Arrendamentos`, `Inquilinos`, `Fiadores` and `Fracoes` are not changed. Unit blocking
  is derived (`EmLitigio` in `usp_Fracoes_*`); `Fracoes.Situacao` is left as Alugada (the legacy
  `usp_Fracoes_SetAsInDispute` procedure is unused). Associated tables are only changed on
  `Resolve` with result 2 (`FicouLivre`), which runs `usp_Arrendamentos_EndLease` (lease inactive
  + `Data_Saida`, unit `Situacao = 2`, tenant/guarantor archived if they have no other active
  lease, and a `HistoricoArrendamentos` row) and closes the dossier in the **same database
  transaction** (`DisputaRepository.ResolveWithLeaseEndAsync`: rollback if either step fails).
- D3: unit blocking uses only an open dossier of the current tenant/lease
  (`usp_Disputas_GetBloqueanteByFracao`); `FracaoVM.EmLitigio` in `usp_Fracoes_*` follows the same
  rule. API returns `409 UNIT_IN_DISPUTE`; rents, payments and receipts stay allowed. Dossiers of
  former tenants never block the unit.
- Reference `LIT-AAAA-NNN` (year of `DataInicio`, next number per year) is generated by
  `usp_Disputas_Insert` and backfilled by the migration.
- Categories: `LitigioCategorias` (7 seeded rows), configurable on `/litigios` (Categorias).
  Inactive categories are hidden for new dossiers but kept for existing ones.
- Events (`DisputaPassos`): typed 1 Nota, 2 Comunicação, 3 Tribunal, 4 Pagamento, 5 Outro. They
  are **never deleted**: editable while open; **Anular** sets `Anulado`, `MotivoAnulacao` and
  `DataAnulacao`. Annulled events stay in the timeline and are ignored by date/count rules.
- Actions (`DisputaAcoes`): description, optional due date, optional linked event (`ID_Passo`);
  states 1 pendente, 2 concluída, 3 cancelada. Overdue = pending with `DataLimite < today`.
  The action dialog's **Acontecimento associado (opcional)** combo always offers
  **Sem acontecimento associado** (`Id 0` -> `ID_Passo = null`), lists the dossier's non-annulled
  events, keeps a currently linked event visible as **(anulado)** if it was annulled later, and
  shows a hint when there are no events yet. API/SP validate that `ID_Passo` belongs to the same
  `ID_Disputa` and is not annulled; keeping an existing annulled link unchanged is allowed.
- Documents (`DisputaDocumentos`): metadata in DB, files under UI
  `wwwroot/uploads/litigios/{disputaId}/` via `UploadLitigationDocumentsController` (20 MB limit,
  extension allowlist, safe file name). The dialog's `SfUploader` must use
  `<UploaderAsyncSettings SaveUrl="..."/>`, `<UploaderEvents Success/OnFailure/>` and
  `ID="UploadFiles"` (Syncfusion posts the file field named after the component ID, which binds to
  the controller's `uploadFiles` parameter), not `SaveUrl`/`Success`/`Multiple` on `SfUploader`.
  The API requires `Caminho` to match `uploads/litigios/{disputaId}/{NomeFicheiro}` (single safe
  file-name segment). Duplicate names per dossier are rejected in the UI; deleting a document
  removes both metadata and file.
- Closed dossiers (state >= 5) are read-only everywhere: dossier, events, actions and documents
  (UI hides the actions; API returns 409; SPs require `Estado < 5`).
- Resolve (`DisputasController.Resolve`): state 5 requires result 1 `MantemAlugada` or 2
  `FicouLivre`; `FicouLivre` ends the lease (`usp_Arrendamentos_EndLease`, same flow as ending a
  lease) and closes the dossier in the **same database transaction**
  (`DisputaRepository.ResolveWithLeaseEndAsync`); if either step fails both are rolled back.
  State 6 stores no result. Closing date must be `>= DataInicio`, `>=` the last non-annulled
  event and `<=` today. Never flip the fraction status directly.
- Validation (UI + API + SPs, same rules): dossier start cannot be in the future, earlier than the
  lease start (when a lease is set), or later than the earliest non-annulled event; a new dossier
  requires a category and an open state (1..4); edits only accept states 1..4; the category is
  required and, when set/changed on API calls, must exist and be active (legacy dossiers with a
  null category remain editable; an existing inactive category is kept while unchanged); an event
  date cannot be earlier than the dossier start and its type must be 1..5; the resolution date
  must be `>=` dossier start, `>=` the last non-annulled event and `<=` today. `Notas` is free
  text (column limit only).
- Validators: `DisputaValidator`, `DisputaPassoValidator`, `DisputaResolucaoValidator`
  (`Application/Validator`), exposed through `IValidationService.ValidateDisputeEntries`,
  `ValidatePassoEntries`, `ValidateResolutionEntries`. They return **resource keys**, not text: the
  Application project cannot reach `UI/Resources/App*.resx`, so the UI resolves them with
  `IStringLocalizer<App>` before showing `ValidateErrorComponent`. Keep new rules as keys in all
  four `App*.resx` (guarded by `AcronymLocalizationTests.LitigiosKeys_ExistInEveryCulture`).
- Server context for the cross-field rules is not persisted: `DisputaVM.DataInicioArrendamento`,
  `DataPrimeiroPasso`, `DataUltimoPasso` and `DisputaPassoVM.DataInicioDisputa` are filled by the
  UI/API just before validating.
- Dashboard (`usp_Disputas_GetResumo`): counts per state plus pending/overdue actions.
- Tenant/unit history: a unit in litigation opens `/litigios?fracaoId={id}` (gavel button in
  Imoveis); the tenant grid detail has a Litigios tab and `/litigios?inquilinoId={id}`. The list
  filters on those query parameters and shows a "Mostrar todos" link to clear the filter.
- `/litigios` shows a permanent warning: when the dossier came from overdue rent or from the lease
  termination letters, those letters and replies are part of the process and are shown in the
  dossier's lease-letters section. The dossier detail also lists the lease letters
  (`EnvioCartaAtrasoRenda`, `EnvioCartaRevogacao` + reply flags/dates).
- Dossier PDF export: `GET api/Disputas/ExportPdf/{id}?culture=xx` (`ExportPdf` in
  `DisputasController`) builds the full dossier with `Api/Helpers/LitigationDossierPdfBuilder.cs`
  (DocIO + `DocIORenderer`, same stack as contracts/letters): identification, actions, events
  (chronological ascending, annulled shown with reason), attached documents (list only; files are
  not embedded) and lease letters. Fixed labels follow the UI culture passed by
  `WrapperDisputas.ExportPdfAsync` through the UI-local `IDisputaExportService`
  (`UI/ApiWrappers/IDisputaExportService.cs`; pt/en/es/fr, fallback pt-PT).
  The `/litigios` detail has an **Exportar PDF** button that previews the PDF in a
  dialog (`SfPdfViewer2`, download/print) for open and closed dossiers.
  Read them from `ArrendamentoVM.DataEnvioCartaAtrasoRenda`; the older `DataEnvioCartaAtraso`
  property never maps (column name mismatch) and is kept untouched.
- Dialogs use the app dirty-state pattern (`DirtyState` snapshots + `ConfirmAppWarning` +
  `UnsavedChangesGuard`): closing a dossier/event/action/resolution dialog with changes asks for
  confirmation, and internal navigation is blocked while a dialog is dirty.
- Tables/SPs: `Disputas`, `DisputaPassos`, `DisputaAcoes`, `DisputaDocumentos`,
  `LitigioCategorias`; all included in the snapshot `SqlData_Script/PropertyManagerDB.sql`.
  Existing databases without the module install it with the idempotent
  `Infrastructure/Database/FractionAlienation.sql` (creates `Alienacoes`, required by the
  `usp_Fracoes_*` readers) followed by `LitigationModule.sql`; databases that already have an
  earlier version of the module apply `LitigationDossierFixes.sql`. Legacy rows with
  `Estado = 2` and `DataResolucao` set are migrated to state 5 by that snapshot/migration history.
- Categories are DB data kept in Portuguese; the UI shows a localized warning when the UI culture
  is not Portuguese and the categories grid allows editing the description. Deactivating a category
  used by any dossier is blocked (UI + API + SP). Closing a dossier is blocked while it has pending
  actions (UI + API + SP); the resolve dialog warns that closing is irreversible (read-only after).
- Out of scope in Phase A (do not assume or document as existing): finance, agreements/installments,
  detailed judicial block, automatic notifications/email, letter generation, dispute relationships,
  audit, permissions, evidence entity, multiple court cases, AI.
- UI: `Pages/Disputas/*`, `Pages/ComponentsBase/DisputasBase.razor.cs`,
  `Controllers/UploadLitigationDocumentsController.cs`, `ApiWrappers/WrapperDisputas.cs`;
  API: `Api/Controllers/DisputasController.cs`; entities/VMs:
  `Core/Entities/Disputa.cs`, `Application/ViewModels/Disputas/DisputaVM.cs`.

## Key files

- `PropertyManagerFL.Core/Entities/{Arrendamento,CoeficienteAtualizacaoRendas,CartaAtualizacao}.cs`
- `PropertyManagerFL.Infrastructure/Repositories/ArrendamentoRepository.cs`
- `PropertyManagerFL.Api/Controllers/ArrendamentosController.cs`
- `PropertyManagerFL.UI/Pages/Arrendamentos/*`, `Pages/Inquilinos/UpdateRentValue.razor`
- `PropertyManagerFL.UI/Pages/ComponentsBase/ArrendamentosBase.razor.cs`

## Verify

Build + tests, then create a lease, apply the current-year coefficient, issue an update letter and
end a lease. Confirm the unit is freed, the tenant is archived, the history row exists and the
current balance is correct.
