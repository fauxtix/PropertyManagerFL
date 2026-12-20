using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.AppSettings;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Common;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.Application.ViewModels.Fiadores;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.UI.DirtyTracking;
using PropertyManagerFLApplication.Utilities;
using Syncfusion.Blazor.Data;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor.Spinner;
using PropertyManagerFL.UI.Services;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;


namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    /// <summary>
    /// Base class for tenants pages
    /// </summary>
    public class InquilinosBase : ComponentBase, IDisposable
    {
        /// <summary>
        /// tenants service
        /// </summary>
        [Inject] public IAppSettingsService appSettingsService { get; set; } = default!;
        [Inject] public IInquilinoService inquilinoService { get; set; } = default!;
        [Inject] public IFracaoService fracaoService { get; set; } = default!;
        [Inject] public IFiadorService FiadorService { get; set; } = default!;
        [Inject] public IArrendamentoService arrendamentosService { get; set; } = default!;

        [Inject] public IRecebimentoService recebimentosService { get; set; } = default!;
        [Inject] public IArrendamentoService arrendamentoService { get; set; } = default!;
        [Inject] public IDisputaService DisputasService { get; set; } = default!;
        [Inject] public IWebHostEnvironment _env { get; set; } = default!;
        [Inject] public NavigationManager nav { get; set; } = default!;
        [Inject] protected IValidationService validatorService { get; set; } = default!;
        [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
        [Inject] public ILogger<App> _logger { get; set; } = default!;

        protected IEnumerable<CC_InquilinoVM>? TenantPaymentsHistory { get; set; }
        protected IEnumerable<InquilinoVM>? Tenants { get; set; }
        /// <summary>
        /// Lista completa devolvida pela API; <see cref="Tenants"/> é a vista filtrada.
        /// </summary>
        protected IEnumerable<InquilinoVM>? AllTenants { get; set; }
        protected TenantListFilter TenantFilter { get; set; } = TenantListFilter.Ativos;
        protected int ActiveTenantsCount => AllTenants?.Count(t => t.Ativo) ?? 0;
        protected int AllTenantsCount => AllTenants?.Count() ?? 0;
        protected IEnumerable<HistoricoAtualizacaoRendasVM>? TenantUpdatedRents { get; set; }
        protected IEnumerable<FiadorVM>? Guarantors { get; set; }

        protected CC_InquilinoVM? SelectedHistoryPayment { get; set; }
        protected InquilinoVM? SelectedTenant { get; set; }
        protected FiadorVM? SelectedGuarantor { get; set; }

        protected DocumentoInquilinoVM? TenantDocument { get; set; }
        protected InquilinoVM? OriginalTenantData { get; set; }
        protected FiadorVM? OriginalGuarantorData { get; set; }
        protected DocumentoInquilinoVM? OriginalTenantDocumentData { get; set; }
        protected OpcoesRegisto RecordMode { get; set; }
        protected int TenantId { get; set; }
        protected int FiadorId { get; set; }
        protected int TenantDocumentId { get; set; }
        protected string? NewCaption { get; set; }
        protected string? EditCaption { get; set; }
        protected string? DeleteCaption;
        protected string? LeaseTermCaption { get; set; } = "";
        protected string? LeaseTermCaptionNote { get; set; } = "";

        protected string? WarningMessage { get; set; }

        protected bool AddEditTenantVisibility { get; set; }
        protected bool AddEditFiadorVisibility { get; set; }
        protected bool AddEditDocumentVisibility { get; set; }
        protected bool ArchiveTenantVisibility { get; set; }
        protected bool ArchiveGuarantorVisibility { get; set; }
        protected bool ReactivateTenantVisibility { get; set; }
        protected bool ReactivateGuarantorVisibility { get; set; }
        protected bool DeleteDocumentVisibility { get; set; }
        protected bool WarningVisibility { get; set; }
        protected bool ErrorVisibility { get; set; } = false;
        protected bool AlertVisibility { get; set; } = false;
        protected bool ShowFileVisibility { get; set; }
        protected bool ShowWordDocumentVisibility { get; set; }

        protected string? documentFilePath { get; set; }
        protected string? documentServiceUrl { get; set; } // Server pdfs

        protected decimal SaldoEsperado;

        protected enum TenantFileTypes
        {
            PDF,
            WINWORD
        }

        /// <summary>
        /// Filtro de visualização da grelha de inquilinos. "Arquivado" é representado por Ativo = 0.
        /// </summary>
        public enum TenantListFilter
        {
            Ativos,
            Todos
        }


        public DialogEffect Effect = DialogEffect.Zoom;
        protected SfSpinner? SpinnerObj { get; set; }
        protected SfGrid<InquilinoVM>? tenantsGridObj { get; set; }
        protected SfToast? ToastObj { get; set; }

        protected string? ToastTitle;
        protected string? ToastMessage;
        protected string? ToastCss;
        protected string? ToastIcon;


        protected bool IsDirty = false;
        protected bool IsDocumentDirty = false;
        private bool _expandFirstRowPending;

        protected bool CheckDirtyForNavigation()
        {
            return (AddEditTenantVisibility && DirtyState.HasChanges(SelectedTenant, OriginalTenantData))
                || (AddEditFiadorVisibility && DirtyState.HasChanges(SelectedGuarantor, OriginalGuarantorData))
                || (AddEditDocumentVisibility && DirtyState.HasChanges(TenantDocument, OriginalTenantDocumentData));
        }
        protected List<string> ValidationsMessages = new();

        protected Modules modulo { get; set; }
        protected AlertMessageType alertMessageType = AlertMessageType.Info;
        protected string? alertTitle = "";

        protected string? tenantName { get; set; }
        protected string? TituloTabDocumentos { get; set; }
        protected int MaxFileSize = 5 * 1024 * 1024; // 5 MB

        protected bool ShowToolbarDueRentLetter { get; set; }
        protected bool ShowToolbarContractRevocationLetter { get; set; }
        protected DocumentoEmitido SendingLetterType { get; set; }
        protected bool SendLetterDialogVisibility { get; set; } = false;
        protected ArrendamentoVM? Lease { get; set; }

        /// <summary>
        /// Startup Inquilinos
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            OriginalTenantData = new();
            OriginalGuarantorData = new();

            AddEditTenantVisibility = false;
            AddEditFiadorVisibility = false;

            ArchiveTenantVisibility = false;
            ArchiveGuarantorVisibility = false;
            ReactivateTenantVisibility = false;
            ReactivateGuarantorVisibility = false;
            DeleteDocumentVisibility = false;

            ErrorVisibility = false;
            AlertVisibility = false;

            DeleteCaption = "";

            IsDirty = false;

            tenantName = "";
            TituloTabDocumentos = L["TituloDocumento"] + "s";

            ToastTitle = "";
            ToastMessage = "";
            ToastCss = "";
            ToastIcon = "";

            documentFilePath = "";
            documentServiceUrl = "";

            WarningVisibility = false;
            WarningMessage = "";
            alertTitle = "";

            TenantId = 0;
            FiadorId = 0;
            TenantDocumentId = 0;

            AllTenants = await GetAllTenants();
            ApplyTenantFilter();
            _expandFirstRowPending = Tenants?.Any() == true;
            TenantUpdatedRents = GetTenantRentUpdates();
            //if (!Tenants.Any())
            //{
            //    WarningMessage = "Sem dados para mostrar";
            //    WarningVisibility = true;
            //}

        }

        /// <summary>
        /// Get all tenants
        /// </summary>
        /// <returns></returns>
        protected async Task<IEnumerable<InquilinoVM>> GetAllTenants()
        {
            IEnumerable<InquilinoVM>? tenantsList = await inquilinoService!.GetAll();
            // tenantsList.OrderByDescending(p => p.Id).ToList();
            return tenantsList.ToList();
        }

        /// <summary>
        /// Aplica o filtro Ativos/Todos sem chamadas extra à API.
        /// </summary>
        protected void ApplyTenantFilter()
        {
            var source = AllTenants ?? Enumerable.Empty<InquilinoVM>();
            Tenants = TenantFilter == TenantListFilter.Todos
                ? source.ToList()
                : source.Where(t => t.Ativo).ToList();
        }

        protected void SetTenantFilter(TenantListFilter filter)
        {
            TenantFilter = filter;
            ApplyTenantFilter();
            _expandFirstRowPending = Tenants?.Any() == true;
        }

        protected async Task OnGridDataBound()
        {
            if (_expandFirstRowPending && tenantsGridObj is not null && Tenants?.Any() == true)
            {
                _expandFirstRowPending = false;
                await tenantsGridObj.ExpandCollapseDetailRowAsync(nameof(InquilinoVM.Id), Tenants.First().Id);
            }
        }

        protected IEnumerable<HistoricoAtualizacaoRendasVM> GetTenantRentUpdates()
        {
            IEnumerable<HistoricoAtualizacaoRendasVM>? result = Task.Run(async () => await inquilinoService!.GetAllRentUpdates()).Result;
            return result ?? Enumerable.Empty<HistoricoAtualizacaoRendasVM>();

        }

        protected IEnumerable<HistoricoAtualizacaoRendasVM> GetTenantRentUpdates(int tenantId)
        {
            IEnumerable<HistoricoAtualizacaoRendasVM> result = Task.Run(async () => await inquilinoService!.GetRentUpdates_ByTenantId(tenantId)).Result;
            return result;

        }

        protected IEnumerable<DocumentoInquilinoVM> GetTenantDocuments(int id)
        {

            IEnumerable<DocumentoInquilinoVM> documentsList = Task.Run(async () => await inquilinoService!.GetDocumentosInquilino(id)).Result;
            return documentsList;
        }

        protected IEnumerable<CC_InquilinoVM> GetTenantPaymentHistory(int id)
        {

            IEnumerable<CC_InquilinoVM> paymentsList = Task.Run(async () => await inquilinoService!.GetTenantPaymentsHistory(id)).Result;
            return paymentsList;
        }


        protected IEnumerable<FiadorVM> GetTenantGuarantors(int id)
        {
            IEnumerable<FiadorVM> fiadoresInquilino = Task.Run(async () => await inquilinoService!.GeFiadorInquilino_ById(id)).Result;
            return fiadoresInquilino;
        }

        protected IEnumerable<DisputaVM> GetTenantDisputes(int id)
        {
            try
            {
                return Task.Run(async () => await DisputasService.GetByInquilino(id)).Result
                    ?? Enumerable.Empty<DisputaVM>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao carregar litígios do inquilino {TenantId}", id);
                return Enumerable.Empty<DisputaVM>();
            }
        }

        protected string DisputaEstadoText(byte estado) => estado switch
        {
            1 => L["LitigioEstadoAberto"],
            2 => L["LitigioEstadoNegociacao"],
            3 => L["LitigioEstadoTratamento"],
            4 => L["LitigioEstadoJudicial"],
            5 => L["LitigioResolvido"],
            6 => L["LitigioSemResolucao"],
            _ => ""
        };

        protected void OnViewDisputesForTenant(int tenantId)
        {
            nav.NavigateTo($"/litigios?inquilinoId={tenantId}");
        }

        protected async Task OnTenantDoubleClickHandler(RecordDoubleClickEventArgs<InquilinoVM> args)
        {
            IsDirty = false;
            TenantId = args!.RowData!.Id;
            modulo = Modules.Inquilinos;

            SelectedTenant = await inquilinoService!.GetInquilino_ById(TenantId);
            OriginalTenantData = DirtyState.Snapshot(SelectedTenant);

            if (SelectedTenant?.Ativo == false)
            {
                EditCaption = $"{L["TituloInquilino"]}";
                RecordMode = OpcoesRegisto.Info;
            }
            else
            {
                EditCaption = $"{L["EditMsg"]} {L["TituloInquilino"]}";
                RecordMode = OpcoesRegisto.Gravar;
            }

            AddEditTenantVisibility = true;
        }


        public async Task OnTenantCommandClicked(CommandClickEventArgs<InquilinoVM> args)
        {
            IsDirty = false;
            modulo = Modules.Inquilinos;

            SelectedTenant = DirtyState.Snapshot(args.RowData) ?? new InquilinoVM();

            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                OriginalTenantData = DirtyState.Snapshot(SelectedTenant);
                if (SelectedTenant.Ativo)
                {
                    EditCaption = $"{L["EditMsg"]} {L["TituloInquilino"]}";
                    RecordMode = OpcoesRegisto.Gravar;
                }
                else
                {
                    EditCaption = $"{L["TituloInquilino"]}";
                    RecordMode = OpcoesRegisto.Info;
                }

                AddEditTenantVisibility = true;
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                await TryOpenArchiveTenantDialog();
            }
        }

        /// <summary>
        /// Arquivar: nunca abre confirmação quando não há mudança de estado (já arquivado
        /// ou com contrato ativo). Evita o toast de sucesso num no-op.
        /// </summary>
        public async Task OnArchiveTenantClicked(InquilinoVM tenant)
        {
            IsDirty = false;
            modulo = Modules.Inquilinos;
            SelectedTenant = DirtyState.Snapshot(tenant) ?? new InquilinoVM();
            await TryOpenArchiveTenantDialog();
        }

        private async Task TryOpenArchiveTenantDialog()
        {
            if (SelectedTenant is null)
                return;

            var title = L["ArchiveMsg"] + " " + L["TituloInquilino"];

            if (!SelectedTenant.Ativo)
            {
                ShowInfoAlert(title, L["ArchiveAlreadyArchivedTenant"]);
                return;
            }

            if (await TenantHasLease())
            {
                ShowWarningAlert(title, L["ArchiveActiveLeaseTenant"]);
                return;
            }

            DeleteCaption = SelectedTenant.Nome;
            ArchiveTenantVisibility = true;
        }

        public void OnReactivateTenantClicked(InquilinoVM tenant)
        {
            IsDirty = false;
            modulo = Modules.Inquilinos;
            SelectedTenant = DirtyState.Snapshot(tenant) ?? new InquilinoVM();
            DeleteCaption = SelectedTenant.Nome;
            ReactivateTenantVisibility = true;
        }

        public async Task OnGuarantorCommandClicked(CommandClickEventArgs<FiadorVM> args)
        {
            IsDirty = false;
            FiadorId = args!.RowData!.Id;
            modulo = Modules.Fiadores;
            DeleteCaption = $"{L["DeleteMsg"]} {L["TituloFiador"]}";
            EditCaption = $"{L["EditMsg"]} {L["TituloFiador"]}";


            SelectedGuarantor = DirtyState.Snapshot(args.RowData) ?? new FiadorVM();
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);
            DeleteCaption = SelectedGuarantor.Nome;


            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                if (SelectedGuarantor.Ativo)
                {
                    EditCaption = $"{L["EditMsg"]} {L["TituloFiador"]}";
                    RecordMode = OpcoesRegisto.Gravar;
                }
                else
                {
                    EditCaption = $"{L["TituloFiador"]}";
                    RecordMode = OpcoesRegisto.Info;
                }

                AddEditFiadorVisibility = true;
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                await TryOpenArchiveGuarantorDialog();
            }
        }

        public async Task OnArchiveGuarantorClicked(FiadorVM guarantor)
        {
            IsDirty = false;
            modulo = Modules.Fiadores;
            SelectedGuarantor = DirtyState.Snapshot(guarantor) ?? new FiadorVM();
            await TryOpenArchiveGuarantorDialog();
        }

        private async Task TryOpenArchiveGuarantorDialog()
        {
            if (SelectedGuarantor is null)
                return;

            var title = L["ArchiveMsg"] + " " + L["TituloFiador"];

            if (!SelectedGuarantor.Ativo)
            {
                ShowInfoAlert(title, L["ArchiveAlreadyArchivedGuarantor"]);
                return;
            }

            var available = (await FiadorService.GetFiadoresDisponiveis()).ToList();
            if (available.Any() && !available.Any(f => f.Id == SelectedGuarantor.Id))
            {
                ShowWarningAlert(title, L["ArchiveActiveLeaseGuarantor"]);
                return;
            }

            DeleteCaption = SelectedGuarantor.Nome;
            ArchiveGuarantorVisibility = true;
        }

        public void OnReactivateGuarantorClicked(FiadorVM guarantor)
        {
            IsDirty = false;
            modulo = Modules.Fiadores;
            SelectedGuarantor = DirtyState.Snapshot(guarantor) ?? new FiadorVM();
            DeleteCaption = SelectedGuarantor.Nome;
            ReactivateGuarantorVisibility = true;
        }

        private void ShowInfoAlert(string title, string message)
        {
            alertMessageType = AlertMessageType.Info;
            alertTitle = title;
            WarningMessage = message;
            AlertVisibility = true;
        }

        private void ShowWarningAlert(string title, string message)
        {
            alertMessageType = AlertMessageType.Warning;
            alertTitle = title;
            WarningMessage = message;
            AlertVisibility = true;
        }

        protected async Task OnGuarantorDoubleClickHandler(RecordDoubleClickEventArgs<FiadorVM> args)
        {
            IsDirty = false;
            FiadorId = args!.RowData!.Id;
            modulo = Modules.Fiadores;

            SelectedGuarantor = DirtyState.Snapshot(args.RowData) ?? new FiadorVM();
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);

            if (SelectedGuarantor.Ativo)
            {
                EditCaption = $"{L["EditMsg"]} {L["TituloFiador"]}";
                RecordMode = OpcoesRegisto.Gravar;
            }
            else
            {
                EditCaption = $"{L["TituloFiador"]}";
                RecordMode = OpcoesRegisto.Info;
            }

            AddEditFiadorVisibility = true;
        }


        public async Task ToolbarClickHandler(Syncfusion.Blazor.Navigations.ClickEventArgs args)
        {
            if (args.Item.Id == "Tenants_Grid_pdfexport")  //Id is combination of Grid's ID and itemname
            {
                await tenantsGridObj!.ExportToPdfAsync();
                return;
            }

            if (args.Item.Text == L["TituloExpandir"])
            {
                await tenantsGridObj!.ExpandAllDetailRowAsync();
            }
            if (args.Item.Text == L["TituloRecolher"])
            {
                await tenantsGridObj!.CollapseAllDetailRowAsync();
            }

            switch (args.Item.Id)
            {
                case "DueRentLetter": // carta de renda em atraso

                    var hasActiveLease = await TenantHasLease();
                    if (hasActiveLease == false)
                    {
                        alertTitle = L["Envio de carta de atraso no pagamento"];
                        AlertVisibility = true;
                        WarningMessage = L["Inquilino não tem contrato de arrendamento! Verifique, p.f"];
                        await ToggleRow();
                        return;
                    }

                    var unpaidRents = await TenantHasUnpaidRents();
                    if (unpaidRents == false)
                    {
                        alertTitle = L["Envio de carta de atraso no pagamento"];
                        AlertVisibility = true;
                        WarningMessage = L["Inquilino não tem rendas em atraso! Verifique, p.f"];
                        await ToggleRow();
                        return;
                    }

                    SendingLetterType = DocumentoEmitido.RendasEmAtraso;
                    SendLetterDialogVisibility = true;
                    break;

                case "ContractOpposition": // carta de oposição à renovação do contrato
                    hasActiveLease = await TenantHasLease();
                    if (hasActiveLease == false)
                    {
                        alertTitle = L["Envio de carta de revogação"];
                        AlertVisibility = true;
                        WarningMessage = L["Inquilino não tem contrato de arrendamento! Verifique, p.f"];
                        await ToggleRow();
                        return;
                    }

                    SendingLetterType = DocumentoEmitido.OposicaoRenovacaoContrato;
                    Lease = (await arrendamentosService!
                        .GetAll())
                        .FirstOrDefault(l => l.ID_Inquilino == TenantId);

                    SendLetterDialogVisibility = true;
                    break;
                case "Resumo":
                    nav.NavigateTo("/inquilinos/detalhe", true);
                    break;
            }


        }

        public async Task OnContextMenuClick(ContextMenuClickEventArgs<InquilinoVM> args)
        {
            if (SelectedTenant is null)
            {
                return;
            }

            var hasActiveLease = await TenantHasLease();
            if (hasActiveLease == false)
            {
                alertTitle = L["Envio de cartas ao inquilino"];
                AlertVisibility = true;
                WarningMessage = L["Inquilino não tem contrato de arrendamento! Verifique, p.f"];
                await ToggleRow();
                return;
            }

            switch (args!.Item!.Id)
            {
                case "DueRentLetter": // carta de renda em atraso

                    alertTitle = L["Envio de carta de atraso no pagamento"];
                    var unpaidRents = await TenantHasUnpaidRents();
                    if (unpaidRents == false)
                    {
                        AlertVisibility = true;
                        WarningMessage = L["Inquilino não tem rendas em atraso! Verifique, p.f"];
                        await ToggleRow();
                        return;
                    }

                    // validate if letters were already sent for the (tenant) payments due
                    var LateRentsLettersAlreadySentValidation = await LateRentsLettersAlreadySent(SelectedTenant!.Id); // returns a string with the result of the validation
                    if (!string.IsNullOrEmpty(LateRentsLettersAlreadySentValidation))
                    {
                        AlertVisibility = true;
                        WarningMessage = LateRentsLettersAlreadySentValidation;
                        await ToggleRow();
                        return;
                    }

                    SendingLetterType = DocumentoEmitido.RendasEmAtraso;
                    SendLetterDialogVisibility = true;
                    break;

                case "ContractOpposition": // carta de oposição à renovação do contrato
                    Lease = (await arrendamentosService!.GetAll())
                        .FirstOrDefault(l => l.ID_Inquilino == TenantId);

                    alertTitle = L["Envio de carta de oposição à renovação"];
                    SendingLetterType = DocumentoEmitido.OposicaoRenovacaoContrato;
                    SendLetterDialogVisibility = true;
                    break;
                case "ManualRentUpdate": // carta de atualização de rendas (do inquilino
                    alertTitle = L["Envio de carta de atualização de renda"];
                    var tenantRentUpdates = await inquilinoService!.GetRentUpdates_ByTenantId(TenantId);
                    if (tenantRentUpdates is null)
                    {
                        AlertVisibility = true;
                        WarningMessage = L["Não foi feito qualquer aumento de renda para o Inquilino"];
                        await ToggleRow();
                        return;
                    }


                    // Usa o aumento mais recente (ano de referência), não apenas o ano de processamento.
                    var currentYearUpdateValues = tenantRentUpdates
                        .OrderByDescending(r => r.ReferenceYear)
                        .ThenByDescending(r => r.DateProcessed)
                        .FirstOrDefault();
                    if (currentYearUpdateValues is null)
                    {
                        AlertVisibility = true;
                        WarningMessage = L["Não foi feito qualquer aumento de renda para o ano corrente"];
                        await ToggleRow();
                        return;
                    }

                    var response = (await inquilinoService.GetRentUpdateLetters()).ToList();
                    var tenantLettersSentThisYear = response.Where(r => r.Id == TenantId && r.CreationDate.Year == DateTime.Now.Year).ToList();
                    if (tenantLettersSentThisYear.Any())
                    {
                        AlertVisibility = true;
                        WarningMessage = L["Já foi enviada carta de aumento para o ano corrente.  Verifique histórico, p.f."];
                        await ToggleRow();
                        return;
                    }


                    SendingLetterType = DocumentoEmitido.AtualizacaoManualRenda;
                    SendLetterDialogVisibility = true;
                    break;
            }
        }

        public async Task OnTenantDocumentCommandClicked(CommandClickEventArgs<DocumentoInquilinoVM> args)
        {
            TenantDocumentId = args!.RowData!.Id;
            DeleteCaption = "";

            IsDocumentDirty = false;
            TenantDocument = await inquilinoService!.GetDocumentoById(TenantDocumentId);
            OriginalTenantDocumentData = DirtyState.Snapshot(TenantDocument);
            DeleteCaption = TenantDocument.DocumentPath;


            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                if (SelectedTenant?.Ativo == false)
                {
                    EditCaption = $"{L["TituloDocumento"]}";
                    RecordMode = OpcoesRegisto.Info;
                }
                else
                {
                    EditCaption = $"{L["EditMsg"]} {L["TituloDocumento"]}";
                    RecordMode = OpcoesRegisto.Gravar;
                }

                AddEditDocumentVisibility = true;
                StateHasChanged();
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                if (SelectedTenant?.Ativo == false)
                {
                    AlertVisibility = true;
                    alertTitle = L["DeleteMsg"] + " " + L["TituloDocumento"];
                    WarningMessage = L["ArchiveAlreadyArchivedTenant"];
                    return;
                }

                DeleteDocumentVisibility = true;
                DeleteCaption = $"{L["DeleteMsg"]} {L["TituloDocumento"]}";
                StateHasChanged();
            }
            else if (args.CommandColumn.Type == CommandButtonType.None)
            {
                RecordMode = OpcoesRegisto.Info;
                string? fileName = args.RowData.DocumentPath; // = string.Empty;
                string? fileExtension = Path.GetExtension(fileName);
                string? folderName = args.RowData.StorageFolder;
                char? storageType = args.RowData.StorageType;


                if (storageType == 'S')
                {
                    documentFilePath = await inquilinoService.GetServerPdfFileName(folderName!, fileName!);
                }
                else
                {
                    documentFilePath = Path.Combine(_env.WebRootPath, "uploads", folderName!, fileName!);
                }

                if (fileExtension!.ToLower() == ".pdf")
                {
                    if (storageType == 'C')
                    {
                        if (File.Exists(documentFilePath))
                        {

                            ShowFileVisibility = true;
                        }
                        else
                        {
                            ShowFileVisibility = false;

                            ToastTitle = L["Leitura de pdf"];
                            ToastMessage = L["Erro ao ler Api"];

                            StateHasChanged();
                            await Task.Delay(100);
                            await ToastObj!.ShowAsync();
                        }
                    }
                    else
                        ShowFileVisibility = true;
                }
                else if (fileExtension.ToLower() == ".docx")
                {
                    if (storageType == 'S')
                    {
                        if (File.Exists(documentFilePath))
                        {
                            ShowWordDocumentVisibility = true;
                        }
                    }
                    else
                    {
                        ShowWordDocumentVisibility = false;
                    }

                }
                StateHasChanged();
            }

        }

        
        public async Task SaveTenantData()
        {
            IsDirty = false;
            ErrorVisibility = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            if (RecordMode != OpcoesRegisto.Gravar && RecordMode != OpcoesRegisto.Inserir)
            {
                return;
            }

            if (RecordMode == OpcoesRegisto.Gravar && SelectedTenant?.Ativo == false)
            {
                AlertVisibility = true;
                alertTitle = L["Atualização de dados do inquilino"];
                WarningMessage = L["ArchiveAlreadyArchivedTenant"];
                return;
            }

            var tenantEx = await MapTenantDataForValidation();
            ValidationsMessages = MessageLocalizer.LocalizeAll(L, validatorService.ValidateTenantEntries(tenantEx));

            if (ValidationsMessages == null)
            {
                if (RecordMode == OpcoesRegisto.Gravar)
                {
                    ToastTitle = $"{L["btnSalvar"]} {L["TituloInquilino"]}";

                    var updateOk = await inquilinoService!.AtualizaInquilino(SelectedTenant!.Id, SelectedTenant);
                    if (!updateOk)
                    {
                        AlertVisibility = true;
                        alertTitle = L["Atualização de dados do inquilino"];
                        WarningMessage = $"{L["MSG_ApiError"]}";
                    }
                    else
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = $"{L["SuccessUpdate"]}";
                        ToastIcon = "fas fa-check";
                    }
                }
                else // !editMode (Insert)
                {
                    ToastTitle = $"{L["creationMsg"]} {L["TituloInquilino"]}";

                    var insertOk = await inquilinoService!.InsereInquilino(SelectedTenant!);
                    if (insertOk == false)
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = $"{L["MSG_ApiError"]}";
                        ToastIcon = "fas fa-times";
                    }
                    else
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = $"{L["SuccessInsert"]}";
                        ToastIcon = "fas fa-check";
                    }

                }
            }
            else
            {
                //AddEditTenantVisibility = true;
                ErrorVisibility = true;
                await Task.Delay(100);
                await SpinnerObj!.HideAsync();
                return;
            }

            AddEditTenantVisibility = false;
            await RefreshTenantLists();
            StateHasChanged();

            await Task.Delay(100);
            await ToastObj!.ShowAsync();
        }

        public async Task SaveFiadorData()
        {
            IsDirty = false;
            ErrorVisibility = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            if (RecordMode != OpcoesRegisto.Gravar && RecordMode != OpcoesRegisto.Inserir)
            {
                return;
            }

            if (RecordMode == OpcoesRegisto.Gravar && SelectedGuarantor?.Ativo == false)
            {
                AlertVisibility = true;
                alertTitle = L["Atualização de dados do Fiador"];
                WarningMessage = L["ArchiveAlreadyArchivedGuarantor"];
                return;
            }

            ValidationsMessages = MessageLocalizer.LocalizeAll(L, validatorService.ValidateFiadorEntries(SelectedGuarantor!));

            if (ValidationsMessages == null)
            {
                if (RecordMode == OpcoesRegisto.Gravar)
                {
                    ToastTitle = L["Gravar dados do Fiador "];

                    var updateOk = await FiadorService.AtualizaFiador(SelectedGuarantor!.Id, SelectedGuarantor);
                    if (!updateOk)
                    {
                        AlertVisibility = true;
                        alertTitle = L["Atualização de dados do Fiador"];
                        WarningMessage = $"{L["MSG_ApiError"]}";
                    }
                    else
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = $"{L["SuccessUpdate"]}";
                        ToastIcon = "fas fa-check";
                    }
                }
                else // !editMode (Insert)
                {
                    ToastTitle = L["Criar Fiador"];

                    var insertOk = await FiadorService!.InsereFiador(SelectedGuarantor!);
                    if (insertOk == false)
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = $"{L["MSG_ApiError"]}";
                        ToastIcon = "fas fa-times";
                    }
                    else
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = $"{L["SuccessInsert"]}";
                        ToastIcon = "fas fa-check";
                    }
                }
            }
            else
            {
                //AddEditTenantVisibility = true;
                ErrorVisibility = true;
                await Task.Delay(100);
                await SpinnerObj!.HideAsync();
            }

            AddEditFiadorVisibility = false;
            Guarantors = await FiadorService!.GetAll();

            StateHasChanged();

            await Task.Delay(100);
            await ToastObj!.ShowAsync();
        }

        public async Task SaveTenantDocument()
        {
            if (RecordMode != OpcoesRegisto.Gravar && RecordMode != OpcoesRegisto.Inserir)
            {
                return;
            }

            if (SelectedTenant?.Ativo == false)
            {
                AlertVisibility = true;
                alertTitle = L["Atualizar dados do documento"];
                WarningMessage = L["ArchiveAlreadyArchivedTenant"];
                return;
            }

            if (RecordMode == OpcoesRegisto.Gravar)
            {

                alertTitle = L["Atualizar dados do documento"];

                bool updateOk = await inquilinoService!.AtualizaDocumentoInquilino(TenantDocument!.Id, TenantDocument!);
                if (!updateOk)
                {
                    ToastCss = "e-toast-danger";
                    ToastMessage = $"{L["MSG_ApiError"]}";
                    ToastIcon = "fas fa-times";
                }
                else
                {
                    ToastTitle = L["Gravar dados do Documento"];
                    ToastCss = "e-toast-success";
                    ToastMessage = $"{L["SuccessUpdate"]}";
                    ToastIcon = "fas fa-check";
                }
            }
            else
            {
                ToastTitle = L["Criação de documento"];

                TenantDocumentId = await inquilinoService!.CriaDocumentoInquilino(TenantDocument!);
                if (TenantDocumentId < 1)
                {
                    ToastCss = "e-toast-danger";
                    ToastMessage = $"{L["MSG_ApiError"]}";
                    ToastIcon = "fas fa-times";
                }
                else
                {
                    ToastCss = "e-toast-success";
                    ToastMessage = $"{L["SuccessInsert"]}";
                    ToastIcon = "fas fa-check";
                }
            }

            IsDocumentDirty = false;
            OriginalTenantDocumentData = DirtyState.Snapshot(TenantDocument);
            AddEditDocumentVisibility = false;

            StateHasChanged();
            await Task.Delay(100);
            await ToastObj!.ShowAsync();
        }

        private void CheckIfTenantDocumentData_Changed()
        {
            IsDocumentDirty = DirtyState.HasChanges(TenantDocument, OriginalTenantDocumentData);
        }

        protected void CloseTenantDocumentDialog()
        {
            ErrorVisibility = false;
            CheckIfTenantDocumentData_Changed();

            if (!IsDocumentDirty)
                AddEditDocumentVisibility = false;

            StateHasChanged();
        }

        protected void ContinueEditTenantDocument()
        {
            IsDocumentDirty = false;
            AddEditDocumentVisibility = true;
            StateHasChanged();
        }

        protected void IgnoreTenantDocumentChangesAlert()
        {
            TenantDocument = DirtyState.Snapshot(OriginalTenantDocumentData) ?? new DocumentoInquilinoVM();
            IsDocumentDirty = false;
            ErrorVisibility = false;
            AddEditDocumentVisibility = false;
            StateHasChanged();
        }

        private void CheckIfTenantData_Changed()
        {
            IsDirty = DirtyState.HasChanges(SelectedTenant, OriginalTenantData);
        }

        /// <summary>
        /// Inicializa dados do inquilino/fiador
        /// </summary>
        /// <param name="args"></param>
        public void onAddTenant(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            RecordMode = OpcoesRegisto.Inserir;
            IsDirty = false;
            NewCaption = $"{L["NewMsg"]} {L["TituloInquilino"]}";

            SelectedTenant = new InquilinoVM()
            {
                Ativo = true,
                Contacto1 = "",
                Contacto2 = "",
                DataNascimento = DateTime.Now,
                eMail = "",
                Identificacao = "",
                ID_EstadoCivil = 1,
                IRSAnual = 0,
                Morada = "",
                Naturalidade = "",
                NIF = "",
                Nome = "",
                Notas = "",
                SaldoCorrente = 0,
                Titular = true,
                ValidadeCC = DateTime.Now,
                Vencimento = 0
            };
            OriginalTenantData = DirtyState.Snapshot(SelectedTenant);

            AddEditTenantVisibility = true;
        }



        public void onAddTenantDocument(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            RecordMode = OpcoesRegisto.Inserir;
            IsDocumentDirty = false;
            NewCaption = $"{L["NewMsg"]} {L["TituloDocumento"]}";
            TenantDocument = new DocumentoInquilinoVM()
            {
                Descricao = "",
                DocumentPath = "",
                TenantId = TenantId,
                CreationDate = DateTime.Now,
                ReferralDate = DateTime.Now,
                DocumentType = 6, // Arquivos de locatário
                StorageType = 'C',
                StorageFolder = "tenants"
            };
            OriginalTenantDocumentData = DirtyState.Snapshot(TenantDocument);

            AddEditDocumentVisibility = true;
        }

        /// <summary>
        /// Inicializa dados do Fiador/fiador
        /// </summary>
        /// <param name="args"></param>
        public void onAddGuarantor(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            RecordMode = OpcoesRegisto.Inserir;
            IsDirty = false;
            NewCaption = $"{L["NewMsg"]} {L["TituloFiador"]}";
            modulo = Modules.Fiadores;

            SelectedGuarantor = new FiadorVM()
            {
                Ativo = true,
                IdInquilino = TenantId,
                Contacto1 = "",
                Contacto2 = "",
                eMail = "",
                Identificacao = "",
                ID_EstadoCivil = 1,
                IRSAnual = 0,
                Morada = "",
                NIF = "",
                Nome = "",
                Notas = "",
                ValidadeCC = DateTime.Now,
                Vencimento = 0
            };
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);

            AddEditFiadorVisibility = true;
        }


        protected void ContinueEditTenant()
        {
            IsDirty = false;
            AddEditTenantVisibility = true;
            StateHasChanged();
        }
        protected void ContinueEditGuarantor()
        {
            IsDirty = false;
            AddEditFiadorVisibility = true;
            StateHasChanged();
        }

        protected void IgnoreTenantChangesAlert()
        {
            SelectedTenant = DirtyState.Snapshot(OriginalTenantData) ?? new InquilinoVM();
            IsDirty = false;
            ErrorVisibility = false;
            AddEditTenantVisibility = false;
            StateHasChanged();
        }
        protected void IgnoreGuarantorChangesAlert()
        {
            SelectedGuarantor = DirtyState.Snapshot(OriginalGuarantorData) ?? new FiadorVM();
            IsDirty = false;
            ErrorVisibility = false;
            AddEditFiadorVisibility = false;
            StateHasChanged();
        }


        public async Task ConfirmArchiveYes()
        {
            WarningVisibility = false;
            WarningMessage = "";

            try
            {
                ArchiveResult result;
                string title;

                if (modulo == Modules.Inquilinos)
                {
                    if (SelectedTenant is null)
                        return;

                    title = L["ArchiveMsg"] + " " + L["TituloInquilino"];
                    result = await inquilinoService!.ArchiveInquilino(SelectedTenant.Id);
                    ArchiveTenantVisibility = false;
                }
                else
                {
                    if (SelectedGuarantor is null)
                        return;

                    title = L["ArchiveMsg"] + " " + L["TituloFiador"];
                    result = await FiadorService!.ArchiveFiador(SelectedGuarantor.Id);
                    ArchiveGuarantorVisibility = false;
                }

                ToastTitle = alertTitle = title;

                // O SP devolve Success = 1 para compatibilidade, mas nada mudou.
                if (result.Code == "ALREADY_ARCHIVED")
                {
                    ShowInfoAlert(title, modulo == Modules.Inquilinos
                        ? L["ArchiveAlreadyArchivedTenant"]
                        : L["ArchiveAlreadyArchivedGuarantor"]);
                    StateHasChanged();
                    return;
                }

                if (result.Success)
                {
                    ToastCss = "e-toast-success";
                    ToastIcon = "fas fa-check";
                    ToastMessage = modulo == Modules.Inquilinos
                        ? L["ArchiveSuccessTenant"]
                        : L["ArchiveSuccessGuarantor"];

                    await RefreshTenantLists();
                    Guarantors = await FiadorService!.GetAll();

                    StateHasChanged();
                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();
                    return;
                }

                WarningMessage = ArchiveFailureMessage(result);
                AlertVisibility = true;
            }
            catch (Exception exc)
            {
                AlertVisibility = true;
                alertTitle = modulo == Modules.Inquilinos
                    ? L["ArchiveMsg"] + " " + L["TituloInquilino"]
                    : L["ArchiveMsg"] + " " + L["TituloFiador"];
                WarningMessage = $"{L["FalhaAnulacaoRegisto"]}. {exc.Message}";
            }

            StateHasChanged();
        }

        public async Task ConfirmReactivateYes()
        {
            WarningVisibility = false;
            WarningMessage = "";

            try
            {
                ArchiveResult result;
                string title;

                if (modulo == Modules.Inquilinos)
                {
                    if (SelectedTenant is null)
                        return;

                    title = L["Reactivate"] + " " + L["TituloInquilino"];
                    result = await inquilinoService!.UnarchiveInquilino(SelectedTenant.Id);
                    ReactivateTenantVisibility = false;
                }
                else
                {
                    if (SelectedGuarantor is null)
                        return;

                    title = L["Reactivate"] + " " + L["TituloFiador"];
                    result = await FiadorService!.UnarchiveFiador(SelectedGuarantor.Id);
                    ReactivateGuarantorVisibility = false;
                }

                ToastTitle = alertTitle = title;

                if (result.Code == "ALREADY_ACTIVE")
                {
                    ShowInfoAlert(title, modulo == Modules.Inquilinos
                        ? L["ReactivateAlreadyActiveTenant"]
                        : L["ReactivateAlreadyActiveGuarantor"]);
                    StateHasChanged();
                    return;
                }

                if (result.Success)
                {
                    ToastCss = "e-toast-success";
                    ToastIcon = "fas fa-check";
                    ToastMessage = modulo == Modules.Inquilinos
                        ? L["ReactivateSuccessTenant"]
                        : L["ReactivateSuccessGuarantor"];

                    await RefreshTenantLists();
                    Guarantors = await FiadorService!.GetAll();

                    StateHasChanged();
                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();
                    return;
                }

                WarningMessage = ArchiveFailureMessage(result);
                AlertVisibility = true;
            }
            catch (Exception exc)
            {
                AlertVisibility = true;
                alertTitle = modulo == Modules.Inquilinos
                    ? L["Reactivate"] + " " + L["TituloInquilino"]
                    : L["Reactivate"] + " " + L["TituloFiador"];
                WarningMessage = $"{L["FalhaAnulacaoRegisto"]}. {exc.Message}";
            }

            StateHasChanged();
        }

        private async Task RefreshTenantLists()
        {
            AllTenants = await GetAllTenants();
            ApplyTenantFilter();
        }

        private string ArchiveFailureMessage(ArchiveResult result)
        {
            if (result.Code == "ACTIVE_LEASE")
                return modulo == Modules.Inquilinos
                    ? L["ArchiveActiveLeaseTenant"]
                    : L["ArchiveActiveLeaseGuarantor"];

            if (result.Code == "ALREADY_ARCHIVED")
                return modulo == Modules.Inquilinos
                    ? L["ArchiveAlreadyArchivedTenant"]
                    : L["ArchiveAlreadyArchivedGuarantor"];

            if (result.Code == "ALREADY_ACTIVE")
                return modulo == Modules.Inquilinos
                    ? L["ReactivateAlreadyActiveTenant"]
                    : L["ReactivateAlreadyActiveGuarantor"];

            if (result.Code == "NOT_FOUND")
                return L["ArchiveNotFound"];

            if (result.Code == "ERROR" &&
                result.Message.Contains("Failed", StringComparison.OrdinalIgnoreCase))
                return L["ArchiveFailed"];

            return string.IsNullOrWhiteSpace(result.Message) ? L["ArchiveFailed"] : MessageLocalizer.Localize(L, result.Message);
        }

        public void ConfirmArchiveNo()
        {
            switch (modulo)
            {
                case Modules.Inquilinos:
                    ArchiveTenantVisibility = false;
                    break;
                case Modules.Fiadores:
                    ArchiveGuarantorVisibility = false;
                    break;
            }
        }

        public void ConfirmReactivateNo()
        {
            switch (modulo)
            {
                case Modules.Inquilinos:
                    ReactivateTenantVisibility = false;
                    break;
                case Modules.Fiadores:
                    ReactivateGuarantorVisibility = false;
                    break;
            }
        }

        public async Task ConfirmDeleteDocumentYes()
        {
            WarningVisibility = false;
            WarningMessage = "";
            try
            {
                ToastTitle = L["DeleteMsg"] + " " + L["TituloDocumento"];
                DeleteDocumentVisibility = false;
                var resultOk = await inquilinoService!.ApagaDocumentoInquilino(TenantDocument!.Id);
                if (resultOk)
                {
                    ToastCss = "e-toast-success";
                    ToastMessage = L["SuccessDelete"];
                    ToastIcon = "fas fa-check";

                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();
                }
                else
                {
                    DeleteDocumentVisibility = false;
                    AlertVisibility = true;
                    alertTitle = L["DeleteMsg"] + " " + L["TituloDocumento"];
                    DeleteCaption = TenantDocument.Descricao;
                    WarningMessage = L["Inquilino tem contrato de arrendamento ativo! Verifique, p.f."];
                }
            }
            catch (Exception exc)
            {
                DeleteDocumentVisibility = false;
                AlertVisibility = true;
                alertTitle = L["FalhaAnulacaoRegisto"];
                WarningMessage = L["Não foi possível concluir operação. {0}", exc.Message];
            }

        }

        public void ConfirmDeleteDocumentNo()
        {
            DeleteDocumentVisibility = false;
        }

        public void CloseValidationErrorBox()
        {
            switch (modulo)
            {
                case Modules.Inquilinos:
                    AddEditTenantVisibility = true;
                    break;
                case Modules.Fiadores:
                    AddEditFiadorVisibility = true;
                    break;
            }
            ErrorVisibility = false;
        }

        protected void CloseEditDialog()
        {
            ErrorVisibility = false;

            if (modulo == Modules.Inquilinos)
            {
                IsDirty = DirtyState.HasChanges(SelectedTenant, OriginalTenantData);
                if (!IsDirty)
                    AddEditTenantVisibility = false;
            }
            else if (modulo == Modules.Fiadores)
            {
                IsDirty = DirtyState.HasChanges(SelectedGuarantor, OriginalGuarantorData);
                if (!IsDirty)
                    AddEditFiadorVisibility = false;
            }
            StateHasChanged();
        }

        protected async Task EditFiador(int idFiador)
        {
            IsDirty = false;
            SelectedGuarantor = await FiadorService!.GetFiador_ById(idFiador);
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);
            AddEditFiadorVisibility = true;
            modulo = Modules.Fiadores;
        }

        protected async Task HideToast()
        {
            await ToastObj!.HideAsync();
        }

        protected async Task<bool> TenantHasUnpaidRents()
        {
            if (SelectedTenant is null)
            {
                return false;
            }

            // Verificar se inquilino tem rendas em atraso
            var _payments = await recebimentosService.GetAll();
            var _tenantId = SelectedTenant!.Id;
            var tenantHaveOwedPayments = _payments.Where(p => p.Estado == 3 && p.ID_Inquilino == _tenantId).ToList();
            return tenantHaveOwedPayments.Any();
        }

        protected async Task<bool> TenantHasLease()
        {
            if (SelectedTenant is null)
            {
                return false;
            }

            // Verificar se inquilino tem arrendamento ativo
            var tenantsWithNoleases = (await inquilinoService.GetInquilinos_SemContrato()).ToList();
            if (tenantsWithNoleases.Any())
            {
                var output = tenantsWithNoleases.Where(t => t.Id == SelectedTenant?.Id).SingleOrDefault();
                if (output is null)
                {
                    return true;
                }

                return false;
            }
            return true;
        }


        protected async Task HandleIssuedLetterConfirmation(DocumentoEmitido letterType)
        {
            switch (letterType)
            {
                case DocumentoEmitido.OposicaoRenovacaoContrato:
                    await IssueContractOppositionLetter();
                    break;
                case DocumentoEmitido.AtualizacaoManualRenda:
                    await IssueRentUpdateLetter();
                    break;
                case DocumentoEmitido.RendasEmAtraso:
                    await IssueLateRentLetter();
                    break;
                default:
                    break;
            }
        }

        protected async Task IssueContractOppositionLetter()
        {

            // TODO - implementar procedimento para 'resposta do inquilino'
            ToastTitle = L["TituloCartaRevogacao"];

            // Verificar se carta já foi enviada
            Lease = (await arrendamentosService
                .GetAll())
                .FirstOrDefault(l => l.ID_Inquilino == TenantId);

            if (Lease?.Id == 0)
            {
                SendLetterDialogVisibility = false;
                alertTitle = ToastTitle; ;
                WarningMessage = L["Erro no processo (Id não existe)... Verifique, p.f."];
                AlertVisibility = true;
                return;
            }

            var alreadySent = await arrendamentosService.VerificaSeExisteCartaRevogacao(Lease!.Id);

            if (alreadySent)
            {
                SendLetterDialogVisibility = false;
                alertTitle = ToastTitle; ;
                WarningMessage = L["Carta já foi enviada... Verifique, p.f."];

                var dateSent = Lease.DataEnvioCartaRevogacao;
                var answerDateExpected = dateSent.AddDays(10); // estão a ser assumidos 10 dias para prazo de resposta. Configurar?

                // Verificar se carta  de oposição enviada já foi respondida pelo inquilino
                var letterAnswered = await arrendamentosService.VerificaSeExisteRespostaCartaRevogacao(Lease.Id);
                if (letterAnswered)
                {
                    // Verifica se a data-limite da resposta foi ultrapassada
                    if (DateTime.Now.Date < answerDateExpected.Date) // dentro do prazo
                    {
                        WarningMessage = L["Processo de envio cancelado. Já foi enviada carta, e Inquilino respondeu no prazo definido... "];
                    }
                    else // prazo ultrapassado
                    {
                        WarningMessage = L["Processo de envio cancelado. Já foi enviada carta, e Inquilino respondeu fora do prazo definido (limite: {0})... Verifique Log , p.f.", answerDateExpected.ToShortDateString()];
                    }
                }
                else // Carta enviada ==> sem registo de resposta
                {
                    // Verifica se data-limite da resposta foi ultrapassada
                    if (DateTime.Now.Date < answerDateExpected.Date) // dentro do prazo
                    {
                        WarningMessage = L["Processo de envio cancelado. Já foi enviada carta, Aguarda resposta do Inquilino"];
                    }
                    else // Inquilino não respondeu no prazo definido como limite
                    {
                        WarningMessage = L["Processo de envio cancelado. Já foi enviada carta. Inquilino não respondeu no prazo (limite: {0})... Verifique, p.f.", answerDateExpected.ToShortDateString()];
                    }
                }

                AlertVisibility = true;

                StateHasChanged();
                return;
            }

            // Recolhe dados para envio da carta
            var oppositionLetterData = await arrendamentosService!.GetDadosCartaOposicaoRenovacaoContrato(Lease!);
            if (oppositionLetterData is null)
            {
                ToastMessage = L["Processo de envio cancelado. Erro ao obter dados para a carta! Verifique log, p.f."];
                ToastCss = "e-toast-danger";

                await ShowToastMessage();
                return;
            }
            else
            {
                // gera documentos (pdf + docx)
                var docGerado = await arrendamentosService.EmiteCartaOposicaoRenovacaoContrato(oppositionLetterData);
                if (string.IsNullOrEmpty(docGerado))
                {
                    // erro ao gerar carta (pdf), alerta e sai 

                    ToastMessage = L["Processo de envio cancelado. Erro ao gerar pdf... Verifique log, p.f."];
                    ToastCss = "e-toast-danger";

                    await ShowToastMessage();
                    return;
                }
                else // carta gerada, regista ocorrência na BD
                {
                    ToastTitle = L["Carta de oposição à renovação do contrato"];

                    var documentoARegistar = docGerado.Replace(".docx", ".pdf");

                    var registerOk = await arrendamentosService.RegistaCartaOposicao(Lease.Id, documentoARegistar);
                    // verifica se processo de registo (final, onde tabelas são alteradas) terminou com sucesso
                    if (registerOk)
                    {
                        ToastMessage = L["Operação terminada com sucesso"];
                        ToastCss = "e-toast-success";
                    }
                    else
                    {
                        // TODO - erro no processo atualização da BD; como os documentos já foram gerados (pdf + docx), haverá necessidade de os remover
                        ToastMessage = L["Processo de envio cancelado. Erro ao registar carta. Verifique log, p.f."];
                        ToastCss = "e-toast-danger";
                    }

                    SendLetterDialogVisibility = false;

                    await ShowToastMessage();
                }
            }
        }

        protected async Task IssueLateRentLetter()
        {
            DateTime? referralDate = null;
            string tentativa = "";
            ToastTitle = L["Carta de aviso - rendas em atraso"];
            await Task.Delay(10);
            await SpinnerObj!.ShowAsync();


            // verifica se inquilino tem valores em divida
            try
            {
                var tenantPayments = (await inquilinoService!.GetTenantPayments(TenantId)).ToList();
                var tenantDuePayments = tenantPayments.Where(p => p.ID_Inquilino == TenantId && p.ValorEmFalta > 0);
                if (tenantDuePayments is not null && tenantDuePayments.Any() == false)
                {
                    alertTitle = L["Envio de carta ao inquilino"];
                    WarningMessage = L["Inquilino não tem pagamentos em atraso!. Verifique, p.f."];
                    await Task.Delay(10);
                    await SpinnerObj!.HideAsync();

                    AlertVisibility = true;
                    return;
                }

                List<DateTime> dueLettersSent = new();

                var dueMonths = tenantDuePayments!.Count();


                var tenantDocuments = await inquilinoService.GetDocumentosInquilino(TenantId);
                if (tenantDocuments is not null)
                {
                    // see if there are any 'Due letter' int the tenant documents
                    var tenantDueLettersSent = tenantDocuments.Where(dl => dl.DocumentType == 18).ToList(); // here, we are assuming that this value (18) will not change in the future...
                    if (tenantDueLettersSent is not null)
                    {
                        if (tenantDueLettersSent.Count > 0 && tenantDueLettersSent.Count == dueMonths)
                        {
                            var monthAsString = tenantDueLettersSent.Select(ds => ds.CreationDate.ToString("MMMM").ToTitleCase());
                            var yearAsString = tenantDueLettersSent.Select(ds => ds.CreationDate.ToString("yyyy"));
                            alertTitle = L["Envio de carta ao inquilino"];
                            WarningMessage = L["Carta de pagamento em atraso (mês {0}  de {1}) já foi enviada!. Verifique, p.f.", monthAsString, yearAsString];
                            AlertVisibility = true;
                            return;
                        }

                        tenantDueLettersSent = tenantDueLettersSent.OrderByDescending(tdl => tdl.CreationDate).ToList();
                        var lastDueLetterSentDate = tenantDueLettersSent.FirstOrDefault()?.CreationDate; // get the date of the last letter created
                        tenantDuePayments = tenantDuePayments!.OrderByDescending(tdp => tdp.DataMovimento).ToList();
                        var lastPaymentDue = tenantDuePayments.FirstOrDefault()?.DataMovimento; // get the date of the last due payment
                        var nextAttempt = tenantDueLettersSent.Count + 1;

                        tentativa = nextAttempt == 2 ? L["2ª tentativa"] : L["3ª tentativa"];

                    }
                    else // 1ª tentativa (no letter sent yet)
                    {
                        tentativa = L["1ª tentativa"];
                    }

                    if (tenantDueLettersSent?.Count > 0 && tenantDueLettersSent.Count == dueMonths)
                    {
                        var monthAsString = dueLettersSent.Select(ds => ds.Date.ToString("MMMM").ToTitleCase());
                        var yearAsString = dueLettersSent.Select(ds => ds.Date.ToString("yyyy"));
                        alertTitle = L["Envio de carta ao inquilino"];
                        WarningMessage = L["Carta de alerta para pagamento em atraso (mês {0}  de {1}) já foi enviada!. Verifique, p.f.", monthAsString, yearAsString];
                        await Task.Delay(10);
                        await SpinnerObj!.HideAsync();
                        AlertVisibility = true;
                        return;
                    }

                    if (dueMonths > 2 && tenantDueLettersSent?.Count < dueMonths - 1)
                    {
                        alertTitle = L["Envio de carta ao inquilino"];
                        WarningMessage = L["Há cartas de aviso que não foram enviadas!. Verifique, p.f."];
                        AlertVisibility = true;
                        await Task.Delay(10);
                        await SpinnerObj!.HideAsync();

                        return;
                    }
                }

                Lease = (await arrendamentosService
                    .GetAll())
                    .FirstOrDefault(l => l.ID_Inquilino == TenantId);

                var leaseId = Lease!.Id;

                var latePaymentLetterData = await arrendamentosService!.GetDadosCartaRendasAtraso(Lease);
                if (latePaymentLetterData is not null)
                {
                    var docGerado = await arrendamentosService.EmiteCartaRendasAtraso(latePaymentLetterData);
                    if (string.IsNullOrEmpty(docGerado))
                    {
                        ToastMessage = L["Erro na emissão de carta. Verifique log, p.f."];
                        ToastCss = "e-toast-danger";
                    }
                    else
                    {
                        var documentoARegistar = docGerado.Replace(".docx", ".pdf");
                        await arrendamentosService.RegistaCartaAtrasoRendas(leaseId, referralDate, tentativa, documentoARegistar);
                        ToastMessage = L["TituloOperacaoOk"];
                        ToastCss = "e-toast-success";
                    }
                }
                else
                {
                    var _errorMessage = L["Erro ao obter dados para emissão de carta"];
                    _logger?.LogError(_errorMessage);

                    ToastMessage = _errorMessage;
                    ToastCss = "e-toast-danger";
                }

                await Task.Delay(10);
                await SpinnerObj!.HideAsync();

                SendLetterDialogVisibility = false;

                await ShowToastMessage();

            }
            catch (Exception ex)
            {
                _logger?.LogError(ex.Message, ex.ToString());
            }
        }

        protected async Task IssueRentUpdateLetter()
        {
            ToastTitle = L["Carta de atualização de rendas para o inquilino"];
            alertTitle = ToastTitle;

            try
            {
                Lease = (await arrendamentosService
                    .GetAll())
                    .FirstOrDefault(l => l.ID_Inquilino == TenantId);

                var leaseId = Lease!.Id;
                var allrentUpdates = await inquilinoService.GetAllRentUpdates();

                if (allrentUpdates == null)
                {
                    AlertVisibility = true;
                    WarningMessage = L["Não foi feito qualquer aumento de renda"];
                    return;
                }

                var tenantRentUpdates = await inquilinoService.GetRentUpdates_ByTenantId(TenantId);
                if (tenantRentUpdates is null)
                {
                    AlertVisibility = true;
                    WarningMessage = L["Não foi feito qualquer aumento de renda para o Inquilino"];
                    return;
                }
                // A carta usa o aumento mais recente e o seu ano de referência,
                // que pode ser o ano seguinte ao processamento.
                var currentYearUpdateValues = tenantRentUpdates
                    .OrderByDescending(r => r.ReferenceYear)
                    .ThenByDescending(r => r.DateProcessed)
                    .FirstOrDefault();
                if (currentYearUpdateValues is null)
                {
                    AlertVisibility = true;
                    WarningMessage = L["Não foi feito qualquer aumento de renda para o ano corrente"];
                    return;
                }

                InquilinoVM DadosInquilino = await inquilinoService.GetInquilino_ById(TenantId);
                var referenceYear = currentYearUpdateValues.ReferenceYear > 0
                    ? currentYearUpdateValues.ReferenceYear
                    : DateTime.Now.Year;
                var ValorRenda = currentYearUpdateValues!.PriorValue;
                var NovoValorRenda = currentYearUpdateValues.UpdatedValue;
                var rentUpdateCoefficientData = (await arrendamentoService!.GetRentUpdatingCoefficients()).ToList();
                var currentYearRentUpdateCoefficientData = rentUpdateCoefficientData
                    .FirstOrDefault(c => int.TryParse(c.Ano, out var ano) && ano == referenceYear);
                if (currentYearRentUpdateCoefficientData is null)
                {
                    AlertVisibility = true;
                    WarningMessage = L["Não foram configurados dados dos aumentos para o ano corrente"];
                    return;
                }

                var rentUpdateData = await inquilinoService!.GetDadosCartaAtualizacaoInquilino(
                    Lease, currentYearRentUpdateCoefficientData, referenceYear);
                if (rentUpdateData is not null)
                {
                    rentUpdateData.ValorRenda = ValorRenda;
                    rentUpdateData.NomeInquilino = DadosInquilino.Nome;
                    rentUpdateData.Naturalidade = DadosInquilino.Naturalidade;
                    rentUpdateData.NovoValorRenda = NovoValorRenda;

                    var docGerado = await inquilinoService.EmiteCartaAtualizacaoInquilino(rentUpdateData);
                    if (string.IsNullOrEmpty(docGerado))
                    {
                        ToastMessage = L["Erro na emissão de carta. Verifique log, p.f."];
                        ToastCss = "e-toast-danger";
                    }
                    else
                    {
                        var documentoARegistar = docGerado.Replace(".docx", ".pdf");
                        try
                        {
                            var creationOk = await inquilinoService.CriaCartaAtualizacaoInquilinoDocumentosInquilino(TenantId, documentoARegistar);
                            if (creationOk)
                            {
                                ToastMessage = L["TituloOperacaoOk"];
                                ToastCss = "e-toast-success";
                            }
                            else
                            {
                                ToastMessage = L["TituloOperacaoComErro"];
                                ToastCss = "e-toast-danger";
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Operation failed");
                            ToastMessage = L["Erro ao registar envio de carta na BD ({0}). Processo terminou com erro! Contacte Administrador, p.f.", MessageLocalizer.Localize(L, ex.Message)];
                            ToastCss = "e-toast-danger";
                        }
                    }
                }
                else
                {
                    ToastMessage = L["Erro ao obter dados para emissão de carta"];
                    ToastCss = "e-toast-danger";
                }

                SendLetterDialogVisibility = false;

                await ShowToastMessage();

            }
            catch (Exception ex)
            {
                _logger?.LogError(ex.Message, ex.ToString());
                throw;
            }
        }

        protected async Task HandleIssuedLetterCancelation()
        {
            SendLetterDialogVisibility = false;
            await tenantsGridObj!.ClearSelectionAsync();
            await ToggleRow();
        }


        protected async Task RowSelectHandler(RowSelectEventArgs<InquilinoVM> args)
        {
            TenantId = args!.Data!.Id;
            SelectedTenant = await inquilinoService!.GetInquilino_ById(TenantId);

            ShowToolbar_LetterOptions();
        }

        protected void RowDeselectHandler(RowDeselectEventArgs<InquilinoVM> args)
        {
            HideToolbar_LetterOptions();
        }

        private async Task<string> LateRentsLettersAlreadySent(int tenantId)
        {
            var tenantPayments = (await inquilinoService!.GetTenantPayments(tenantId)).ToList();
            var tenantDuePayments = tenantPayments.Where(p => p.ID_Inquilino == TenantId && p.ValorEmFalta > 0);

            if (!tenantDuePayments.Any())
            {
                return L["Inquilino não tem pagamentos em atraso!. Verifique, p.f."];
            }

            var tenantDocuments = await inquilinoService!.GetDocumentosInquilino(TenantId);
            var tenantDueLettersSent = tenantDocuments?.Where(dl => dl.DocumentType == 18).ToList();

            if (tenantDueLettersSent?.Any() ?? false)
            {
                var result = tenantPayments
                    .Join(tenantDueLettersSent,
                        r => r.ID_Inquilino,
                        d => d.TenantId,
                        (r, d) => r.ValorEmFalta == r.ValorPrevisto
                            ? new { Month = r.DataMovimento.Month, Year = r.DataMovimento.Year }
                            : null)
                    .Distinct()
                    .ToList();

                if (result.Any())
                {
                    return L["Cartas já foram enviadas para os pagamentos em atraso. Verifique, p.f."];
                }
            }

            return "";
        }

        private async Task< InquilinoVMEx> MapTenantDataForValidation()
        {
            var appSettings = await GetSettings();
            InquilinoVMEx mappedTenant = new()
            {
                Ativo = SelectedTenant!.Ativo,
                Contacto1 = SelectedTenant.Contacto1,
                Contacto2 = SelectedTenant.Contacto2,
                Contrato = SelectedTenant.Contrato,
                DataNascimento = SelectedTenant.DataNascimento,
                eMail = SelectedTenant.eMail,
                EstadoCivil = SelectedTenant.EstadoCivil,
                Identificacao = SelectedTenant.Identificacao,
                ID_EstadoCivil = SelectedTenant.ID_EstadoCivil,
                IRSAnual = SelectedTenant.IRSAnual,
                Morada = SelectedTenant.Morada,
                Naturalidade = SelectedTenant.Naturalidade,
                NIF = SelectedTenant.NIF,
                Nome = SelectedTenant.Nome,
                Notas = SelectedTenant.Notas,
                SaldoCorrente = SelectedTenant.SaldoCorrente,
                SaldoPrevisto = SelectedTenant.SaldoPrevisto,
                Titular = SelectedTenant.Titular,
                ValidadeCC = SelectedTenant.ValidadeCC,
                Vencimento = SelectedTenant.Vencimento,
                Settings = appSettings
            };

            return mappedTenant;
        }
        private async Task<ApplicationSettingsVM> GetSettings()
        {
            return await appSettingsService!.GetSettingsAsync();
        }

        private void HideToolbar_LetterOptions()
        {
            ShowToolbarDueRentLetter = false;
            ShowToolbarContractRevocationLetter = false;
        }
        private void ShowToolbar_LetterOptions()
        {
            ShowToolbarDueRentLetter = true;
            ShowToolbarContractRevocationLetter = true;
        }

        public async Task ToggleRow()
        {
            var selRow = tenantsGridObj?.SelectedRowIndexes[0];
            await tenantsGridObj!.SelectRowAsync(selRow!.Value, false);
        }

        private async Task ShowToastMessage()
        {
            StateHasChanged();
            await Task.Delay(100);
            await ToastObj!.ShowAsync();
        }


        public void Dispose()
        {
            SpinnerObj?.Dispose();
            tenantsGridObj?.Dispose();
            ToastObj?.Dispose();
        }
    }
}