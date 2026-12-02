using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.ViewModels.AppSettings;
using Syncfusion.Blazor.Buttons;
using Syncfusion.Blazor.Notifications;



namespace PropertyManagerFL.UI.Pages.Admin;
public partial class AppSettings_old
{

    [Inject] public IStringLocalizer<App> L { get; set; } = default!;
    [Inject] public ILogger<App> logger { get; set; } = default!;
    [Inject] public IAppSettingsService AppSettingsService { get; set; } = default!;


    private ApplicationSettingsVM? settings;
    private SfButton? ToggleBtnObj;

    private string? culture;
    private string selectedCulture = Thread.CurrentThread.CurrentCulture.Name;

    private string portugues = default!;
    protected SfToast? ToastObj { get; set; } = default!;

    protected string? ToastTitle;
    protected string? ToastMessage;
    protected string? ToastCss;
    protected string? ToastIcon;

    private bool InitializationMessageVisibility = false;
    private string InitializationMessage = string.Empty;


    protected override async Task OnInitializedAsync()
    {
        portugues = L["TituloIdiomaPortugues"]; // TODO set languages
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
    }

    public void OnToggleClick()
    {
        if (ToggleBtnObj?.Content == "Ssl")
        {
            settings!.EnableSSL = true; // Hotmail
        }
        else
        {
            settings!.EnableSSL = false;

        }
    }

    private async Task UpdateSettings()
    {
        ToastTitle = "Update email settings";

        try
        {
            await AppSettingsService.UpdateSettingsAsync(settings!);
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
        ToastTitle = "Update other settings";
        try
        {
            await AppSettingsService.UpdateOtherSettingsAsync(settings!);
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

    private void OnSelected(Syncfusion.Blazor.DropDowns.ChangeEventArgs<string, CountryModel> e)
    {
        if (e.Value == null)
            return;

        culture = e.Value.ToString();
        selectedCulture = culture;

        settings!.DefaultLanguage = culture;

    }

    private async Task InitializeTables()
    {
        var result = await AppSettingsService!.InitializeRentProcessingTables();
        InitializationMessage = result.Success
            ? L["Processo terminou com sucesso"]
            : $"{L["Erro na inicialização. Verifique log, p.f."]} {result.Error}";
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
        new CountryModel { ID ="pt-PT", Text = "TituloIdiomaPortugues", Pic = "portugal" },
        new CountryModel { ID = "es", Text = "TituloIdiomaEspanhol", Pic = "espanha", },
        new CountryModel { ID ="en-US", Text = "TituloIdiomaIngles", Pic = "american_flag",},
        new CountryModel { ID ="fr", Text = "TituloIdiomaFrances", Pic = "franca" }
};

    public class CountryModel
    {
        public string ID { get; set; } = string.Empty;
        public string? Text { get; set; } = default!;
        public string? Pic { get; set; } = default!;
    }


}