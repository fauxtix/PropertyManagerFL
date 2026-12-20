using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Relatorios;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Grids;

namespace PropertyManagerFL.UI.Pages.Relatorios;

public partial class RentRoll
{
    [Inject] protected IRelatoriosService Service { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected IJSRuntime JS { get; set; } = default!;
    [Inject] protected ILogger<RentRoll> Logger { get; set; } = default!;

    protected bool _loading = true;
    protected string? _errorMessage;
    protected List<RentRollVM> _rows = new();
    protected SfGrid<RentRollVM>? Grid;

    protected decimal TotalRenda => _rows.Sum(r => r.Renda);

    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        try
        {
            _rows = (await Service.GetRentRoll()).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the rent roll.");
            _errorMessage = MessageLocalizer.Localize(L, ex.Message);
        }
        finally
        {
            _loading = false;
        }
    }

    protected async Task ExportCsvAsync()
    {
        if (_rows.Count == 0) return;

        var sb = new StringBuilder();
        sb.Append(ReportExportHelper.BuildCsvLine(new[]
        {
            T("TituloFracao"), T("TituloImovel"), T("RentRollLocalizacao"), T("RentRollAndar"), T("RentRollLado"),
            T("TituloInquilino"), T("RentRollNIF"), T("RentRollContacto"), T("TituloRenda"), T("RentRollCaucao"),
            T("TituloDataInicio"), T("TituloDataFim"), T("RentRollEstadoPagamento"), T("RentRollUltimoAumento"), T("TituloNotas")
        }));
        sb.Append("\r\n");

        foreach (var row in _rows)
        {
            sb.Append(ReportExportHelper.BuildCsvLine(new[]
            {
                row.Fracao, row.Imovel, row.Localizacao, row.Andar, row.Lado,
                row.Inquilino, row.NIF, row.Contacto, ReportExportHelper.FormatDecimal(row.Renda),
                row.Caucao ? T("Sim") : T("Nao"), ReportExportHelper.FormatDate(row.DataInicio),
                ReportExportHelper.FormatDate(row.DataFim), row.EstadoPagamento,
                row.UltimoAumentoAno?.ToString() ?? string.Empty, row.Notas
            }));
            sb.Append("\r\n");
        }

        var module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/reportDownload.js");
        try
        {
            await module.InvokeVoidAsync(
                "downloadTextFile",
                $"rent_roll_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                "text/csv;charset=utf-8",
                ReportExportHelper.CsvHeaderWithBom(sb.ToString()));
        }
        finally
        {
            await module.DisposeAsync();
        }
    }

    protected async Task ExportExcelAsync()
    {
        if (Grid is not null)
            await Grid.ExportToExcelAsync();
    }

    protected async Task ExportPdfAsync()
    {
        if (Grid is not null)
            await Grid.ExportToPdfAsync();
    }

    private string T(string key) => L[key].Value;
}
