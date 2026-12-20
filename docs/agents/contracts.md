# Contracts, guarantor and contract documents — agent playbook

Read this before changing lease creation, contract issuing, the guarantor relation, contract
templates or the contract PDF viewer.

## Issue flow

- `Arrendamentos → Emitir contrato` must resolve the **row actually selected in the grid**. Use the
  selected record and the `issueContractLeaseId` fixed when the dialog opens; never trust a stale
  `SelectedLease`/`LeaseId` (the original bug generated a contract for another tenant).
- The confirmation must show `#<lease id> — <tenant> (<unit>)`. While it runs, `SfSpinner` blocks the
  whole page (page-scoped CSS: `position:fixed`, `z-index:1500`; the theme default is `absolute`/1000
  and the sidebar is 1050) and the label advances through `MsgGerandoContrato` and
  `MsgRegistandoContrato`. `IsIssuingContract` also disables the toolbar/buttons and blocks re-entry.
  When done, success and failure both open a localized result dialog; see
  `TituloContratoEmitidoSucesso`, `MsgContratoEmitidoSucesso`, `TituloErroEmissaoContrato`,
  `MsgErroEmissaoContrato`.
- Failure messages carry a short correlation id (`Ref. XXXXXXXX`) logged with lease/tenant/unit, so
  "check the log" is actionable (`Administração → Logs`). `WrapperMailMerge` must reject non-2xx
  responses and `WrapperContratos.EmiteContrato` must return `string.Empty` (never `"Error"`) so a
  failure can never be treated as a generated document. Do not notify via the bell: this is a
  synchronous flow, the result dialog is the notification.
- The first outorgante of the contract is the single owner (`Proprietarios`): `NomeOutorgante_1`,
  `DataNascimento`, `MoradaOutorgante_1`, `Naturalidade`, `EstadoCivil`, `Identificacao`,
  `ValidadeCC`, `NIF_Outorgante_1` and `IBAN` (stored in `Contrato.IBAN`, not a merge field). These
  fields are validated in `ProprietarioValidator` (see [core-data.md](core-data.md)); the sender
  block of letters is documented in [operations.md](operations.md).
- `ContractDocumentProcessor` handles the optional guarantor and unresolved placeholders; do not
  create a second template or edit the `.dotx` for this.

## Guarantor is optional

- `ID_Fiador=0`/`Fiador=0` means **no guarantor**. `ArrendamentoValidator` and `RequirementsMet`
  must not require one; the form shows **Sem fiador** and `SaveLeaseData` syncs
  `Fiador = ID_Fiador > 0`.
- With a guarantor, the contract keeps the whole third-party block and fills
  `NIF_Outorgante_3`. Without one, `Api/Helpers/ContractDocumentProcessor.cs` removes the heading,
  identification, preamble ("com fiador"/"con fiador"/"avec un garant"/"with a guarantor"), clause,
  declaration, signature and "Article 6 (Garantie)" **in memory before mail merge**.
- After the DOCX is saved and before the PDF, the same helper replaces unresolved placeholders such
  as `«NIF_Outorgante_3»` with the field value. This is the fix for malformed/plain-text NIF fields.
- The place of signature and the licence-issuing municipality are `«LocalEmissao»` in the four
  contract templates (the value is the property's `ConcelhoImovel`). Do not hardcode a municipality.
  Keep `LocalEmissao` in `MergeFieldCatalog.ContractFields` and in `WrapperContratos.EmiteContrato`
  (`aCampos`/`aDados` must stay aligned).

## PDF viewer

- The shared `Components/PdfViewer.razor` keeps `Height="800px"`/`ZoomValue="100"` for all
  documents. Only the contracts dialog overrides the host (`Width="60%"`, `Height="70vh"`).
  Do not add `Compact` or `FitToWidth` (it can render at ~16%).
- Details and verification: [ui.md](ui.md).

## Key files

- `PropertyManagerFL.UI/Pages/Arrendamentos/Arrendamentos.razor`
- `PropertyManagerFL.UI/Pages/ComponentsBase/ArrendamentosBase.razor.cs`
- `PropertyManagerFL.UI/ApiWrappers/WrapperContratos.cs`
- `PropertyManagerFL.Api/Controllers/MailMergeController.cs`
- `PropertyManagerFL.Api/Helpers/ContractDocumentProcessor.cs`
- `PropertyManagerFL.Core/Entities/Contrato.cs`

## Verify

Build + tests, then generate a contract **with** and **without** guarantor in the four templates.
Check the DOCX/PDF text: NIF present (not `«NIF_Outorgante_3»`); no guarantor means no third-party
block; with guarantor means the block remains.
