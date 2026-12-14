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

## Litigios (contencioso)

- `/litigios` lists disputes in a hierarchical grid: one row per dispute and its `Passos` in the
  detail template. A fraction has at most one open dispute (`UX_Disputas_Fracao_Ativa`).
- While a dispute is open `FracaoVM.EmLitigio` is true and the fraction is read-only in
  Imoveis/Fracoes (API returns `409 UNIT_IN_DISPUTE`); rents, payments and receipts stay allowed.
- `Passos` support create/update/delete (`DisputasController.InsertPasso`, `UpdatePasso`,
  `DeletePasso`). The API and the stored procedures only accept changes while the dispute is open,
  so resolved history is immutable.
- Resolve with `MantemAlugada` closes the dispute and keeps the lease. `FicouLivre` first calls
  `IArrendamentoRepository.EndLeaseAsync` (same flow as ending a lease) and only then closes the
  dispute; never flip the fraction status directly.
- Validation (UI + API + SPs, same rules): dispute start cannot be in the future, earlier than the
  lease start, or later than the earliest step; a step date cannot be earlier than the dispute start;
  the resolution date must be `>=` dispute start, `>=` the last step and `<=` today. `Notas`
  (Observações) is the only free-text field with no business rule (column limit only).
- Validators: `DisputaValidator`, `DisputaPassoValidator`, `DisputaResolucaoValidator`
  (`Application/Validator`), exposed through `IValidationService.ValidateDisputeEntries`,
  `ValidatePassoEntries`, `ValidateResolutionEntries`. They return **resource keys**, not text: the
  Application project cannot reach `UI/Resources/App*.resx`, so the UI resolves them with
  `IStringLocalizer<App>` before showing `ValidateErrorComponent`. Keep new rules as keys in all four
  `App*.resx` (guarded by `AcronymLocalizationTests.LitigiosKeys_ExistInEveryCulture`).
- Server context for the cross-field rules is not persisted: `DisputaVM.DataInicioArrendamento`,
  `DataPrimeiroPasso`, `DataUltimoPasso` and `DisputaPassoVM.DataInicioDisputa` are filled by the
  UI/API just before validating.
- `/litigios` shows a permanent warning: when the dispute came from overdue rent or from the lease
  termination letters, those letters and replies must be part of the process. The dispute detail also
  lists the lease letters (`EnvioCartaAtrasoRenda`, `EnvioCartaRevogacao` + reply flags/dates). Read
  them from the new `ArrendamentoVM.DataEnvioCartaAtrasoRenda`; the older `DataEnvioCartaAtraso`
  property never maps (column name mismatch) and is kept untouched.
- Dialogs use the app dirty-state pattern (`DirtyState` snapshots + `ConfirmAppWarning` +
  `UnsavedChangesGuard`): closing a dispute/step/resolution dialog with changes asks for confirmation,
  and internal navigation is blocked while a dialog is dirty.
- Tables/SPs: `Disputas`, `DisputaPassos`; migration `Infrastructure/Database/FractionDisputes.sql`.
  UI: `Pages/Disputas/*`, `Pages/ComponentsBase/DisputasBase.razor.cs`.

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
