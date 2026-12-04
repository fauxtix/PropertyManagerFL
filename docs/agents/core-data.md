# Core data — agent playbook

Properties, units, tenants, guarantors, owner and uploaded images. Read this before changing those
screens or their repositories.

## Model and invariants

- `Imovel` 1–N `Fracao` (`Fracao.Id_Imovel`). A unit is free/occupied through `Fracao.Situacao` and
  the active lease; do not infer occupancy from the tenant list alone.
- `Inquilino` belongs to a unit and has `Ativo`, `SaldoCorrente`, `SaldoPrevisto`, `IRSAnual`,
  `Vencimento`, `EstadoCivil`. Tenant lookups use `Ativo = 1 AND Data_Saida IS NULL`; do not filter
  only by `Ativo`.
- `Fiador` belongs to the tenant (`Fiador.IdInquilino`) and is optional in the lease
  (`ID_Fiador = 0`). Guarantor rules live in [contracts.md](contracts.md).
- Deleting a lease is a **hard delete** (`usp_arrendamentos_Delete`) that also frees the unit. To end
  a lease with history use `EndLease` instead — see [leases.md](leases.md). Never delete a lease,
  tenant or unit to "clean" data; ask first.
- Images: `ImagemFracao` / `Fracao.Fotos`. Uploads go to the `uploads` folder through
  `ImagesController.Save`/`upload`, which use `SafePath` to keep the path inside the root. Keep that
  guard when adding upload endpoints.

## Validation and mapping

- FluentValidation validators live in `PropertyManagerFL.Application/Validator/`; the API and UI
  register them in their own `Configuration/*.cs` files.
- AutoMapper profiles exist in both `Api/Configuration/AutoMapperConfig.cs` and
  `UI/Configuration/AutoMapperConfig.cs`. Add a profile to both when the UI needs it.
- NIF/identity fields are plain strings; do not parse or reformat them, and do not assume they are
  numeric.

## Key files

- `PropertyManagerFL.Core/Entities/{Imovel,Fracao,Inquilino,Fiador,Proprietario,ImagemFracao}.cs`
- `PropertyManagerFL.Infrastructure/Repositories/{Imovel,Fracao,Inquilino,Fiador,Proprietario}Repository.cs`
- `PropertyManagerFL.Api/Controllers/{Imoveis,Fracoes,Inquilinos,Fiadores,Proprietarios,Images}Controller.cs`
- `PropertyManagerFL.UI/Pages/{Imoveis,Fracoes,Inquilinos,Proprietario}/*`
- `PropertyManagerFL.UI/Components/FileUploadComponent.razor`

## Verify

Build + tests, then create/edit one property, one unit, one tenant and one guarantor. Confirm the
unit status, the tenant list filter and the uploaded image still work. Do not use real tenant data in
tests.
