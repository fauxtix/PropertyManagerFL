using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.ViewModels.AppSettings;
using PropertyManagerFL.UI.DirtyTracking;
using Syncfusion.Blazor.Buttons;
using Syncfusion.Blazor.Notifications;

namespace PropertyManagerFL.UI.Pages.Admin;
public partial class AppSettings
{
    [Inject] public IStringLocalizer<App> L { get; set; } = default!;
    [Inject] public ILogger<App> logger { get; set; } = default!;
    [Inject] public IAppSettingsService AppSettingsService { get; set; } = default!;
    [Inject] public NavigationManager NavigationManager { get; set; } = default!;

    private ApplicationSettingsVM? settings;
    private ApplicationSettingsVM? originalSettings;
    private bool IsDirty;
    private string? pendingNode;
    private string? culture;
    private string selectedCulture = Thread.CurrentThread.CurrentCulture.Name;

    protected SfToast? ToastObj { get; set; }
    protected string? ToastTitle;
    protected string? ToastMessage;
    protected string? ToastCss;
    protected string? ToastIcon;

    private bool InitializationMessageVisibility = false;
    private string InitializationMessage = string.Empty;

    private List<SettingsGroup> SettingsGroups { get; set; } = new();
    private string SelectedNode { get; set; } = "geral";
    private readonly HashSet<string> ExpandedGroups = new() { "configuracao" };

    private string SelectedLeafTitle =>
        SettingsGroups.SelectMany(group => group.Leaves)
                      .FirstOrDefault(leaf => leaf.Id == SelectedNode)?.ResxKey ?? string.Empty;

    private bool HasEditableSettings => SelectedNode is "geral" or "email";

    protected override async Task OnInitializedAsync()
    {
        ToastTitle = "";
        ToastMessage = "";
        ToastCss = "";
        ToastIcon = "";

        try
        {
            settings = await AppSettingsService!.GetSettingsAsync();
        }
        catch
        {
            settings = new();
        }

        if (!string.IsNullOrWhiteSpace(settings.DefaultLanguage))
        {
            selectedCulture = settings.DefaultLanguage;
        }

        originalSettings = DirtyState.Snapshot(settings);

        SettingsGroups = new List<SettingsGroup>
        {
            new("configuracao", "TituloDefinicoes", "fa-cog", new List<SettingsLeaf>
            {
                new("geral", "Configuração geral", "fa-sliders"),
                new("proprietario", "TituloMenuProprietario", "fa-user"),
                new("modelos", "TituloModelosMenu", "fa-file-lines")
            }),
            new("coeficientes", "Gestão de coeficientes", "fa-calculator", new List<SettingsLeaf>
            {
                new("coeficientes-rendas", "Coeficientes de atualização de rendas", "fa-line-chart"),
                new("coeficientes-imi", "Coeficientes de IMI", "fa-percent")
            }),
            new("manutencao", "lblManutencao", "fa-wrench", new List<SettingsLeaf>
            {
                new("tabelas-apoio", "menu-admin-lookup-tables", "fa-table"),
                new("inicializar-tabelas", "Inicializar tabelas", "fa-refresh")
            }),
            new("integracoes", "Integrações", "fa-plug", new List<SettingsLeaf>
            {
                new("email", "E-Mail", "fa-envelope")
            })
        };
    }

    private void ToggleGroup(string id)
    {
        if (!ExpandedGroups.Remove(id))
        {
            ExpandedGroups.Add(id);
        }
    }

    private bool CheckSettingsDirty()
    {
        return DirtyState.HasChanges(settings, originalSettings);
    }

    private void SelectNode(string id)
    {
        if (CheckSettingsDirty())
        {
            pendingNode = id;
            IsDirty = true;
            StateHasChanged();
            return;
        }

        SelectedNode = id;
    }

    private void ContinueEditSettings()
    {
        IsDirty = false;
        pendingNode = null;
        StateHasChanged();
    }

    private void DiscardSettingsChanges()
    {
        settings = DirtyState.Snapshot(originalSettings) ?? new();
        selectedCulture = settings.DefaultLanguage ?? selectedCulture;
        IsDirty = false;

        if (!string.IsNullOrEmpty(pendingNode))
            SelectedNode = pendingNode;

        pendingNode = null;
        StateHasChanged();
    }

    private async Task SaveCurrentSettings()
    {
        if (SelectedNode == "email")
        {
            await UpdateSettings();
        }
        else if (SelectedNode == "geral")
        {
            await UpdateOtherSettings();
        }
    }

    private async Task UpdateSettings()
    {
        ToastTitle = L["E-Mail"];

        try
        {
            await AppSettingsService.UpdateSettingsAsync(settings!);
            originalSettings = DirtyState.Snapshot(settings);
            ToastCss = "e-toast-success";
            ToastMessage = $"{L["SuccessUpdate"]}";
            ToastIcon = "fas fa-check";
            await ShowToastMessage();
        }
        catch (Exception ex)
        {
            ToastCss = "e-toast-danger";
            ToastMessage = $"{L["MSG_ApiError"]}";
            ToastIcon = "fas fa-times";
            await ShowToastMessage();
            logger?.LogError(ex.Message);
        }
    }

    private async Task UpdateOtherSettings()
    {
        ToastTitle = L["TituloDefinicoes"];
        try
        {
            var previousLanguage = originalSettings?.DefaultLanguage;

            await AppSettingsService.UpdateOtherSettingsAsync(settings!);
            originalSettings = DirtyState.Snapshot(settings);
            ToastCss = "e-toast-success";
            ToastMessage = $"{L["SuccessUpdate"]}";
            ToastIcon = "fas fa-check";
            await ShowToastMessage();

            // O idioma guardado é a fonte de verdade; recarrega para o aplicar já
            // (o cookie é reescrito pelo CultureController e pela BD no arranque).
            if (!string.Equals(previousLanguage, settings!.DefaultLanguage, StringComparison.OrdinalIgnoreCase))
            {
                var redirectUri = "/" + NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
                NavigationManager.NavigateTo(
                    $"/Culture/SetCulture?culture={Uri.EscapeDataString(settings.DefaultLanguage ?? string.Empty)}&redirectUri={Uri.EscapeDataString(redirectUri)}",
                    forceLoad: true);
            }
        }
        catch (Exception ex)
        {
            ToastCss = "e-toast-danger";
            ToastMessage = $"{L["MSG_ApiError"]}";
            ToastIcon = "fas fa-times";
            await ShowToastMessage();
            logger?.LogError(ex.Message);
        }
    }

    private void OnSelected(Syncfusion.Blazor.DropDowns.ChangeEventArgs<string, CountryModel> e)
    {
        if (e.Value == null)
        {
            return;
        }

        culture = e.Value.ToString();
        selectedCulture = culture;
        settings!.DefaultLanguage = culture;
    }

    private async Task InitializeTables()
    {
        try
        {
            var result = await AppSettingsService!.InitializeRentProcessingTables();
            if (result.Success)
            {
                InitializationMessage = L["Processo terminou com sucesso"];
            }
            else
            {
                var detail = string.IsNullOrWhiteSpace(result.Error) ? L["Erro na inicialização. Verifique log, p.f."] : result.Error;
                InitializationMessage = $"{L["Erro na inicialização. Verifique log, p.f."]} {detail}";
                logger?.LogError("Erro na inicialização das tabelas: {Detail}", detail);
            }
        }
        catch (Exception ex)
        {
            InitializationMessage = $"{L["Erro na inicialização. Verifique log, p.f."]} {ex.Message}";
            logger?.LogError(ex, "Erro na inicialização das tabelas");
        }

        InitializationMessageVisibility = true;
        StateHasChanged();
    }

    private async Task ShowToastMessage()
    {
        StateHasChanged();
        await Task.Delay(100);
        await ToastObj!.ShowAsync();
    }

    protected async Task HideToast()
    {
        await ToastObj!.HideAsync();
    }

    public List<CountryModel> CountryData = new List<CountryModel>
    {
        new CountryModel { ID = "pt-PT", Text = "TituloIdiomaPortugues", Pic = "portugal" },
        new CountryModel { ID = "es", Text = "TituloIdiomaEspanhol", Pic = "espanha" },
        new CountryModel { ID = "en-US", Text = "TituloIdiomaIngles", Pic = "american_flag" },
        new CountryModel { ID = "fr", Text = "TituloIdiomaFrances", Pic = "franca" }
    };

    public class CountryModel
    {
        public string ID { get; set; } = string.Empty;
        public string? Text { get; set; }
        public string? Pic { get; set; }
    }

    private sealed class SettingsGroup
    {
        public SettingsGroup(string id, string resxKey, string icon, List<SettingsLeaf> leaves)
        {
            Id = id;
            ResxKey = resxKey;
            Icon = icon;
            Leaves = leaves;
        }

        public string Id { get; }
        public string ResxKey { get; }
        public string Icon { get; }
        public List<SettingsLeaf> Leaves { get; }
    }

    private sealed class SettingsLeaf
    {
        public SettingsLeaf(string id, string resxKey, string icon)
        {
            Id = id;
            ResxKey = resxKey;
            Icon = icon;
        }

        public string Id { get; }
        public string ResxKey { get; }
        public string Icon { get; }
    }
}
