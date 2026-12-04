# Shared UI components and PDF viewer — agent playbook

Read this before changing a component used by more than one page or debugging a layout/PDF viewer
problem.

## Rule for shared components

- Reproduce in the browser first and measure the real DOM (`e-dialog`, `e-dlg-content`, viewer
  container and page element).
- Change the **host screen** (dialog width/height/class) before changing the shared component.
- Do not add per-screen modes (`Compact`, etc.) or change shared defaults for one screen.
- After one scoped change: build + tests + smoke the touched screen **and one untouched consumer**.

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
