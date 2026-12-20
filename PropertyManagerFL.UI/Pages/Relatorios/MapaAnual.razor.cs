using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Relatorios;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Grids;

namespace PropertyManagerFL.UI.Pages.Relatorios;

public partial class MapaAnual
{
    [Inject] protected IRelatoriosService Service { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected IJSRuntime JS { get; set; } = default!;
    [Inject] protected ILogger<MapaAnual> Logger { get; set; } = default!;

    protected bool _loading = true;
    protected string? _errorMessage;
    protected int _ano = DateTime.Today.Year;
    protected MapaAnualResultadoVM? _data;
    protected SfGrid<MapaAnualRendimentoVM>? RendimentosGrid;
    protected SfGrid<MapaAnualDespesaVM>? DespesasGrid;

    protected IReadOnlyList<int> AvailableYears { get; } = Enumerable
        .Range(DateTime.Today.Year - 5, 7)
        .Reverse()
        .ToList();

    protected override async Task OnInitializedAsync()
    {
        await LoadAsync();
    }

    protected async Task LoadAsync()
    {
        _loading = true;
        _errorMessage = null;
        try
        {
            _data = await Service.GetMapaAnual(_ano);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the annual map.");
            _errorMessage = MessageLocalizer.Localize(L, ex.Message);
            _data = null;
        }
        finally
        {
            _loading = false;
        }
    }

    protected decimal GetTotalRendimentosMes(int mes) =>
        _data is not null && mes is >= 1 and <= 12 ? _data.TotaisRendimentosMes[mes - 1] : 0m;

    protected decimal GetTotalDespesasMes(int mes) =>
        _data is not null && mes is >= 1 and <= 12 ? _data.TotaisDespesasMes[mes - 1] : 0m;

    protected static string MonthLabel(int mes) => ReportExportHelper.MonthAbbreviation(mes);

    protected async Task ExportCsvAsync()
    {
        if (_data is null) return;

        var sb = new StringBuilder();
        var monthHeaders = Enumerable.Range(1, 12).Select(MonthLabel).ToList();

        sb.Append(ReportExportHelper.BuildCsvLine(new[] { T("TituloFracao"), T("TituloLocalidade") }.Concat(monthHeaders).Append(T("Total"))));
        sb.Append("\r\n");
        foreach (var row in _data.RendimentosPorFracao)
        {
            var fields = new List<string?>
            {
                row.Fracao,
                row.Localizacao
            };
            for (var mes = 1; mes <= 12; mes++)
                fields.Add(ReportExportHelper.FormatDecimal(row.GetMes(mes)));
            fields.Add(ReportExportHelper.FormatDecimal(row.Total));
            sb.Append(ReportExportHelper.BuildCsvLine(fields));
            sb.Append("\r\n");
        }

        sb.Append("\r\n");
        sb.Append(ReportExportHelper.BuildCsvLine(new[] { T("TituloCategoria") }.Concat(monthHeaders).Append(T("Total"))));
        sb.Append("\r\n");
        foreach (var row in _data.DespesasPorCategoria)
        {
            var fields = new List<string?> { row.Categoria };
            for (var mes = 1; mes <= 12; mes++)
                fields.Add(ReportExportHelper.FormatDecimal(row.GetMes(mes)));
            fields.Add(ReportExportHelper.FormatDecimal(row.Total));
            sb.Append(ReportExportHelper.BuildCsvLine(fields));
            sb.Append("\r\n");
        }

        sb.Append("\r\n");
        sb.Append(ReportExportHelper.BuildCsvLine(new[] { T("RelatoriosTotaisPorMes") }.Concat(monthHeaders).Append(T("Total"))));
        sb.Append("\r\n");
        var totRend = new List<string?> { T("RelatoriosRendimentos") };
        var totDesp = new List<string?> { T("RelatoriosDespesas") };
        for (var mes = 1; mes <= 12; mes++)
        {
            totRend.Add(ReportExportHelper.FormatDecimal(GetTotalRendimentosMes(mes)));
            totDesp.Add(ReportExportHelper.FormatDecimal(GetTotalDespesasMes(mes)));
        }
        totRend.Add(ReportExportHelper.FormatDecimal(_data.TotalRendimentos));
        totDesp.Add(ReportExportHelper.FormatDecimal(_data.TotalDespesas));
        sb.Append(ReportExportHelper.BuildCsvLine(totRend));
        sb.Append("\r\n");
        sb.Append(ReportExportHelper.BuildCsvLine(totDesp));
        sb.Append("\r\n");

        var module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/reportDownload.js");
        try
        {
            await module.InvokeVoidAsync(
                "downloadTextFile",
                $"mapa_anual_{_data.Ano}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                "text/csv;charset=utf-8",
                ReportExportHelper.CsvHeaderWithBom(sb.ToString()));
        }
        finally
        {
            await module.DisposeAsync();
        }
    }

    protected async Task ExportRendimentosExcelAsync()
    {
        if (RendimentosGrid is not null) await RendimentosGrid.ExportToExcelAsync();
    }

    protected async Task ExportRendimentosPdfAsync()
    {
        if (RendimentosGrid is not null) await RendimentosGrid.ExportToPdfAsync();
    }

    protected async Task ExportDespesasExcelAsync()
    {
        if (DespesasGrid is not null) await DespesasGrid.ExportToExcelAsync();
    }

    protected async Task ExportDespesasPdfAsync()
    {
        if (DespesasGrid is not null) await DespesasGrid.ExportToPdfAsync();
    }

    private string T(string key) => L[key].Value;
}
