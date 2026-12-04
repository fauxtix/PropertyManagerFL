# Finance — agent playbook

Expenses, IRS/IMI/VPT estimates, dashboards and receipts. Rents and payments are in
[rents.md](rents.md); do not duplicate those rules here.

## Expenses

- `Despesa` records `DataMovimento`, `Valor_Pago`, `NumeroDocumento`, `ID_TipoDespesa`,
  `ID_CategoriaDespesa`, `ID_ModoPagamento` and `Notas`. Types/categories are lookup tables with
  their own manager pages.
- `/despesas/manutencao` is the CRUD screen; `/despesas/tipodespesas` manages types; the dashboard is
  `/expenses/dashboard`.
- Expenses are reference data for the dashboards. Do not delete historical rows to make a total look
  right; correct the row and explain the change.

## IRS, IMI and VPT

- The dashboard computes IRS from the annual rent (`ValorRenda * 12`) and
  `ApplicationSettings.TaxaIRS`. `TaxaIRS <= 0` falls back to 25; a value `<= 1` is treated as a
  fraction and multiplied by 100. Keep that behaviour unless the user asks to change the rule.
- IMI uses the unit's `ValorUltAvaliacao` and the concelho coefficient
  (`DistritosConcelhosRepository`). VPT and IMI simulators live in
  `Pages/Simuladores/CalculadoraVPT.razor`, `CalculadoraIMI.razor` and
  `GestaoCoeficientesIMI.razor`.
- The tax names are **IRS, IMI, VPT in every language**, with translated descriptions. See
  [localization.md](localization.md).

## Reporting

- `PaymentsDashboardController` and `PaymentsReportingController` feed the payment dashboards;
  `StatsController` feeds the home summary. They read the same payment rows, so a status change must
  be visible consistently (dashboard, tenant balance, alert).
- The app does not generate rent receipts; do not document or add a receipt flow unless the user
  asks for one.

## Key files

- `PropertyManagerFL.Core/Entities/{Despesa,TipoDespesa,CategoriaDespesa,Recebimento}.cs`
- `PropertyManagerFL.Infrastructure/Repositories/{Despesa,TipoDespesa,Recebimento,Stats}Repository.cs`
- `PropertyManagerFL.Api/Controllers/{Despesas,TipoDespesas,ExpensesDashboard,PaymentsDashboard,PaymentsReporting,Stats}Controller.cs`
- `PropertyManagerFL.UI/Pages/Despesas/*`, `Pages/Simuladores/*`

## Verify

Build + tests, then add/edit one expense and check the dashboard totals. Open both simulators with a
known unit and confirm IRS/IMI/VPT values and the translated acronyms. Check one payment total on the
payments dashboard after a status change.
