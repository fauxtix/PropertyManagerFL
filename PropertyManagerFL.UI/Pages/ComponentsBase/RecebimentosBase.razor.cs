using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.Recebimentos;
using PropertyManagerFL.UI.DirtyTracking;
using PropertyManagerFLApplication.Utilities;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Spinner;
using Syncfusion.Blazor.SplitButtons;
using System.Globalization;
using PropertyManagerFL.UI.Services;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    public class RecebimentosBase : ComponentBase, IDisposable
    {
        [Inject] protected NavigationManager navigation { get; set; } = default!;
        [Inject] protected ILogger<App> _logger { get; set; } = default!;
        [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
        [Inject] protected IRecebimentoService transactionsService { get; set; } = default!;
        [Inject] protected IFracaoService unitsService { get; set; } = default!;
        [Inject] protected IArrendamentoService leasesService { get; set; } = default!;
        [Inject] protected ILookupTableService lookupsService { get; set; } = default!;
        [Inject] protected IValidationService validatorService { get; set; } = default!;


        protected IEnumerable<RecebimentoVM>? Transactions { get; set; }
        protected IEnumerable<RecebimentoVM>? AllTransactions { get; set; }
        protected bool ShowHistoricalPayments { get; set; }
        protected int HistoricalPaymentsCount => AllTransactions?.Count(t => t.FracaoAlienada) ?? 0;
        protected int CurrentPaymentsCount => AllTransactions?.Count(t => !t.FracaoAlienada) ?? 0;
        protected IEnumerable<RecebimentoVM>? BatchTransactions { get; set; }

        protected string currentCulture = CultureInfo.CurrentCulture.Name;

        protected SfToast? ToastObj { get; set; }
        protected SfSpinner? SpinnerObj { get; set; }
        protected SfGrid<RecebimentoVM>? gridObj { get; set; }


        protected string ToastTitle = "";
        protected string ToastContent = "";
        protected string ToastCssClass = "";

        protected string? ToastMessage;
        protected string? ToastCss;
        protected string? ToastIcon;


        protected string spinnerLabel = "";

        protected bool WarningVisibility { get; set; }
        protected string? WarningMessage { get; set; }

        protected int transactionId;
        protected bool AlertVisibility { get; set; } = false;
        protected string? alertTitle = "";

        protected Modules modulo { get; set; }
        protected OpcoesRegisto RecordMode { get; set; }

        protected string WarningCaption = "";
        protected string WarningTitle = "";

        protected bool EditTransationDialogVisibility { get; set; } = false;
        protected bool DeleteConfirmVisibility { get; set; } = false;
        protected bool ErrorVisibility { get; set; } = false;
        protected bool AddEditMonthlyTransactionsVisibility { get; set; } = false;
        protected bool AddEditSaveButtonEnabled { get; set; } = true;
        protected bool SettlePaymentConfirmVisibility { get; set; } = false;

        protected List<string> Error_Warnings_Msgs = new();


        protected bool editRecord = true;
        protected RecebimentoVM SelectedTransation = new();
        protected RecebimentoVM OriginalSelectedTransaction = new();

        protected bool IsDirty = false;

        protected bool CheckDirtyForNavigation()
        {
            return EditTransationDialogVisibility && DirtyState.HasChanges(SelectedTransation, OriginalSelectedTransaction);
        }
        protected List<string> ValidationsMessages = new();
        protected string? NewCaption { get; set; }
        protected string? EditCaption { get; set; }
        protected string? DeleteCaption;

        protected int TransactionsCount { get; set; }
        protected string? pageBadgeCaption;

        protected string[] GroupedColumns = new string[] { "Imovel" };

        protected string tbrSelectedValue = "AllExpenses";
        protected class SelectOption
        {
            public string? Id { get; set; }
            public string? CaptionText { get; set; }
        }

        protected async override Task OnInitializedAsync()
        {
            AddEditMonthlyTransactionsVisibility = false;
            SettlePaymentConfirmVisibility = false;

            pageBadgeCaption = L["TituloPagamentosTodosPagamentos"];

            if (currentCulture == "pt")
                currentCulture = "pt-PT";

            WarningCaption = "";
            WarningTitle = "";


            await GetTransactions();
            TransactionsCount = Transactions?.Count() == 6 ? 12 : Transactions!.Count();

        }

        private void ShowPaymentReadOnlyAlert()
        {
            alertTitle = L["Historico"];
            WarningMessage = L["PagamentoFracaoAlienadaReadOnly"];
            AlertVisibility = true;
            StateHasChanged();
        }

        protected async Task GetTransactions()
        {
            spinnerLabel = L["MSG_PreparandoDados"];
            await Task.Delay(200);
            await SpinnerObj!.ShowAsync();

            AllTransactions = (await transactionsService!.GetAll())?.ToList() ?? Enumerable.Empty<RecebimentoVM>();
            ApplyPaymentFilter();

            await Task.Delay(200);
            await SpinnerObj.HideAsync();
        }

        protected void ApplyPaymentFilter()
        {
            var source = AllTransactions ?? Enumerable.Empty<RecebimentoVM>();
            Transactions = (ShowHistoricalPayments
                ? source.Where(t => t.FracaoAlienada)
                : source.Where(t => !t.FracaoAlienada))
                .ToList();
            TransactionsCount = Transactions.Count() == 6 ? 12 : Transactions.Count();
        }

        protected async Task SetShowHistoricalPayments(bool showHistorical)
        {
            ShowHistoricalPayments = showHistorical;
            ApplyPaymentFilter();
            StateHasChanged();
            await Task.CompletedTask;
        }


        // Outros pagamentos - pagamento de rendas em módulo autónomo
        protected async Task onAddTransaction(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            IsDirty = false;

            // Antes de criar transação, verificar se há registo de frações/arrendamento disponíveis...

            var leases = await leasesService.GetAll();
            var canContinue = leases?.Count() > 0;
            if (canContinue == false)
            {
                AlertVisibility = true;
                alertTitle = L["Criar registo de pagamento"];
                WarningMessage = L["Não há registo de Arrendamentos! Verifique, p.f."];
                return;
            }

            var availableUnits = (await unitsService!.GetFracoes_Disponiveis())?.ToList();
            canContinue = availableUnits is { Count: > 0 };
            if (canContinue == false)
            {
                AlertVisibility = true;
                alertTitle = L["Novo pagamento"];
                WarningMessage = L["SemFracoesAlugadasDisponiveis"];
                return;
            }

            NewCaption = L["Novo pagamento"];
            editRecord = false;
            SelectedTransation = new()
            {
                DataMovimento = DateTime.Today,
                Renda = false,
                ID_Inquilino = 0,
                ID_Propriedade = 0,
                ID_TipoRecebimento = 0,
                ValorEmFalta = 0,
                ValorRecebido = 0,
                ValorPrevisto = 0,
                GeradoPeloPrograma = false,
                Notas = ""
            };
            OriginalSelectedTransaction = DirtyState.Snapshot(SelectedTransation)!;

            EditTransationDialogVisibility = true;
        }


        protected async Task HandleBatchTransaction()
        {
            ToastTitle = L["TituloProcessamentoRendas"];
            try
            {
                //var month = args.ProcessingMonth;
                //var year = args.ProcessingYear;

                // if this work, then above sentence shoul be passing the parameters
                var transactionResult = await transactionsService!.ProcessMonthlyRentPayments(); // ProcessMonthlyRentPayments(month, year)
                if (transactionResult == 1)
                {
                    ToastCss = "e-toast-success";
                    ToastMessage = L["TituloOperacaoOk"];
                    ToastIcon = "fas fa-check";
                }
                else
                {
                    ToastCss = "e-toast-danger";
                    ToastMessage = L["Error while processings monthly rents! Check log, please."];
                    ToastIcon = "fas fa-exclamation";
                }
            }
            catch (Exception ex)
            {
                var _errorMessage = L["Error while processings monthly rents! ({0}). Please check log.", ex.Message];
                _logger?.LogError(_errorMessage);
                ToastCss = "e-toast-danger";
                ToastMessage = _errorMessage;
                ToastIcon = "fas fa-exclamation";
            }
            finally
            {
                AddEditMonthlyTransactionsVisibility = false;
                await GetTransactions();

                navigation?.NavigateTo("/Recebimentos");

                StateHasChanged();

                await Task.Delay(100);
                await ToastObj!.ShowAsync();
            }
        }

        public async Task HandleCancelBatchTransaction()
        {
            ToastTitle = L["Cancelamento de Processamento de rendas"];
            try
            {
                // Lê pagamentos (temp) criados
                var pagamentosGerados = await transactionsService!.GetAllTemp();
                if (pagamentosGerados != null)
                {
                    await transactionsService.DeleteRecebimentosTemp();
                }
                ToastCss = "e-toast-success";
                ToastMessage = L["TituloOperacaoOk"];
                ToastIcon = "fas fa-check";
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Operation failed");

                ToastCss = "e-toast-danger";
                ToastMessage = L["Erro ao cancelar! Verifique log, p.f."];
                ToastIcon = "fas fa-exclamation";
            }
            finally
            {
                StateHasChanged();
                AddEditMonthlyTransactionsVisibility = false;
                await GetTransactions();

                await Task.Delay(100);
                await ToastObj!.ShowAsync();
            }
        }


        public async Task AddOrSaveTransaction()
        {
            IsDirty = false;
            ErrorVisibility = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            try
            {
                ValidationsMessages = MessageLocalizer.LocalizeAll(L, validatorService!.ValidateTransactonsEntries(SelectedTransation!));
                ToastTitle = L["TituloPagamentos"];

                if (ValidationsMessages == null)
                {

                    // Se fôr pagamento de renda, verifica se data de entrada é anterior à data do último pagamento
                    if (SelectedTransation.Renda)
                    {
                        var rentsPaid = Transactions!.Where(r => r.Renda && r.ID_Inquilino == SelectedTransation.ID_Inquilino).ToList();
                        if (rentsPaid.Count > 0)
                        {
                            var lastPayment = rentsPaid!.OrderByDescending(r => r.DataMovimento).FirstOrDefault()!.DataMovimento;
                            if (SelectedTransation.DataMovimento < lastPayment)
                            {
                                ValidationsMessages = new List<string>
                            {
                                L["Data de pagamento ({0}) inválida. Já existe movimento com data posterior! ({1})", SelectedTransation.DataMovimento.ToShortDateString(), lastPayment.ToShortDateString()] };
                                ErrorVisibility = true;
                                return;
                            }
                        }
                    }

                    if (RecordMode == OpcoesRegisto.Gravar)
                    {
                        if (SelectedTransation.Renda == false)
                        {
                            SelectedTransation.ValorPrevisto = 0;
                        }


                        var updateOk = await transactionsService!.UpdateRecebimento(transactionId, SelectedTransation);

                        if (updateOk)
                        {
                            ToastCss = "e-toast-success";
                            ToastMessage = L["TituloOperacaoOk"];
                            ToastIcon = "fas fa-check";
                        }
                        else
                        {
                            _logger?.LogError("Erro ao atualizar dados da transação (Recebimentos");

                            ToastCss = "e-toast-danger";
                            ToastMessage = L["Erro ao atualizar dados"];
                            ToastIcon = "fas fa-exclamation";
                        }

                    }

                    else // !editMode (Insert) - só acessível a 'outros' recebimentos
                    {
                        SelectedTransation.ValorPrevisto = 0;
                        var InsertOk = await transactionsService!.InsertRecebimento(SelectedTransation!);
                        if (InsertOk > 0)
                        {
                            ToastCss = "e-toast-success";
                            ToastMessage = L["TituloOperacaoOk"];
                            ToastIcon = "fas fa-check";
                        }
                        else
                        {
                            _logger?.LogError("Erro ao inserir pagamento na base de dados");
                            ToastCss = "e-toast-danger";
                            ToastMessage = L["Erro ao inserir pagamento na base de dados"];
                            ToastIcon = "fas fa-exclamation";
                        }
                    }

                    StateHasChanged();
                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();

                    await GetTransactions();
                    await gridObj!.Refresh();

                    EditTransationDialogVisibility = false;
                }
                else // dados inválidos ou em falta
                {
                    ErrorVisibility = true;
                }

            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Operation failed");
            }
        }

        protected async Task CustomToolbarItemSelected(MenuEventArgs args)
        {
            var optionSelected = args.Item.Id;

            tbrSelectedValue = optionSelected;

            await GetTransactions();

            if (optionSelected != null)
            {
                switch (optionSelected.ToLower())
                {
                    case "thisyear":
                        DateTime startTY = new DateTime(DateTime.Now.Year, 1, 1);
                        DateTime endTY = startTY.AddYears(1);

                        var TYQry = from record in Transactions
                                    where record.DataMovimento >= startTY
                                     && record.DataMovimento < endTY
                                    select record;
                        pageBadgeCaption = L["TituloDespesasEsteAno"];
                        Transactions = TYQry;

                        break;
                    case "lastyear":
                        DateTime startLY = new DateTime(DateTime.Now.Year, 1, 1).AddYears(-1);
                        DateTime endLY = startLY.AddYears(1);

                        var LYQry = from record in Transactions
                                    where record.DataMovimento >= startLY
                                     && record.DataMovimento < endLY
                                    select record;
                        pageBadgeCaption = L["TituloDespesasAnoAnterior"];
                        Transactions = LYQry;

                        break;
                    case "thismonth":
                        var thisMonthQry = Transactions!
                        .Where(p => p.DataMovimento.Year == DateTime.Today.Year &&
                        p.DataMovimento.Date.Month == DateTime.Today.Month);
                        pageBadgeCaption = L["TituloDespesasEsteMes"];

                        Transactions = thisMonthQry;

                        break;
                    case "lastmonth":
                        var lastMonthQry = Transactions!
                        .Where(p => p.DataMovimento.Year == DateTime.Today.Year && p.DataMovimento.Date.Month == DateTime.Today.Month - 1);
                        pageBadgeCaption = L["TituloMesAnterior"];

                        Transactions = lastMonthQry;

                        break;
                    case "rentsonly":
                        var rentsQry = Transactions!
                            .Where(p => p.Renda == true && p.Estado == 1);

                        pageBadgeCaption = L["TituloRenda"] + "s";

                        Transactions = rentsQry;
                        break;
                    case "partlypaidrents":
                        var partlyPaidRentsQry = Transactions!
                            .Where(p => p.Renda && p.Estado == 2);

                        pageBadgeCaption = L["TituloEmFalta"];

                        Transactions = partlyPaidRentsQry;
                        break;
                    case "duerentspayments":
                        var dueRentPaymentsQry = Transactions!
                            .Where(p => p.Renda && p.Estado == 3);

                        pageBadgeCaption = L["TituloValorDivida"];

                        Transactions = dueRentPaymentsQry;
                        break;
                    case "otherpayments":
                        var notRentsQry = Transactions!
                            .Where(p => p.Renda == false);

                        pageBadgeCaption = L["TituloPagamentosOutrosPagamentos"];

                        Transactions = notRentsQry;
                        break;
                    case "allrents":
                        pageBadgeCaption = L["TituloPagamentosTodosPagamentos"];
                        await GetTransactions();
                        break;
                    default:
                        break;
                }
            }
        }

        protected async Task ToolbarClickHandler(Syncfusion.Blazor.Navigations.ClickEventArgs args)
        {

            if (args.Item.Id == "Payments_Grid_excelexport")
            {

                var canContinue = Transactions!.Count() > 0;
                if (canContinue == false)
                {
                    AlertVisibility = true;
                    alertTitle = L["Exportar pagamentos para Excel"];
                    WarningMessage = L["Não há pagamentos para listar. Verifique, p.f."];
                    return;
                }

                ExcelExportProperties excelExportProperties = new ExcelExportProperties();
                List<GridColumn> ExportColumns = new List<GridColumn>();
#pragma warning disable BL0005
                ExportColumns.Add(new GridColumn() { Field = "Imovel", HeaderText = L["Imóvel"], Width = "200" });
                ExportColumns.Add(new GridColumn() { Field = "DataMovimento", HeaderText = L["Data"], Width = "120", Format = "d" });
                ExportColumns.Add(new GridColumn() { Field = "ValorPrevisto", HeaderText = L["Previsto"], Width = "120", Format = "C2", TextAlign = TextAlign.Right });
                ExportColumns.Add(new GridColumn() { Field = "ValorRecebido", HeaderText = L["Recebido"], Width = "120", Format = "C2", TextAlign = TextAlign.Right });
                ExportColumns.Add(new GridColumn() { Field = "ValorEmFalta", HeaderText = L["Em falta"], Width = "120", Format = "C2", TextAlign = TextAlign.Right });
                ExportColumns.Add(
                    new GridColumn()
                    {
                        Field = "Estado",
                        HeaderText = L["Estado"],
                        Width = "150"
                    });
#pragma warning restore BL0005
                excelExportProperties.Columns = ExportColumns;
                excelExportProperties.IncludeTemplateColumn = true;
                excelExportProperties.IncludeHeaderRow = true;
                excelExportProperties.FileName = $"Payments_{DateTime.Now.ToShortTimeString()}.xlsx";
                await gridObj!.ExportToExcelAsync(excelExportProperties);
            }
        }

        protected async Task PaymentDoubleClickHandler(RecordDoubleClickEventArgs<RecebimentoVM> args)
        {
            IsDirty = false;
            transactionId = args!.RowData!.Id;
            modulo = Modules.Recebimentos;

            SelectedTransation = await transactionsService.GetRecebimento_ById(transactionId);

            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                return;
            }

            OriginalSelectedTransaction = DirtyState.Snapshot(SelectedTransation)!;
            EditTransationDialogVisibility = true;
            EditCaption = L["Editar dados de pagamento"];
            RecordMode = OpcoesRegisto.Gravar;
        }


        public async Task OnTransactionCommandClicked(CommandClickEventArgs<RecebimentoVM> args)
        {
            IsDirty = false;
            transactionId = args!.RowData!.Id;
            modulo = Modules.Recebimentos;
            DeleteCaption = "";

            SelectedTransation = await transactionsService.GetRecebimento_ById(transactionId);

            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                return;
            }

            OriginalSelectedTransaction = DirtyState.Snapshot(SelectedTransation)!;
            DeleteCaption = $"{SelectedTransation.DataMovimento.ToString("MMMM-yyyy").ToTitleCase()} - {SelectedTransation.Inquilino}";

            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                EditTransationDialogVisibility = true;
                EditCaption = L["Editar dados de pagamento"];
                RecordMode = OpcoesRegisto.Gravar;
                StateHasChanged();
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                if (SelectedTransation.ID_TipoRecebimento == 13) // Caução
                {
                    alertTitle = L["Valores das cauções não podem ser removidos"];
                    WarningMessage = L["Esclareça com Administrador da aplicação, p.f."];
                    AlertVisibility = true;
                    return;
                }

                WarningTitle = SelectedTransation.Renda ? L["TituloMarcaRendaComoNaoPaga"] : L["DeleteMsg"] + " " + L["TituloPagamentos"];
                DeleteConfirmVisibility = true;
                StateHasChanged();
            }

            // TODO - ao regularizar, texto da 'Nota' deveria passar a 'regularizado'
            if (args.CommandColumn.Type == CommandButtonType.None) // Acertar pagamento
            {
                // "Acertar" liquida o valor em falta. Numa renda já paga (Estado=1 e
                // ValorEmFalta=0) a operação não faz sentido e chegava a zerar o
                // ValorRecebido na base de dados.
                if (SelectedTransation.Estado != 2 && SelectedTransation.Estado != 3 ||
                    SelectedTransation.ValorEmFalta <= 0)
                {
                    alertTitle = L["TituloAcertarPagamento"];
                    WarningMessage = L["TituloAcertarSoEmDivida"];
                    AlertVisibility = true;
                    StateHasChanged();
                    return;
                }

                WarningMessage = L["Transação: {0} / {1} ", SelectedTransation.DataMovimento.ToShortDateString(), SelectedTransation.ValorEmFalta];
                StateHasChanged();
                SettlePaymentConfirmVisibility = true;
            }
        }

        public async Task OnEditPaymentClicked(RecebimentoVM payment)
        {
            transactionId = payment.Id;
            modulo = Modules.Recebimentos;
            SelectedTransation = await transactionsService.GetRecebimento_ById(transactionId);

            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                return;
            }

            OriginalSelectedTransaction = DirtyState.Snapshot(SelectedTransation)!;
            EditTransationDialogVisibility = true;
            EditCaption = L["Editar dados de pagamento"];
            RecordMode = OpcoesRegisto.Gravar;
        }

        public async Task OnDeletePaymentClicked(RecebimentoVM payment)
        {
            transactionId = payment.Id;
            modulo = Modules.Recebimentos;
            SelectedTransation = await transactionsService.GetRecebimento_ById(transactionId);

            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                return;
            }

            if (SelectedTransation.ID_TipoRecebimento == 13)
            {
                alertTitle = L["Valores das cauções não podem ser removidos"];
                WarningMessage = L["Esclareça com Administrador da aplicação, p.f."];
                AlertVisibility = true;
                return;
            }

            WarningsForDeletePayment();
        }

        public async Task OnSettlePaymentClicked(RecebimentoVM payment)
        {
            transactionId = payment.Id;
            modulo = Modules.Recebimentos;
            SelectedTransation = await transactionsService.GetRecebimento_ById(transactionId);

            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                return;
            }

            if (SelectedTransation.Estado != 2 && SelectedTransation.Estado != 3 ||
                SelectedTransation.ValorEmFalta <= 0)
            {
                alertTitle = L["TituloAcertarPagamento"];
                WarningMessage = L["TituloAcertarSoEmDivida"];
                AlertVisibility = true;
                return;
            }

            WarningMessage = L["Transação: {0} / {1} ", SelectedTransation.DataMovimento.ToShortDateString(), SelectedTransation.ValorEmFalta];
            SettlePaymentConfirmVisibility = true;
        }

        private void WarningsForDeletePayment()
        {
            WarningTitle = SelectedTransation.Renda
                ? L["TituloMarcaRendaComoNaoPaga"]
                : L["DeleteMsg"] + " " + L["TituloPagamentos"];
            DeleteCaption = $"{SelectedTransation.DataMovimento.ToString("MMMM-yyyy").ToTitleCase()} - {SelectedTransation.Inquilino}";
            DeleteConfirmVisibility = true;
            StateHasChanged();
        }

        protected async Task ConfirmDeleteYes()
        {
            if (SelectedTransation.FracaoAlienada)
            {
                ShowPaymentReadOnlyAlert();
                DeleteConfirmVisibility = false;
                return;
            }

            ToastTitle = $"{L["DeleteMsg"]} {L["TituloPagamentos"]}";
            var expenseDeleted = false;

            try
            {
                var deleteOk = await transactionsService!.DeleteRecebimento(transactionId);

                if (deleteOk == false)
                {
                    ToastCssClass = "e-toast-danger";
                    ToastContent = $"{L["lblExplanation"]}";
                }
                else
                {
                    expenseDeleted = true;
                    ToastCssClass = "e-toast-success";
                    ToastMessage = L["TituloOperacaoOk"];
                }

                DeleteConfirmVisibility = false;

                if (expenseDeleted)
                    await GetTransactions();

                StateHasChanged();

                await Task.Delay(200);
                await ToastObj!.ShowAsync();

            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Operation failed");

                expenseDeleted = false;
                ToastCssClass = "e-toast-danger";
                ToastContent = L["Transação não terminou com sucesso. Verifique (erro: {0})", MessageLocalizer.Localize(L, ex.Message)];
                await Task.Delay(200);
                await ToastObj!.ShowAsync();
            }
        }

        protected async Task SettlePayment()
        {
            // Estado: 1 => Pago, 2=> Pago parcialmente, 3=> Em atraso
            try
            {
                SettlePaymentConfirmVisibility = false;

                if (SelectedTransation.FracaoAlienada)
                {
                    ShowPaymentReadOnlyAlert();
                    return;
                }

                // Proteção adicional: nunca "acertar" uma renda já paga ou sem dívida.
                if (SelectedTransation.Estado != 2 && SelectedTransation.Estado != 3 ||
                    SelectedTransation.ValorEmFalta <= 0)
                {
                    return;
                }

                var paymentState = SelectedTransation.Estado;
                if (paymentState == 3) // renda em atraso
                {
                    ToastTitle = L["TituloPagamentoRendaEmAtraso"];
                }
                else //  parcialmente
                {
                    ToastTitle = L["TituloPagamentosEmDivida"];
                }

                var processOk = await transactionsService!.AcertaPagamentoRenda(transactionId, paymentState, SelectedTransation.ValorEmFalta);
                if (processOk == false)
                {
                    _logger?.LogError("Erro ao acertar pagamento. Verifique log, p.f");
                    ToastCssClass = "e-toast-danger";
                    ToastContent = L["Erro ao acertar pagamento. Verifique log, p.f."];
                }
                else
                {
                    ToastCssClass = "e-toast-success";
                    ToastMessage = L["TituloOperacaoOk"];
                }

                await GetTransactions();
                StateHasChanged();
                await Task.Delay(200);
                await ToastObj!.ShowAsync();

            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Operation failed");
            }
        }


        protected void CloseEditDialog()
        {
            ErrorVisibility = false;
            IsDirty = DirtyState.HasChanges(SelectedTransation, OriginalSelectedTransaction);

            if (!IsDirty)
                EditTransationDialogVisibility = false;
        }

        protected void IgnoreChangesAlert()
        {
            SelectedTransation = DirtyState.Snapshot(OriginalSelectedTransaction) ?? new RecebimentoVM();
            IsDirty = false;
            ErrorVisibility = false;
            EditTransationDialogVisibility = false;
        }

        protected void ContinueEdit()
        {
            IsDirty = false;
            EditTransationDialogVisibility = true;
        }

        protected async Task HideToast()
        {
            await ToastObj!.HideAsync();
        }
        public void Dispose()
        {
            ToastObj?.Dispose();
            SpinnerObj?.Dispose();
            gridObj?.Dispose();
        }
    }
}
