using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using PropertyManagerFL.Application.Interfaces.Services.Reporting;
using PropertyManagerFL.Application.ViewModels.Contabilidade;
using PropertyManagerFL.UI.Services;
using Syncfusion.Blazor.Notifications;

namespace PropertyManagerFL.UI.Pages.Relatorios;

public partial class ExportacaoContabilidade
{
    [Inject] protected IContabilidadeExportService Service { get; set; } = default!;
    [Inject] protected IStringLocalizer<App> L { get; set; } = default!;
    [Inject] protected IJSRuntime JS { get; set; } = default!;
    [Inject] protected AuthenticationStateProvider AuthState { get; set; } = default!;
    [Inject] protected ILogger<ExportacaoContabilidade> Logger { get; set; } = default!;

    protected bool _loading = true;
    protected bool _busy;
    protected string? _loadError;
    protected SfToast? ToastObj;
    protected List<ExportacaoContabilPerfilVM> _perfis = new();
    protected List<OrigemMapeamentoVM> _options = new();
    protected List<ExportacaoContabilLoteVM> _lotes = new();
    protected List<MappingRow> _mappingRows = new();
    protected ExportacaoContabilPerfilVM _editPerfil = NewProfile();
    protected int _selectedPerfilId;
    protected bool _profileDirty;
    protected bool _deleteProfileConfirmVisible;
    protected bool _duplicateConfirmVisible;
    private string? _pendingExportFormat;
    protected ContabilidadeExportFiltro _filtro = new();
    protected ExportacaoContabilPreviewVM? _preview;

    protected string DeleteProfileMessage =>
        _perfis.FirstOrDefault(p => p.Id == _selectedPerfilId)?.Nome ?? _editPerfil.Nome;

    public sealed class MappingRow
    {
        public string OrigemTipo { get; set; } = string.Empty;
        public int OrigemId { get; set; }
        public string OrigemDescricao { get; set; } = string.Empty;
        public string? Contexto { get; set; }
        public string? ContaDestino { get; set; }
        public string? DescricaoDestino { get; set; }
    }

    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        try
        {
            var auth = await AuthState.GetAuthenticationStateAsync();
            _filtro.Utilizador = auth.User.Identity?.Name;

            var today = DateTime.Today;
            _filtro.DataInicio = new DateTime(today.Year, today.Month, 1);
            _filtro.DataFim = today;
            _filtro.IncluirRendas = true;
            _filtro.IncluirDespesas = true;

            _options = await Service.GetOpcoesMapeamento();
            _lotes = await Service.GetLotes(50);
            await LoadPerfisAsync();

            if (_perfis.Count > 0)
                SelectPerfil(_perfis[0].Id);
            else
                NewPerfil();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not load the accounting export page.");
            _loadError = MessageLocalizer.Localize(L, ex.Message);
        }
        finally
        {
            _loading = false;
        }
    }

    private static ExportacaoContabilPerfilVM NewProfile() => new()
    {
        Id = 0,
        Nome = string.Empty,
        Formato = ContabilidadeExportFormatos.Csv,
        Separador = ";",
        DecimalSeparador = ",",
        Codificacao = "utf-8",
        FormatoData = "dd/MM/yyyy"
    };

    protected async Task LoadPerfisAsync()
    {
        _perfis = await Service.GetPerfis();
    }

    protected void NewPerfil()
    {
        _selectedPerfilId = 0;
        _profileDirty = true;
        _editPerfil = NewProfile();
        BuildMappingRows(null);
        _preview = null;
    }

    protected void OnProfileEdited()
    {
        _profileDirty = true;
        _preview = null;
    }

    protected void OnFilterChanged()
    {
        _preview = null;
    }

    protected async Task OnPerfilSelectionChangedAsync()
    {
        if (_selectedPerfilId <= 0)
        {
            NewPerfil();
            return;
        }

        SelectPerfil(_selectedPerfilId);
        await Task.CompletedTask;
    }

    protected void SelectPerfil(int id)
    {
        var perfil = _perfis.FirstOrDefault(p => p.Id == id);
        if (perfil is null)
        {
            NewPerfil();
            return;
        }

        _selectedPerfilId = perfil.Id;
        _editPerfil = new ExportacaoContabilPerfilVM
        {
            Id = perfil.Id,
            Nome = perfil.Nome,
            Formato = perfil.Formato,
            Separador = perfil.Separador,
            DecimalSeparador = perfil.DecimalSeparador,
            Codificacao = perfil.Codificacao,
            FormatoData = perfil.FormatoData
        };
        _profileDirty = false;
        BuildMappingRows(perfil.Mapeamentos);
        _preview = null;
    }

    protected void BuildMappingRows(IEnumerable<ExportacaoContabilMapeamentoVM>? mappings)
    {
        var byKey = (mappings ?? Enumerable.Empty<ExportacaoContabilMapeamentoVM>())
            .GroupBy(m => (m.OrigemTipo, m.OrigemId))
            .ToDictionary(g => g.Key, g => g.First());

        _mappingRows = _options.Select(option =>
        {
            byKey.TryGetValue((option.OrigemTipo, option.OrigemId), out var mapping);
            return new MappingRow
            {
                OrigemTipo = option.OrigemTipo,
                OrigemId = option.OrigemId,
                OrigemDescricao = option.OrigemTipo == ContabilidadeExportOrigemTipos.Renda
                    ? L["ContabOrigemRenda"]
                    : option.Descricao,
                Contexto = option.Contexto,
                ContaDestino = mapping?.ContaDestino,
                DescricaoDestino = mapping?.DescricaoDestino
            };
        }).ToList();
    }

    protected string OriginTypeLabel(string origemTipo) => origemTipo switch
    {
        ContabilidadeExportOrigemTipos.Renda => L["ContabOrigemRenda"],
        ContabilidadeExportOrigemTipos.TipoRecebimento => L["ContabOrigemTipoRecebimento"],
        ContabilidadeExportOrigemTipos.CategoriaDespesa => L["ContabOrigemCategoriaDespesa"],
        ContabilidadeExportOrigemTipos.TipoDespesa => L["ContabOrigemTipoDespesa"],
        _ => origemTipo
    };

    protected async Task SavePerfilAsync()
    {
        if (string.IsNullOrWhiteSpace(_editPerfil.Nome))
        {
            await ShowToastAsync(L["ContabErroNomeObrigatorio"], false);
            return;
        }

        if (string.IsNullOrWhiteSpace(_editPerfil.Formato) ||
            string.IsNullOrWhiteSpace(_editPerfil.Separador) ||
            string.IsNullOrWhiteSpace(_editPerfil.DecimalSeparador) ||
            string.IsNullOrWhiteSpace(_editPerfil.Codificacao) ||
            string.IsNullOrWhiteSpace(_editPerfil.FormatoData))
        {
            await ShowToastAsync(L["ContabCamposObrigatorios"], false);
            return;
        }

        if (!ContabilidadeExportRules.IsValidFormato(_editPerfil.Formato))
        {
            await ShowToastAsync(L["ContabErroFormato"], false);
            return;
        }

        if (!ContabilidadeExportRules.IsValidSeparador(_editPerfil.Separador) ||
            !ContabilidadeExportRules.IsValidDecimalSeparador(_editPerfil.DecimalSeparador) ||
            _editPerfil.Separador == _editPerfil.DecimalSeparador)
        {
            await ShowToastAsync(L["ContabSeparadorInvalido"], false);
            return;
        }

        if (!ContabilidadeExportRules.IsValidCodificacao(_editPerfil.Codificacao))
        {
            await ShowToastAsync(L["ContabCodificacaoInvalida"], false);
            return;
        }

        if (!ContabilidadeExportRules.IsValidFormatoData(_editPerfil.FormatoData))
        {
            await ShowToastAsync(L["ContabFormatoDataInvalido"], false);
            return;
        }

        if (_mappingRows.Any(r => string.IsNullOrWhiteSpace(r.ContaDestino) && !string.IsNullOrWhiteSpace(r.DescricaoDestino)))
        {
            await ShowToastAsync(L["ContabErroContaObrigatoria"], false);
            return;
        }

        _busy = true;
        try
        {
            var perfil = new ExportacaoContabilPerfilVM
            {
                Id = _editPerfil.Id,
                Nome = _editPerfil.Nome,
                Formato = _editPerfil.Formato,
                Separador = _editPerfil.Separador,
                DecimalSeparador = _editPerfil.DecimalSeparador,
                Codificacao = _editPerfil.Codificacao,
                FormatoData = _editPerfil.FormatoData,
                Mapeamentos = _mappingRows
                    .Where(r => !string.IsNullOrWhiteSpace(r.ContaDestino))
                    .Select(r => new ExportacaoContabilMapeamentoVM
                    {
                        OrigemTipo = r.OrigemTipo,
                        OrigemId = r.OrigemId,
                        ContaDestino = r.ContaDestino!.Trim(),
                        DescricaoDestino = string.IsNullOrWhiteSpace(r.DescricaoDestino) ? null : r.DescricaoDestino.Trim()
                    })
                    .ToList()
            };

            var id = await Service.SavePerfil(perfil);
            await LoadPerfisAsync();
            if (_perfis.Any(p => p.Id == id))
            {
                _selectedPerfilId = id;
                SelectPerfil(id);
            }
            await ShowToastAsync(L["ContabPerfilGuardado"], true);
        }
        catch (Exception ex)
        {
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected void PromptDeletePerfil()
    {
        if (_selectedPerfilId <= 0) return;
        _deleteProfileConfirmVisible = true;
    }

    protected void CancelDeletePerfil()
    {
        _deleteProfileConfirmVisible = false;
    }

    protected async Task ConfirmDeletePerfilAsync()
    {
        _deleteProfileConfirmVisible = false;
        if (_selectedPerfilId <= 0) return;

        _busy = true;
        try
        {
            await Service.DeletePerfil(_selectedPerfilId);
            await LoadPerfisAsync();
            if (_perfis.Count > 0)
                SelectPerfil(_perfis[0].Id);
            else
                NewPerfil();
            await ShowToastAsync(L["ContabPerfilEliminado"], true);
        }
        catch (Exception ex)
        {
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected async Task PreviewAsync()
    {
        if (_selectedPerfilId <= 0 || _profileDirty)
        {
            await ShowToastAsync(L["ContabGuardarPerfilPrimeiro"], false);
            return;
        }
        if (_filtro.DataInicio == default || _filtro.DataFim == default)
        {
            await ShowToastAsync(L["ContabDataObrigatoria"], false);
            return;
        }
        if (_filtro.DataInicio.Date > _filtro.DataFim.Date)
        {
            await ShowToastAsync(L["ContabDataOrdem"], false);
            return;
        }
        if (!_filtro.IncluirRendas && !_filtro.IncluirDespesas)
        {
            await ShowToastAsync(L["ContabTipoObrigatorio"], false);
            return;
        }

        _busy = true;
        try
        {
            _filtro.PerfilId = _selectedPerfilId;
            _preview = await Service.PreviewAsync(_filtro);
        }
        catch (Exception ex)
        {
            _preview = null;
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected async Task ExportarAsync(string formato)
    {
        if (_profileDirty)
        {
            await ShowToastAsync(L["ContabGuardarPerfilPrimeiro"], false);
            return;
        }
        if (_preview is null || !_preview.PodeExportar)
            return;

        _busy = true;
        try
        {
            var existingLotes = await Service.GetLotes(50);
            _lotes = existingLotes;
            var alreadyExported = existingLotes.Any(l =>
                l.PerfilId == _selectedPerfilId &&
                l.DataInicio.Date == _filtro.DataInicio.Date &&
                l.DataFim.Date == _filtro.DataFim.Date &&
                l.IncluirRendas == _filtro.IncluirRendas &&
                l.IncluirDespesas == _filtro.IncluirDespesas);
            if (alreadyExported)
            {
                _pendingExportFormat = formato;
                _duplicateConfirmVisible = true;
                return;
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Could not check previous accounting exports.");
            await ShowToastAsync(ex.Message, false);
            return;
        }
        finally
        {
            _busy = false;
        }

        await ExportarCoreAsync(formato);
    }

    protected async Task ConfirmDuplicateExportAsync()
    {
        _duplicateConfirmVisible = false;
        var formato = _pendingExportFormat;
        _pendingExportFormat = null;
        if (formato is not null)
            await ExportarCoreAsync(formato);
    }

    protected void CancelDuplicateExport()
    {
        _duplicateConfirmVisible = false;
        _pendingExportFormat = null;
    }

    private async Task ExportarCoreAsync(string formato)
    {
        _busy = true;
        try
        {
            _filtro.PerfilId = _selectedPerfilId;
            _filtro.Formato = formato;
            var result = await Service.ExportarAsync(_filtro);
            if (!result.Sucesso || result.Conteudo is null)
            {
                await ShowToastAsync(result.Erro ?? L["ContabErroExportar"], false);
                return;
            }

            var module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/reportDownload.js");
            try
            {
                await module.InvokeVoidAsync(
                    "downloadBase64File",
                    result.FileName ?? "exportacao_contabil",
                    result.ContentType ?? "application/octet-stream",
                    Convert.ToBase64String(result.Conteudo));
            }
            finally
            {
                await module.DisposeAsync();
            }

            _lotes = await Service.GetLotes(50);
            await ShowToastAsync(L["ContabExportacaoConcluida"], true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Accounting export failed.");
            await ShowToastAsync(ex.Message, false);
        }
        finally
        {
            _busy = false;
        }
    }

    protected string PreviewBlockMessage()
    {
        if (_preview is null) return string.Empty;
        if (_preview.TotalLinhas == 0) return L["ContabSemMovimentos"];
        if (_preview.NaoMapeados.Count > 0) return L["ContabMensagemNaoMapeados"];
        if (!_preview.FechamentoOk) return L["ContabMensagemFechamento"];
        return MessageLocalizer.Localize(L, _preview.MensagemBloqueio ?? "ContabErroExportar");
    }

    private async Task ShowToastAsync(string message, bool success)
    {
        if (ToastObj is null || string.IsNullOrWhiteSpace(message)) return;
        message = MessageLocalizer.Localize(L, message);
        await ToastObj.ShowAsync(new ToastModel
        {
            Title = L["ContabTitulo"],
            Content = message,
            Timeout = 4000,
            CssClass = success ? "e-toast-success" : "e-toast-danger"
        });
    }
}
