# User Manual — Property Manager

> Practical guide to the **Property Manager** application: properties, units, tenants, lease agreements, rents, payments, expenses, documents, messages, calendar and administration.
>
> Written for the application's single user. No programming knowledge is required.
>
> 💡 This manual is available **inside the application**: click the `?` button in the **top bar** to open it in a dialog without leaving the page you are on.
>
> 💡 The **book icon** button, next to `?`, opens the **Operations guide** — a shorter companion focused on unpaid/partial rents and how alerts work.

---

## Contents

- [Scope and limitations (Portugal)](#scope-and-limitations-portugal)
- [1. Getting started](#1-getting-started)
- [2. Overview and navigation](#2-overview-and-navigation)
- [3. Dashboard](#3-dashboard)
- [4. Properties](#4-properties)
- [5. Units](#5-units)
- [6. Tenants](#6-tenants)
- [7. Leases](#7-leases)
  - [7.6 Litigation (dossier)](#76-litigation-dossier)
- [8. Rents and payments](#8-rents-and-payments)
- [9. Expenses](#9-expenses)
- [10. Contacts, owner and documents](#10-contacts-owner-and-documents)
- [11. Messages, notifications and calendar](#11-messages-notifications-and-calendar)
- [12. Letter templates](#12-letter-templates)
- [13. Calculators and maps](#13-calculators-and-maps)
- [14. Administration](#14-administration)
- [15. Troubleshooting](#15-troubleshooting)
- [16. Frequently asked questions](#16-frequently-asked-questions)
- [Appendix A — Main routes](#appendix-a--main-routes)

---

## Scope and limitations (Portugal)

> **This application is for Portugal.** The UI and templates are available in four languages, but the tax, registry and coefficient rules are Portuguese. Translating the UI or a template does not change the jurisdiction.

- **It is not professional advice.** Confirm values, deadlines and obligations with an accountant, lawyer, the Portuguese Tax Authority, the municipality or the land registry.
- **Currency.** Amounts are always in euros, regardless of the language: the symbol is `€` and separators/order follow the active culture.
- **IMI and VPT are estimates.** The official VPT is on the Caderneta Predial; IMI depends on the municipal coefficient and may include exemptions/reductions the application does not apply. The coefficient is updated manually.
- **IRS and income.** The rate is configurable and does not distinguish residents from non-residents; it does not replace tax returns. The minimum annual and monthly income thresholds for IRS (Portuguese personal income tax) used by the application are configurable by the installation, must be reviewed annually and are not permanent legal values.
- **Rent coefficients and letters.** The annual coefficient is entered manually; letter deadlines and renewal/revocation rules are configurable but do not legally validate the action.
- **Portuguese data.** Portuguese NIFs are validated; a foreign tax ID may be rejected. Caderneta Predial/Matriz, energy certificate, gas inspection, licence and insurance are informational records — confirm their legal validity.
- **What the application does not do.** It does not issue certified invoices/electronic receipts/e-fatura/SAF-T, report leases to the Tax Authority, file IMI/IRS, or handle debt collection/eviction. Receipts are internal records.
- **Personal data.** The application stores NIFs, identification, income and documents; backups contain personal data. Restrict access, define retention, and remember that archiving does not delete.

> These limitations apply in particular to sections 5 (units), 6 (tenants), 7 (leases), 12 (letter templates), 13 (calculators) and 14.2 (backups).

---

## 1. Getting started

### 1.1 Signing in

1. Open the application address in your browser.
2. Enter your **email** and **password**.
3. Click **Sign in**.
4. If you do not have an account yet, use the **register** link on the sign-in screen (in some installations accounts are created by the administrator).

### 1.2 Choosing a language

1. In the top bar, use the **language selector**.
2. Choose **Portuguese**, **English**, **Spanish** or **French**.
3. The choice is saved in the application settings and reloads the interface.

> 💡 Content you enter (names, addresses, descriptions) is **not translated** — only the interface. You can have the interface in English and your data in Portuguese.
>
> 📄 **UI language ≠ document language.** Issued contracts and letters are always in **Portuguese**, which is the version that prevails. The UI language only changes menus and on-screen text. In **Letter Templates** you can view each template in PT/EN/ES/FR; translated versions are marked as **courtesy translations** (watermark and footer) and do not replace the Portuguese version.

### 1.3 Configuring the Owner (landlord)

The **Owner** is the single landlord — the real user of the application. They are the person who owns the properties, the **sender** of every letter and the **first party** in contracts. In a new installation, start here: while the name, address or postcode is missing, creating leases is blocked.

1. In the sidebar, open **Landlord** (`/ProprietarioPage`).
2. Fill in the personal details: **Name**, **Address**, **Postcode** (free text, e.g. `2870-348 Montijo`), **Birthplace**, **Date of Birth**, **Marital Status**, **Documentation**, **Expiration date**, **NIF** and, if applicable, **IBAN**, **Contacts** and **email**.
3. Click **Save**. If the fields are valid, you are asked to confirm the data (creation/change); **Yes** saves, **No** returns to the form.
4. If any field is missing or invalid, a validation window lists the errors; correct the indicated fields and save again.
5. When saving succeeds, you return to **Settings** (`/admin/appsettings`).

> 💡 There is only **one** Owner record. Do not create a second one: these details are the sender of all letters (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) and the first party in the contract.

### 1.4 Creating your first property

1. In the sidebar, open **Properties** (`/imoveis`).
2. Click **New** (the green `+` button).
3. Fill in the identification details and the **address** of the property.
4. Click **Save**.

### 1.5 Creating your first unit

1. Open **Properties** and select the property.
2. Add a **unit** — for example an apartment or a shop.
3. Fill in the unit identification, the **rent**, the **type** and the **status**.
4. You can upload **images** of the unit in the image manager (`/fracoes/imagesmanager`).

### 1.6 Creating your first tenant

1. In the sidebar, open **Tenants** (`/inquilinos`).
2. Click **New** and fill in the personal and contact details.
3. If applicable, associate a **guarantor**.
4. Save.

### 1.7 Creating your first lease

1. Open **Leases** (`/arrendamentos`).
2. Click **New**.
3. Associate the **unit** and the **tenant**, then enter the start date, term and rent amount.
4. Save. From here you can generate the contract and related letters.

### 1.8 «I want to do X → I go to Y» table

| I want to… | Go to… | Route |
|---|---|---|
| See the general summary | Home | `/` |
| Configure the landlord's details | Landlord | `/ProprietarioPage` |
| Manage properties | Properties | `/imoveis` |
| Manage units and images | Properties → unit | `/fracoes/viewunits` |
| Manage tenants | Tenants | `/inquilinos` |
| Manage leases | Leases | `/arrendamentos` |
| Process monthly rents | Payments → Process rents | `/monthlyrentprocessing` |
| Record payments | Payments → Maintenance | `/recebimentos/manutencao` |
| Manage expenses | Expenses → Maintenance | `/despesas/manutencao` |
| Edit letters | Administration → Letter templates | `/LetterTemplates` |
| See notifications | Bell in the top bar | `/notifications` |
| Open the calendar | Calendar | `/scheduler` |
| Settings and backups | Maintenance | `/admin/appsettings` |

---

## 2. Overview and navigation

### 2.1 Top bar

It contains:

- The **sidebar toggle** button.
- The application name.
- The **help** button (`?`) — opens this manual without leaving the page.
- The **book icon** button — opens the **Operations guide** (unpaid rents, partial payments and alerts).
- The **notifications bell**.
- The **language selector**.
- The **username** (link to manage the account).
- The **light/dark theme** button.
- The **sign out** option.

### 2.2 Sidebar

The menu is organised into groups:

- **General** — Home, Properties, Tenants, Leases, Expenses, Payments, Calculators, Contacts, Documents, Messages and Calendar.
- **Administration / maintenance** — Logs, Settings, Database backup and Files backup.

Groups with children expand/collapse when clicked. The active item is highlighted.

### 2.3 Grids

Almost all listings use a grid with a toolbar. The most common operations are:

| Action | How |
|---|---|
| Search | Search box in the grid toolbar |
| Sort | Click a column header |
| Export | `PdfExport` or `ExcelExport` in the toolbar |
| Expand/collapse rows | Expand/collapse buttons in the toolbar |
| Create | **New** button |
| Edit / delete | Buttons on the row or the context menu |

> 💡 In some grids, right-clicking opens a **context menu** with quick actions (late-payment letters, rent updates, etc.).

---

## 3. Dashboard

The home page (`/`) shows the general indicators: a summary of properties, tenants, leases, rents and expenses, plus alerts and recent activity.

- Use the cards to jump to the corresponding area.
- If a figure is out of date, refresh the page (F5).
- The dashboard **alerts** are the same ones shown by the notifications bell — they are not different warnings per page.

---

## 4. Properties

Page: **Properties** (`/imoveis`). An alternative view is available at `/properties`.

### 4.1 What is a property

A **property** is the top level: a building, a house or a set of units. **Units** live inside it.

### 4.2 Create and edit

1. Click **New**.
2. Fill in the identification and address.
3. Save.
4. To change it, use the edit button on the grid row.

### 4.3 Export and search

The grid allows searching, sorting and exporting to PDF. When a property is selected, **Export PDF** generates the **Property Summary**: a header with the photo and property details, followed by one card per current (non-alienated) unit with type, typology, floor/side, rent, areas, bathrooms, checked amenities, energy certification, conservation state, matrix article, habitation licence and remarks. Alienated units are not included.

---

## 5. Units

Pages: **Units** (`/fracoes/viewunits`) and **Image manager** (`/fracoes/imagesmanager`).

### 5.1 What is a unit

A **unit** is a division inside a property — for example an apartment, a shop or a garage. The **lease** and the **rent** are associated with the unit.

### 5.2 Main fields

- Identification and description.
- **Unit type** and **status** (for example available or rented).
- **Rent** and **municipal property tax (IMI)** value.
- Associated **insurance**.
- **Active / inactive**.

> 💡 Clearing **Active** automatically changes the **status** to **Reserved**: an inactive unit cannot remain "Rented". Re-activating the unit sets it to **Available**.

### 5.3 Images

1. Open the image manager (`/fracoes/imagesmanager`).
2. Select the unit.
3. Upload one or more images.
4. Confirm the upload; the images become available in the unit view.

> 💡 If the upload fails with `Access to the path ... is denied`, the server upload folder is not writable — ask the administrator to fix the IIS permissions.

---

## 6. Tenants

Page: **Tenants** (`/inquilinos`).

### 6.1 Creating a tenant

1. Click **New**.
2. Fill in the **name**, **contacts** and identification details.
3. If applicable, associate a **guarantor**.
4. Save.

### 6.2 The tenant record

The record brings together:

- Personal and contact details.
- Uploaded **documents** (`DocumentosInquilino`).
- **Current balance** (`SaldoCorrenteInquilino`) — what is owed or in credit.
- Associated leases.

### 6.3 Updating the rent amount

There are two ways:

- **Manually**: in **Leases**, select the lease and choose **Update rent amount** in the toolbar (opens `/updaterentvalue/{id}` for the lease's tenant). In the dialog you can choose the **coefficient year**; the new value is `rent × coefficient`, rounded to the cent.
- **By letter**: via **Leases → Rent update** (`/updaterentsletter`).

> ℹ️ The rent increase letter generated from **Leases** uses the tenant's latest manual increase and the coefficient of its **reference year**. The valid window runs from `Data_Fim - PrazoEnvioCartaAumento` to `Data_Fim` (inclusive); outside it, a non-blocking warning is shown. A deadline of `0` disables the warning.

### 6.4 Quick letters

The tenant context menu can generate directly:

- **Late-payment letter**.
- **Cancellation / contract opposition letter**.
- **Rent update letter**.

> ⚠️ Before generating a letter, check that the lease and tenant details are correct — the letter uses the stored values.

> ℹ️ The generated lease uses the landlord's **IBAN**, the **deposit** set in Settings (rent × months) and the **energy certificate validity** (unit issue date + configured years).

> ℹ️ Issued documents are always in **Portuguese** and use the `_Portugues` template; amounts are always in **euros**. The default language in **Admin → Settings** only affects the interface. To read a template in another language, use **Letter Templates → Document language**: EN/ES/FR versions are courtesy translations, marked with a watermark and footer, and the Portuguese version prevails. You do not need to change the application language to issue Portuguese documents.

### 6.5 Archiving a tenant or guarantor

- The grid button with the box icon changed from **Delete** to **Archive**. It sets `Ativo=0` and appends a note with the decision date; it does not delete records.
- Leases, receipts, documents, history and notifications remain queryable, including old contracts.
- A tenant or guarantor with an active lease cannot be archived: end the lease first. The record stays in the grid with **Active** unchecked.
- The **Tenants** list shows only **Active** records by default; use **All** to see archived ones and **Reactivate** (arrow icon) to make them active again. Archiving an already archived record only shows a notice and changes nothing.

### 6.6 Removing a fraction from the portfolio

In **Properties**, use **Remove from portfolio** on the fraction. The fraction becomes read-only history; nothing is deleted. Leases, tenants, payments, expenses and documents remain, and received rent still counts in statistics. Removal is only allowed without an active lease, debt or pending batch. It is final and cannot be reversed. The Properties grid shows all properties and indicates whether they are **Active** or in **History** (portfolio); occupancy is shown at the fraction level. Fractions outside the portfolio are read-only.

---

## 7. Leases

Page: **Leases** (`/arrendamentos`).

### 7.1 What is a lease

A lease links a **tenant** to a **unit**, with a start date, term and rent amount. The application warns when a contract is nearing its end or when rents are overdue.

### 7.2 Creating a contract

There are two buttons, depending on whether the contract already exists:

| Button | When to use | What the application does on save |
|---|---|---|
| **New** | A contract starting now with no history in the application. | Creates the lease and automatically generates the first rent and the deposit. The tenant's current balance is updated with the initial payments. Term, automatic renewal, supporting documents and deposit follow **Admin → Settings**. |
| **Existing** | A contract already signed or in progress whose history is not registered in the application. | Does not generate the initial rent or deposit. Asks for the **last payment date**, calculates the amount already due and lets you tick **Up-to-date payments** or enter the amount **Due value**; that amount is recorded in the tenant's current account as the balance at that date. |

**New**

1. Click **New**.
2. Select the **unit** and the **tenant**.
3. Enter the **start date**, **term** and **rent amount**.
4. Save.

**Existing**

1. Click **Existing**.
2. Select the **unit** and the **tenant** and enter the contract's real **start date**.
3. Enter the **last payment date** (it must be recent: from the first day of the month two months ago).
4. If payments are up to date, tick **Up-to-date payments**; otherwise confirm the amount **Due value**.
5. Save.

> ℹ️ At the end, in both cases, the application asks whether to **Issue contract**. With **Existing** this records the already-signed document; the lease is registered even if you do not issue it.

> ⚠️ The unit cannot have another active lease registered. **Existing** does not replace **New** for new contracts: it does not create the initial rent or deposit.

> ⚠️ To create or save a lease, a landlord, property, unit and tenant must be registered. Until then, the **New**, **Existing** and **Save** buttons are disabled and a warning is shown.

### 7.3 Grid actions

The toolbar and context menu allow you to:

- **Issue contract** — for active leases, generates the contract and records the document; it also allows regeneration when the contract is marked as issued but has no document recorded.
- **View the contract** (`View contract`).

> ℹ️ Issuing requires a valid landlord, unit and tenant. If the lease has a guarantor, the guarantor data must also be valid; if any required data is missing, the application shows an error and leaves the lease unchanged. If the lease has no guarantor, the third-party block is omitted from the generated document; when present, the guarantor's tax number is filled in.

> ℹ️ While the contract is being generated, the application blocks actions and shows the current step. When it finishes it always shows the result: contract issued or error. On error, the message includes a reference (Ref.) to locate the entry in **Administration → Logs**.
- **Extend the contract term**.
- **Update the rent amount** (changes the unit's rent, used by monthly rent processing).
- **Update rents** and generate the corresponding letter.
- Check the tenant's **current balance** on the tenant record.

> In **History**, only **View the contract** is available, and only when the contract has been issued; actions that change the lease require an active lease.

### 7.4 Ending a lease (archiving)

1. In the **Active** view (default), select an active lease.
2. Click **End lease** in the toolbar — it is enabled only for an active selection.
3. Enter the **leave date**, **reason** and, optionally, **notes**; confirm.
4. The lease moves to **History**. In **All**, the **State** column shows which leases are active and which are historical.

Ending is **transactional**: it sets the leave date, frees the unit, writes history and appends `Contrato já não está ativo; decisão tomada em <date>` to the lease, tenant and eligible guarantor notes. Nothing is deleted — tenants, guarantors and leases remain queryable. The tenant is archived; the guarantor is archived only when it has no other active lease.

> ⚠️ Outstanding debt **does not block** termination, but it raises a warning alert with a suggested action to settle the debt.

> ℹ️ The dialog also shows a non-blocking reminder about the **revocation letter**: it uses the configured send/response deadlines and asks for confirmation when there is no sent letter, the response is overdue, or the letter was sent too late. The lease date is never changed automatically.

> 💡 `Data_Fim` is read-only. **Automatic renewal** only raises an alert to confirm the term; it never changes the date silently. To update the term, select the lease in **Leases** and use **Extend the contract term** in the toolbar. Each action adds the contract term to the current `Data_Fim`; if the term expired years ago, several actions may be needed.

### 7.5 Update coefficients

In **Leases → Coefficients** (`/updatecoefficients`) you can manage the coefficients used to calculate annual rent updates.

> ℹ️ `Year` must have 4 digits and the coefficient must be between 0 and 10 (up to 5 decimal places); both `.` and `,` are accepted as the decimal separator. If saving fails, the toast shows the reason and a correlation ID — look for the same ID in the application logs.

> ℹ️ In **Update rent amount** you can choose the **coefficient year** (the current year by default). The proposed value is `rent × coefficient`, rounded to the cent (e.g. 400 € × 1.0256 = 410.24 €). The "already updated" warning is checked against the selected reference year.

> 💡 Depending on the installation settings, the *Leases* menu may appear with submenus (Maintenance and Rent update) instead of a single item.

### 7.6 Litigation (dossier)

Page: **Disputes** (`/litigios`).

A dispute is a **dossier per unit + tenant** — not per lease. An existing dossier does not disappear when the lease moves to **History**: it remains under **Disputes** for consultation (and for editing, if it is still open). **You cannot create a new dossier from a lease in History** — **New dispute** requires a rented unit with an active lease. Each dossier has an automatic reference `LIT-YYYY-NNN`, a category, motive, start date, state and notes.

Open a dispute only when the situation cannot be settled amicably — for example, unpaid rent with no agreement, failure to carry out repairs, or refusal to vacate the unit at the end of the lease after the revocation letter. An instalment plan can be tracked under **Payments → Maintenance** with partial payments, without a dossier. If a dossier is opened and an agreement is then reached, close it as **Resolved — Remains rented**. The application does not record who won or lost: use the **motive** and **notes** for the outcome. Revocation letters and alerts **do not open dossiers automatically**.

1. In **Disputes**, click **New dispute**.
2. Pick the **property** (active properties with rented units only) and then the **rented unit** of that property; the **tenant** is informative only and is filled from the unit's active lease.
3. Pick the **category** (manage the list in **Categories**), enter the **motive** and the **start date** (cannot be in the future).
4. Save.

Rules:

- There can be only **one open dossier per unit + tenant**; several motives live in the same dossier. Dossiers for other tenants, former tenants or already closed ones may coexist.
- Creating a **new dispute** is limited to **rented units** (with an active lease); situations after the lease ends are not handled in this application. Existing dossiers remain available for viewing/editing even after the lease moves to **History**.
- While the **current tenant/lease** has an open dossier the unit is blocked for editing and deletion (**In dispute**); rents, payments and receipts keep working. A former tenant's dossier does **not** block the unit.
- **States**: **Open**, **In negotiation**, **In progress**, **In court** (open) and **Resolved** / **Unresolved** (closed). Between open states you can move freely.
- Close with **Resolve dispute**: choose the state (**Resolved** or **Unresolved**), the closing date (between the start, the last non-annulled event and today) and, when applicable, the **outcome**: **Remains rented** or **Unit became available** — the latter ends the lease through the normal lease termination flow. The outcome records the fate of the unit, not who won: **Remains rented** also covers an agreement with the tenant, and **Unit became available** does not require a court decision. You can add **closing notes**. A closed dossier **does not reopen** and becomes read-only.
- **Events** (in the dossier): type **Note**, **Communication**, **Court**, **Payment** or **Other**, with a date (never before the dossier start) and a description. They can be edited while the dossier is open, but **are never deleted**: use **Annul event** and give the reason; the event stays recorded as annulled.
- **Actions**: dossier tasks (e.g. "send registered letter"), with a description, an optional due date and, optionally, a **Linked event**. That list shows the dossier's own events that have not been annulled (format `date - description`); if the dossier has no events yet, the list shows only **No linked event** and a hint to add an event first under **Events**. Choose **No linked event** to remove the link. If the linked event is annulled, it stays visible in the list marked as **(annulled)**. Actions stay **Pending** until marked **Completed** or **Cancelled**; pending actions past their due date show as **overdue** and a dossier cannot be closed while it has pending actions.
- **Documents**: click **Attach document**, enter an optional description and choose a file up to **20 MB** (PDF, Word, Excel, text, images, `.msg`/`.eml` e-mail and `.zip`); the upload starts immediately. The same file name cannot be repeated in a dossier. PDFs open in the in-app viewer; deleting a document removes both the record and the file.
- **Categories**: managed in **Categories**; an inactive category no longer appears for new dossiers but is kept on existing dossiers and cannot be deactivated while it is in use.
- **Lease letters**: the dossier detail shows the overdue-rent and revocation letters (sent and reply) recorded on the lease; the warning at the top of the page reminds that they are part of the process.
- On existing dossiers, **Edit dispute** lets you change category, motive, notes, state, unit and lease (the lease must belong to the chosen unit).
- After closing, data, events, actions and documents are **read-only**.
- The **dashboard** at the top shows the number of dossiers per state and pending/overdue actions.
- **Export PDF**: in the dossier detail, the **Export PDF** button generates the complete dossier as a PDF (identification, actions, events, documents and lease letters), in the interface language, with a preview to download or print. Documents are listed; the files are not embedded in the PDF.
- From the **tenant** history (tenants grid, **Disputes** tab) and from the **unit** (gavel button **In dispute** in the units grid) the list opens already filtered; use **Show all** to clear the filter.

**Complete flow (from opening to closing):**

1. **Open the dossier** with **New dispute** (property → rented unit → category, motive and start date).
2. **Record events** under **Events** (Note, Communication, Court, Payment or Other) with date and description; use **Annul** with a reason to correct a record (it is never deleted).
3. **Create actions** under **Actions** (tasks/deadlines), optionally linking each one to an event; mark them **Completed** or **Cancelled** when done.
4. **Attach documents** with **Attach document** (up to 20 MB per file); PDFs open in the in-app viewer and deleting a document removes both the record and the file.
5. **Update the state** between **Open**, **In negotiation**, **In progress** and **In court** as the case progresses.
6. **Resolve dispute** when finished: choose **Resolved** (with outcome **Remains rented** or **Unit became available**) or **Unresolved**, enter the closing date (not before the start or the last non-annulled event, and not in the future) and the closing notes. If you choose **Unit became available**, the lease is terminated in the same step.
7. **Export PDF** at any time (open or closed) to get the complete dossier; after closing, the dossier is read-only.

---

## 8. Rents and payments

Pages: **Payments → Maintenance** (`/recebimentos/manutencao`), **Process rents** (`/monthlyrentprocessing`) and **Payments dashboard** (`/payments/dashboard`).

### 8.1 Recording a payment

1. Open **Payments → Maintenance**.
2. Click **New** (or equivalent).
3. Select the **tenant**, the **concept**, the **amount** and the **date**.
4. Save.

The grid allows searching, sorting and exporting to Excel.

### 8.2 Monthly rent processing

1. Open **Payments → Process rents** (`/monthlyrentprocessing`).
2. Confirm the **month/year** and the criteria.
3. Review the preview of the rents to be processed.
4. Confirm the processing.

> ⚠️ The batch is created with **every rent marked as paid** (`ValorRecebido` = rent,
> `ValorEmFalta` = 0). Use the confirmation screen to correct who did not pay or paid only part:
> enter the amount received (0 for “not paid”, an intermediate amount for a partial payment).

> ⚠️ Batch processing creates several records at once. Always review the list before confirming.
>
> 💡 The step-by-step for “paid in full / paid part / did not pay / paid later” is in the
> **Operations guide** (book icon next to `?`).

> ⚠️ Only **active** leases within their term generate rents. Ended leases stay in history and produce no new records.

> ℹ️ Leases start on the **1st day of the month**; the start month is included in that month's
> processing, provided the lease is active and the unit rent is filled in.

> ℹ️ If no leases or units are registered, the **New** button is disabled and the reason is shown. The page no longer stays on "Preparing data".

> ℹ️ When generating rents for the selected month/year, the app distinguishes three situations: **no active leases**, **active leases with no rents eligible for the period** (for example, leases with an end or move-out date before that month), and **an error generating the payments**. Each situation shows its own message; if it is an error, check the logs.

### 8.3 Payments dashboard

The dashboard (`/payments/dashboard`) summarises payments by period and helps you track what has been paid and what is outstanding.

If no payments are registered, the dashboard shows **No data to display** instead of zero-value cards and empty grids.

The dashboard also shows **Net amount** and **IRS withheld** (Portuguese personal income tax) for the current and previous year. The rate in force when each month was processed is stored with that processing run; runs created before the migration use `25%` as the backfilled rate.

### 8.4 Settling payments and partial payments

In the **Payments → Maintenance** grid, each payment has two actions:

- **Settle** (✓) — settles the **full outstanding amount** in one go. It is only available for rents
  that are **overdue** or **partially paid**; a fully paid rent has nothing to settle.
- **Edit** (✏️) — records a **partial amount paid**. "Outstanding" shows what remains and the record is marked **partially paid**. For "pay as you can", edit the payment and enter the **total paid so far** (sum of the instalments); once it reaches the expected amount, the record becomes **Paid**.

For a **rent**, the **trash icon** does not delete history: it opens **“Mark rent as unpaid”**. The
row remains, with `ValorRecebido = 0` and `ValorEmFalta` equal to the expected amount, and the debt
is posted to the tenant's current account. Use it when the tenant did not pay; use **Settle** when
the outstanding amount is received later.

> 💡 The **Operations guide** (book icon in the top bar) describes the four rent-month scenarios and
> the processing limitations.

---

## 9. Expenses

Pages: **Expenses → Maintenance** (`/despesas/manutencao`), **Expense types** (`/despesas/tipodespesas`) and **Expenses dashboard** (`/expenses/dashboard`).

### 9.1 Recording an expense

1. Open **Expenses → Maintenance**.
2. Click **New**.
3. Fill in the **description**, **amount**, **date** and **expense type**.
4. Save.

### 9.2 Expense types

In **Expense types** you can create, edit and organise the categories used when recording expenses.

### 9.3 Charts

The dashboard shows expenses by type and over time (line and pie charts). Hover over a point to see the exact value.

> ℹ️ The IRS calculation uses the **IRS rate (%)** set in Settings (25% by default). Older databases that stored the rate as a fraction (`0.25`) are automatically converted to `25`.

---

## 10. Contacts, owner and documents

### 10.1 Contacts

Page: `/contactos`. Stores useful contacts (administrators, condominiums, suppliers, etc.).

### 10.2 Owner

Page: **Landlord** (`/ProprietarioPage`; the old `/Proprietario` route redirects there). Holds the details of the **single landlord** — the real user of the application and owner of the properties.

- **Sender and first party:** these details fill the sender block of every letter (`NomeSenhorio`, `MoradaSenhorio`, `CodigoPostalSenhorio`) and the first party of contracts. Set them up before creating properties, units and tenants; without a **name**, **address** and **postcode** you cannot create leases.
- **Required fields:** **Name** (5 to 60 characters), **Address** (up to 60), **Postcode** (free text; may include the locality, e.g. `2870-348 Montijo`; the format is not validated), **Birthplace** (up to 50), **Date of Birth** (before today), **Marital Status**, **Documentation** (up to 75), **Expiration date** and **NIF** (9 valid digits). **Contacts** (up to 20), **email** (up to 128) and **IBAN** are optional; if you fill in the IBAN it is validated (format and check digit). The postcode is used in letters and contracts exactly as entered (including the locality); the user assumes the risk of the format.
- **Save:** the **Save** button validates the fields and lists the errors in its own window; if anything is missing or invalid, nothing is saved. If valid, you are asked to confirm a summary of the data to create/change; it only saves after **Yes** and, on success, returns to **Settings** (`/admin/appsettings`).
- **Single record:** the application assumes the first `Proprietarios` row; never create a second one. If duplicates exist in the database, do not delete them without confirming first.

### 10.3 Documents

Page: **Documents** (`/documentos`). This is the landlord's **reference library**: one place to keep and consult portarias (official ordinances), rent-update rules, IRS/IMI changes, model letters and property registers — the old version, the evolution and the current one — without searching through each property or tenant record. For tenant-specific documents, use the tenant record.

- **Create:** **New** → choose the **Category** (Properties, Units, Tenants, Leases, Payments, Other) and the matching **Type** (for example, *Rules and regulations*, *Property registers*, templates and letters) → fill in **Title** and **Synopsis** → upload a PDF or paste the page URL into the **URL** box. The category follows from the selected type.
- **Open:** clicking the PDF icon opens an **external link** (`http://` or `https://`) in a new tab, or shows an **uploaded PDF** in the built-in viewer. The link you copied or the stored file is always at hand.
- **Manage:** the grid supports filtering, grouping, sorting and searching; the export button produces a PDF of the list.
- **History:** to track changes (for example, a 2024 rule and a 2027 one), create one entry per version and identify it in the title/synopsis and by date. The app has no "current" flag: old and current entries coexist in the list.

Example: you found a page about the new 2027 rental law — copy the URL, create an entry under **Other → Rules and regulations**, paste the link and note in the synopsis why it matters. From then on, the PDF icon opens the page directly.

### 10.4 Reports and accounting export

The **Reports** menu groups four screens plus the **Portfolio overview** block on the Home page. They help track the portfolio, close the month with the accountant without re-entering data and keep each unit's value history; they do not create ledger entries or replace accounting. The detailed guide is in `docs/RELATORIOS.md`.

- **Accounting export** (`/relatorios/exportacao-contabilidade`)
  - **Purpose and situations:** hand the accountant the month's rents/receipts and expenses already mapped to destination accounts; reconcile totals before exporting; keep a batch history. Expenses are portfolio-wide (no cost centre per unit) and the application does not issue certified invoices, e-fatura/SAF-T or replace accounting software.
  - **How to use:** choose or create a profile and fill in the required fields (name, CSV/XLSX format, separator, decimal, encoding, date format); in the **accounting mapping** associate rents, receipt types and expense categories/types with a destination account (expense type takes priority over category) and **save the profile**. Set the period and include rents and/or expenses; **Preview** validates unmapped origins, shows file vs application totals, reconciliation and the first rows; only then **Export CSV/XLSX**. Changing the profile or period clears the preview and requires a new preview; re-exporting the same profile/period asks for confirmation. The history records every batch.
  - **Files:** CSV detail with the profile's separator/decimal/encoding/date format (BOM by default; choose `utf-8` for no BOM); XLSX with **Movimentos** and **Resumo** sheets. Only movements with a non-zero amount are exported; text starting with `=`, `+`, `-` or `@` is neutralised in CSV.
- **Rent roll** (`/relatorios/rent-roll`): **Purpose:** list active leases for reviewing terms, renewals, handovers or checking with the accountant. **How to use:** browse the grid (unit, location, tenant, NIF, contact, rent, deposit, dates, payment status, last increase) and export CSV, Excel or PDF; the header shows the number of leases and total monthly rent.
- **Annual map** (`/relatorios/mapa-anual`): **Purpose:** month-by-month annual view for year-end closing and checking with the accountant. **How to use:** choose the year; view income by unit, expenses by category and monthly totals; export CSV (everything in one file) or Excel/PDF per grid. It includes all units with receipts in that year (including inactive/outside-portfolio ones) and portfolio-wide expenses; it is not a per-unit result.
- **Valuations** (`/relatorios/avaliacoes`): **Purpose:** per-unit value history to track appreciation and update the current value used for IMI/VPT and insurance. **How to use:** filter by unit (all units are shown with `(Inactive)`/`(Outside portfolio)`), use **New valuation** (active units still in the portfolio only) or edit/delete in the **Actions** column; export CSV, Excel or PDF. Date and amount (> 0) are required; valuer and notes are optional. A newer valuation updates the unit's current value; editing/deleting the one that defined the value applies the previous one, if any.

On the **Home** page, the **Portfolio overview** block gives a quick reading of the portfolio for the selected year: occupancy (active, in-portfolio units with an active lease), debt aging (0–30, 31–60, 61–90 and more than 90 days), top debtors by tenant, upcoming due dates (10 days), leases ending in 90 days and monthly received-vs-expenses flow.

---

## 11. Messages, notifications and calendar

### 11.1 Notifications

The **bell** in the top bar opens the notification centre. You can also open the full page at `/notifications`.

- Notifications include operational alerts (appointments, rents, letters, contracts).
- Each alert can include a **suggested action** — for example, open the tenant record, record a payment or generate the corresponding letter. The suggestion is a hint for the next step, not a complete explanation.
- Alerts include: overdue rent, a missing overdue-rent letter, rent due soon, a rent update due (lease anniversary), a revocation letter with no reply, a lease marked as issued without a generated document, and a lease terminated with outstanding rent. Alert messages are shown in the UI language.
- Unread messages are highlighted.
- Each alert behaves like a task: use **Mark done** to complete it and **Reopen** to make it pending again. Opening an alert only follows its suggested link — it does not complete it.
- **Mark done does not fix the problem**: it only archives the alert. Fixing the debt or issuing the letter **does not close the alert automatically**; after resolving it, click **Mark done**. If you completed it by mistake, use **Reopen**.
- This is a **single-user** app (one landlord): there is one notification inbox.
- The **revocation letter with no reply** alert is closed by registering the tenant's reply: in the lease edit form, the **Register tenant's reply** button records the response date.
- The **All** tab shows both pending and completed alerts; **To do** shows only pending ones. The bell counter shows pending alerts.
- The panel footer has **Mark all as done** (asks for confirmation); the header icon opens the full list at `/notifications`, which has a button to close it.
- Pending alerts are generated automatically when the API starts, even on a new database; opening the bell does not duplicate them.

> 💡 The “alert → when it appears → what to do → how it closes” table is in the **Operations guide**
> (book icon in the top bar).

### 11.2 Messages

Page: **Messages** (`/messages-modern`; the legacy version is at `/messages`). Lets you send and read messages.

### 11.3 Calendar

Page: **Calendar** (`/scheduler`). Lets you record appointments and view them in a calendar, with event search (`/scheduler/search-events`).

Besides the appointments you create, the calendar automatically receives **`[PMFL]` reminders** (timed events, starting at 09:00) calculated from the deadlines in **Admin → Settings → General → Deadlines and values**:

- sending the rent-update letter (lease anniversary minus the configured notice);
- the effective date of the rent update;
- reviewing the lease term (end date minus the configured notice);
- reply deadlines for letters that were actually sent (revocation and late rent), with a new reminder when the reply does not arrive;
- rent due in the next 10 days.

Reminders are created when the API starts and when the bell/notifications are opened; they are not duplicated and are not deleted automatically (you can delete them in the calendar like any event).

---

## 12. Letter templates

Page: **Letter templates** (`/LetterTemplates`).

### 12.1 What templates are

They are `.dotx` files used to automatically generate letters and contracts (late notices, rent updates, cancellations, lease agreements, etc.).

### 12.2 Editing a template

1. Open **Letter templates**.
2. Select the template from the list.
3. Edit the document in the text editor.
4. To see the result with sample values, use **Preview**.
5. **Save** only when you are satisfied.

### 12.3 Merge fields

Templates contain **merge fields** (for example `«NomeInquilino»`) that are filled with the lease/tenant data when the letter is generated. The sender block uses `«NomeSenhorio»`, `«MoradaSenhorio»` and `«CodigoPostalSenhorio»`, filled from the **Owner** record. Do not delete these fields unless necessary.

> ⚠️ Deleting a template is permanent. Always confirm before deleting.

---

## 13. Calculators and maps

### 13.1 Calculators

The **Calculators** menu includes:

- **Municipal property tax (IMI)** (`/CalculadoraIMI`) — Portuguese municipal property tax calculation.
- **Taxable value (VPT)** (`/CalculadoraVPT`) — VPT calculator (taxable property value).
  VPT is the taxable value used as the basis for IMI. It is usually lower than market value, and the calculator produces only an estimate; the official value is on the Caderneta Predial (property tax document).
  The formula is `Vt = Vc × A × Ca × Cl × Cq × Cv`; fields `A` and `Cv` are filled automatically from the unit and property.
- **Property tax (IMI) coefficient management** (`/ManutencaoCoeficientesIMI`).

> ℹ️ The municipal property tax (IMI) and VPT calculators need registered properties and units. With no data, the dropdowns are disabled, a warning is shown and the **Calculate** button is disabled. For IMI, confirm the VPT and coefficient; for VPT, confirm the unit data and coefficients.

### 13.2 Maps

The pages `/maps` and `/gmap` show the location of properties on a map.

---

## 14. Administration

### 14.1 Settings

Page: **Settings** (`/admin/appsettings`). Configures general parameters such as the default language and automatic rent adjustment.

It also includes **IRS rate (%)** (a percentage; 25 by default), used for the net amount of processed rents and in the dashboards. Changing the default language here only changes the interface; issued letters/contracts remain in Portuguese.

The **Market profile** (PT/ES/FR/EN) sets the app's market: outside `PT`, the **IMI/VPT** calculators — Portugal-specific — are hidden from the menu.

### 14.2 Backups

- **Database** (`/BackupDatabase`) — creates a copy of the database.
- **Files / uploads** (`/backupuploads/1`) — creates copies of the uploaded file folders.

> 💡 Back up regularly and store copies somewhere other than the server.

### 14.3 Logs

- **Application logs** (`/admin/viewapplogs`) — application errors, warnings and events.
- **Login information** (`/admin/logininfo`) — records of sign-ins.

### 14.4 Tables and dashboards

- **Administration panel** (`/admin/adminpanel`) and **table configuration** (`/admin/configapptables`).
- **Summary dashboard** (`/summarydashboard`).

---

## 15. Troubleshooting

| Symptom | Likely cause | What to do |
|---|---|---|
| «Access to the path ... is denied» when uploading files | The server upload folder is not writable | Ask the administrator to fix the IIS permissions |
| Saving the Owner shows a validation window | Required fields are missing (name, address, postcode, birthplace, NIF, identification, expiry, marital status) or values are invalid (NIF, IBAN, email) | Correct the fields listed in the window and save again |
| Grid does not load | API unavailable or database connection failed | Check the logs (`/admin/viewapplogs`) and try again |
| Manual does not open | `docs/Help*.md` file missing on the server | Make sure the `docs` folder was published with the application |
| Data «disappeared» | Active grid filter or a different user | Clear the filters and confirm which account you signed in with |
| Buttons not responding | Page loaded before the Blazor connection was ready | Wait a second and try again; refresh if it persists |

---

## 16. Frequently asked questions

**Do I need to know how to program to use the application?**
No. Everything is done through forms and grids.

**Can I use the application in another language?**
Yes. Portuguese, English, Spanish and French. Choose the language selector in the top bar.

**Is my data deleted when I change the language?**
No. Only the interface changes.

**What happens if I delete a tenant with contracts?**
Tenants are not deleted: they are **archived**. The archive button sets `Ativo=0` and keeps the
history. You cannot archive a tenant with an active lease; end the lease first.

**How do I know whether a rent has been paid?**
Open **Payments → Maintenance** and check **Amount received**, **Outstanding** and **Status**
(filter by tenant if needed). The **payments dashboard** provides the aggregated view. The legacy
current-balance page is not reliable in this version.

**What do I do if the tenant did not pay or paid only part?**
Enter the amount received on the batch confirmation screen (0 for “not paid”) or edit the row in
**Payments → Maintenance**. The step-by-step is in the **Operations guide** (book icon).

**Is the manual updated without restarting the application?**
Yes. The file is read from disk each time you open the dialog.

---

## Appendix A — Main routes

| Area | Route |
|---|---|
| Home | `/` |
| Properties | `/imoveis`, `/properties` |
| Units | `/fracoes/viewunits`, `/fracoes/imagesmanager` |
| Tenants | `/inquilinos`, `/Inquilinos/Detalhe` |
| Leases | `/arrendamentos`, `/updaterentsletter`, `/updatecoefficients` |
| Disputes | `/litigios` |
| Rents | `/monthlyrentprocessing` |
| Payments | `/recebimentos/manutencao`, `/payments/dashboard` |
| Expenses | `/despesas/manutencao`, `/despesas/tipodespesas`, `/expenses/dashboard` |
| Contacts | `/contactos` |
| Owner | `/ProprietarioPage` (the old `/Proprietario` route redirects) |
| Documents | `/documentos` |
| Messages | `/messages-modern`, `/messages` |
| Notifications | `/notifications` |
| Calendar | `/scheduler` |
| Letter templates | `/LetterTemplates` |
| Calculators | `/CalculadoraIMI`, `/CalculadoraVPT`, `/ManutencaoCoeficientesIMI` |
| Maps | `/maps`, `/gmap` |
| Settings | `/admin/appsettings` |
| Backups | `/BackupDatabase`, `/backupuploads/1` |
| Logs | `/admin/viewapplogs`, `/admin/logininfo` |
