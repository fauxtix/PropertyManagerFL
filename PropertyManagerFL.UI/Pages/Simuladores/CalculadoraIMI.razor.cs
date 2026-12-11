using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.ViewModels;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.LookupTables;
using Syncfusion.Blazor.DropDowns;

namespace PropertyManagerFL.UI.Pages.Simuladores;
public partial class CalculadoraIMI
{

    /*
    * Se o valor do IMI for igual ou inferior a 100 euros, tem de ser pago na totalidade, em maio.
    * Caso o valor do imposto seja superior a 100 euros e inferior a 500 euros, o pagamento � efetuado em duas presta��es, em maio e novembro.
    * A partir de 500 euros, o valor de IMI � pago em tr�s presta��es, em maio, agosto e novembro.
    */

    [Inject] public IImovelService ImoveisService { get; set; } = default!;
    [Inject] public IFracaoService FracoesService { get; set; } = default!;
    [Inject] public IDistritosConcelhosService DistritosConcelhosService { get; set; } = default!;
    [Inject] public IStringLocalizer<App> L { get; set; } = default!;
    [Inject] public NavigationManager navigation { get; set; } = default!;


    protected IEnumerable<LookupTableVM>? PropertiesLookup { get; set; }
    protected List<LookupTableVM>? UnitsLookup { get; set; } = new();
    protected List<FracaoVM>? Units { get; set; } = new();

    protected IEnumerable<LookupTableVM>? Distritos { get; set; }
    protected IEnumerable<DistritoConcelho>? Concelhos { get; set; }
    protected bool distritoSelected;
    protected int idxDistrito;
    protected int idxConcelho;
    protected int idxTipoImovel;
    protected decimal coeficiente;
    protected string coeficienteCaption = string.Empty;
    protected decimal valorPatrimonio;
    protected decimal valorIMI;
    protected decimal valorPrestacaoIMI;
    protected List<string> listaCaptionsPrestacoes = new();

    protected bool generalUse = false;
    protected int idxProperty;
    protected int idxUnit;
    protected bool ShowUnitsCombo;
    protected bool HideResults = true;
    protected string? coefCaption;

    protected SfDropDownList<int, LookupTableVM>? ddlUnits;

    protected int pagamentosFracionados = 1;

    protected bool HasProperties => PropertiesLookup?.Any() == true;
    protected bool CanCalculate => string.IsNullOrEmpty(CalculateRequirementMessage);

    protected string CalculateRequirementMessage =>
        !HasProperties ? L["CalculadoraSemImoveis"]
        : idxProperty == 0 ? L["CalculadoraSelecioneImovelEFracao"]
        : UnitsLookup?.Any() != true ? L["CalculadoraSemFracoes"]
        : idxUnit == 0 ? L["CalculadoraSelecioneImovelEFracao"]
        : valorPatrimonio <= 0 || coeficiente <= 0 ? L["CalculadoraDadosInsuficientes"]
        : string.Empty;

    protected bool ShowCalculateButton => CanCalculate;
    protected bool ResultVisibility = false;
    protected string? DescricaoImovel = "";
    protected string? DescricaoFracao = "";

    protected List<LookupTableVM> TiposImovel { get; set; } = new List<LookupTableVM>()
{
    new LookupTableVM{Id = 1, Descricao = "Urbano"},
    new LookupTableVM{Id = 2, Descricao = "Rústico"}
};
    protected override async Task OnInitializedAsync()
    {
        coeficienteCaption = string.Empty;
        idxTipoImovel = 1;
        coeficiente = 0;
        valorIMI = 0;
        distritoSelected = false;
        Distritos = (await DistritosConcelhosService!.GetDistritos() ?? Enumerable.Empty<LookupTableVM>()).ToList();
        Concelhos = (await DistritosConcelhosService.GetConcelhos() ?? Enumerable.Empty<DistritoConcelho>()).ToList();
        PropertiesLookup = await ImoveisService!.GetPropertiesAsLookupTables() ?? Enumerable.Empty<LookupTableVM>();
    }

    protected async void OnChangeDistrito(ChangeEventArgs<int, LookupTableVM> args)
    {
        idxDistrito = args.Value;
        distritoSelected = true;

        // ao escolher distrito, devolve concelhos pertencentes a este; permite visualiza��o da respetiva combo (distritoSelected = true)
        Concelhos = (await DistritosConcelhosService!.GetConcelhosByDistrito(idxDistrito)).ToList();
        StateHasChanged();
    }
    protected void OnChangeConcelho(ChangeEventArgs<int, DistritoConcelho> args)
    {
        if (args.Value == 0) return;

        idxConcelho = args.Value;
        // ao escolher concelho, determina qual o coeficiente aplic�vel ao mesmo
        coeficiente = args.ItemData.Coeficiente;

        // valor em % para apresentar ao utilizador
        coeficienteCaption = Math.Round(args.ItemData.Coeficiente * 100, 2).ToString();

        StateHasChanged();
    }
    protected void OnChangeTipoImovel(ChangeEventArgs<int, LookupTableVM> args)
    {
        idxTipoImovel = args.Value;
        StateHasChanged();
    }

    protected async Task OnChangeProperty(ChangeEventArgs<int, LookupTableVM> args)
    {
        idxProperty = args.Value;
        idxUnit = 0;
        ShowUnitsCombo = false;
        HideResults = true;
        ResultVisibility = false;
        valorPatrimonio = 0;
        valorIMI = 0;
        valorPrestacaoIMI = 0;
        DescricaoImovel = "";
        DescricaoFracao = "";

        UnitsLookup = new();
        Units = new();

        if (idxProperty == 0) return;

        var property = await ImoveisService.GetImovel_ById(idxProperty);
        var freguesia = property?.FreguesiaImovel;
        if (freguesia is not null)
        {
            var concelhos = await DistritosConcelhosService.GetConcelhos();
            Tuple<int, int, decimal>? codes = concelhos
                .Where(p => p.Descricao == freguesia)
                .Select(c => new { c.IdDistrito, c.Id, c.Coeficiente })
                .AsEnumerable()
                .Select(c => new Tuple<int, int, decimal>(c.IdDistrito, c.Id, c.Coeficiente))
                .SingleOrDefault();

            if (codes?.Item1 > 0 && codes?.Item2 > 0)
            {
                idxDistrito = codes.Item1;
                idxConcelho = codes.Item2;
                coeficiente = codes.Item3;
                coeficienteCaption = Math.Round(coeficiente * 100, 2).ToString();

            }
            else
            {
                idxDistrito = 0;
                idxConcelho = 0;
                coeficiente = 0;
                coeficienteCaption = string.Empty;
            }
        }

        if (ddlUnits is not null)
        {
            await ddlUnits.ClearAsync();
        }

        Units = (await FracoesService!.GetFracoes_Imovel(idxProperty))
            .Where(u => !u.IsAlienada)
            .ToList();
        foreach (var unit in Units)
        {
            UnitsLookup!.Add(
                 new LookupTableVM { Id = unit.Id, Descricao = unit.Descricao });
        }

        // ap�s escolha do im�vel, e filtragem das fra��es pertencentes ao mesmo, disponibiliza combo das fra��es
        ShowUnitsCombo = true;
        StateHasChanged();
    }
    protected async Task OnChangeUnit(ChangeEventArgs<int, LookupTableVM> args)
    {
        idxUnit = args.Value;
        if (idxUnit < 1)
        {
            idxUnit = 0;
            valorPatrimonio = 0;
            return;
        }

        var unit = await FracoesService!.GetFracao_ById(idxUnit);
        // ao escolher uma fra��o, guarda valor tribut�vel
        valorPatrimonio = unit.ValorUltAvaliacao;

        DescricaoImovel = unit.DescricaoImovel;
        DescricaoFracao = unit.Descricao;
    }

    protected async Task Clear()
    {
        idxProperty = 0;
        idxUnit = 0;
        idxDistrito = 0;
        idxConcelho = 0;
        coeficiente = 0;
        coeficienteCaption = string.Empty;
        idxTipoImovel = 1;
        ShowUnitsCombo = false;
        HideResults = true;
        ResultVisibility = false;
        valorPatrimonio = 0;
        valorIMI = 0;
        valorPrestacaoIMI = 0;
        DescricaoImovel = "";
        DescricaoFracao = "";
        UnitsLookup = new();
        Units = new();
        if (ddlUnits is not null)
        {
            await ddlUnits.ClearAsync();
        }
    }

    protected void Calculate()
    {
        if (!CanCalculate) return;

        listaCaptionsPrestacoes.Clear();
        coefCaption = $"{coeficiente:F2}%";
        valorIMI = Math.Round(valorPatrimonio * (decimal)coeficiente, 2);
        switch (valorIMI)
        {
            case decimal valor when valor <= 100:
                pagamentosFracionados = 1;
                listaCaptionsPrestacoes = new List<string>
            {
                L["Maio"]
            };
                break;
            case decimal valor when valor < 500:
                pagamentosFracionados = 2;
                listaCaptionsPrestacoes = new List<string>
            {
                L["Maio"], L["Novembro"]
            };
                break;
            case decimal valor when valor >= 500:
                pagamentosFracionados = 3;
                listaCaptionsPrestacoes = new List<string>
            {
                L["Maio"], L["Agosto"], L["Setembro"]
            };
                break;
        }

        valorPrestacaoIMI = valorIMI / pagamentosFracionados;
        ResultVisibility = true;
        // HideResults = false;
    }

    protected void GoBack()
    {
        navigation?.NavigateTo("/");
    }

    protected class IMIResults
    {
        public decimal ValPatrimonio { get; set; }
        public string? Descricao { get; set; }
        public double Coeficiente { get; set; }
        public decimal ValorPagar { get; set; }
    }

}