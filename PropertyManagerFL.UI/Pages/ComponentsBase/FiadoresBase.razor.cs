using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.Common;
using PropertyManagerFL.Application.ViewModels.Fiadores;
using PropertyManagerFL.UI.DirtyTracking;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor.Spinner;
using PropertyManagerFL.UI.Services;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;

namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    /// <summary>
    /// Base class for guarantors pages
    /// </summary>
    public class FiadoresBase : ComponentBase, IDisposable
    {
        /// <summary>
        /// guarantors service
        /// </summary>
        [Inject] public IFiadorService Fiadoreservice { get; set; } = default!;
        [Inject] public IRecebimentoService recebimentosService { get; set; } = default!;
        [Inject] public IArrendamentoService arrendamentoService { get; set; } = default!;
        [Inject] public IWebHostEnvironment _env { get; set; } = default!;
        [Inject] public NavigationManager nav { get; set; } = default!;
        [Inject] protected IValidationService validatorService { get; set; } = default!;
        [Inject] protected IStringLocalizer<App> L { get; set; } = default!;


        /// <summary>
        /// list of guarantors
        /// </summary>
        protected IEnumerable<FiadorVM> Guarantors { get; set; } = default!;
        protected FiadorVM? SelectedGuarantor { get; set; } = default!;
        protected FiadorVM? OriginalGuarantorData { get; set; } = default!;
        protected OpcoesRegisto RecordMode { get; set; } = default!;
        protected int guarantorId { get; set; }
        protected string? NewCaption { get; set; } = default!;
        protected string? EditCaption { get; set; } = default!;
        protected string? DeleteCaption;
        protected string? WarningMessage { get; set; } = default!;

        protected bool AddEditVisibility { get; set; }
        protected bool DeleteVisibility { get; set; }
        protected bool WarningVisibility { get; set; }
        protected bool ErrorVisibility { get; set; } = false;
        protected bool AlertVisibility { get; set; } = false;
        protected bool ShowFileVisibility { get; set; }

        protected enum guarantorFileTypes
        {
            PDF,
            WINWORD
        }


        public DialogEffect Effect = DialogEffect.Zoom;
        protected SfSpinner? SpinnerObj;

        protected bool IsDirty = false;
        protected List<string> ValidationsMessages = new();


        protected Modules modulo { get; set; } = default!;
        protected AlertMessageType? alertMessageType = AlertMessageType.Info;
        protected string? alertTitle = "";

        protected string? guarantorName { get; set; } = default!;
        protected int MaxFileSize = 5 * 1024 * 1024; // 5 MB

        protected int dataSourceFilter;

        /// <summary>
        /// Startup Fiadores
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            OriginalGuarantorData = new();
            AddEditVisibility = false;
            DeleteVisibility = false;
            DeleteCaption = "";
            ErrorVisibility = false;
            guarantorName = "";


            WarningVisibility = false;
            WarningMessage = "";
            alertTitle = "";

            AlertVisibility = false;

            guarantorId = 0;
            IsDirty = false;

            dataSourceFilter = 1;

            Guarantors = await GetAllGuarantors();
            if (!Guarantors.Any())
            {
                WarningMessage = L["Sem dados para mostrar"];
                WarningVisibility = true;
            }

        }

        /// <summary>
        /// Get all guarantors
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<FiadorVM>> GetAllGuarantors()
        {
            IEnumerable<FiadorVM>? guarantorsList = await Fiadoreservice!.GetAll();
            guarantorsList.OrderByDescending(p => p.Id).ToList();
            return guarantorsList;
        }


        protected async Task OnGuarantorDoubleClickHandler(RecordDoubleClickEventArgs<FiadorVM> args)
        {
            IsDirty = false;
            guarantorId = args!.RowData!.Id;
            modulo = Modules.Fiadores;

            SelectedGuarantor = await Fiadoreservice!.GetFiador_ById(guarantorId);
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);
            EditCaption = L["Editar dados do Fiador"];
            RecordMode = OpcoesRegisto.Gravar;
            AddEditVisibility = true;
        }


        public async Task OnGuarantorCommandClicked(CommandClickEventArgs<FiadorVM> args)
        {
            IsDirty = false;
            guarantorId = args!.RowData!.Id;
            modulo = Modules.Fiadores;
            DeleteCaption = "";

            SelectedGuarantor = await Fiadoreservice!.GetFiador_ById(guarantorId);
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);
            DeleteCaption = SelectedGuarantor.Nome;


            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                AddEditVisibility = true;
                EditCaption = L["Editar dados do Fiador"];
                RecordMode = OpcoesRegisto.Gravar;
                StateHasChanged();
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                DeleteVisibility = true;
                DeleteCaption = SelectedGuarantor.Nome;
                StateHasChanged();
            }
        }


        public async Task SaveGuarantorData()
        {
            IsDirty = false;
            ErrorVisibility = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            ValidationsMessages = MessageLocalizer.LocalizeAll(L, validatorService.ValidateFiadorEntries(SelectedGuarantor!));

            if (ValidationsMessages == null)
            {
                if (RecordMode == OpcoesRegisto.Gravar)
                {
                    //CheckIfguarantorData_Changed(); // 08/2022
                    //if (IsDirty) // registo alterado
                    //{
                    //}

                    var updateOk = await Fiadoreservice!.AtualizaFiador(SelectedGuarantor!.Id, SelectedGuarantor);
                    if (!updateOk)
                    {
                        AlertVisibility = true;
                        alertTitle = L["Atualização de dados do Fiador"];
                        WarningMessage = L["Erro na na operação!"];
                        return;
                    }

                }
                else // !editMode (Insert)
                {
                    var insertOk = await Fiadoreservice!.InsereFiador(SelectedGuarantor!);
                    if (!insertOk)
                    {
                        AlertVisibility = true;
                        alertTitle = L["Atualização de dados do Fiador"];
                        WarningMessage = L["Erro na na operação!"];
                        return;
                    }
                }

            }
            else
            {
                //AddEditVisibility = true;
                ErrorVisibility = true;
                await Task.Delay(100);
                await SpinnerObj!.HideAsync();
            }

            AddEditVisibility = false;
            Guarantors = await GetAllGuarantors();

        }

        private void CheckIfguarantorData_Changed()
        {
            IsDirty = DirtyState.HasChanges(SelectedGuarantor, OriginalGuarantorData);
        }

        /// <summary>
        /// Inicializa dados do Fiador/fiador
        /// </summary>
        /// <param name="args"></param>
        public void onAddguarantor(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            RecordMode = OpcoesRegisto.Inserir;
            IsDirty = false;
            NewCaption = L["Novo Fiador"];

            SelectedGuarantor = new FiadorVM()
            {
                Ativo = true,
                Contacto1 = "",
                Contacto2 = "",
                eMail = "",
                Identificacao = "",
                ID_EstadoCivil = 1,
                IRSAnual = 0,
                Morada = "",
                NIF = "",
                Nome = "",
                Notas = "",
                ValidadeCC = DateTime.Now,
                Vencimento = 0
            };
            OriginalGuarantorData = DirtyState.Snapshot(SelectedGuarantor);

            AddEditVisibility = true;
        }


        protected void ContinueEdit()
        {
            IsDirty = false;
            AddEditVisibility = true;

        }

        protected void IgnoreChangesAlert()
        {
            SelectedGuarantor = DirtyState.Snapshot(OriginalGuarantorData) ?? new FiadorVM();
            IsDirty = false;
            ErrorVisibility = false;
            AddEditVisibility = false;
        }

        public async Task ConfirmDeleteYes()
        {
            WarningVisibility = false;
            WarningMessage = "";
            try
            {
                DeleteVisibility = false;
                var result = await Fiadoreservice!.ArchiveFiador(SelectedGuarantor!.Id);

                if (result.Success)
                {
                    Guarantors = await GetAllGuarantors();
                }
                else
                {
                    AddEditVisibility = false;
                    AlertVisibility = true;
                    alertTitle = L["ArchiveMsg"] + " " + L["TituloFiador"];
                    DeleteCaption = SelectedGuarantor.Nome;
                    WarningMessage = result.Code == "ACTIVE_LEASE"
                        ? L["ArchiveActiveLeaseGuarantor"]
                        : (string.IsNullOrWhiteSpace(result.Message) ? L["ArchiveFailed"] : MessageLocalizer.Localize(L, result.Message));
                }
            }
            catch (Exception exc)
            {
                AlertVisibility = true;
                alertTitle = L["ArchiveMsg"] + " " + L["TituloFiador"];
                WarningMessage = L["Não foi possível concluir operação. {0}", exc.Message];
            }
            StateHasChanged();
        }

        public void ConfirmDeleteNo()
        {
            DeleteVisibility = false;
        }

        public void CloseValidationErrorBox()
        {
            ErrorVisibility = false;
            AddEditVisibility = true;
        }

        protected void CloseEditDialog()
        {
            ErrorVisibility = false;
            CheckIfguarantorData_Changed();

            if (!IsDirty)
                AddEditVisibility = false;
        }

        public void Dispose()
        {
            SpinnerObj?.Dispose();
        }
    }
}