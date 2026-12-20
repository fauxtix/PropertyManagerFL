using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Dashboard;
using PropertyManagerFL.UI.Services;

namespace PropertyManagerFL.UI.Components.Dashboard;

public partial class PortfolioOverview : ComponentBase, IDisposable
{
    [Inject] protected IRelatoriosService Service { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected ThemeStateService ThemeState { get; set; } = default!;
    [Inject] protected ILogger<PortfolioOverview> Logger { get; set; } = default!;

    [Parameter] public int Year { get; set; } = DateTime.Today.Year;

    protected bool _loading = true;
    protected string? _errorMessage;
    protected PortfolioDashboardVM? _data;
    protected List<FluxoChartRow> _chartData = new();
    private int _lastLoadedYear = -1;

    public sealed class FluxoChartRow
    {
        public string MesLabel { get; set; } = string.Empty;
        public decimal Recebido { get; set; }
        public decimal Despesas { get; set; }
    }

    private Syncfusion.Blazor.Theme ChartTheme => ThemeState.IsDark
        ? Syncfusion.Blazor.Theme.Bootstrap5Dark
        : Syncfusion.Blazor.Theme.Bootstrap5;

    protected override void OnInitialized()
    {
        ThemeState.Changed += OnThemeChanged;
    }

    private void OnThemeChanged() => StateHasChanged();

    protected override async Task OnParametersSetAsync()
    {
        if (_lastLoadedYear == Year && _data is not null)
            return;

        await LoadAsync();
    }

    protected async Task LoadAsync()
    {
        _loading = true;
        _errorMessage = null;
        try
        {
            _data = await Service.GetDashboard(Year);
            _chartData = _data.FluxoMensal.Select(f => new FluxoChartRow
            {
                MesLabel = ReportExportHelper.MonthAbbreviation(f.Mes),
                Recebido = f.Recebido,
                Despesas = f.Despesas
            }).ToList();
            _lastLoadedYear = Year;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the portfolio dashboard.");
            _errorMessage = MessageLocalizer.Localize(L, ex.Message);
            _data = null;
        }
        finally
        {
            _loading = false;
        }
    }

    protected string AgingLabel(int escalao) => escalao switch
    {
        0 => L["DashboardEscalao0a30"],
        1 => L["DashboardEscalao31a60"],
        2 => L["DashboardEscalao61a90"],
        _ => L["DashboardEscalaoMais90"]
    };

    public void Dispose()
    {
        ThemeState.Changed -= OnThemeChanged;
    }
}
