---
name: Contracts smoke
description: Verify contract issue flow, optional guarantor, NIF merge fields and contract PDF viewing. Use when touching Arrendamentos, ContractDocumentProcessor, MailMergeController or contract templates.
---

# Contracts smoke

1. From the repository root, read `docs/agents/contracts.md` (and `docs/agents/ui.md` for the PDF viewer).
2. Build and test:
   - `dotnet build PropertyManagerFL.sln`
   - `dotnet test PropertyManagerFL.Tests/PropertyManagerFL.Tests.csproj`
3. Confirm the issue action targets the row actually selected: select one lease, then another, and
   check the confirmation shows `#id â€” tenant (unit)` for the second one.
4. Generate one contract **with** a guarantor and one **without** (`ID_Fiador=0`), in at least two
   template languages. Inspect the DOCX/PDF text:
   - NIF value present and `Â«NIF_Outorgante_3Â»` absent;
   - without guarantor: no third-party heading/identification/clause/declaration/signature and no
     "com fiador"/"con fiador"/"avec un garant"/"with a guarantor";
   - with guarantor: the block remains.
5. Open the contract PDF: the page must fit the dialog width at 100%, and the internal scroll must
   reach the end.
6. Do not change user data to create scenarios without explicit permission; restore any test data
   and delete generated test files/documents. Stop the app and free the ports.

