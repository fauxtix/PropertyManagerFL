namespace PropertyManagerFL.UI.Pages.ComponentsBase;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Contract;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.AppSettings;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.UI.DirtyTracking;
using PropertyManagerFL.UI.Services;
using PropertyManagerFLApplication.Utilities;
using Syncfusion.Blazor.Data;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Navigations;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor.Spinner;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;



public class ArrendamentosBase : ComponentBase, IDisposable
{
    [Inject] public IArrendamentoService arrendamentosService { get; set; } = default!;
    [Inject] public ILogger<ArrendamentosBase> _logger { get; set; } = default!;
    [Inject] public IContratoService contratosService { get; set; } = default!;
    [Inject] public IInquilinoService inquilinosService { get; set; } = default!;
    [Inject] public IRecebimentoService recebimentosService { get; set; } = default!;
    [Inject] public IFracaoService fracoesService { get; set; } = default!;
    [Inject] protected IValidationService validatorService { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected IAppSettingsService appSettingsService { get; set; } = default!;
    [Inject] public IConfiguration _config { get; set; } = default!;

    protected IEnumerable<ArrendamentoVM>? leases { get; set; }
    protected IEnumerable<ArrendamentoVM>? activeLeases { get; set; }

    /// <summary>Client-side view filter — GetAll() still returns every lease.</summary>
    protected string LeaseFilter { get; set; } = "Active";
    protected IEnumerable<ArrendamentoVM> VisibleLeases
    {
        get
        {
            var all = leases ?? Enumerable.Empty<ArrendamentoVM>();
            return LeaseFilter switch
            {
                "History" => all.Where(l => !l.Ativo),
                "All" => all,
                _ => all.Where(l => l.Ativo)
            };
        }
    }

    protected async Task ChangeLeaseFilter(string filter)
    {
        LeaseFilter = filter;
        await ClearLeaseSelectionAsync();
    }

    protected bool EndLeaseVisibility { get; set; } = false;
    protected bool ShowToolbarEndLease { get; set; } = false;
    protected DateTime EndLeaveDate { get; set; } = DateTime.Today;
    protected string? EndLeaseReason { get; set; } = string.Empty;
    protected string? EndLeaseNotes { get; set; } = string.Empty;
    protected string? EndLeaseWarning { get; set; } = string.Empty;
    protected bool IsEndLeaseDirty = false;
    private EndLeaseState? originalEndLeaseState;
    private EndLeaseState CurrentEndLeaseState => new()
    {
        LeaveDate = EndLeaveDate,
        Reason = EndLeaseReason ?? string.Empty,
        Notes = EndLeaseNotes ?? string.Empty
    };

    protected IEnumerable<CoeficienteAtualizacaoRendas>? rentCoefficients { get; set; }
    protected ArrendamentoVM? SelectedLease { get; set; }
    protected ArrendamentoVM? OriginalLeaseData { get; set; }
    protected CoeficienteAtualizacaoRendas? SelectedRentCoefficient { get; set; }
    protected CoeficienteAtualizacaoRendas? OriginalRentCoefficientData { get; set; }
    protected OpcoesRegisto RecordMode { get; set; }

    protected int LeaseId { get; set; }
    protected int CoefficientId { get; set; }
    protected byte DefaultLeaseTermInYears { get; set; }
    protected string? NewCaption { get; set; }
    protected string? EditCaption { get; set; }

    protected string? DeleteLeaseCaption;
    protected bool AddEditLeaseVisibility { get; set; }
    protected bool AddEditRentCoefficientVisibility { get; set; }
    protected bool DeleteLeaseVisibility { get; set; }
    protected bool ShowPdfVisibility { get; set; }

    protected bool ShowToolbarDueRentLetter { get; set; }
    protected bool ShowToolbaContractRevocationLetter { get; set; }
    protected bool ShowToolbarContractLeaseTerm { get; set; }
    protected bool ShowToolbarUpdateRentValue { get; set; }
    protected bool ShowToolbarViewContract { get; set; }
    protected bool ShowToolbarIssueContract { get; set; }

    // Separadores só existem entre dois botões visíveis, para não deixar separadores órfãos.
    protected bool ShowContextSeparator1 =>
        (ShowToolbarViewContract || ShowToolbarIssueContract) && ShowToolbarDueRentLetter;
    protected bool ShowContextSeparator2 => ShowToolbarDueRentLetter && ShowToolbarContractLeaseTerm;
    protected bool ShowContextSeparator3 => ShowToolbarContractLeaseTerm && ShowToolbarUpdateRentValue;
    protected bool ShowContextSeparator4 => ShowToolbarUpdateRentValue && ShowToolbarEndLease;

    protected bool IsDirty = false;

    protected bool CheckDirtyForNavigation()
    {
        return (AddEditLeaseVisibility && DirtyState.HasChanges(SelectedLease, OriginalLeaseData))
            || (EndLeaseVisibility && DirtyState.HasChanges(CurrentEndLeaseState, originalEndLeaseState));
    }
    protected bool CanAddLease { get; set; } = false;
    protected List<string> ValidationMessages = new();

    protected string? alertTitle = "";
    protected bool AlertVisibility { get; set; } = false;
    protected string? WarningMessage { get; set; }

    protected bool ErrorVisibility { get; set; } = false;
    protected bool IssueRentalContractVisibility { get; set; } = false;

    /// <summary>
    /// Emissão de contrato em curso: impede reentrada e desativa as ações da página
    /// até o processo terminar (o spinner cobre o ecrã, isto cobre o teclado).
    /// </summary>
    protected bool IsIssuingContract { get; private set; }
    private int issueContractLeaseId;
    private ArrendamentoVM? selectedRowData;
    public bool LeaseTermVisibility { get; set; } = false;
    protected string? LeaseTermCaption { get; set; } = "";
    protected string? LeaseTermCaptionNote { get; set; } = "";

    /// <summary>Aviso informativo sobre o prazo legal da carta de atualização (não bloqueia o envio).</summary>
    protected string RentIncreaseDeadlineWarning { get; set; } = string.Empty;

    protected bool ConfirmUpdateRentDialogVisibility { get; set; } = false;
    protected bool ConfirmManualUpdateRentDialogVisibility { get; set; } = false;
    protected bool ConfirmManualUpdateRentVisibility { get; set; } = false;
    protected decimal NewRentUpdated { get; set; }
    protected int NewRentReferenceYear { get; set; } = DateTime.Now.Year;
    protected bool AutomaticRentAdjustment { get; set; }

    protected SfGrid<ArrendamentoVM>? leasesGridObj { get; set; }
    protected SfGrid<CoeficienteAtualizacaoRendas>? coefsGridObj { get; set; }

    public DialogEffect Effect = DialogEffect.Zoom;
    protected SfSpinner? SpinnerObj { get; set; }
    protected SfToast? ToastObj { get; set; }

    public decimal SaldoCorrenteInquilino { get; set; }

    protected Modules? modulo { get; set; }
    protected AlertMessageType alertMessageType = AlertMessageType.Warning;
    protected OpcoesRegisto alertOperationType = OpcoesRegisto.Warning;

    protected DocumentoEmitido SendingLetterType { get; set; }
    protected bool SendLetterDialogVisibility { get; set; } = false;

    protected string? PdfFilePath { get; set; }
    protected bool TableHasData { get; set; }
    protected string? ToastTitle;
    protected string? ToastMessage;
    protected string? ToastCss;

    protected DateTime? DataAtualizacaoRenda { get; set; }
    protected bool SpinnerVisibility { get; set; } = false;

    /// <summary>Texto do spinner: é atualizado a cada fase do processamento, para o utilizador saber o que está a decorrer.</summary>
    protected string SpinnerLabel { get; private set; } = string.Empty;
    private List<string> messages = new List<string>();
    protected ApplicationSettingsVM? AppSettings { get; set; } = new();
    protected ArrendamentoVM? Lease { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        ToastTitle = "";
        ToastMessage = "";
        ToastCss = "e-toast-success";
        SpinnerLabel = L["MSG_PreparandoDados"].Value;

        ShowPdfVisibility = false;
        PdfFilePath = "";

        HideToolbar_LetterOptions();

        OriginalLeaseData = new();
        AddEditLeaseVisibility = false;
        DeleteLeaseVisibility = false;
        LeaseId = 0;
        IsDirty = false;

        CanAddLease = await arrendamentosService!.RequirementsMet();

        // Arrendamentos
        leases = await GetAllLeases();

        // Coeficientes de atualização
        rentCoefficients = await GetAllRentCoefficients();

        TableHasData = leases.Count() > 0 || leases is not null;

        AppSettings = await GetSettings();

        // ShowToolbarDueRentLetter é definido em ShowToolbar_LetterOptions(): a carta é uma opção contextual.
        DefaultLeaseTermInYears = AppSettings.PrazoContratoEmAnos;

        var rentAdjustmentSetting = _config?.GetSection("AppSettings:AutomaticRentAdjustment").Value;
        if (!string.IsNullOrEmpty(rentAdjustmentSetting) && bool.TryParse(rentAdjustmentSetting, out var automaticRentAdjustment))
        {
            AutomaticRentAdjustment = automaticRentAdjustment;
        }
    }

    /// <summary>
    /// Get all leases
    /// </summary>
    /// <returns></returns>
    protected async Task<IEnumerable<ArrendamentoVM>> GetAllLeases()
    {
        try
        {
            IEnumerable<ArrendamentoVM> listOfleases = await arrendamentosService!.GetAll();
            if (listOfleases is not null && listOfleases.Any())
            {
                listOfleases = listOfleases.OrderByDescending(l => l.Id).ToList();
                return listOfleases;
            }
            else
                return new List<ArrendamentoVM>();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Operation failed");
            return new List<ArrendamentoVM>();

        }
    }
    protected async Task<IEnumerable<CoeficienteAtualizacaoRendas>?> GetAllRentCoefficients()
    {
        try
        {
            IEnumerable<CoeficienteAtualizacaoRendas> listOfCoefficients = await arrendamentosService!.GetRentUpdatingCoefficients();
            if (listOfCoefficients is not null && listOfCoefficients.Any())
            {
                listOfCoefficients.OrderByDescending(l => l.Id).ToList();
                return listOfCoefficients!.ToList();
            }
            else
                return new List<CoeficienteAtualizacaoRendas>();
        }
        catch (Exception ex)
        {
            _logger!.LogError(ex, "Erro ao pesquisar coeficientes de atualização de rendas");
            return null;
        }
    }

    /// <summary>
    /// Novo arrendamento
    /// </summary>
    /// <param name="args"></param>
    protected void onAddLease(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        if (!CanAddLease) return;

        PrepareAndCreateNewLease();
    }

    protected void onAddExistentLease(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        if (!CanAddLease) return;

        PrepareAndCreateExistingLease();
    }

    // Grava dados do arrendamento
    protected async Task SaveLeaseData()
    {
        if (!CanAddLease) return;

        IsDirty = false;
        ErrorVisibility = false;

        // Verifica se há erros de validação
        ValidationMessages = MessageLocalizer.LocalizeAll(L, validatorService!.ValidateLeasesEntries(SelectedLease!));

        if (ValidationMessages == null) // Dados ok, atualizada ou insere dados
        {
            SelectedLease!.Fiador = SelectedLease.ID_Fiador > 0;

            if (RecordMode == OpcoesRegisto.Gravar)
            {
                var updateOk = await arrendamentosService!.UpdateArrendamento(SelectedLease!.Id, SelectedLease);
                if (!updateOk)
                {
                    ErrorVisibility = true;
                    ValidationMessages = new List<string> { L["Erro na atualização de Arrendamento"] };
                }
                else
                {
                    ToastTitle = L["Atualização de Arrendamento"];
                    ToastMessage = L["Registo atualizado com sucesso"];
                    ToastCss = "e-toast-success";

                    // Fechar o diálogo antes de limpar SelectedLease: o EditForm ainda está montado.
                    AddEditLeaseVisibility = false;
                    StateHasChanged();
                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();
                    await ClearLeaseSelectionAsync();
                }
            }
            else // Insert
            {
                if (await arrendamentosService!.ArrendamentoExiste(SelectedLease!.ID_Fracao))
                {
                    ErrorVisibility = true;
                    ValidationMessages = new List<string> { L["Já existe arrendamento ativo para essa fração"], L["Verifique, p.f."] };
                    _logger?.LogWarning("Criar arrendamento - Já existe arrendamento ativo para fração");
                }
                else
                {
                    DateTime leaseStart = SelectedLease.Data_Inicio;
                    DateTime leaseEnd = SelectedLease.Data_Fim;
                    int leaseMonths = Utilitarios.GetMonthDifference(leaseStart, leaseEnd);
                    if (SelectedLease.Prazo == 1 && leaseMonths > 12)
                    {
                        SelectedLease.Prazo_Meses = 36; // contratos com duração de um ano, após a não revogação nesse período passam a ser de 36 meses (Prazo = 3)
                    }

                    var insertOk = await arrendamentosService!.InsertArrendamento(SelectedLease!);
                    if (insertOk == false)
                    {
                        ErrorVisibility = true;
                        _logger?.LogError("Criação de arrendamento - Erro no API");
                        ValidationMessages = new List<string> { L["Erro na criação de Arrendamento"] };
                    }
                    else
                    {
                        AddEditLeaseVisibility = false;
                        LeaseId = await arrendamentosService.GetLastId();
                        SelectedLease = await arrendamentosService.GetArrendamento_ById(LeaseId) ?? SelectedLease;
                        issueContractLeaseId = LeaseId;

                        if (SelectedLease.ArrendamentoNovo == false)
                        {
                            await UpdateTenantBalance(SelectedLease.ID_Inquilino, SaldoCorrenteInquilino);
                            IssueRentalContractVisibility = true; // 12/03/2024 - permitir geração do contrato, mesmo quando o contrato não é novo
                        }
                        else
                        {
                            IssueRentalContractVisibility = true;
                        }

                        ToastTitle = L["Criação de Arrendamento"];
                        ToastMessage = L["Registo criado com sucesso"];
                        ToastCss = "e-toast-success";

                        StateHasChanged();
                        await Task.Delay(100);
                        await ToastObj!.ShowAsync();

                    }
                }
            }

            AddEditLeaseVisibility = false;
            leases = await GetAllLeases();
            StateHasChanged();
        }
        else // Não passou validação... dados incorretos ou em falta => exibe diálogo ao utilizador
        {
            ErrorVisibility = true;
        }
    }

    protected async Task ToolbarClickHandler(Syncfusion.Blazor.Navigations.ClickEventArgs args)
    {
        AlertVisibility = false;

        if (args.Item.Id == "EndLease")
        {
            await OpenEndLeaseDialog();
            return;
        }

        // Estas ações incidem sobre a linha selecionada; não dependem de existirem contratos ativos na vista atual.
        if (args.Item.Id == "ContractLeaseTerm")
        {
            if (SelectedLease is null || LeaseId <= 0)
                return;

            LeaseTermCaption = L["Confirma operação?"];
            LeaseTermCaptionNote = SelectedLease.Data_Fim != default
                ? $"{L["TituloFim"]}: {SelectedLease.Data_Fim.ToShortDateString()}"
                : null;
            alertMessageType = AlertMessageType.Info;
            LeaseTermVisibility = true;
            return;
        }

        if (args.Item.Id == "UpdateRentValue")
        {
            await OpenUpdateRentValueDialog();
            return;
        }

        if (args.Item.Id == "IssueLeaseContract")
        {
            var selected = await GetSelectedLeaseFromGridAsync();
            if (selected is null)
            {
                ShowContractResult(
                    L["TituloErroEmissaoContrato"],
                    L["MsgSelecioneContrato"],
                    AlertMessageType.Error,
                    OpcoesRegisto.Error);
                return;
            }

            LeaseId = selected.Id;
            SelectedLease = await arrendamentosService!.GetArrendamento_ById(LeaseId) ?? selected;

            // Repetir a emissão só é permitido quando ainda não existe documento gerado.
            if (SelectedLease.ContratoEmitido && !string.IsNullOrWhiteSpace(SelectedLease.DocumentoGerado))
                return;

            issueContractLeaseId = LeaseId;
            IssueRentalContractVisibility = true;
            return;
        }

        // Necessário para o relatório PDF; as ações contextuais incidem sobre a linha selecionada,
        // que pode pertencer ao filtro Histórico/Todos (contrato já inativo).
        activeLeases = leases?.Where(l => l.Ativo == true);

        switch (args.Item.Id)
        {
            case "Leases_Grid_pdfexport":
                await LeasingAgreements_Report();
                break;
            case "DueRentLetter": // carta de renda em atraso
                var unpaidRents = await TenantHasUnpaidRents();
                if (unpaidRents == false)
                {
                    alertTitle = L["Envio de carta ao inquilino"];
                    AlertVisibility = true;
                    WarningMessage = L["Inquilino não tem rendas em atraso! Verifique, p.f"];
                    return;
                }

                SendingLetterType = DocumentoEmitido.RendasEmAtraso;
                RentIncreaseDeadlineWarning = string.Empty;
                SendLetterDialogVisibility = true;
                break;
            case "RisingRentsIncreaseLetter": // aumentos de renda
                LeaseTermCaption = L["Confirma operação?"];
                alertMessageType = AlertMessageType.Info;
                SendingLetterType = DocumentoEmitido.AtualizacaoRendas;
                RentIncreaseDeadlineWarning = await BuildRentIncreaseDeadlineWarningAsync(SelectedLease);
                SendLetterDialogVisibility = true;
                break;
            case "ViewLeaseContract": // Visualizar Pdf do contrato de arrendamento
                await ViewLeaseContract();
                break;
            default:
                break;
        }
    }

    private async Task OpenUpdateRentValueDialog()
    {
        if (SelectedLease is null || SelectedLease.ID_Inquilino <= 0)
            return;

        if (AutomaticRentAdjustment)
        {
            ConfirmUpdateRentDialogVisibility = true;
            return;
        }

        // A verificação de "já atualizado" é feita ao gravar, com o ano escolhido no diálogo:
        // o mesmo inquilino pode já ter o aumento do ano corrente e receber o do ano seguinte.
        ConfirmManualUpdateRentDialogVisibility = true;
    }

    protected async Task ToolbarClickHandler_Coef(Syncfusion.Blazor.Navigations.ClickEventArgs args)
    {
        if (args.Item.Id == "Coefs_Grid_pdfexport")
        {
            await coefsGridObj!.ExportToPdfAsync();
        }
    }

    private async Task OpenEndLeaseDialog()
    {
        if (SelectedLease is null || !SelectedLease.Ativo || LeaseId <= 0)
        {
            ToastTitle = L["TituloTerminarContrato"];
            ToastMessage = L["EndLeaseSelectActive"];
            ToastCss = "e-toast-warning";
            _ = ShowToastMessage();
            return;
        }

        EndLeaveDate = DateTime.Today;
        EndLeaseReason = string.Empty;
        EndLeaseNotes = string.Empty;
        EndLeaseWarning = await BuildRevocationWarningAsync(SelectedLease);
        originalEndLeaseState = DirtyState.Snapshot(CurrentEndLeaseState);
        IsEndLeaseDirty = false;
        EndLeaseVisibility = true;
        StateHasChanged();
    }

    /// <summary>
    /// Non-blocking reminder about the configured revocation/response deadlines.
    /// The application never changes Data_Fim automatically.
    /// </summary>
    private async Task<string> BuildRevocationWarningAsync(ArrendamentoVM lease)
    {
        var warnings = new List<string>();

        ApplicationSettingsVM? settings = null;
        try
        {
            settings = await appSettingsService!.GetSettingsAsync();
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Could not read application settings for the revocation warning");
        }

        var sendDays = settings?.PrazoEnvioCartaRevogacao ?? 0;
        var responseDays = settings?.PrazoRespostaCartaRevogacao > 0
            ? settings.PrazoRespostaCartaRevogacao
            : (byte)10;

        if (!lease.EnvioCartaRevogacao || lease.DataEnvioCartaRevogacao == default)
        {
            warnings.Add(sendDays > 0
                ? string.Format(L["EndLeaseNoRevocationLetter"], sendDays)
                : L["EndLeaseNoRevocationLetterNoDeadline"]);
            return string.Join(" ", warnings);
        }

        var sentDate = lease.DataEnvioCartaRevogacao;
        var responseDueDate = sentDate.AddDays(responseDays);

        if (!lease.RespostaCartaRevogacao)
        {
            warnings.Add(responseDueDate.Date < DateTime.Today
                ? string.Format(L["EndLeaseRevocationResponseOverdue"],
                    sentDate.ToString("dd/MM/yyyy"), responseDays, responseDueDate.ToString("dd/MM/yyyy"))
                : string.Format(L["EndLeaseRevocationAwaitingResponse"],
                    sentDate.ToString("dd/MM/yyyy"), responseDueDate.ToString("dd/MM/yyyy"), responseDays));
        }

        if (sendDays > 0 && lease.Data_Fim != default &&
            (lease.Data_Fim.Date - sentDate.Date).TotalDays < sendDays)
        {
            warnings.Add(string.Format(L["EndLeaseRevocationShortNotice"],
                sentDate.ToString("dd/MM/yyyy"), sendDays, lease.Data_Fim.ToString("dd/MM/yyyy")));
        }

        return string.Join(" ", warnings);
    }

    private void CheckIfEndLeaseData_Changed()
    {
        IsEndLeaseDirty = DirtyState.HasChanges(CurrentEndLeaseState, originalEndLeaseState);
    }

    protected async Task CancelEndLease()
    {
        CheckIfEndLeaseData_Changed();
        if (!IsEndLeaseDirty)
        {
            EndLeaseVisibility = false;
            EndLeaseWarning = string.Empty;
            await ClearLeaseSelectionAsync();
            return;
        }

        StateHasChanged();
    }

    protected void ContinueEditEndLease()
    {
        IsEndLeaseDirty = false;
        EndLeaseVisibility = true;
        StateHasChanged();
    }

    protected async Task IgnoreEndLeaseChangesAlert()
    {
        var restored = DirtyState.Snapshot(originalEndLeaseState);
        EndLeaveDate = restored?.LeaveDate ?? DateTime.Today;
        EndLeaseReason = restored?.Reason ?? string.Empty;
        EndLeaseNotes = restored?.Notes ?? string.Empty;
        IsEndLeaseDirty = false;
        EndLeaseVisibility = false;
        EndLeaseWarning = string.Empty;
        await ClearLeaseSelectionAsync();
    }

    /// <summary>
    /// Terminates the contract through the transactional API. Debt is allowed; the API raises an alert.
    /// </summary>
    protected async Task ConfirmEndLeaseAsync()
    {
        if (SelectedLease is null || LeaseId <= 0)
            return;

        try
        {
            await ShowSpinner();
            var result = await arrendamentosService!.EndLease(LeaseId, new EndLeaseRequest
            {
                LeaveDate = EndLeaveDate,
                Reason = EndLeaseReason ?? string.Empty,
                Notes = EndLeaseNotes
            });

            if (result.Success)
            {
                IsEndLeaseDirty = false;
                EndLeaseVisibility = false;
                EndLeaseWarning = string.Empty;

                ToastTitle = L["TituloTerminarContrato"];
                ToastMessage = result.OutstandingDebt > 0
                    ? L["EndLeaseSuccessWithDebt"] + " " + result.OutstandingDebt.ToString("C", CultureInfo.CurrentCulture)
                    : L["EndLeaseSuccess"];
                ToastCss = result.OutstandingDebt > 0 ? "e-toast-warning" : "e-toast-success";
            }
            else
            {
                EndLeaseVisibility = false;
                EndLeaseWarning = MessageLocalizer.Localize(L, result.Message);
                ToastTitle = L["TituloTerminarContrato"];
                ToastMessage = MessageLocalizer.Localize(L, result.Message);
                ToastCss = "e-toast-danger";
            }

            StateHasChanged();
            await ShowToastMessage();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Operation failed");
            EndLeaseVisibility = false;
            EndLeaseWarning = MessageLocalizer.Localize(L, ex.Message);
            ToastTitle = L["TituloTerminarContrato"];
            ToastMessage = MessageLocalizer.Localize(L, ex.Message);
            ToastCss = "e-toast-danger";
            StateHasChanged();
            await ShowToastMessage();
        }
        finally
        {
            await HideSpinner();
            IsEndLeaseDirty = false;
            await ClearLeaseSelectionAsync();
        }
    }

    protected async Task OnLeaseDoubleClickHandler(RecordDoubleClickEventArgs<ArrendamentoVM> args)
    {
        HideToolbar_LetterOptions();

        IsDirty = false;
        LeaseId = args!.RowData!.Id;
        selectedRowData = args.RowData;
        SelectedLease = await arrendamentosService!.GetArrendamento_ById(LeaseId);

        if (await IsLeaseFractionAlienated(SelectedLease))
        {
            AlertVisibility = true;
            WarningMessage = L["FracaoAlienadaReadOnly"];
            return;
        }

        OriginalLeaseData = DirtyState.Snapshot(SelectedLease);

        AddEditLeaseVisibility = true;
        EditCaption = L["EditMsg"] + " " + L["TituloArrendamento"];
        RecordMode = OpcoesRegisto.Gravar;
    }

    protected async Task OnLeaseCommandClicked(CommandClickEventArgs<ArrendamentoVM> args)
    {
        HideToolbar_LetterOptions();

        IsDirty = false;
        LeaseId = args!.RowData!.Id;
        selectedRowData = args.RowData;
        var optionId = args!.CommandColumn!.ID;

        SelectedLease = await arrendamentosService!.GetArrendamento_ById(LeaseId);

        if (await IsLeaseFractionAlienated(SelectedLease))
        {
            AlertVisibility = true;
            WarningMessage = L["FracaoAlienadaReadOnly"];
            return;
        }

        DeleteLeaseCaption = SelectedLease?.NomeInquilino;

        OriginalLeaseData = DirtyState.Snapshot(SelectedLease);
        if (args.CommandColumn.Type == CommandButtonType.Edit)
        {
            AddEditLeaseVisibility = true;
            EditCaption = L["EditMsg"] + " " + L["TituloArrendamento"];
            RecordMode = OpcoesRegisto.Gravar;
            StateHasChanged();
        }
        else if (args.CommandColumn.Type == CommandButtonType.Delete)
        {
            RecordMode = OpcoesRegisto.Apagar;
            DeleteLeaseVisibility = true;
            StateHasChanged();
        }
    }

    private async Task<bool> IsLeaseFractionAlienated(ArrendamentoVM? lease)
    {
        if (lease is null || lease.ID_Fracao <= 0)
            return false;

        var fraction = await fracoesService.GetFracao_ById(lease.ID_Fracao);
        return fraction?.IsAlienada == true;
    }

    protected async Task OnCoefficientCommandClicked(CommandClickEventArgs<CoeficienteAtualizacaoRendas> args)
    {
        CoefficientId = args!.RowData!.Id;
        SelectedRentCoefficient = await arrendamentosService!.GetRentUpdatingCoefficient_ById(args.RowData.Id);
        OriginalRentCoefficientData = DirtyState.Snapshot(SelectedRentCoefficient);

        if (args!.CommandColumn!.Type == CommandButtonType.Edit)
        {
            AddEditLeaseVisibility = true;
            EditCaption = L["EditMsg"] + " " + L["TituloMenuCoeficientesRendas"];
            RecordMode = OpcoesRegisto.Gravar;
            StateHasChanged();
        }
    }

    protected async Task OnCoefficientDoubleClickHandler(RecordDoubleClickEventArgs<CoeficienteAtualizacaoRendas> args)
    {

        CoefficientId = args!.RowData!.Id;
        SelectedRentCoefficient = await arrendamentosService!.GetRentUpdatingCoefficient_ById(args.RowData.Id);
        OriginalRentCoefficientData = DirtyState.Snapshot(SelectedRentCoefficient);

        AddEditRentCoefficientVisibility = true;
        EditCaption = L["EditMsg"] + " " + L["TituloMenuCoeficientesRendas"];
        RecordMode = OpcoesRegisto.Gravar;
    }

    private void CheckIfLeaseData_Changed()
    {
        IsDirty = DirtyState.HasChanges(SelectedLease, OriginalLeaseData);
    }

    protected async Task CloseEditDialog()
    {
        ErrorVisibility = false;
        CheckIfLeaseData_Changed();

        if (!IsDirty)
        {
            AddEditLeaseVisibility = false;
            await ClearLeaseSelectionAsync();
        }
    }

    protected void ContinueEdit()
    {
        IsDirty = false;
        AddEditLeaseVisibility = true;
    }

    protected async Task IgnoreChangesAlert()
    {
        SelectedLease = DirtyState.Snapshot(OriginalLeaseData) ?? new ArrendamentoVM();
        IsDirty = false;
        ErrorVisibility = false;
        AddEditLeaseVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected sealed class EndLeaseState
    {
        public DateTime LeaveDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    protected async Task ConfirmDeleteYes()
    {
        try
        {
            HideToolbar_LetterOptions();

            DeleteLeaseVisibility = false;

            var leaseHasPayments = await arrendamentosService!.ChildrenExists(SelectedLease!.ID_Fracao);
            if (leaseHasPayments)
            {
                ErrorVisibility = true;
                ValidationMessages = new List<string> { L["Arrendamento tem pagamentos associados! Operação cancelada."] };
            }
            else
            {
                DeleteLeaseVisibility = false;
                var resultOk = await arrendamentosService!.DeleteArrendamento(SelectedLease!.Id);
                if (resultOk)
                {
                    ToastTitle = L["DeleteMsg"] + " " + L["TituloArrendamento"];

                    ToastMessage = L["SuccessDelete"];
                    ToastCss = "e-toast-success";

                    await ShowToastMessage();
                }
                else
                {
                    ErrorVisibility = true;
                    ValidationMessages = new List<string> { L["Erro ao remover Arrendamento"] };
                } // delete ok?
            } // are there payments in the leasing?
        }
        catch (Exception exc)
        {
            _logger.LogError(exc.ToString());

            ErrorVisibility = true;
            ValidationMessages = new List<string> { L["Não foi possível concluir operação. {0}", exc.Message] };
        }
        finally
        {
            await ClearLeaseSelectionAsync();
        }
    }

    protected async Task ConfirmDeleteNo()
    {
        DeleteLeaseVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected async Task ExtendLeaseTerm(int Id)
    {
        if (Id <= 0 || SelectedLease is null)
        {
            await ClearLeaseSelectionAsync();
            return;
        }

        LeaseTermVisibility = false;
        var resultOk = await arrendamentosService!.ExtendLeaseTerm(Id);
        if (resultOk)
        {
            ToastTitle = L["Atualização do termo do contrato"];
            ToastMessage = L["RegistoGravadoSucesso"];
            ToastCss = "e-toast-success";
            await ShowToastMessage();
        }
        else
        {
            ErrorVisibility = true;
            ValidationMessages = new List<string> { L["Erro ao atualizar data-fim do contrato (Arrendamentos)"] };
        }

        await ClearLeaseSelectionAsync();
    }

    protected void HandleRentChange(RentUpdateSelection selection)
    {
        NewRentUpdated = selection.NewValue;
        NewRentReferenceYear = selection.ReferenceYear > 0 ? selection.ReferenceYear : DateTime.Now.Year;
        ConfirmManualUpdateRentDialogVisibility = false;
        ConfirmManualUpdateRentVisibility = selection.NewValue > 0;
    }

    protected async Task UpdateTenantRent_Manually()
    {
        ConfirmManualUpdateRentVisibility = false;
        if (SelectedLease is null || NewRentUpdated <= 0)
        {
            await ClearLeaseSelectionAsync();
            return;
        }

        alertTitle = L["TituloAtualizarValorRenda"];
        alertMessageType = AlertMessageType.Warning;
        AlertVisibility = true;

        var tenantId = SelectedLease.ID_Inquilino;
        var oldRentValue = await inquilinosService!.GetTenantRent(tenantId);
        var updateAlreadyMade = await inquilinosService.PriorRentUpdatesForYear(tenantId, NewRentReferenceYear);
        if (updateAlreadyMade)
        {
            WarningMessage = L["Já foi efetuado o aumento de renda para este inquilino. Verifique histórico, p.f."];
            await ClearLeaseSelectionAsync();
            return;
        }

        // O wrapper converte '.' em ',' para a API; evitar separadores de milhares (ex.: "1,234.00").
        var result = await inquilinosService.AtualizaRendaInquilino_Manual(
            tenantId,
            oldRentValue.ToString("0.00", CultureInfo.InvariantCulture),
            NewRentUpdated.ToString("0.00", CultureInfo.InvariantCulture),
            NewRentReferenceYear);

        if (string.IsNullOrEmpty(result))
        {
            alertMessageType = AlertMessageType.Info;
            WarningMessage = L["Operação terminou com sucesso."];
        }
        else
        {
            alertMessageType = AlertMessageType.Error;
            WarningMessage = L["Operação terminou com erro ({0})", MessageLocalizer.Localize(L, result)];
        }

        await ClearLeaseSelectionAsync();
    }

    protected async Task UpdateRentYes()
    {
        if (SelectedLease is null)
        {
            await ClearLeaseSelectionAsync();
            return;
        }

        ConfirmUpdateRentDialogVisibility = false;
        alertTitle = L["Atualização de renda"];
        AlertVisibility = true;

        var result = await inquilinosService!.AtualizaRendaInquilino(SelectedLease.ID_Inquilino);
        if (string.IsNullOrEmpty(result))
        {
            alertMessageType = AlertMessageType.Info;
            WarningMessage = L["Operação terminou com sucesso."];
        }
        else
        {
            alertMessageType = AlertMessageType.Error;
            WarningMessage = MessageLocalizer.Localize(L, result);
        }

        await ClearLeaseSelectionAsync();
    }

    /// <summary>
    ///  Fecha diálogo de validação
    /// </summary>
    protected void CloseValidationErrorBox()
    {
        ErrorVisibility = false;
        switch (RecordMode)
        {
            case OpcoesRegisto.Gravar:
            case OpcoesRegisto.Inserir:
                AddEditLeaseVisibility = true;
                break;
            case OpcoesRegisto.Apagar:
                DeleteLeaseVisibility = false;
                break;
        }
    }

    private async Task UpdateUnitSituation(int id)
    {
        await contratosService!.AtualizaSituacaoFracao(id); // fração
    }

    private async Task UpdateTenantBalance(int IdInquilino, decimal decSaldoCorrente)
    {
        await inquilinosService!.AtualizaSaldo(IdInquilino, decSaldoCorrente);
    }

    private async Task Create_InitialContractPayments(ArrendamentoVM arrendamento, int idFracao)
    {
        await arrendamentosService!.GeraMovimentos(arrendamento, idFracao);
    }

    protected string ContractConfirmationMessage =>
        SelectedLease is null
            ? string.Empty
            : L["MsgConfirmarEmissaoContrato",
                SelectedLease.Id,
                SelectedLease.NomeInquilino ?? string.Empty,
                SelectedLease.Fracao ?? string.Empty].Value;

    private async Task<ArrendamentoVM?> GetSelectedLeaseFromGridAsync()
    {
        if (leasesGridObj is not null)
        {
            var selected = await leasesGridObj.GetSelectedRecordsAsync();
            if (selected?.Any() == true)
                return selected.First();
        }

        // Fallback para o último RowSelected. Em alguns fluxos o Syncfusion ainda
        // não expõe a seleção através de GetSelectedRecordsAsync quando o toolbar
        // recebe o clique.
        return selectedRowData;
    }

    private void ShowContractResult(
        string title,
        string message,
        AlertMessageType type,
        OpcoesRegisto operation)
    {
        ErrorVisibility = false;
        alertTitle = title;
        WarningMessage = message;
        alertMessageType = type;
        alertOperationType = operation;
        AlertVisibility = true;
    }


    /// <summary>
    /// Detalhe do erro mostrado ao utilizador: mantém a explicação existente e acrescenta
    /// a referência do log, para que "verifique o log" seja acionável.
    /// </summary>
    private string ContractErrorDetail(string correlationId, string? reason = null)
    {
        var detail = string.IsNullOrWhiteSpace(reason) ? L["ErroGeracaoContrato"].Value : reason;
        return $"{detail} {L["TituloVerificarLog"].Value} (Ref. {correlationId})";
    }

    protected async Task Emite_Contrato()
    {
        // Reentrada: o overlay do spinner bloqueia o rato, mas um segundo clique/Enter
        // podia gerar dois documentos para o mesmo contrato.
        if (IsIssuingContract)
            return;

        // A linha selecionada na grelha é a fonte de verdade. O issueContractLeaseId
        // fica fixado quando o diálogo é aberto (grelha ou fluxo pós-criação).
        var selected = await GetSelectedLeaseFromGridAsync();
        var leaseId = issueContractLeaseId > 0
            ? issueContractLeaseId
            : selected?.Id ?? LeaseId;

        if (leaseId <= 0)
        {
            IssueRentalContractVisibility = false;
            ShowContractResult(
                L["TituloErroEmissaoContrato"],
                L["MsgSelecioneContrato"],
                AlertMessageType.Error,
                OpcoesRegisto.Error);
            return;
        }

        var lease = await arrendamentosService!.GetArrendamento_ById(leaseId);
        if (lease is null)
        {
            IssueRentalContractVisibility = false;
            issueContractLeaseId = 0;
            ShowContractResult(
                L["TituloErroEmissaoContrato"],
                L["ErroGeracaoContrato"],
                AlertMessageType.Error,
                OpcoesRegisto.Error);
            return;
        }

        LeaseId = lease.Id;
        SelectedLease = lease;

        // Um contrato com documento já emitido não deve ser gerado outra vez.
        // A exceção é o estado inconsistente detetado pelo alerta
        // "Contrato emitido sem documento": ContratoEmitido=true, DocumentoGerado vazio.
        if (lease.ContratoEmitido && !string.IsNullOrWhiteSpace(lease.DocumentoGerado))
        {
            IssueRentalContractVisibility = false;
            issueContractLeaseId = 0;
            ShowContractResult(
                L["TituloErroEmissaoContrato"],
                L["MsgErroEmissaoContrato",
                    lease.Id,
                    lease.NomeInquilino ?? string.Empty,
                    lease.Fracao ?? string.Empty,
                    L["Contrato já foi emitido.\r\n\r\nVerifique, p.f"].Value].Value,
                AlertMessageType.Error,
                OpcoesRegisto.Error);
            return;
        }

        var correlationId = Guid.NewGuid().ToString("N")[..8];
        IsIssuingContract = true;

        // O diálogo de confirmação tem z-index superior ao overlay do spinner; fechá-lo
        // antes evita que fique por cima durante a animação de fecho.
        IssueRentalContractVisibility = false;

        try
        {
            await ShowSpinner(L["MsgGerandoContrato"].Value);

            // Emite contrato
            Contrato contrato = await contratosService!.GetDadosContrato(lease);

            // O mail merge recusa gerar quando ContratoEmitido=true. No estado
            // inconsistente (flag ligada, documento em falta) a flag está errada:
            // limpamos apenas o objeto em memória para permitir a regeneração.
            if (lease.ContratoEmitido && string.IsNullOrWhiteSpace(lease.DocumentoGerado))
            {
                contrato.ContratoEmitido = false;
            }

            string docGerado = await contratosService.EmiteContrato(contrato);

            // Verifica se contrato foi gerado (fração está livre?)
            if (string.IsNullOrEmpty(docGerado))
            {
                await HideSpinner();
                _logger.LogWarning(
                    "Emissão de contrato sem documento gerado. Ref={CorrelationId}; LeaseId={LeaseId}; Tenant={Tenant}; Unit={Unit}",
                    correlationId, lease.Id, lease.NomeInquilino, lease.Fracao);

                ShowContractResult(
                    L["TituloErroEmissaoContrato"],
                    L["MsgErroEmissaoContrato",
                        lease.Id,
                        lease.NomeInquilino ?? string.Empty,
                        lease.Fracao ?? string.Empty,
                        ContractErrorDetail(correlationId, L["Fração não está livre para arrendamento..."].Value)].Value,
                    AlertMessageType.Error,
                    OpcoesRegisto.Error);
            }
            else
            {
                await SetSpinnerLabelAsync(L["MsgRegistandoContrato"].Value);

                // Marca contrato de arrendamento como emitido
                await AtualizaSituacaoContrato(lease.Id, docGerado);

                bool creationOk = await CreateTenantLease(contrato, docGerado);
                await HideSpinner();

                if (creationOk)
                {
                    _logger.LogInformation(
                        "Contrato emitido. Ref={CorrelationId}; LeaseId={LeaseId}; Tenant={Tenant}; Unit={Unit}; Document={Document}",
                        correlationId, lease.Id, lease.NomeInquilino, lease.Fracao, docGerado);

                    ShowContractResult(
                        L["TituloContratoEmitidoSucesso"],
                        L["MsgContratoEmitidoSucesso",
                            lease.Id,
                            lease.NomeInquilino ?? string.Empty,
                            lease.Fracao ?? string.Empty].Value,
                        AlertMessageType.Success,
                        OpcoesRegisto.Inserir);
                }
                else
                {
                    _logger.LogError(
                        "Contrato emitido mas documento não registado na ficha do inquilino. Ref={CorrelationId}; LeaseId={LeaseId}; Tenant={Tenant}; Document={Document}",
                        correlationId, lease.Id, lease.NomeInquilino, docGerado);

                    ShowContractResult(
                        L["TituloErroEmissaoContrato"],
                        L["MsgErroEmissaoContrato",
                            lease.Id,
                            lease.NomeInquilino ?? string.Empty,
                            lease.Fracao ?? string.Empty,
                            ContractErrorDetail(correlationId, L["FalhaCriacaoRegisto"].Value)].Value,
                        AlertMessageType.Error,
                        OpcoesRegisto.Error);
                }
            }
        }
        catch (Exception ex)
        {
            await HideSpinner();
            _logger.LogError(ex,
                "Falha ao emitir contrato. Ref={CorrelationId}; LeaseId={LeaseId}; Tenant={Tenant}; Unit={Unit}",
                correlationId, lease.Id, lease.NomeInquilino, lease.Fracao);

            ShowContractResult(
                L["TituloErroEmissaoContrato"],
                L["MsgErroEmissaoContrato",
                    lease.Id,
                    lease.NomeInquilino ?? string.Empty,
                    lease.Fracao ?? string.Empty,
                    ContractErrorDetail(correlationId)].Value,
                AlertMessageType.Error,
                OpcoesRegisto.Error);
        }
        finally
        {
            IsIssuingContract = false;
            if (SpinnerVisibility)
            {
                await HideSpinner();
            }

            issueContractLeaseId = 0;
        }

        await ClearLeaseSelectionAsync();
    }

    private async Task AtualizaSituacaoContrato(int idArrendamento, string docGerado)
    {
        await arrendamentosService!.MarcaContratoComoEmitido(idArrendamento, docGerado);
        //blnContratoEmitido = true;
    }
    private async Task AtualizaSituacaoEnvioAtualizacaoRendas(int idArrendamento, string docGerado)
    {
        await arrendamentosService!.MarcaCartaAtualizacaoComoEmitida(idArrendamento, docGerado);
    }

    private async Task<bool> RegistaEnvioAtualizacaoRendas()
    {
        return await arrendamentosService!.RegistaProcessamentoAtualizacaoRendas();
    }

    protected async Task HideToast()
    {
        await ToastObj!.HideAsync();
    }

    protected void HandleTenantBalanceChange(decimal balance)
    {
        SaldoCorrenteInquilino = balance;
    }

    // check if lease has more than one year
    private bool CanUpdateRentsLetterBeSent(DateTime start)
    {

        var result = (DateTime.Now.Year - start.Year - 1) +
            (((DateTime.Now.Month > start.Month) ||
            ((DateTime.Now.Month == start.Month) && (DateTime.Now.Day >= start.Day)))
            ? 1
            : 0);
        return result >= 1;
    }

    protected async Task RentCoefficientActionBeginHandler(ActionEventArgs<CoeficienteAtualizacaoRendas> Args)
    {
        ToastTitle = L["TituloMenuCoeficientesRendas"];

        if (Args.RequestType != Syncfusion.Blazor.Grids.Action.Save)
            return;

        var rentCoefficient = Args.Data;
        var correlationId = Guid.NewGuid().ToString("N")[..8];

        _logger?.LogInformation(
            "Gravar coeficiente. CorrelationId={CorrelationId}; RequestType={RequestType}; Action={Action}; Ano={Ano}; Coeficiente={Coeficiente}; DiplomaLegalPreenchido={HasDiplomaLegal}; UrlDiplomaPreenchido={HasUrlDiploma}",
            correlationId, Args.RequestType, Args.Action, rentCoefficient?.Ano, rentCoefficient?.Coeficiente,
            !string.IsNullOrWhiteSpace(rentCoefficient?.DiplomaLegal), !string.IsNullOrWhiteSpace(rentCoefficient?.UrlDiploma));

        try
        {
            if (string.Equals(Args.Action, "add", StringComparison.OrdinalIgnoreCase))
            {
                var (insertOk, error) = await arrendamentosService!.InsertRentCoefficient(rentCoefficient!, correlationId);
                if (insertOk)
                {
                    ToastMessage = L["TituloOperacaoOk"];
                    ToastCss = "e-toast-success";
                }
                else
                {
                    _logger?.LogError(
                        "Falha ao criar coeficiente. CorrelationId={CorrelationId}; Motivo={Error}; Ano={Ano}; Coeficiente={Coeficiente}",
                        correlationId, error, rentCoefficient?.Ano, rentCoefficient?.Coeficiente);

                    ToastMessage = L["Não foi possível concluir operação - Erro: {0}", $"{MessageLocalizer.Localize(L, error)} (ID {correlationId})"];
                    ToastCss = "e-toast-danger";
                }
            }
            else
            {
                var updateOk = await arrendamentosService!.UpdateRentCoefficient(rentCoefficient!.Id, rentCoefficient);
                if (updateOk)
                {
                    ToastMessage = L["RegistoGravadoSucesso"];
                    ToastCss = "e-toast-success";
                }
                else
                {
                    _logger?.LogError(
                        "Falha ao atualizar coeficiente. CorrelationId={CorrelationId}; Id={Id}; Ano={Ano}",
                        correlationId, rentCoefficient.Id, rentCoefficient.Ano);

                    var failureMessage = L["FalhaGravacaoRegisto"];
                    ToastMessage = $"{failureMessage} (ID {correlationId})";
                    ToastCss = "e-toast-danger";
                }
            }

            rentCoefficients = await GetAllRentCoefficients();
            if (coefsGridObj is not null)
                await coefsGridObj.Refresh();

            // A persistência é feita pela API; a grid não deve aplicar também a alteração localmente.
            Args.Cancel = true;
            await ShowToastMessage();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex,
                "Erro inesperado ao gravar coeficiente. CorrelationId={CorrelationId}; Action={Action}; Ano={Ano}",
                correlationId, Args.Action, rentCoefficient?.Ano);

            ToastMessage = L["Não foi possível concluir operação - Erro: {0}", $"{MessageLocalizer.Localize(L, ex.Message)} (ID {correlationId})"];
            ToastCss = "e-toast-danger";
            Args.Cancel = true;
            await ShowToastMessage();
        }
    }
    protected async Task LeasingAgreements_Report()
    {
        if (activeLeases!.Count() == 0)
        {
            ToastTitle = L["Listagem de arrendamentos"];
            ToastMessage = L["Não há contratos ativos! Verifique, p.f."];
            ToastCss = "e-toast-warning";

            await ShowToastMessage();
            return;
        }

        await leasesGridObj!.ExportToPdfAsync();
    }

    //protected async Task IssueLateRentLetter()
    //{

    //    ToastTitle = "Carta de aviso - rendas em atraso";

    //    // TODO - testar se data da emissão está dentro do prazo (3 pagamentos - 90 dias)
    //    // alertar user em conformidade

    //    // Verificar se carta já foi enviada
    //    var letterAlreadySent = await arrendamentosService.VerificaEnvioCartaAtrasoEfetuado(LeaseId);
    //    if (letterAlreadySent)
    //    {
    //        alertTitle = "Envio de carta ao inquilino";
    //        WarningMessage = "Carta já foi enviada!. Verifique, p.f.";
    //        AlertVisibility = true;
    //        return;
    //    }

    //    var latePaymentLetterData = await arrendamentosService!.GetDadosCartaRendasAtraso(SelectedLease!);
    //    if (latePaymentLetterData is not null)
    //    {
    //        var docGerado = await arrendamentosService.EmiteCartaRendasAtraso(latePaymentLetterData);
    //        if (string.IsNullOrEmpty(docGerado))
    //        {
    //            ToastMessage = "Erro na emissão de carta. Verifique log, p.f.";
    //            ToastCss = "e-toast-danger";
    //        }
    //        else
    //        {
    //            var documentoARegistar = docGerado.Replace(".docx", ".pdf");
    //            try
    //            {
    //                await arrendamentosService.RegistaCartaAtrasoRendas(LeaseId, documentoARegistar);
    //                ToastMessage = L["TituloOperacaoOk"];
    //                ToastCss = "e-toast-success";
    //            }
    //            catch (Exception ex)
    //            {
    //                ToastMessage = $"Erro ao registar envio de carta na BD ({ex.Message}). Processo terminou com erro! Contacte Administrador, p.f.";
    //                ToastCss = "e-toast-danger";
    //            }
    //        }
    //    }
    //    else
    //    {
    //        ToastMessage = "Erro ao obter dados para emissão de carta";
    //        ToastCss = "e-toast-danger";
    //    }

    //    SendLetterDialogVisibility = false;

    //    await ShowToastMessage();
    //}

    protected async Task IssueContractOppositionLetter()
    {

        // TODO - implementar procedimento para 'resposta do inquilino'
        ToastTitle = L["TituloCartaRevogacao"];

        // Verificar se carta já foi enviada

        var alreadySent = await arrendamentosService.VerificaSeExisteCartaRevogacao(LeaseId);

        if (alreadySent)
        {
            SendLetterDialogVisibility = false;
            alertTitle = ToastTitle; ;
            WarningMessage = L["Carta já foi enviada... Verifique, p.f."];

            var dateSent = SelectedLease!.DataEnvioCartaRevogacao;
            var answerDateExpected = dateSent.AddDays(10); // estão a ser assumidos 10 dias para prazo de resposta. Configurar?

            // Verificar se carta enviada já foi respondida pelo inquilino
            var letterAnswered = await arrendamentosService.VerificaSeExisteRespostaCartaRevogacao(LeaseId);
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
        var oppositionLetterData = await arrendamentosService!.GetDadosCartaOposicaoRenovacaoContrato(SelectedLease!);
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

                var registerOk = await arrendamentosService.RegistaCartaOposicao(LeaseId, documentoARegistar);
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

    private void PrepareAndCreateNewLease()
    {
        RecordMode = OpcoesRegisto.Inserir;
        IsDirty = false;
        NewCaption = L["NewMsg"] + " " + L["TituloArrendamento"];

        SelectedLease = new ArrendamentoVM()
        {
            ArrendamentoNovo = true,
            Ativo = true,
            ContratoEmitido = false,
            Data_Inicio = FirstDayOfNextMonth(DateTime.Now),
            Data_Fim = FirstDayOfNextMonth(DateTime.Now.AddYears(DefaultLeaseTermInYears)),
            Data_Pagamento = DateTime.Now,
            Data_Saida = default, // só preenchida em revogação/saída/arquivo
            Prazo = DefaultLeaseTermInYears,
            DocumentoGerado = "",
            Doc_IRS = AppSettings!.ComprovativoIRS,
            Doc_Vencimento = AppSettings.ComprovativoReciboVencimento,
            Caucao = AppSettings.CaucaoRequerida,
            EstadoPagamento = "Pendente",
            Fiador = true,
            FormaPagamento = 2,
            ID_Fiador = 0,
            ID_Fracao = 0,
            ID_Inquilino = 0,
            Notas = "",
            Prazo_Meses = DefaultLeaseTermInYears * 12,
            RenovacaoAutomatica = AppSettings.RenovacaoAutomatica,
            Valor_Renda = 0,
            SaldoInicial = 0
        };
        OriginalLeaseData = DirtyState.Snapshot(SelectedLease);

        AddEditLeaseVisibility = true;
        StateHasChanged();
    }

    private void PrepareAndCreateExistingLease()
    {
        RecordMode = OpcoesRegisto.Inserir;
        IsDirty = false;
        NewCaption = L["NewMsg"] + " " + L["TituloArrendamento"] + " - " + L["TituloContratoExistente"];

        // O prazo do contrato existente tem de usar a mesma fonte que o fluxo "Novo":
        // Data_Fim e Prazo/Prazo_Meses têm de contar a mesma história. Data_Saida só na saída/revogação.
        int leaseTermInYears = Math.Max(1, (int)(AppSettings?.PrazoContratoEmAnos ?? DefaultLeaseTermInYears));

        SelectedLease = new ArrendamentoVM()
        {
            ArrendamentoNovo = false,
            Ativo = true,
            ContratoEmitido = false,
            Data_Inicio = FirstDayOfNextMonth(DateTime.Now),
            Data_Fim = FirstDayOfNextMonth(DateTime.Now.AddYears(leaseTermInYears)),
            Data_Pagamento = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
            Data_Saida = default, // só preenchida em revogação/saída/arquivo
            DocumentoGerado = "",
            Doc_IRS = true,
            Doc_Vencimento = true,
            Caucao = true,
            EstadoPagamento = "Pendente",
            Fiador = true,
            FormaPagamento = 2,
            ID_Fiador = 0,
            ID_Fracao = 0,
            ID_Inquilino = 0,
            Notas = "",
            Prazo_Meses = leaseTermInYears * 12,
            Prazo = leaseTermInYears,
            RenovacaoAutomatica = true,
            Valor_Renda = 0,
            SaldoInicial = 0
        };
        OriginalLeaseData = DirtyState.Snapshot(SelectedLease);

        AddEditLeaseVisibility = true;
        StateHasChanged();
    }



    private async Task Process_Opposition_Letter()
    {
        // Verificar se carta já foi enviada
        var alreadySent = await arrendamentosService!.VerificaSeExisteCartaRevogacao(LeaseId);
        if (alreadySent)
        {
            ToastMessage = L["Já foi enviada uma carta de oposição... Verifique, p.f."];
            ToastCss = "e-toast-warning";

            // Verificar se carta já foi respondida pelo inquilino
            var letterAnswered = await arrendamentosService.VerificaSeExisteRespostaCartaRevogacao(LeaseId);
            if (letterAnswered)
            {
                ToastMessage = L["Já foi enviada uma carta de oposição e Inquilino já respondeu... Verifique, p.f."];
                ToastCss = "e-toast-warning";
            }
            else // inquilino não respondeu 
            {
                // Verifica se data de resposta já foi ultrapassada
                var dateSent = SelectedLease!.DataEnvioCartaRevogacao;
                var answerDateExpected = dateSent.AddDays(10); // estão a ser assumidos 10 dias para prazo de resposta. Configurar?

                if (answerDateExpected < DateTime.Now)
                {
                    ToastMessage = L["Já foi enviada uma carta de oposição ==> prazo de resposta ultrapassado... Verifique, p.f."];
                    ToastCss = "e-toast-danger";
                }
                else // prazo ultrapassado
                {
                    ToastMessage = L["Já foi enviada uma carta de oposição e Inquilino ainda não respondeu (limite: {0})... Verifique, p.f.", answerDateExpected.ToShortDateString()];
                    ToastCss = "e-toast-warning";
                }
            }

            await ShowToastMessage();
            return;
        }


        var oppositionLetterData = await arrendamentosService!.GetDadosCartaOposicaoRenovacaoContrato(SelectedLease!);
        if (oppositionLetterData is not null)
        {
            var docGerado = await arrendamentosService.EmiteCartaOposicaoRenovacaoContrato(oppositionLetterData);
            if (string.IsNullOrEmpty(docGerado))
            {
                // TODO erro no documento gerado... informar user
            }
            else
            {
                var documentoARegistar = docGerado.Replace(".docx", ".pdf");
                await arrendamentosService.RegistaCartaOposicao(LeaseId, documentoARegistar);
                ToastTitle = L["Carta de oposição à renovação do contrato"];
                ToastMessage = L["Operação terminada com sucesso"];
                ToastCss = "e-toast-success";

                await ShowToastMessage();
            }
        }

    }

    //private async Task Process_LatePayment_Letter()
    //{
    //    // TODO - testar se data da emissão está dentro do prazo (3 pagamentos - 90 dias)
    //    // alertar user em conformidade

    //    var latepaymentLetterData = await arrendamentosService!.GetDadosCartaRendasAtraso(SelectedLease!);
    //    if (latepaymentLetterData is not null)
    //    {
    //        var docGerado = await arrendamentosService.EmiteCartaRendasAtraso(latepaymentLetterData);
    //        if (string.IsNullOrEmpty(docGerado))
    //        {
    //            // TODO erro no documento gerado... informar user
    //        }
    //        else
    //        {
    //            var documentoARegistar = docGerado.Replace(".docx", ".pdf");
    //            await arrendamentosService.RegistaCartaAtrasoRendas(LeaseId, documentoARegistar);
    //            ToastTitle = "Carta de aviso de rendas em atraso";
    //            ToastMessage = "Operação terminada com sucesso";
    //            ToastCss = "e-toast-success";

    //            await ShowToastMessage();
    //        }
    //    }

    //}
    protected async Task RowSelectHandler(RowSelectEventArgs<ArrendamentoVM> args)
    {
        LeaseId = args!.Data!.Id;
        selectedRowData = args.Data;
        SelectedLease = await arrendamentosService!.GetArrendamento_ById(LeaseId);

        ShowToolbar_LetterOptions();
    }

    private async Task ViewLeaseContract()
    {
        var agreementIssued = SelectedLease?.ContratoEmitido;
        RecordMode = OpcoesRegisto.Info;
        if (agreementIssued is not null)
        {
            var docxFile = SelectedLease?.DocumentoGerado;

            PdfFilePath = await arrendamentosService!.GetPdfFilename(docxFile);
            if (string.IsNullOrEmpty(PdfFilePath))
            {
                ShowPdfVisibility = false;

                ToastTitle = L["Leitura de pdf"];
                ToastMessage = L["Ficheiro {0} não existe no local indicado!", PdfFilePath];
                ToastCss = "e-toast-danger";
                alertMessageType = AlertMessageType.Warning;
                WarningMessage = L["Ficheiro não existe no local previsto"];
                alertTitle = L["Erro ao abrir contrato para visualização"];
                AlertVisibility = true;

                //await ShowToastMessage();
            }
            else
            {
                ShowPdfVisibility = true;
            }
        }

    }

    /// <summary>
    /// Enquanto um diálogo contextual estiver aberto, SelectedLease é o modelo desse diálogo
    /// (por exemplo, o EditForm de AddEditArrendamento) e não pode ser anulado pela grid.
    /// </summary>
    private bool ContextDialogOpen =>
        AddEditLeaseVisibility || ErrorVisibility || DeleteLeaseVisibility ||
        EndLeaseVisibility || IsEndLeaseDirty || LeaseTermVisibility ||
        IssueRentalContractVisibility || SendLetterDialogVisibility ||
        ConfirmUpdateRentDialogVisibility || ConfirmManualUpdateRentDialogVisibility ||
        ConfirmManualUpdateRentVisibility || ShowPdfVisibility || IsDirty;

    protected async Task RowDeselectHandler(RowDeselectEventArgs<ArrendamentoVM> args)
    {
        // Ao trocar de linha, a grid dispara RowDeselected da linha antiga e RowSelected da nova.
        // Só limpar o estado quando não existir outra linha selecionada.
        await Task.Yield();
        var anotherRowSelected = leasesGridObj is not null &&
            (await leasesGridObj.GetSelectedRecordsAsync()).Any();
        if (anotherRowSelected)
            return;

        HideToolbar_LetterOptions();

        if (ContextDialogOpen)
            return;

        SelectedLease = null;
        OriginalLeaseData = null;
        LeaseId = 0;
        selectedRowData = null;
        RentIncreaseDeadlineWarning = string.Empty;
    }

    /// <summary>
    /// Repõe a página no estado inicial: sem linha selecionada, sem opções contextuais
    /// e com os dados da grid recarregados.
    /// </summary>
    protected async Task ClearLeaseSelectionAsync()
    {
        if (leasesGridObj is not null)
            await leasesGridObj.ClearSelectionAsync();

        SelectedLease = null;
        OriginalLeaseData = null;
        LeaseId = 0;
        issueContractLeaseId = 0;
        selectedRowData = null;
        RentIncreaseDeadlineWarning = string.Empty;
        HideToolbar_LetterOptions();

        leases = await GetAllLeases();
        if (leasesGridObj is not null)
            await leasesGridObj.Refresh();

        NotifyStateChanged();
    }

    // Após confirmação de emissão de carta pelo utilizador
    protected async Task HandleIssuedLetterConfirmation(DocumentoEmitido letterType)
    {
        SendLetterDialogVisibility = false;
        switch (letterType)
        {
            case DocumentoEmitido.ContratoArrendamento:
                break;
            case DocumentoEmitido.AtualizacaoRendas:
                await SendIncreaseRentsLetter();
                break;
            case DocumentoEmitido.OposicaoRenovacaoContrato:
                AlertVisibility = true;

                // await IssueContractOppositionLetter();
                break;
            //case DocumentoEmitido.RendasEmAtraso:
            //    await IssueLateRentLetter();
            //    break;
            default:
                break;
        }

        await ClearLeaseSelectionAsync();
    }

    protected async Task<bool> TenantHasUnpaidRents()
    {
        // Verificar se inquilino tem rendas em atraso
        var _payments = await recebimentosService!.GetAll();
        var _tenantId = SelectedLease?.ID_Inquilino;
        var tenantHaveOwedPayments = _payments.Where(p => p.Estado == 3 && p.ID_Inquilino == _tenantId).ToList();
        return tenantHaveOwedPayments.Any();
    }
    protected async Task HandleIssuedLetterCancelation()
    {
        SendLetterDialogVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected async Task CancelExtendLeaseTerm()
    {
        LeaseTermVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected async Task CancelIssueRentalContract()
    {
        IssueRentalContractVisibility = false;
        issueContractLeaseId = 0;
        await ClearLeaseSelectionAsync();
    }

    protected async Task CancelUpdateRent()
    {
        ConfirmUpdateRentDialogVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected async Task CancelManualUpdateRent()
    {
        ConfirmManualUpdateRentVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected async Task ClosePdfViewer()
    {
        ShowPdfVisibility = false;
        await ClearLeaseSelectionAsync();
    }

    protected int GetMonthDifference(DateTime startDate, DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
        {
            return 0;
        }

        int monthsApart = 12 * (startDate.Year - endDate.Year) + startDate.Month - endDate.Month;
        return Math.Abs(monthsApart);
    }

    protected async Task<ApplicationSettingsVM> GetSettings()
    {
        return await appSettingsService!.GetSettingsAsync();
    }

    /// <summary>
    /// Aviso não bloqueante: a carta de atualização só deve ser enviada entre
    /// PrazoEnvioCartaAumento dias antes do fim do contrato e a própria data de fim.
    /// </summary>
    protected async Task<string> BuildRentIncreaseDeadlineWarningAsync(ArrendamentoVM? lease)
    {
        if (lease is null || lease.Data_Fim == default)
            return string.Empty;

        ApplicationSettingsVM? settings;
        try
        {
            settings = await GetSettings();
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Could not read application settings for the rent increase letter deadline");
            return string.Empty;
        }

        var status = RentIncreaseLetterDeadline.Evaluate(
            DateTime.Today, lease.Data_Fim, settings.PrazoEnvioCartaAumento);

        return status switch
        {
            RentIncreaseLetterDeadlineStatus.TooEarly => string.Format(
                L["RentIncreaseLetterTooEarly"], settings.PrazoEnvioCartaAumento, lease.Data_Fim.ToString("dd/MM/yyyy")),
            RentIncreaseLetterDeadlineStatus.Expired => string.Format(
                L["RentIncreaseLetterExpired"], lease.Data_Fim.ToString("dd/MM/yyyy"), settings.PrazoEnvioCartaAumento),
            _ => string.Empty
        };
    }

    protected async Task SendIncreaseRentsLetter()
    {
        ToastTitle = L["Cartas de atualização de rendas"];
        alertTitle = ToastTitle;

        if (SelectedLease is null)
        {
            AlertVisibility = true;
            WarningMessage = L["EndLeaseSelectActive"];
            SendLetterDialogVisibility = false;
            return;
        }

        try
        {
            var lease = SelectedLease;
            var tenantId = lease.ID_Inquilino;
            var currentYear = DateTime.Today.Year;

            // A carta usa o aumento manual mais recente registado para este inquilino
            // e o respetivo ano de referência (pode ser o ano seguinte ao processamento).
            var tenantRentUpdates = await inquilinosService!.GetRentUpdates_ByTenantId(tenantId);
            var currentYearUpdateValues = tenantRentUpdates?
                .OrderByDescending(r => r.ReferenceYear)
                .ThenByDescending(r => r.DateProcessed)
                .FirstOrDefault();
            if (currentYearUpdateValues is null)
            {
                AlertVisibility = true;
                WarningMessage = L["Não foi registado aumento de renda para este inquilino no ano corrente"];
                SendLetterDialogVisibility = false;
                return;
            }

            var referenceYear = currentYearUpdateValues.ReferenceYear > 0
                ? currentYearUpdateValues.ReferenceYear
                : currentYear;

            var rentUpdateCoefficientData = (await arrendamentosService!.GetRentUpdatingCoefficients()).ToList();
            var currentYearRentUpdateCoefficientData = rentUpdateCoefficientData
                .FirstOrDefault(c => int.TryParse(c.Ano, out var ano) && ano == referenceYear);
            if (currentYearRentUpdateCoefficientData is null)
            {
                AlertVisibility = true;
                WarningMessage = L["Não foram configurados dados dos aumentos para o ano corrente"];
                SendLetterDialogVisibility = false;
                return;
            }

            var valorRenda = currentYearUpdateValues.PriorValue;
            var novoValorRenda = currentYearUpdateValues.UpdatedValue;

            var dadosInquilino = await inquilinosService.GetInquilino_ById(tenantId);
            var rentUpdateData = await inquilinosService.GetDadosCartaAtualizacaoInquilino(
                lease, currentYearRentUpdateCoefficientData, referenceYear);
            if (rentUpdateData is not null)
            {
                rentUpdateData.ValorRenda = valorRenda;
                rentUpdateData.NomeInquilino = dadosInquilino.Nome;
                rentUpdateData.Naturalidade = dadosInquilino.Naturalidade;
                rentUpdateData.NovoValorRenda = novoValorRenda;

                var docGerado = await inquilinosService.EmiteCartaAtualizacaoInquilino(rentUpdateData);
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
                        var creationOk = await inquilinosService.CriaCartaAtualizacaoInquilinoDocumentosInquilino(tenantId, documentoARegistar);
                        ToastMessage = creationOk ? L["TituloOperacaoOk"] : L["TituloOperacaoComErro"];
                        ToastCss = creationOk ? "e-toast-success" : "e-toast-danger";
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(ex, "Operation failed");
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
            RentIncreaseDeadlineWarning = string.Empty;
            await ShowToastMessage();
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex.Message, ex.ToString());
            throw;
        }
    }

    private async Task<bool> CreateTenantLease(Contrato leaseCreated, string documentPath)
    {
        DocumentoInquilinoVM tenantDocument = new()
        {
            CreationDate = DateTime.Now,
            Descricao = L["Contrato de arrendamento"],
            DocumentPath = Path.GetFileName(documentPath).Replace("docx", "pdf"),
            DocumentType = 4,
            TenantId = leaseCreated!.Inquilino!.Id,
            NomeInquilino = leaseCreated.Inquilino.Nome,
            StorageType = 'S',
            ReferralDate = DateTime.Now,
            StorageFolder = "Contratos"
        };

        try
        {
            int documentId = await inquilinosService.CriaDocumentoInquilino(tenantDocument);
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Falha ao registar o documento do contrato na ficha do inquilino. TenantId={TenantId}; Document={Document}",
                tenantDocument.TenantId, tenantDocument.DocumentPath);
            return false;
        }

    }

    private DateTime FirstDayOfNextMonth(DateTime dt)
    {
        DateTime ss = new DateTime(dt.Year, dt.Month, 1);
        return ss.AddMonths(1);
    }
    private async Task ShowToastMessage()
    {
        StateHasChanged();
        await Task.Delay(100);
        await ToastObj!.ShowAsync();
    }

    private void HideToolbar_LetterOptions()
    {
        ShowToolbarViewContract = false;
        ShowToolbarIssueContract = false;
        ShowToolbarDueRentLetter = false;
        ShowToolbarContractLeaseTerm = false;
        ShowToolbarUpdateRentValue = false;
        ShowToolbarEndLease = false;
    }

    /// <summary>
    /// As ações contextuais (carta, prazo, renda e fim) só se aplicam a contratos ativos.
    /// A visualização do contrato é uma consulta e continua disponível em Histórico
    /// quando o contrato foi emitido. A carta também depende de CartasAumentoAutomaticas.
    /// </summary>
    private void ShowToolbar_LetterOptions()
    {
        var isActive = SelectedLease?.Ativo == true;
        var hasDocument = SelectedLease?.ContratoEmitido == true &&
                          !string.IsNullOrWhiteSpace(SelectedLease.DocumentoGerado);

        ShowToolbarViewContract = hasDocument;
        // Emitir também serve para regenerar o documento em falta no estado
        // inconsistente que origina o alerta "Contrato emitido sem documento".
        ShowToolbarIssueContract = isActive && !hasDocument;
        ShowToolbarDueRentLetter = isActive && (AppSettings?.CartasAumentoAutomaticas == true);
        ShowToolbarContractLeaseTerm = isActive;
        ShowToolbarUpdateRentValue = isActive;
        ShowToolbarEndLease = isActive;
    }

    /// <summary>
    /// Notificação de render. É virtual para permitir exercitar o fluxo em testes
    /// sem um renderer ativo (StateHasChanged lança fora de um renderer).
    /// </summary>
    protected virtual void NotifyStateChanged() => StateHasChanged();

    private async Task ShowSpinner(string? label = null)
    {
        SpinnerLabel = string.IsNullOrWhiteSpace(label) ? L["MSG_PreparandoDados"].Value : label;
        await Task.Delay(100);
        SpinnerVisibility = true;
        NotifyStateChanged();
    }

    /// <summary>Atualiza o texto do spinner e dá tempo ao Blazor Server de o enviar ao browser.</summary>
    private async Task SetSpinnerLabelAsync(string label)
    {
        SpinnerLabel = label;
        NotifyStateChanged();
        await Task.Delay(60);
    }

    private async Task HideSpinner()
    {
        if (!SpinnerVisibility)
            return;

        await Task.Delay(100);
        SpinnerVisibility = false;
        NotifyStateChanged();
    }

    public void Dispose()
    {
        leasesGridObj?.Dispose();
        coefsGridObj?.Dispose();
        SpinnerObj?.Dispose();
        ToastObj?.Dispose();
    }
}
