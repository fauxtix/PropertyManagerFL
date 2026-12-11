# Rents and payments — agent playbook

Read this before touching monthly processing, payment status, `Acertar`, or rent alerts.

## Monthly processing

- `Pagamentos → Processar rendas` generates one row per eligible active lease. Contracts start on
  **day 1**, so the start month is eligible. Only the current or next month can be processed and a
  processed month cannot be processed again.
- The batch is pre-filled as **Paid**: `Estado=1`, `ValorRecebido=ValorPrevisto`, `ValorEmFalta=0`.
  The confirmation screen is where the user corrects it.
- `0` is valid in the confirmation and means **not paid** (`Estado=3`, full `ValorEmFalta`). A value
  between 0 and the rent means **partially paid** (`Estado=2`).
- In `Pagamentos → Manutenção`, the trash icon on a **rent** means **mark as unpaid** (soft delete):
  `Estado=3`, `ValorRecebido=0`, `ValorEmFalta=ValorPrevisto`, debt posted to the tenant current
  account, contract marked "Pendente de regularização". It is not a hard delete.
- `Acertar` settles the full outstanding amount and is only valid for `Estado=2` or `3`. It is
  blocked for paid rows in `RecebimentosBase` and in
  `RecebimentoRepository.AcertaPagamentoRenda` (otherwise the SP zeroes `ValorRecebido`).
- There is no UI undo for a processed month. Correct rows individually; a full month reversal needs
  an administrator/DB intervention.

## Status and alerts

- Processing status order: 0 received = "Em dívida"; `ValorEmFalta>0` = "Pagamento parcial";
  full = "Ok".
- The "Rendas em atraso" alert considers any rent with `Estado=3` or `ValorEmFalta>0` and has **no
  due-date filter**. Do not mark a future month unpaid early.
- Payments of **fractions outside the portfolio** are history: the grid hides them by default and
  shows them read-only under **Histórico**. They still count in financial totals. Do not allow
  edit, delete, `Acertar` or `marcar não paga` on those rows; the API returns
  `FRACTION_ALIENATED` (technical code). New payments are only allowed for fractions with an
  active lease and no `Alienacoes` row.
- `GuiaOperacoes.md` explains the user-facing flow; update it when the behavior changes.

## Key files

- `PropertyManagerFL.Infrastructure/Repositories/RecebimentoRepository.cs`
- `PropertyManagerFL.UI/Pages/Recebimentos/ConfirmRentsPaidBatchProcessing.razor`
- `PropertyManagerFL.UI/Pages/ComponentsBase/RecebimentosBase.razor.cs`
- `PropertyManagerFL.Infrastructure/Services/NotificationService.cs`

## Verify

Build + tests, then a smoke pass: one full payment, one partial, one not paid, then `Acertar` one of
the debts. Confirm the dashboard, tenant balance and alert.
