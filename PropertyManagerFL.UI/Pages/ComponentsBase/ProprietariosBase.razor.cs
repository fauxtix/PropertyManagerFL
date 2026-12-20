using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Repositories;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Common;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.LookupTables;
using PropertyManagerFL.Application.ViewModels.Proprietarios;
using PropertyManagerFL.UI.DirtyTracking;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Spinner;
using PropertyManagerFL.UI.Services;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    public class ProprietariosBase : ComponentBase, IDisposable
    {
        public ProprietarioVM? Owner { get; set; }
        [Inject] public IProprietarioService OwnerService { get; set; } = default!;
        [Inject] NavigationManager nav { get; set; } = default!;
        [Inject] public IStringLocalizer<App> L { get; set; } = default!;
        [Inject] protected IValidationService validatorService { get; set; } = default!;

        [Inject] public ILookupTableService LookupTablesService { get; set; } = default!;

        protected OpcoesRegisto RecordMode { get; set; }
        protected string? HeaderCaption { get; set; }
        protected bool AddEditVisibility = false;

        protected SfSpinner? SpinnerObj { get; set; }
        protected SfToast? ToastObj { get; set; }

        protected string? ToastTitle;
        protected string? ToastMessage;
        protected string? ToastCss;
        protected string? ToastIcon;

        protected int OwnerId;

        protected List<string> ValidationsMessages = new();
        protected bool ErrorVisibility { get; set; } = false;
        protected bool IsDirty = false;
        protected ProprietarioVM? OriginalOwnerData;

        /// <summary>Mensagem de resultado da gravação mostrada dentro do diálogo.</summary>
        protected string? StatusMessage { get; set; }
        protected bool StatusIsError { get; set; }

        /// <summary>Diálogo de confirmação dos dados antes de gravar.</summary>
        protected bool ConfirmSaveVisibility { get; set; }

        protected string OwnerMaritalStatusDescricao =>
            MaritalStatus?.FirstOrDefault(item => item.Id == Owner?.ID_EstadoCivil)?.Descricao ?? "";

        protected static string FormatOwnerDate(DateTime? date) =>
            date.HasValue && date.Value != default ? date.Value.ToString("dd/MM/yyyy") : "";

        protected bool CheckDirtyForNavigation()
        {
            return AddEditVisibility && DirtyState.HasChanges(Owner, OriginalOwnerData);
        }

        protected int idxEstadoCivil;
        protected IEnumerable<LookupTableVM>? MaritalStatus { get; set; }

        protected Dictionary<string, object> NotesAttribute = new Dictionary<string, object>()
        {
            {"rows", "3" }
        };


        protected override async Task OnInitializedAsync()
        {
            ToastTitle = "";
            ToastMessage = "";
            ToastCss = "";
            ToastIcon = "";

            MaritalStatus = (await LookupTablesService!.GetLookupTableData("EstadoCivil")).ToList();

            try
            {
                var landlordCreated = await OwnerService!.TableHasData();

                if (landlordCreated)
                {
                    var ownerId = await OwnerService.GetFirstId();
                    if (ownerId <= 0) ownerId = 1;

                    RecordMode = OpcoesRegisto.Gravar;
                    HeaderCaption = L["EditMsg"] + " " + L["TituloMenuProprietario"];
                    Owner = await OwnerService!.GetProprietario_ById(ownerId);

                    idxEstadoCivil = Owner!.ID_EstadoCivil;
                }
                else
                {
                    Owner = new()
                    {
                        Contacto = "",
                        CodPostal = "",
                        DataNascimento = default,
                        eMail = "",
                        IBAN = "",
                        Identificacao = "",
                        ID_EstadoCivil = 1,
                        Morada = "",
                        Naturalidade = "",
                        NIF = "",
                        Nome = "",
                        Notas = "",
                        ValidadeCC = DateTime.Today.AddYears(2)
                    };
                    RecordMode = OpcoesRegisto.Inserir;
                    HeaderCaption = L["NewMsg"] + " " + L["TituloMenuProprietario"];
                }
                OriginalOwnerData = DirtyState.Snapshot(Owner);
                IsDirty = false;
                AddEditVisibility = true;

            }
            catch
            {
                throw;
            }
        }

        protected void onChangeEstadoCivil(Syncfusion.Blazor.DropDowns.ChangeEventArgs<int, LookupTableVM> args)
        {
            idxEstadoCivil = args.Value;
            Owner!.ID_EstadoCivil = idxEstadoCivil;
        }


        /// <summary>
        /// Botão «Gravar»: valida os campos e, se estiverem corretos, pede confirmação
        /// dos dados (criados/alterados) antes de gravar de facto.
        /// </summary>
        public Task SaveLandlordData()
        {
            StatusMessage = null;
            StatusIsError = false;
            ConfirmSaveVisibility = false;

            var validationErrors = validatorService.ValidateLandlordEntry(Owner!);

            if (validationErrors != null)
            {
                // O validator devolve chaves de recursos; traduzir aqui antes de mostrar.
                ValidationsMessages = MessageLocalizer.LocalizeAll(L, validationErrors)!;
                ErrorVisibility = true;
                StateHasChanged();
                return Task.CompletedTask;
            }

            ConfirmSaveVisibility = true;
            StateHasChanged();
            return Task.CompletedTask;
        }

        protected void CancelSaveLandlordData()
        {
            ConfirmSaveVisibility = false;
            StateHasChanged();
        }

        /// <summary>
        /// Executa a gravação depois de o utilizador confirmar os dados no diálogo.
        /// Em caso de sucesso volta às Definições (/admin/appsettings).
        /// </summary>
        protected async Task ConfirmSaveLandlordData()
        {
            ConfirmSaveVisibility = false;

            if (RecordMode == OpcoesRegisto.Gravar)
            {
                var updateOk = await OwnerService!.Update(Owner!.Id, Owner);
                if (updateOk)
                {
                    ToastTitle = L["editionMsg"] + " " + L["Record"] + " " + L["TituloMenuProprietario"];
                    ToastCss = "e-toast-success";
                    ToastMessage = L["TituloOperacaoOk"];
                    ToastIcon = "fas fa-check";
                    StatusIsError = false;
                    StatusMessage = ToastMessage;
                }
                else
                {
                    ToastCss = "e-toast-danger";
                    ToastMessage = L["FalhaGravacaoRegisto"];
                    ToastIcon = "fas fa-exclamation";
                    StatusIsError = true;
                    StatusMessage = ToastMessage;
                }
            }
            else
            {
                OwnerId = await OwnerService!.Insert(Owner!);
                if (OwnerId > 0)
                {
                    Owner!.Id = OwnerId;
                    RecordMode = OpcoesRegisto.Gravar;
                    HeaderCaption = L["EditMsg"] + " " + L["TituloMenuProprietario"];

                    ToastTitle = L["creationMsg"] + " " + L["Record"] + " " + L["TituloMenuProprietario"];
                    ToastCss = "e-toast-success";
                    ToastMessage = L["TituloOperacaoOk"];
                    ToastIcon = "fas fa-check";
                    StatusIsError = false;
                    StatusMessage = ToastMessage;
                }
                else
                {
                    ToastCss = "e-toast-danger";
                    ToastMessage = L["FalhaCriacaoRegisto"];
                    ToastIcon = "fas fa-exclamation";
                    StatusIsError = true;
                    StatusMessage = ToastMessage;
                }
            }

            if (!StatusIsError)
            {
                IsDirty = false;
                OriginalOwnerData = DirtyState.Snapshot(Owner);
            }

            StateHasChanged();
            if (ToastObj is not null)
            {
                await ToastObj.ShowAsync();
            }

            if (!StatusIsError)
            {
                await Task.Delay(1500);
                nav?.NavigateTo("/admin/appsettings");
            }
        }

        protected void CheckIfOwnerData_Changed()
        {
            IsDirty = DirtyState.HasChanges(Owner, OriginalOwnerData);
        }

        protected async Task GotoIndex()
        {
            CheckIfOwnerData_Changed();
            if (IsDirty)
            {
                StateHasChanged();
                return;
            }

            await Task.Delay(1000);
            nav?.NavigateTo("/admin/appsettings");
        }

        protected void ContinueEdit()
        {
            IsDirty = false;
            AddEditVisibility = true;
            StateHasChanged();
        }

        protected async Task IgnoreOwnerChangesAlert()
        {
            Owner = DirtyState.Snapshot(OriginalOwnerData) ?? new ProprietarioVM();
            IsDirty = false;
            ErrorVisibility = false;
            AddEditVisibility = false;
            await Task.Delay(100);
            nav?.NavigateTo("/admin/appsettings");
        }

        protected async Task HideToast()
        {
            await ToastObj!.HideAsync();
        }

        public void CloseValidationErrorBox()
        {
            AddEditVisibility = true;
            ErrorVisibility = false;
        }

        public void Dispose()
        {
            SpinnerObj?.Dispose();
            ToastObj?.Dispose();
        }
    }
}
