# Agent playbooks

On-demand instructions for coding agents working in this repository. `AGENTS.md` is the global
contract; read the relevant playbook before editing an area.

| Area | Playbook | Skill |
|---|---|---|
| Orientation: architecture, modules, routes, data model | [project-map.md](project-map.md) | — |
| Properties, units, owner, tenants, guarantors, images | [core-data.md](core-data.md) | — |
| Lease lifecycle, rent updates, coefficients, termination | [leases.md](leases.md) | — |
| Rents, payments, monthly processing, settlement | [rents.md](rents.md) | — |
| Contracts, guarantor, contract documents | [contracts.md](contracts.md) | `contracts-smoke` |
| Expenses, IRS/IMI/VPT, dashboards, reporting | [finance.md](finance.md) | — |
| Documents, templates, mail merge, messages, calendar, maps, admin, auth | [operations.md](operations.md) | — |
| Notifications and alerts | [notifications.md](notifications.md) | — |
| Localization, resource files, user manuals | [localization.md](localization.md) | `localization-audit` |
| Shared UI components and PDF viewer | [ui.md](ui.md) | `ui-verify` |
| Release, commit, push, CD | [release.md](release.md) | `release-check` |

Project skills live in `.opencode/skills/` and are discovered by OpenCode on demand; they are
checklists for repeatable verification, not a replacement for the playbooks.

These files are **agent documentation**, not end-user manuals. User documentation is
`docs/*.md` (Portuguese canonical), `README.md`/`README-EN.md` and
`PropertyManagerFL.UI/docs/Help*.md` + `GuiaOperacoes.md`.

Keep the playbooks short. Move a rule here only when it is specific to that area; keep universal
rules in `AGENTS.md`. Never put secrets, credentials or tenant PII in these files.
