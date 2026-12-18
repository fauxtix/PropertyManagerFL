# Shared UI components and PDF viewer — agent playbook

Read this before changing a component used by more than one page or debugging a layout/PDF viewer
problem.

## Rule for shared components

- Reproduce in the browser first and measure the real DOM (`e-dialog`, `e-dlg-content`, viewer
  container and page element).
- Change the **host screen** (dialog width/height/class) before changing the shared component.
- Do not add per-screen modes (`Compact`, etc.) or change shared defaults for one screen.
- After one scoped change: build + tests + smoke the touched screen **and one untouched consumer**.

## UI consistency rules

New screens and components must look and behave like the rest of the app:

- **Use the existing components before writing raw HTML/JS:** `ConfirmDeleteComponent` for
  destructive confirmations, `ConfirmAppWarning` for non-destructive confirmations, `SfDialog` for
  create/edit forms, `SfButton` (with icon and standard classes such as `e-primary e-round-corner`,
  `e-outline e-round-corner`, `e-outline e-danger e-round-corner`, `e-success e-round-corner`),
  `SfGrid`, `SfChart`, `SfMessage` for empty states and `SfToast` for transient feedback.
- **Never call native `confirm`/`alert`/`prompt`/`eval` through `IJSRuntime`.** JS interop is only
  for browser capabilities with no app component (e.g. a small ES module to download a generated
  file). Pass strings to JS; a `LocalizedString` argument must use `.Value`.
- **Feedback:** operation success/errors use `SfToast` with a finite `Timeout` (e.g. 4000 ms), never
  a persistent success/error banner. Inline alerts are only for page-load failures or contextual
  preview warnings.
- **Simple HTML controls are allowed** only when they fulfill the objective without a heavier
  component (dense mapping tables, small filters, date/number inputs). They must use
  `theme-tokens.css` tokens/classes (`.form-control`, `.form-select`, `.form-check-input`, `.table`,
  `.report-panel`, `var(--app-*)`) and must be verified in both light and dark themes. Never hardcode
  colours or `table-light` backgrounds.
- **Icons:** use Font Awesome 6 names present in `wwwroot/css/font-awesome/js/all.min.js` (for
  example `fas fa-file-csv`, `fas fa-file-excel`, `fas fa-file-pdf`, `fas fa-save`, `fa fa-edit`,
  `fa fa-trash`, `fas fa-times`). Old FA4 aliases (`fa-file-pdf-o`, `fa-file-excel-o`,
  `fa-file-text-o`) do not render correctly with the loaded kit.
- **Validation and buttons:** disable action buttons while busy or when prerequisites are missing;
  keep the same validation on the server. Changing a form after a preview must invalidate the
  preview.
- **Verify in the browser:** build + tests + Playwright smoke in light/dark theme; confirm dialogs
  are `SfDialog`-based, icons render as SVG, no `[object Object]` text appears and the console has no
  new errors (ignore the pre-existing `jQuery is not defined` noise).

## PdfViewer

- `Components/PdfViewer.razor` is shared by contracts, documents, tenants and lookup cards.
- Keep the shared defaults: `Height="800px"`, `ZoomValue="100"`, no `Compact`, no `ZoomMode`.
- Only the contracts dialog in `Pages/Arrendamentos/Arrendamentos.razor` overrides the host:
  `Width="60%"` and `PdfViewer Height="70vh"`.
- Do not reintroduce `FitToWidth`: it can measure before the dialog reaches its final width and
  render at ~16%.
- Check `.e-pv-page-div` width fits `.e-pv-viewer-container` and that its `scrollTop` can reach the
  end.

## Build / console noise

- If the build fails with MSB3027/MSB3021, stop `PropertyManagerFL.Api`/`UI` (Visual Studio debug
  can relaunch them); do not kill Visual Studio.
- `jQuery is not defined` in the browser console is pre-existing noise on these Blazor pages; ignore
  it unless a flow actually fails.
