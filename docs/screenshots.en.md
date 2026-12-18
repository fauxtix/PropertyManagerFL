# Screenshots

> **Language:** this is the full English gallery; the Portuguese version is [screenshots.md](screenshots.md).

A visual tour of PropertyManagerFL, grouped by area. All screens use **demo data** (fictitious names, addresses, amounts and documents). Screens 3–29 are illustrative mockups with an AI-generated base and the updated sidebar menu (Litigation, Reports); screens 36–41 and the module and architecture diagrams (1–2 and 30–35) are generated from HTML/SVG.

The UI is available in four languages (PT/EN/ES/FR). This gallery shows EN and [PT](screenshots.md); the other languages reuse the same screens. The images keep the file numbering in `PropertyManagerFL.UI/wwwroot/images/App/en/` (`PropertyManagerFL_1.png` … `_41.png`), so the group order below is not strictly numeric.

**See also:** [README](../README-EN.md) · [Help](../PropertyManagerFL.UI/docs/Help.en.md) · [Operations guide (PT)](../PropertyManagerFL.UI/docs/GuiaOperacoes.md) · [Install on a new PC](INSTALL-NEW-PC.en.md)

## Contents

1. [Overview](#1-overview)
2. [Daily operation](#2-daily-operation)
3. [Rents, IRS and calculations](#3-rents-irs-and-calculations)
4. [Documents and communication](#4-documents-and-communication)
5. [Settings and administration](#5-settings-and-administration)
6. [Sign-in](#6-sign-in)
7. [Architecture and flows](#7-architecture-and-flows)
8. [Reports, accounting and litigation](#8-reports-accounting-and-litigation)

---

## 1. Overview

**1.** Application module map — properties and units, tenants and guarantors, leases and litigation, rents and IRS, expenses, reports and accounting, letters and documents, communication and schedule, calculators and maps, and administration and backups — on Blazor Server, ASP.NET Core API, SQL Server and IIS + GitHub Actions deployment.

![Module and stack overview](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_1.png)

**2.** The same module overview in a presentation variant, highlighting the link between UI, API and database.

![Module map — presentation variant](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_2.png)

## 2. Daily operation

**3.** **Home** — current-year dashboard with outstanding payments, expense panel and increased rents, compared with the previous year.

![Home — current-year dashboard](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_3.png)

**4.** **Properties** — property and unit portfolio with address, value and status.

![Properties and units](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_4.png)

**28.** **Map** — property locations and boundary synchronisation.

![Property map](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_28.png)

**5.** **Tenants** — records, contacts, missing documents and associated amounts.

![Tenants and guarantors](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_5.png)

**6.** **Leases** — contracts with start and end dates, status and history.

![Leases](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_6.png)

**7.** **Expenses** — entries by category (maintenance, insurance, condominium, other) and by property.

![Expenses by property](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_7.png)

**8.** **Payments** — period rents with date, amount and status.

![Rent payments](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_8.png)

**27.** **Confirm payments** — rent settlement with expected amount, amount paid and amount missing.

![Confirm payments](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_27.png)

## 3. Rents, IRS and calculations

**16.** **Monthly rent processing** — processing history with amount, IRS rate, withheld amount and net amount.

![Monthly rent processing](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_16.png)

**9.** **IMI calculator** — IMI estimate from the VPT and the municipal coefficient.

![IMI calculator](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_9.png)

**19.** **VPT calculator** — taxable property value estimate.

![VPT calculator](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_19.png)

**18.** **Update coefficients** — annual coefficients, applicable legislation and application date.

![Rent update coefficients](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_18.png)

**17.** **Rent update letters** — management of update letters (issue and history).

![Rent update letters](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_17.png)

## 4. Documents and communication

**10.** **Documentation** — property and contract documents (property register, contract, energy certificate, insurance policy, letters) with validity and association.

![Documentation](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_10.png)

**25.** **Letter templates** — template editor with merge fields and letter preview.

![Letter templates](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_25.png)

**11.** **Messages** — communication log with tenants and the condominium, including payment proofs and IBAN changes.

![Messages](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_11.png)

**12.** **Schedule** — monthly appointments (visits, meetings and deadlines).

![Schedule](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_12.png)

**13.** **Notifications** — alert centre with a suggested action; each alert can be completed or reopened.

![Notification centre](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_13.png)

**14.** **Contacts** — main contacts (tenants, estate agency, condominium), quotas and meetings.

![Contacts](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_14.png)

## 5. Settings and administration

**20.** **Settings** — application configuration: landlord, templates, rent update and IMI coefficients, support tables and e-mail integration.

![Settings](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_20.png)

**24.** **Landlord** — tax and bank details used in contracts and letters.

![Landlord details](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_24.png)

**15.** **Expense types** — category catalogue used when recording expenses.

![Expense types](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_15.png)

**29.** **Support tables** — reference lists (districts, property types, typologies and others).

![Support tables](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_29.png)

**23.** **Logs** — log viewer (information and warnings) for troubleshooting.

![Log viewer](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_23.png)

**21.** **Database backup** — full backup with operation confirmation.

![Database backup](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_21.png)

**22.** **File backup** — documents and images, with progress.

![File backup](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_22.png)

## 6. Sign-in

**26.** **Sign in** — UI authentication, with an option to register a new user.

![Sign in](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_26.png)

## 7. Architecture and flows

**30.** **Feature map** — how the modules connect in one system.

![Feature map](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_30.png)

**31.** **Lease life cycle** — from lettable unit to archive, with states and actions at each stage, including unit blocking during litigation.

![Lease life cycle](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_31.png)

**32.** **Monthly financial cycle** — from configuration to accounting export, month after month.

![Monthly financial cycle](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_32.png)

**33.** **Notification centre and automations** — every alert is a task with a suggested action; SignalR pushes new alerts.

![Notification centre and automations](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_33.png)

**34.** **How everything interacts** — data flow and action feedback between modules.

![How everything interacts](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_34.png)

**35.** **Executive dashboard** — rent received, debt, withheld IRS, net amount and portfolio summary on one screen.

![Executive dashboard](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_35.png)

## 8. Reports, accounting and litigation

**36.** **Litigation** — dossiers per unit + tenant with automatic reference, statuses, events, actions, attached documents and full dossier PDF export.

![Litigation](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_36.png)

**37.** **Accounting export** — CSV/XLSX profile, period, preview with validated closing totals, account mapping and export with batch history.

![Accounting export](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_37.png)

**38.** **Rent roll** — active leases with unit, tenant, rent, deposit, dates, payment status and last increase; CSV, Excel or PDF export.

![Rent roll](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_38.png)

**39.** **Annual map** — income by unit and expenses by category, month by month, with year totals and CSV, Excel or PDF export.

![Annual map](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_39.png)

**40.** **Valuations** — value history per unit; the latest valuation updates the current value used for IMI/VPT and insurance.

![Valuations](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_40.png)

**41.** **Home — Portfolio summary** — occupancy, debt aging, top debtors, upcoming due dates, leases ending and monthly received vs expenses flow.

![Home — Portfolio summary](../PropertyManagerFL.UI/wwwroot/images/App/en/PropertyManagerFL_41.png)
