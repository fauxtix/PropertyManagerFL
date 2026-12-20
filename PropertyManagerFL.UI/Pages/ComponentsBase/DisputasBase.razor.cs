using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.Imoveis;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.Infrastructure.Security;
using PropertyManagerFL.UI.ApiWrappers;
using PropertyManagerFL.UI.DirtyTracking;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Inputs;
using Syncfusion.Blazor.Navigations;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.SfPdfViewer;

namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    public class DisputasBase : ComponentBase
    {
        [Inject] protected IDisputaService DisputasService { get; set; } = default!;
        [Inject] protected IDisputaExportService DisputaExportService { get; set; } = default!;
        [Inject] protected IArrendamentoService ArrendamentosService { get; set; } = default!;
        [Inject] protected IFracaoService FracoesService { get; set; } = default!;
        [Inject] protected IImovelService ImoveisService { get; set; } = default!;
        [Inject] protected IInquilinoService InquilinosService { get; set; } = default!;
        [Inject] protected IValidationService ValidationService { get; set; } = default!;
        [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
        [Inject] protected IWebHostEnvironment Env { get; set; } = default!;
        [Inject] protected ILogger<DisputasBase> Logger { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;

        [SupplyParameterFromQuery(Name = "fracaoId")] public int? FracaoIdQuery { get; set; }
        [SupplyParameterFromQuery(Name = "inquilinoId")] public int? InquilinoIdQuery { get; set; }

        protected bool HasQueryFilter => FracaoIdQuery.HasValue || InquilinoIdQuery.HasValue;

        // O DataSource da grid tem de ser uma referência estável entre renders: uma propriedade
        // calculada devolve um novo iterador LINQ e obriga o SfGrid a rebind, fechando os detalhes.
        protected List<DisputaVM> GridData = new();

        protected List<DisputaVM>? Disputas;
        protected List<ArrendamentoVM> Leases = new();
        protected List<FracaoVM> Units = new();
        protected List<ImovelVM> Properties = new();
        protected List<InquilinoVM> Tenants = new();
        protected List<LitigioCategoriaVM> Categories = new();
        protected LitigioResumoVM Resumo = new();

        protected Dictionary<int, List<DisputaPassoVM>> PassosPorDisputa = new();
        protected Dictionary<int, List<DisputaAcaoVM>> AcoesPorDisputa = new();
        protected Dictionary<int, List<DisputaDocumentoVM>> DocumentosPorDisputa = new();

        protected DisputaVM? Selected;
        protected SfGrid<DisputaVM>? DisputesGrid;
        protected SfToast? ToastObj;

        protected bool ShowDialog;
        protected bool ShowPassoDialog;
        protected bool ShowResolveDialog;
        protected bool ShowAcaoDialog;
        protected bool ShowAnnulDialog;
        protected bool ShowCategoryDialog;
        protected bool ShowValidationDialog;
        protected bool ShowDocumentDialog;
        protected bool ShowDocumentViewer;
        protected bool ShowExportDialog;
        protected bool ExportBusy;
        protected byte[]? ExportPdfBytes;
        protected string? ExportDossierTitle;
        protected SfPdfViewer2? ExportViewer;
        private bool _exportLoaded;
        protected bool IsNew;
        protected bool IsNewPasso;
        protected bool IsNewAcao;
        protected bool IsReadOnlyDispute;
        protected string? ErrorMessage;
        protected List<string>? ValidationErrors;

        // dossier form
        protected DisputaVM EditModel = new();

        // event form
        protected DisputaPassoVM? EditPasso;
        protected DisputaVM? DisputaDoPasso;
        protected DisputaPassoVM? PassoToAnull;
        protected string AnnulReason = string.Empty;

        // action form
        protected DisputaAcaoVM? EditAcao;
        protected DisputaAcaoVM? AcaoToRemove;

        // resolve
        protected DateTime ResolveDate = DateTime.Today;
        protected byte ResolveEstado = 5; // 5 Resolvido, 6 Sem resolução
        protected byte ResolveResultado = 1; // 1 mantem, 2 ficou livre
        protected string? ResolveNotas;

        // document upload
        protected SfUploader? Uploader;
        protected DisputaVM? DocumentDispute;
        protected string? DocumentDescription;

        // document viewer (PDFs open in the shared in-app PdfViewer)
        protected DisputaDocumentoVM? ViewingDocument;
        protected string? ViewingDocumentUrl;

        // category form
        protected string NewCategoryName = string.Empty;
        protected bool ShowCategoryEditDialog;
        protected LitigioCategoriaVM? EditingCategory;
        protected string? EditCategoryName;
        protected bool ShowCategoriesPortugueseWarning =>
            !string.Equals(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, "pt", StringComparison.OrdinalIgnoreCase);

        // dirty state (snapshots taken when each dialog opens)
        private DisputaVM? _disputaSnapshot;
        private DisputaPassoVM? _passoSnapshot;
        private DisputaAcaoVM? _acaoSnapshot;
        private DateTime _resolveDateSnapshot;
        private byte _resolveEstadoSnapshot;
        private byte _resolveResultadoSnapshot;
        private string? _resolveNotasSnapshot;
        protected bool ShowDirtyWarning;

        private enum CloseTarget { None, Disputa, Passo, Acao, Resolve }
        private CloseTarget _closeTarget;

        private bool _expandPending;

        protected override async Task OnInitializedAsync()
        {
            await LoadAsync();
        }

        protected override Task OnParametersSetAsync()
        {
            ApplyGridFilter();
            return Task.CompletedTask;
        }

        private void ApplyGridFilter()
        {
            GridData = (Disputas ?? new List<DisputaVM>())
                .Where(d => !FracaoIdQuery.HasValue || d.Id_Fracao == FracaoIdQuery.Value)
                .Where(d => !InquilinoIdQuery.HasValue || d.Id_Inquilino == InquilinoIdQuery.Value)
                .ToList();
        }

        protected async Task OnGridDataBound()
        {
            if (_expandPending && DisputesGrid is not null && GridData.Count > 0)
            {
                _expandPending = false;
                await DisputesGrid.ExpandCollapseDetailRowAsync(nameof(DisputaVM.Id), GridData.First().Id);
            }
        }

        protected async Task LoadAsync()
        {
            ErrorMessage = null;
            try
            {
                var disputasTask = DisputasService.GetAll();
                var leasesTask = ArrendamentosService.GetAll();
                var unitsTask = FracoesService.GetAll();
                var propertiesTask = ImoveisService.GetAll();
                var tenantsTask = InquilinosService.GetAll();
                var categoriesTask = DisputasService.GetCategorias();
                var resumoTask = DisputasService.GetResumo();

                await Task.WhenAll(disputasTask, leasesTask, unitsTask, propertiesTask, tenantsTask, categoriesTask, resumoTask);

                Disputas = disputasTask.Result.ToList();
                Leases = leasesTask.Result.ToList();
                Units = unitsTask.Result.ToList();
                Properties = propertiesTask.Result.ToList();
                Tenants = tenantsTask.Result.ToList();
                Categories = categoriesTask.Result.ToList();
                Resumo = resumoTask.Result;

                var passosTask = Task.WhenAll(Disputas.Select(async d =>
                    (d.Id, Items: (await DisputasService.GetPassos(d.Id)).ToList())));
                var acoesTask = Task.WhenAll(Disputas.Select(async d =>
                    (d.Id, Items: (await DisputasService.GetAcoes(d.Id)).ToList())));
                var docsTask = Task.WhenAll(Disputas.Select(async d =>
                    (d.Id, Items: (await DisputasService.GetDocumentos(d.Id)).ToList())));

                await Task.WhenAll(passosTask, acoesTask, docsTask);

                PassosPorDisputa = passosTask.Result.ToDictionary(x => x.Id, x => x.Items);
                AcoesPorDisputa = acoesTask.Result.ToDictionary(x => x.Id, x => x.Items);
                DocumentosPorDisputa = docsTask.Result.ToDictionary(x => x.Id, x => x.Items);

                ApplyGridFilter();

                if (HasQueryFilter)
                {
                    Selected = GridData.FirstOrDefault(d => d.Estado < 5)
                               ?? GridData.FirstOrDefault();
                }

                _expandPending = GridData.Count > 0;
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
                Disputas ??= new();
            }
        }

        protected List<DisputaPassoVM> GetPassos(int idDisputa) =>
            PassosPorDisputa.TryGetValue(idDisputa, out var passos) ? passos : new List<DisputaPassoVM>();

        protected List<DisputaAcaoVM> GetAcoes(int idDisputa) =>
            AcoesPorDisputa.TryGetValue(idDisputa, out var acoes) ? acoes : new List<DisputaAcaoVM>();

        protected List<DisputaDocumentoVM> GetDocumentos(int idDisputa) =>
            DocumentosPorDisputa.TryGetValue(idDisputa, out var docs) ? docs : new List<DisputaDocumentoVM>();

        protected async Task LoadPassosAsync(int disputaId) =>
            PassosPorDisputa[disputaId] = (await DisputasService.GetPassos(disputaId)).ToList();

        protected async Task LoadAcoesAsync(int disputaId) =>
            AcoesPorDisputa[disputaId] = (await DisputasService.GetAcoes(disputaId)).ToList();

        protected async Task LoadDocumentosAsync(int disputaId) =>
            DocumentosPorDisputa[disputaId] = (await DisputasService.GetDocumentos(disputaId)).ToList();

        protected async Task RefreshResumoAsync() => Resumo = await DisputasService.GetResumo();

        protected async Task ToolbarClickHandler(ClickEventArgs args)
        {
            if (args.Item.Id == "Disputes_Grid_pdfexport")
            {
                await DisputesGrid!.ExportToPdfAsync();
                return;
            }
            if (args.Item.Id == "ExpandirTudo")
            {
                await DisputesGrid!.ExpandAllDetailRowAsync();
                return;
            }
            if (args.Item.Id == "RecolherTudo")
            {
                await DisputesGrid!.CollapseAllDetailRowAsync();
            }
        }

        protected async Task DisputeDoubleClickHandler(RecordDoubleClickEventArgs<DisputaVM> args)
        {
            if (args.RowData is null) return;

            if (args.RowData.Estado < 5)
                await EditDispute(args.RowData);
            else
                ViewDispute(args.RowData);
        }

        protected void NewDispute()
        {
            ErrorMessage = null;
            IsNew = true;
            IsReadOnlyDispute = false;
            EditModel = new DisputaVM
            {
                DataInicio = DateTime.Today,
                Estado = 1,
                Id_Categoria = Categories.FirstOrDefault(c => c.Ativa)?.Id
            };

            // Creating a dossier is limited to rented fractions (Alugada = 1) with an active lease.
            if (FracaoIdQuery.HasValue)
            {
                PrefillFromFraction(FracaoIdQuery.Value);
            }
            else if (InquilinoIdQuery.HasValue)
            {
                var lease = Leases.FirstOrDefault(l => l.ID_Inquilino == InquilinoIdQuery.Value && l.Ativo);
                if (lease is not null)
                {
                    PrefillFromFraction(lease.ID_Fracao);
                }
            }

            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
        }

        private void PrefillFromFraction(int fractionId)
        {
            var unit = Units.FirstOrDefault(u => u.Id == fractionId && u.Situacao == 1);
            if (unit is null) return;

            EditModel.Id_Fracao = unit.Id;
            var lease = Leases.FirstOrDefault(l => l.ID_Fracao == unit.Id && l.Ativo);
            if (lease is not null)
            {
                EditModel.Id_Arrendamento = lease.Id;
                EditModel.Id_Inquilino = lease.ID_Inquilino;
            }
        }

        protected void ViewDispute(DisputaVM disputa)
        {
            ErrorMessage = null;
            IsNew = false;
            IsReadOnlyDispute = true;
            EditModel = Copy(disputa);
            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
        }

        protected Task EditDispute(DisputaVM disputa)
        {
            ErrorMessage = null;
            IsNew = false;
            IsReadOnlyDispute = false;
            EditModel = Copy(disputa);
            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
            return Task.CompletedTask;
        }

        protected async Task ChangeStateAsync(DisputaVM disputa, byte estado)
        {
            if (disputa.Estado >= 5 || estado is < 1 or > 4 || estado == disputa.Estado)
                return;

            ErrorMessage = null;
            try
            {
                var model = Copy(disputa);
                model.Estado = estado;
                model.DataPrimeiroPasso = GetPassos(disputa.Id).Where(p => !p.Anulado)
                    .Select(p => (DateTime?)p.Data.Date).Min();
                model.DataInicioArrendamento = LeaseOf(model.Id_Arrendamento)?.Data_Inicio.Date;

                await DisputasService.Update(model);
                await LoadAsync();
                Selected = Disputas?.FirstOrDefault(d => d.Id == disputa.Id);
                await Toast(L["LitigioEstadoAlterado"]);
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
            }
        }

        protected async Task SaveAsync()
        {
            if (IsReadOnlyDispute) return;

            ErrorMessage = null;
            try
            {
                EditModel.DataInicio = EditModel.DataInicio.Date;
                EditModel.DataInicioArrendamento = LeaseOf(EditModel.Id_Arrendamento)?.Data_Inicio.Date;

                var passos = IsNew ? new List<DisputaPassoVM>() : GetPassos(EditModel.Id).Where(p => !p.Anulado).ToList();
                EditModel.DataPrimeiroPasso = passos.Count > 0 ? passos.Min(p => p.Data).Date : null;
                EditModel.DataUltimoPasso = passos.Count > 0 ? passos.Max(p => p.Data).Date : null;

                if (!Validate(ValidationService.ValidateDisputeEntries(EditModel)))
                    return;

                if (IsNew)
                {
                    var tenantId = EditModel.Id_Inquilino ?? LeaseOf(EditModel.Id_Arrendamento)?.ID_Inquilino;
                    var existing = Disputas?.Any(d => d.Id_Fracao == EditModel.Id_Fracao
                                                     && d.Estado < 5
                                                     && d.Id_Inquilino == tenantId) == true;
                    if (existing) { ErrorMessage = L["JaExisteLitigioAberto"]; return; }

                    var id = await DisputasService.Insert(EditModel);
                    ShowDialog = false;
                    await LoadAsync();
                    Selected = Disputas?.FirstOrDefault(d => d.Id == id);
                    await Toast(L["LitigioCriadoSucesso"]);
                }
                else
                {
                    await DisputasService.Update(EditModel);
                    ShowDialog = false;
                    await LoadAsync();
                    Selected = Disputas?.FirstOrDefault(d => d.Id == EditModel.Id);
                    await Toast(L["LitigioGuardadoSucesso"]);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
            }
        }

        // ---------- events ----------

        protected void OpenNewPasso(DisputaVM disputa)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            IsNewPasso = true;
            EditPasso = new DisputaPassoVM
            {
                Id_Disputa = disputa.Id,
                Data = DateTime.Today,
                Tipo = 1,
                DataInicioDisputa = disputa.DataInicio.Date
            };
            _passoSnapshot = DirtyState.Snapshot(EditPasso);
            ShowPassoDialog = true;
        }

        protected void OpenEditPasso(DisputaVM disputa, DisputaPassoVM passo)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            IsNewPasso = false;
            EditPasso = new DisputaPassoVM
            {
                Id = passo.Id,
                Id_Disputa = passo.Id_Disputa,
                Data = passo.Data,
                Tipo = passo.Tipo,
                Descricao = passo.Descricao,
                DataInicioDisputa = disputa.DataInicio.Date
            };
            _passoSnapshot = DirtyState.Snapshot(EditPasso);
            ShowPassoDialog = true;
        }

        protected async Task SavePassoAsync()
        {
            if (EditPasso is null) return;

            ErrorMessage = null;
            try
            {
                EditPasso.Data = EditPasso.Data.Date;
                EditPasso.DataInicioDisputa = DisputaDoPasso?.DataInicio.Date;

                if (!Validate(ValidationService.ValidatePassoEntries(EditPasso)))
                    return;

                if (IsNewPasso)
                    await DisputasService.InsertPasso(EditPasso);
                else
                    await DisputasService.UpdatePasso(EditPasso);

                await LoadPassosAsync(EditPasso.Id_Disputa);
                await LoadAcoesAsync(EditPasso.Id_Disputa);
                await RefreshResumoAsync();
                ShowPassoDialog = false;
                await Toast(L["PassoGuardado"]);
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
            }
        }

        protected void AskAnularPasso(DisputaVM disputa, DisputaPassoVM passo)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            PassoToAnull = passo;
            AnnulReason = string.Empty;
            ShowAnnulDialog = true;
        }

        protected async Task ConfirmAnularPassoAsync()
        {
            if (PassoToAnull is null) return;
            if (string.IsNullOrWhiteSpace(AnnulReason))
            {
                ErrorMessage = L["IndiqueMotivoAnulacao"];
                return;
            }

            ErrorMessage = null;
            try
            {
                await DisputasService.AnularPasso(PassoToAnull.Id, AnnulReason.Trim());
                await LoadPassosAsync(PassoToAnull.Id_Disputa);
                await LoadAcoesAsync(PassoToAnull.Id_Disputa);
                ShowAnnulDialog = false;
                PassoToAnull = null;
                AnnulReason = string.Empty;
                await Toast(L["PassoAnulado"]);
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
            }
        }

        protected void CloseAnnulDialog()
        {
            ShowAnnulDialog = false;
            PassoToAnull = null;
            AnnulReason = string.Empty;
        }

        // ---------- actions ----------

        protected void OpenNewAcao(DisputaVM disputa)
        {
            ErrorMessage = null;
            IsNewAcao = true;
            EditAcao = new DisputaAcaoVM
            {
                Id_Disputa = disputa.Id,
                Estado = 1,
                DataLimite = DateTime.Today.AddDays(7)
            };
            _acaoSnapshot = DirtyState.Snapshot(EditAcao);
            ShowAcaoDialog = true;
        }

        protected void OpenEditAcao(DisputaAcaoVM acao)
        {
            ErrorMessage = null;
            IsNewAcao = false;
            EditAcao = new DisputaAcaoVM
            {
                Id = acao.Id,
                Id_Disputa = acao.Id_Disputa,
                Descricao = acao.Descricao,
                DataLimite = acao.DataLimite,
                Estado = acao.Estado,
                Id_Passo = acao.Id_Passo,
                DataCriacao = acao.DataCriacao,
                DataConclusao = acao.DataConclusao
            };
            _acaoSnapshot = DirtyState.Snapshot(EditAcao);
            ShowAcaoDialog = true;
        }

        protected async Task SaveAcaoAsync()
        {
            if (EditAcao is null) return;
            if (string.IsNullOrWhiteSpace(EditAcao.Descricao))
            {
                ErrorMessage = L["ValAcaoDescricaoObrigatoria"];
                return;
            }

            ErrorMessage = null;
            try
            {
                if (IsNewAcao)
                    await DisputasService.InsertAcao(EditAcao);
                else
                    await DisputasService.UpdateAcao(EditAcao);

                await LoadAcoesAsync(EditAcao.Id_Disputa);
                await RefreshResumoAsync();
                ShowAcaoDialog = false;
                await Toast(L["AcaoGuardada"]);
            }
            catch (Exception ex)
            {
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
            }
        }

        protected async Task SetAcaoEstadoAsync(DisputaAcaoVM acao, byte estado)
        {
            ErrorMessage = null;
            try
            {
                await DisputasService.SetAcaoEstado(acao.Id, estado);
                await LoadAcoesAsync(acao.Id_Disputa);
                await RefreshResumoAsync();
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        // ---------- categories ----------

        protected void OpenCategories()
        {
            ErrorMessage = null;
            NewCategoryName = string.Empty;
            ShowCategoryDialog = true;
        }

        protected async Task AddCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName)) return;
            ErrorMessage = null;
            try
            {
                var id = await DisputasService.InsertCategoria(NewCategoryName.Trim());
                if (id <= 0) { ErrorMessage = L["CategoriaJaExiste"]; return; }
                NewCategoryName = string.Empty;
                Categories = (await DisputasService.GetCategorias()).ToList();
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        protected async Task ToggleCategoryAsync(LitigioCategoriaVM categoria)
        {
            ErrorMessage = null;
            if (categoria.Ativa && categoria.EmUso > 0)
            {
                ErrorMessage = L["CategoriaEmUso"];
                return;
            }
            try
            {
                await DisputasService.UpdateCategoria(categoria.Id, categoria.Descricao, !categoria.Ativa);
                Categories = (await DisputasService.GetCategorias()).ToList();
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        protected void OpenEditCategory(LitigioCategoriaVM categoria)
        {
            ErrorMessage = null;
            EditingCategory = categoria;
            EditCategoryName = categoria.Descricao;
            ShowCategoryEditDialog = true;
        }

        protected void CloseEditCategory()
        {
            ShowCategoryEditDialog = false;
            EditingCategory = null;
            EditCategoryName = null;
            ErrorMessage = null;
        }

        protected async Task SaveEditCategoryAsync()
        {
            if (EditingCategory is null) return;
            var name = EditCategoryName?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                ErrorMessage = L["ValCategoriaDescricaoObrigatoria"];
                return;
            }
            if (Categories.Any(c => c.Id != EditingCategory.Id && string.Equals(c.Descricao, name, StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = L["CategoriaJaExiste"];
                return;
            }

            ErrorMessage = null;
            try
            {
                await DisputasService.UpdateCategoria(EditingCategory.Id, name, EditingCategory.Ativa);
                Categories = (await DisputasService.GetCategorias()).ToList();
                ShowCategoryEditDialog = false;
                EditingCategory = null;
                EditCategoryName = null;
                await Toast(L["CategoriaGuardada"]);
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        // ---------- resolve ----------

        protected bool HasPendingActions(int disputaId) =>
            GetAcoes(disputaId).Any(a => a.Estado == 1);

        protected void OpenResolve(DisputaVM disputa)
        {
            ErrorMessage = null;
            Selected = disputa;
            ResolveDate = DateTime.Today;
            ResolveEstado = 5;
            ResolveResultado = 1;
            ResolveNotas = null;
            _resolveDateSnapshot = ResolveDate;
            _resolveEstadoSnapshot = ResolveEstado;
            _resolveResultadoSnapshot = ResolveResultado;
            _resolveNotasSnapshot = ResolveNotas;
            ShowResolveDialog = true;
        }

        protected async Task ConfirmResolveAsync()
        {
            if (Selected is null) return;

            var disputaId = Selected.Id;
            ErrorMessage = null;
            if (HasPendingActions(disputaId))
            {
                ErrorMessage = L["LitigioAcoesPendentesBloqueiamFecho"];
                return;
            }
            try
            {
                var validationModel = Copy(Selected);
                validationModel.DataResolucao = ResolveDate.Date;
                var passos = GetPassos(disputaId).Where(p => !p.Anulado).ToList();
                validationModel.DataUltimoPasso = passos.Count > 0 ? passos.Max(p => p.Data).Date : null;

                if (!Validate(ValidationService.ValidateResolutionEntries(validationModel)))
                    return;

                byte? resultado = ResolveEstado == 5 ? ResolveResultado : null;
                await DisputasService.Resolve(disputaId, ResolveDate.Date, ResolveEstado, resultado, ResolveNotas);
                ShowResolveDialog = false;
                await LoadAsync();
                Selected = Disputas?.FirstOrDefault(d => d.Id == disputaId);
                await Toast(L["LitigioResolvidoSucesso"]);
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        // ---------- documents ----------

        protected void OpenDocuments(DisputaVM disputa)
        {
            ErrorMessage = null;
            SetDocumentDispute(disputa);
            ShowDocumentDialog = true;
        }

        protected void CloseDocumentDialog()
        {
            ShowDocumentDialog = false;
            DocumentDispute = null;
            DocumentDescription = null;
        }

        protected string DocumentUploadUrl =>
            DocumentDispute is null
                ? string.Empty
                : $"/api/UploadLitigationDocuments/Save?disputaId={DocumentDispute.Id}";

        protected void SetDocumentDispute(DisputaVM disputa)
        {
            DocumentDispute = disputa;
            DocumentDescription = null;
        }

        protected static bool IsPdfDocument(DisputaDocumentoVM doc) =>
            string.Equals(doc.Tipo, "pdf", StringComparison.OrdinalIgnoreCase)
            || doc.NomeFicheiro.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

        protected void OpenDocumentViewer(DisputaDocumentoVM doc)
        {
            if (!IsPdfDocument(doc)) return;
            ViewingDocument = doc;
            ViewingDocumentUrl = new Uri(new Uri(Nav.BaseUri), doc.Url).AbsoluteUri;
            ShowDocumentViewer = true;
        }

        protected void CloseDocumentViewer()
        {
            ShowDocumentViewer = false;
            ViewingDocument = null;
            ViewingDocumentUrl = null;
        }

        // ---------- dossier PDF export preview ----------

        protected async Task ExportDossierPdfAsync(DisputaVM disputa)
        {
            ErrorMessage = null;
            ExportDossierTitle = string.IsNullOrWhiteSpace(disputa.Referencia) ? disputa.Motivo : disputa.Referencia;
            ExportPdfBytes = null;
            _exportLoaded = false;
            ExportBusy = true;
            try
            {
                var bytes = await DisputaExportService.ExportPdfAsync(disputa.Id);
                if (bytes is null || bytes.Length == 0)
                {
                    ExportBusy = false;
                    await Toast(L["LitigioExportPdfErro"]);
                    return;
                }

                ExportPdfBytes = bytes;
                ExportBusy = false;
                ShowExportDialog = true;
            }
            catch (Exception ex)
            {
                ExportBusy = false;
                ErrorMessage = MessageLocalizer.Localize(L, ex.Message);
                Logger.LogError(ex, "Could not export the litigation dossier PDF.");
                await Toast(L["LitigioExportPdfErro"]);
            }
        }

        protected async Task OnExportViewerCreated()
        {
            if (!ShowExportDialog || _exportLoaded || ExportViewer is null || ExportPdfBytes is null)
                return;

            _exportLoaded = true;
            try
            {
                await ExportViewer.LoadAsync(ExportPdfBytes, null!);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Could not load the litigation dossier PDF in the viewer.");
                CloseExportDialog();
                await Toast(L["LitigioExportPdfErro"]);
            }
        }

        protected void CloseExportDialog()
        {
            ShowExportDialog = false;
            ExportBusy = false;
            ExportPdfBytes = null;
            ExportDossierTitle = null;
            ExportViewer = null;
            _exportLoaded = false;
        }

        protected async Task OnDocumentUploadSuccess(SuccessEventArgs args)
        {
            if (DocumentDispute is null) return;
            try
            {
                if (GetDocumentos(DocumentDispute.Id).Any(d => d.NomeFicheiro == args.File.Name))
                {
                    await Toast(L["DocumentoJaExiste"]);
                    await ClearUploaderAsync();
                    return;
                }

                var id = await DisputasService.InsertDocumento(new DisputaDocumentoVM
                {
                    Id_Disputa = DocumentDispute.Id,
                    NomeFicheiro = args.File.Name,
                    Caminho = $"uploads/litigios/{DocumentDispute.Id}/{args.File.Name}",
                    Descricao = string.IsNullOrWhiteSpace(DocumentDescription) ? args.File.Name : DocumentDescription,
                    Tamanho = (long)args.File.Size,
                    Tipo = System.IO.Path.GetExtension(args.File.Name).TrimStart('.')
                });
                if (id > 0)
                {
                    await LoadDocumentosAsync(DocumentDispute.Id);
                    await Toast(L["DocumentoGuardado"]);
                }
                await ClearUploaderAsync();
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        protected async Task OnDocumentUploadFailure(Syncfusion.Blazor.Inputs.FailureEventArgs args)
        {
            var message = args.Response?.StatusText;
            ErrorMessage = string.IsNullOrWhiteSpace(message) ? L["LitigioUploadErro"].Value : MessageLocalizer.Localize(L, message);
            await Toast(L["LitigioUploadErro"]);
        }

        private async Task ClearUploaderAsync()
        {
            if (Uploader is null) return;
            try { await Uploader.ClearAllAsync(); }
            catch { /* o uploader já pode estar fechado/recriado */ }
        }

        protected async Task DeleteDocumentoAsync(DisputaDocumentoVM doc)
        {
            ErrorMessage = null;
            try
            {
                await DisputasService.DeleteDocumento(doc.Id);
                await LoadDocumentosAsync(doc.Id_Disputa);

                try
                {
                    var root = SafePath.CombineContained(
                        Env.WebRootPath ?? Env.ContentRootPath,
                        "uploads", "litigios", doc.Id_Disputa.ToString());
                    var relative = (doc.Caminho ?? string.Empty).Replace('\\', '/').TrimStart('/');
                    var prefix = $"uploads/litigios/{doc.Id_Disputa}/";
                    var fileName = relative.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                        ? relative.Substring(prefix.Length)
                        : doc.NomeFicheiro;
                    var path = SafePath.CombineContained(root, SafePath.FileName(fileName));
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }
                catch (Exception fileEx)
                {
                    Logger.LogWarning(fileEx, "Não foi possível apagar o ficheiro do documento {DocId}", doc.Id);
                }
            }
            catch (Exception ex) { ErrorMessage = MessageLocalizer.Localize(L, ex.Message); }
        }

        // ---------- dirty state ----------

        protected bool IsDisputeDirty =>
            ShowDialog && !IsReadOnlyDispute && DirtyState.HasChanges(EditModel, _disputaSnapshot);

        protected bool IsPassoDirty =>
            ShowPassoDialog && DirtyState.HasChanges(EditPasso, _passoSnapshot);

        protected bool IsAcaoDirty =>
            ShowAcaoDialog && DirtyState.HasChanges(EditAcao, _acaoSnapshot);

        protected bool IsResolveDirty =>
            ShowResolveDialog &&
            (ResolveDate.Date != _resolveDateSnapshot.Date
             || ResolveEstado != _resolveEstadoSnapshot
             || ResolveResultado != _resolveResultadoSnapshot
             || ResolveNotas != _resolveNotasSnapshot);

        protected bool HasUnsavedChanges =>
            ShowDirtyWarning || IsDisputeDirty || IsPassoDirty || IsAcaoDirty || IsResolveDirty;

        protected bool CheckDirtyForNavigation() => HasUnsavedChanges;

        protected void CloseDialog() => RequestClose(CloseTarget.Disputa);
        protected void ClosePassoDialog() => RequestClose(CloseTarget.Passo);
        protected void CloseAcaoDialog() => RequestClose(CloseTarget.Acao);
        protected void CloseResolve() => RequestClose(CloseTarget.Resolve);

        private void RequestClose(CloseTarget target)
        {
            var dirty = target switch
            {
                CloseTarget.Disputa => IsDisputeDirty,
                CloseTarget.Passo => IsPassoDirty,
                CloseTarget.Acao => IsAcaoDirty,
                CloseTarget.Resolve => IsResolveDirty,
                _ => false
            };

            _closeTarget = target;
            if (dirty)
            {
                ShowDirtyWarning = true;
                return;
            }
            CloseTargetNow(target);
        }

        protected void DiscardChangesAndClose()
        {
            var target = _closeTarget;
            ShowDirtyWarning = false;
            _closeTarget = CloseTarget.None;

            if (target == CloseTarget.Resolve)
            {
                ResolveDate = _resolveDateSnapshot;
                ResolveEstado = _resolveEstadoSnapshot;
                ResolveResultado = _resolveResultadoSnapshot;
                ResolveNotas = _resolveNotasSnapshot;
            }
            CloseTargetNow(target);
        }

        protected void ContinueEditing()
        {
            ShowDirtyWarning = false;
            _closeTarget = CloseTarget.None;
        }

        private void CloseTargetNow(CloseTarget target)
        {
            switch (target)
            {
                case CloseTarget.Disputa:
                    ShowDialog = false;
                    _disputaSnapshot = null;
                    break;
                case CloseTarget.Passo:
                    ShowPassoDialog = false;
                    _passoSnapshot = null;
                    break;
                case CloseTarget.Acao:
                    ShowAcaoDialog = false;
                    _acaoSnapshot = null;
                    break;
                case CloseTarget.Resolve:
                    ShowResolveDialog = false;
                    break;
            }
        }

        // ---------- validation ----------

        private bool Validate(List<string> errors)
        {
            if (errors is null)
                return true;

            ValidationErrors = MessageLocalizer.LocalizeAll(L, errors);
            ShowValidationDialog = true;
            return false;
        }

        protected void CloseValidationDialog()
        {
            ShowValidationDialog = false;
            ValidationErrors = null;
        }

        // ---------- helpers ----------

        protected ArrendamentoVM? LeaseOf(int? idArrendamento) =>
            idArrendamento.HasValue ? Leases.FirstOrDefault(l => l.Id == idArrendamento.Value) : null;

        protected bool HasLeaseLetters(ArrendamentoVM? lease) =>
            lease is not null && (lease.EnvioCartaAtrasoRenda || lease.EnvioCartaRevogacao ||
                                  lease.RespostaCartaAtrasoRenda || lease.RespostaCartaRevogacao);

        protected static string DateText(DateTime date) => date == default ? "" : date.ToString("d");

        protected string EstadoText(byte estado) => estado switch
        {
            1 => L["LitigioEstadoAberto"],
            2 => L["LitigioEstadoNegociacao"],
            3 => L["LitigioEstadoTratamento"],
            4 => L["LitigioEstadoJudicial"],
            5 => L["LitigioResolvido"],
            6 => L["LitigioSemResolucao"],
            _ => string.Empty
        };

        protected string EstadoCss(byte estado) => estado switch
        {
            1 => "bg-danger",
            2 => "bg-warning text-dark",
            3 => "bg-info text-dark",
            4 => "bg-primary",
            5 => "bg-success",
            6 => "bg-secondary",
            _ => "bg-light text-dark"
        };

        protected string TipoPassoText(byte tipo) => tipo switch
        {
            1 => L["PassoTipoNota"],
            2 => L["PassoTipoComunicacao"],
            3 => L["PassoTipoTribunal"],
            4 => L["PassoTipoPagamento"],
            _ => L["PassoTipoOutro"]
        };

        protected string AcaoEstadoText(byte estado) => estado switch
        {
            1 => L["AcaoPendente"],
            2 => L["AcaoConcluida"],
            _ => L["AcaoCancelada"]
        };

        protected string AcaoEstadoCss(byte estado) => estado switch
        {
            1 => "bg-warning text-dark",
            2 => "bg-success",
            _ => "bg-secondary"
        };

        protected string UnitLabel(int id) =>
            Units.FirstOrDefault(u => u.Id == id) is { } u ? $"{u.DescricaoImovel} - {u.Descricao}" : $"#{id}";

        protected string TenantLabel(int? id) =>
            id.HasValue ? Tenants.FirstOrDefault(t => t.Id == id.Value)?.Nome ?? $"#{id}" : "";

        protected DateTime ResolveMinDate
        {
            get
            {
                if (Selected is null) return DateTime.Today;

                var inicio = Selected.DataInicio.Date;
                var passos = GetPassos(Selected.Id).Where(p => !p.Anulado).ToList();
                var ultimoPasso = passos.Count > 0 ? passos.Max(p => p.Data).Date : inicio;
                return ultimoPasso > inicio ? ultimoPasso : inicio;
            }
        }

        protected DateTime ResolveMaxDate => DateTime.Today;

        protected string ResultadoText(DisputaVM d) => d.Resultado switch
        {
            2 => L["FicouLivre"],
            1 => L["MantemAlugada"],
            _ => ""
        };

        private async Task Toast(string content)
        {
            if (ToastObj != null)
                await ToastObj.ShowAsync(new ToastModel { Title = L["TituloLitigios"], Content = content, CssClass = "e-toast-success" });
        }

        private static DisputaVM Copy(DisputaVM source) => new()
        {
            Id = source.Id,
            Referencia = source.Referencia,
            Id_Fracao = source.Id_Fracao,
            Id_Arrendamento = source.Id_Arrendamento,
            Id_Inquilino = source.Id_Inquilino,
            Id_Categoria = source.Id_Categoria,
            Motivo = source.Motivo,
            Notas = source.Notas,
            DataInicio = source.DataInicio,
            DataResolucao = source.DataResolucao,
            Estado = source.Estado,
            Resultado = source.Resultado,
            NotasFecho = source.NotasFecho,
            CategoriaDescricao = source.CategoriaDescricao,
            FracaoDescricao = source.FracaoDescricao,
            ImovelDescricao = source.ImovelDescricao,
            Id_Imovel = source.Id_Imovel,
            NomeInquilino = source.NomeInquilino,
            EmLitigio = source.EmLitigio,
            AcoesPendentes = source.AcoesPendentes,
            AcoesEmAtraso = source.AcoesEmAtraso,
            DataInicioArrendamento = source.DataInicioArrendamento,
            DataPrimeiroPasso = source.DataPrimeiroPasso,
            DataUltimoPasso = source.DataUltimoPasso
        };
    }
}
