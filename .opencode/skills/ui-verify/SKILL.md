---
name: UI verify
description: Verify a UI fix or shared component change in the browser. Use when touching PdfViewer or other components used by multiple pages, or when a layout/scroll/zoom issue is reported.
---

# UI verify

1. From the repository root, read `docs/agents/ui.md`.
2. Reproduce on the Development Kestrel instance (API 5001 / UI 7181), not IIS.
3. Measure the real DOM before editing: `e-dialog`, `e-dlg-content`, the viewer container and page
   element. Capture dimensions and scroll values.
4. Change the **host screen** (dialog width/height/class) before changing a shared component. Do not
   add per-screen modes or change shared defaults.
5. Check the UI consistency rules in `docs/agents/ui.md`: existing components/dialogs instead of
   native JS `confirm`/`alert`, themed native controls, Font Awesome 6 icons and transient toasts.
6. Build and test:
   - `dotnet build PropertyManagerFL.sln`
   - `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`
7. Playwright smoke:
   - the touched screen renders correctly and scrolls to the end;
   - one untouched consumer of the shared component still renders as before.
8. Stop the app and free ports 5000/5001/5152/7181.
9. Do not chase the pre-existing `jQuery is not defined` console noise unless a flow fails.

