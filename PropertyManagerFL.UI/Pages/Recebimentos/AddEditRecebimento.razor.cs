using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.ViewModels.LookupTables;
using PropertyManagerFL.Application.ViewModels.Recebimentos;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Calendars;

namespace PropertyManagerFL.UI.Pages.Recebimentos;
public partial class AddEditRecebimento
{

    [Inject] public IArrendamentoService ArrendamentosService { get; set; } = default!;
    [Inject] public IFracaoService FracoesService { get; set; } = default!;
    [Inject] public ILookupTableService LookupTablesService { get; set; } = default!;
    [Inject] IRecebimentoService RecebimentosService { get; set; } = default!;
    [Inject] IStringLocalizer<App> L { get; set; } = default!;

    public IEnumerable<LookupTableVM>? TiposRecebimento { get; set; }
    public IEnumerable<LookupTableVM>? Fracoes { get; set; }

    [Parameter] public RecebimentoVM? SelectedRecord { get; set; }
    [Parameter] public bool EditMode { get; set; }
    [Parameter] public string? HeaderCaption { get; set; }

    protected int idxTipoRecebimento;
    protected int idxFracao;

    protected decimal ValorRenda { get; set; }
    protected decimal ValorEmFalta { get; set; }
    protected bool PagamentoRenda { get; set; }

    protected int idTipoRecebimento;
    protected int idFracao;
    protected int idInquilino;
    protected string nomeInquilino = "";
    protected string valorRenda = "";
    protected DateTime ultimoPagamentoRenda = DateTime.MinValue;
    protected bool EnableValue;
    protected bool HideTenantName;
    protected bool HideComboTipoRecebimento = true;

    protected decimal MaxValueAllowed { get; set; }
    protected decimal ValueReceived { get; set; }

    protected DateTime transactionDate { get; set; } = DateTime.Now;

    // TODO mostrar valor em d�vida, ap�s selecionar fra��o
    protected decimal UnitDueValue { get; set; } = 0;
    protected bool DueRentsSelected = false;

    protected bool ErrorVisibility { get; set; } = false;
    protected List<string> ValidationsMessages = new();

    protected bool AlertVisibility { get; set; } = false;
    protected string? alertTitle = "";

    protected bool WarningVisibility { get; set; }
    protected string? WarningMessage { get; set; }


    protected Dictionary<string, object> NotesAttribute = new Dictionary<string, object>()
{
        {"rows", "3" }
};

    protected override void OnInitialized()
    {
        idFracao = SelectedRecord!.ID_Propriedade;
        EnableValue = false;
        HideTenantName = true;
        PagamentoRenda = true;
        ValorRenda = 0;
        ValorEmFalta = 0;
    }
    protected override async Task OnParametersSetAsync()
    {
        PagamentoRenda = SelectedRecord!.Renda;

        if (EditMode)
        {
            ValorRenda = SelectedRecord!.ValorRecebido;
            ValorEmFalta = SelectedRecord.ValorEmFalta;
            ultimoPagamentoRenda = await ArrendamentosService!.GetLastPaymentDate(SelectedRecord.ID_Propriedade);
            ValueReceived = SelectedRecord!.ValorRecebido;
        }

        if (PagamentoRenda)
        {
            HideComboTipoRecebimento = true;
            idxTipoRecebimento = 99;
        }
        else
        {
            idxTipoRecebimento = SelectedRecord!.ID_TipoRecebimento;
            HideComboTipoRecebimento = false;
        }

        idxFracao = SelectedRecord!.ID_Propriedade;
        TiposRecebimento = (await LookupTablesService!.GetLookupTableData("TipoRecebimento")).ToList();

        Fracoes = (await FracoesService.GetFracoes_Disponiveis()).ToList();
    }

    protected async Task onChangeTipoRecebimento(Syncfusion.Blazor.DropDowns.ChangeEventArgs<int, LookupTableVM> args)
    {
        idxTipoRecebimento = args.Value;
        if (idxTipoRecebimento == 1) // pagamento parcial
        {
            DueRentsSelected = true;
            Fracoes = (await FracoesService!.GetFracoes_WithDuePayments()).ToList(); // 11/04/2023
        }
        else
        {
            Fracoes = (await FracoesService.GetFracoes_Disponiveis()).ToList();
        }

        SelectedRecord!.ID_TipoRecebimento = idxTipoRecebimento;

        // Ao mudar o tipo, a lista de frações é reposta; se a fração já selecionada
        // deixou de existir na nova lista, limpa seleção/valor. Se ainda existe,
        // recarrega para garantir que o campo "Valor recebido" fica habilitado
        // (o ValueChange da fração pode não disparar em todos os cenários).
        if (idxFracao > 0 && Fracoes?.Any(f => f.Id == idxFracao) == true)
        {
            await LoadFracaoAsync(idxFracao);
        }
        else if (idxFracao > 0)
        {
            idxFracao = 0;
            SelectedRecord.ID_Propriedade = 0;
            SelectedRecord.ID_Inquilino = 0;
            EnableValue = false;
            HideTenantName = true;
            nomeInquilino = string.Empty;
            ValorRenda = 0;
        }

        StateHasChanged();
    }

    protected async Task onChangeFracao(Syncfusion.Blazor.DropDowns.ChangeEventArgs<int, LookupTableVM> args)
    {
        await LoadFracaoAsync(args.Value);
    }

    protected async Task LoadFracaoAsync(int fracaoId)
    {
        try
        {
            idxFracao = fracaoId;
            SelectedRecord!.ID_Propriedade = idxFracao;

            if (idxFracao <= 0)
            {
                EnableValue = false;
                HideTenantName = true;
                return;
            }

            var unit = await FracoesService.GetFracao_ById(idxFracao);
            if (unit is null)
            {
                EnableValue = false;
                HideTenantName = true;
                WarningMessage = L["TituloFracao"] + ": " + L["TituloSemDadosParaMostrar"];
                WarningVisibility = true;
                return;
            }

            if (PagamentoRenda)
            {
                ValorRenda = unit.ValorRenda;
                ultimoPagamentoRenda = await ArrendamentosService.GetLastPaymentDate(idxFracao);
            }
            else
            {
                ValorRenda = unit.ValorRenda;
                ultimoPagamentoRenda = await ArrendamentosService.GetLastPaymentDate(idxFracao);
            }

            idInquilino = await ArrendamentosService.GetIdInquilino_ByUnitId(idxFracao);
            if (idInquilino <= 0)
            {
                EnableValue = false;
                HideTenantName = true;
                WarningMessage = L["MSG_ApiError"];
                WarningVisibility = true;
                return;
            }

            MaxValueAllowed = await RecebimentosService.GetMaxValueAllowed_ManualInput(idInquilino);
            if (MaxValueAllowed == -1) // no debts, max value can be set for no higher than 3x the value of the fee (rent value)
            {
                MaxValueAllowed = ValorRenda * 3;
            }

            nomeInquilino = await ArrendamentosService.GetNomeInquilino(idInquilino);
            nomeInquilino = nomeInquilino?.Replace("\"", "") ?? string.Empty;
            SelectedRecord.ID_Inquilino = idInquilino;
            SelectedRecord.ValorRecebido = ValorRenda;

            EnableValue = true;
            HideTenantName = false;
        }
        catch (Exception ex)
        {
            EnableValue = false;
            HideTenantName = true;
            WarningMessage = MessageLocalizer.Localize(L, ex.Message);
            WarningVisibility = true;
        }
        finally
        {
            StateHasChanged();
        }
    }

    protected void OnDateChange(ChangedEventArgs<DateTime> args)
    {
        SelectedRecord!.DataMovimento = args.Value;
        StateHasChanged();
    }

    protected void onAmountChanged(Syncfusion.Blazor.Inputs.ChangeEventArgs<decimal> args)
    {
        var inputAmount = args.Value;
        if (inputAmount > MaxValueAllowed && PagamentoRenda) // TODO n�o faz sentido  esta valida��o; este form n�o permitir� cria��o de pagamento de rendas
        {
            AlertVisibility = true;
            WarningMessage = $"{L["TituloValorMaximoPermitido"]} {MaxValueAllowed} {L["TituloUltrapassado"]}. {L["TituloVerificar"]}";

            alertTitle = L["TituloPagamentosOutrosPagamentos"];
            StateHasChanged();
            return;
        }

        if (PagamentoRenda)
        {
            var inDebt = ValorRenda - inputAmount;
            SelectedRecord!.ValorEmFalta = inDebt;
        }
        else
        {
            SelectedRecord!.ValorEmFalta = 0;
        }

        StateHasChanged();
    }

    private void OnChangeRent(Syncfusion.Blazor.Buttons.ChangeEventArgs<bool> args)
    {
        PagamentoRenda = args.Checked == true;
        HideComboTipoRecebimento = PagamentoRenda;
        SelectedRecord!.Renda = PagamentoRenda;
    }
}