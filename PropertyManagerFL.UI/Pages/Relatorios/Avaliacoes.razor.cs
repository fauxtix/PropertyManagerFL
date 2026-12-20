using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.Relatorios;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Notifications;

namespace PropertyManagerFL.UI.Pages.Relatorios;

public partial class Avaliacoes
{
    [Inject] protected IRelatoriosService Service { get; set; } = default!;
    [Inject] protected IFracaoService FracoesService { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected IJSRuntime JS { get; set; } = default!;
    [Inject] protected ILogger<Avaliacoes> Logger { get; set; } = default!;

    protected bool _loading = true;
    protected bool _busy;
    protected string? _loadError;
    protected SfToast? ToastObj;
    protected List<FracaoAvaliacaoVM> _rows = new();
    protected List<FracaoVM> _fracoes = new();
    protected int _filterIdFracao;
    protected bool _editing;
    protected FracaoAvaliacaoInputVM _editModel = new();
    protected SfGrid<FracaoAvaliacaoVM>? Grid;
    protected bool _deleteConfirmVisible;
    protected FracaoAvaliacaoVM? _deleteCandidate;
    private int _originalFracaoId;

    protected string DeleteConfirmMessage => _deleteCandidate is null
        ? string.Empty
        : $"{_deleteCandidate.Fracao} — {_deleteCandidate.DataAvaliacao:dd/MM/yyyy}";

    protected IEnumerable<FracaoVM> ActiveFracoes =>
        _fracoes.Where(f => f.Ativa && !f.IsAlienada);

    /// <summary>
    /// New valuations only accept active fractions still in the portfolio. When editing a
    /// historical valuation whose fraction is now inactive/alienated, that fraction is kept
    /// as an option so the record can still be corrected.
    /// </summary>
    protected IEnumerable<FracaoVM> FormFracoes
    {
        get
        {
            var list = ActiveFracoes.ToList();
            if (_editModel.Id > 0)
            {
                var current = _fracoes.FirstOrDefault(f => f.Id == _editModel.ID_Fracao);
                if (current is not null && (!current.Ativa || current.IsAlienada) && list.All(f => f.Id != current.Id))
                    list.Insert(0, current);
            }
            return list;
        }
    }

    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        try
        {
            _fracoes = (await FracoesService.GetAll()).OrderBy(f => f.DescricaoImovel).ThenBy(f => f.Descricao).ToList();
            _rows = (await Service.GetAvaliacoes()).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the valuations page.");
            _loadError = MessageLocalizer.Localize(L, ex.Message);
        }
        finally
        {
            _loading = false;
        }
    }

    protected async Task LoadAvaliacoesAsync()
    {
        _loadError = null;
        try
        {
            _rows = (await Service.GetAvaliacoes(_filterIdFracao > 0 ? _filterIdFracao : null)).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load valuations.");
            await ShowToastAsync(ex.Message, false);
        }
    }

    protected void NewAvaliacao()
    {
        _editing = true;
        _originalFracaoId = 0;
        var selectedFilter = _fracoes.FirstOrDefault(f => f.Id == _filterIdFracao);
        _editModel = new FracaoAvaliacaoInputVM
        {
            Id = 0,
            ID_Fracao = selectedFilter is not null && selectedFilter.Ativa && !selectedFilter.IsAlienada
                ? selectedFilter.Id
                : 0,
            DataAvaliacao = DateTime.Today,
            Valor = 0,
            Avaliador = null,
            Notas = null
        };
    }

    protected void EditAvaliacao(FracaoAvaliacaoVM row)
    {
        _editing = true;
        _originalFracaoId = row.ID_Fracao;
        _editModel = new FracaoAvaliacaoInputVM
        {
            Id = row.Id,
            ID_Fracao = row.ID_Fracao,
            DataAvaliacao = row.DataAvaliacao,
            Valor = row.Valor,
            Avaliador = row.Avaliador,
            Notas = row.Notas
        };
    }

    protected void CancelEdit()
    {
        _editing = false;
        _originalFracaoId = 0;
    }

    protected async Task SaveAsync()
    {
        if (_editModel.ID_Fracao <= 0)
        {
            await ShowToastAsync(L["AvaliacoesErroFracao"], false);
            return;
        }
        var selectedFracao = _fracoes.FirstOrDefault(f => f.Id == _editModel.ID_Fracao);
        if (selectedFracao is null)
        {
            await ShowToastAsync(L["AvaliacoesErroFracao"], false);
            return;
        }
        if (!selectedFracao.Ativa || selectedFracao.IsAlienada)
        {
            var keepingOriginal = _editModel.Id > 0 && selectedFracao.Id == _originalFracaoId;
            if (!keepingOriginal)
            {
                await ShowToastAsync(L["AvaliacoesErroFracaoEstado"], false);
                return;
            }
        }
        if (_editModel.DataAvaliacao == default)
        {
            await ShowToastAsync(L["AvaliacoesErroData"], false);
            return;
        }
        if (_editModel.Valor <= 0)
        {
            await ShowToastAsync(L["AvaliacoesErroValor"], false);
            return;
        }

        _busy = true;
        try
        {
            if (_editModel.Id > 0)
                await Service.UpdateAvaliacao(_editModel.Id, _editModel);
            else
                await Service.InsertAvaliacao(_editModel);

            _editing = false;
            await LoadAvaliacoesAsync();
            await ShowToastAsync(L["AvaliacoesGuardada"], true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not save valuation.");
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected void PromptDelete(FracaoAvaliacaoVM row)
    {
        _deleteCandidate = row;
        _deleteConfirmVisible = true;
    }

    protected void CancelDelete()
    {
        _deleteConfirmVisible = false;
        _deleteCandidate = null;
    }

    protected async Task ConfirmDeleteAsync()
    {
        var row = _deleteCandidate;
        _deleteConfirmVisible = false;
        _deleteCandidate = null;
        if (row is null) return;

        _busy = true;
        try
        {
            await Service.DeleteAvaliacao(row.Id);
            await LoadAvaliacoesAsync();
            await ShowToastAsync(L["AvaliacoesEliminada"], true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not delete valuation.");
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected async Task ExportCsvAsync()
    {
        if (_rows.Count == 0) return;

        var sb = new StringBuilder();
        sb.Append(ReportExportHelper.BuildCsvLine(new[]
        {
            T("AvaliacoesData"), T("TituloFracao"), T("TituloImovel"), T("AvaliacoesValor"),
            T("AvaliacoesAvaliador"), T("TituloNotas"), T("AvaliacoesRegistadoEm")
        }));
        sb.Append("\r\n");
        foreach (var row in _rows)
        {
            sb.Append(ReportExportHelper.BuildCsvLine(new[]
            {
                ReportExportHelper.FormatDate(row.DataAvaliacao), row.Fracao, row.Imovel,
                ReportExportHelper.FormatDecimal(row.Valor), row.Avaliador, row.Notas,
                row.RegistadoEm == default ? string.Empty : row.RegistadoEm.ToString("dd/MM/yyyy HH:mm")
            }));
            sb.Append("\r\n");
        }

        var module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/reportDownload.js");
        try
        {
            await module.InvokeVoidAsync(
                "downloadTextFile",
                $"avaliacoes_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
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
        if (Grid is not null) await Grid.ExportToExcelAsync();
    }

    protected async Task ExportPdfAsync()
    {
        if (Grid is not null) await Grid.ExportToPdfAsync();
    }

    protected string FracaoLabel(FracaoVM fracao)
    {
        var baseLabel = string.IsNullOrWhiteSpace(fracao.DescricaoImovel)
            ? fracao.Descricao ?? $"#{fracao.Id}"
            : $"{fracao.Descricao} — {fracao.DescricaoImovel}";

        if (fracao.IsAlienada)
            return $"{baseLabel} ({L["AvaliacoesEstadoAlienada"]})";
        if (!fracao.Ativa)
            return $"{baseLabel} ({L["AvaliacoesEstadoInativa"]})";
        return baseLabel;
    }

    private async Task ShowToastAsync(string message, bool success)
    {
        if (ToastObj is null || string.IsNullOrWhiteSpace(message)) return;
        await ToastObj.ShowAsync(new ToastModel
        {
            Title = L["RelatoriosAvaliacoes"],
            Content = MessageLocalizer.Localize(L, message),
            Timeout = 4000,
            CssClass = success ? "e-toast-success" : "e-toast-danger"
        });
    }

    private string T(string key) => L[key].Value;
}
