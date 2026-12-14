using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;
using PropertyManagerFL.Application.ViewModels.Disputas;
using PropertyManagerFL.UI.DirtyTracking;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Navigations;
using Syncfusion.Blazor.Notifications;

namespace PropertyManagerFL.UI.Pages.ComponentsBase
{
    public class DisputasBase : ComponentBase
    {
        [Inject] protected IDisputaService DisputasService { get; set; } = default!;
        [Inject] protected IArrendamentoService ArrendamentosService { get; set; } = default!;
        [Inject] protected IValidationService ValidationService { get; set; } = default!;
        [Inject] protected IStringLocalizer<App> L { get; set; } = default!;

        [SupplyParameterFromQuery(Name = "fracaoId")] public int? FracaoIdQuery { get; set; }

        protected List<DisputaVM>? Disputas;
        protected List<ArrendamentoVM> Leases = new();
        protected Dictionary<int, List<DisputaPassoVM>> PassosPorDisputa = new();
        protected DisputaVM? Selected;
        protected SfGrid<DisputaVM>? DisputesGrid;
        protected SfToast? ToastObj;

        protected bool ShowDialog;
        protected bool ShowPassoDialog;
        protected bool ShowResolveDialog;
        protected bool ShowDeletePassoDialog;
        protected bool ShowValidationDialog;
        protected bool IsNew;
        protected bool IsNewPasso;
        protected bool IsReadOnlyDispute;
        protected string? ErrorMessage;
        protected List<string>? ValidationErrors;

        // dispute form
        protected DisputaVM EditModel = new();

        // step form
        protected DisputaPassoVM? EditPasso;
        protected DisputaVM? DisputaDoPasso;
        protected DisputaPassoVM? PassoToDelete;

        // resolve
        protected DateTime ResolveDate = DateTime.Today;
        protected byte ResolveResultado = 1; // 1 mantem, 2 ficou livre

        // dirty state (snapshots taken when each dialog opens)
        private DisputaVM? _disputaSnapshot;
        private DisputaPassoVM? _passoSnapshot;
        private DateTime _resolveDateSnapshot;
        private byte _resolveResultadoSnapshot;
        protected bool ShowDirtyWarning;

        private enum CloseTarget { None, Disputa, Passo, Resolve }
        private CloseTarget _closeTarget;

        private bool _expandPending;

        protected override async Task OnInitializedAsync()
        {
            await LoadAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_expandPending && DisputesGrid is not null)
            {
                _expandPending = false;
                await DisputesGrid.ExpandAllDetailRowAsync();
                StateHasChanged();
            }
        }

        protected async Task LoadAsync()
        {
            ErrorMessage = null;
            try
            {
                Disputas = (await DisputasService.GetAll()).ToList();

                // Todos os arrendamentos: um litígio resolvido ("fracção ficou livre") continua a
                // precisar do arrendamento para mostrar as cartas que fizeram parte do processo.
                Leases = (await ArrendamentosService.GetAll()).ToList();

                PassosPorDisputa.Clear();
                var passoLists = await Task.WhenAll(Disputas.Select(async d =>
                {
                    var items = (await DisputasService.GetPassos(d.Id)).ToList();
                    return (d.Id, Items: items);
                }));
                foreach (var pair in passoLists)
                    PassosPorDisputa[pair.Id] = pair.Items;

                if (FracaoIdQuery.HasValue && Disputas.Count > 0)
                {
                    Selected = Disputas.FirstOrDefault(d => d.Id_Fracao == FracaoIdQuery.Value && d.Estado == 1)
                               ?? Disputas.FirstOrDefault(d => d.Id_Fracao == FracaoIdQuery.Value);
                    _expandPending = Selected is not null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                Disputas ??= new();
            }
        }

        protected List<DisputaPassoVM> GetPassos(int idDisputa) =>
            PassosPorDisputa.TryGetValue(idDisputa, out var passos) ? passos : new List<DisputaPassoVM>();

        protected async Task LoadPassosAsync(int disputaId)
        {
            PassosPorDisputa[disputaId] = (await DisputasService.GetPassos(disputaId)).ToList();
        }

        protected async Task ToolbarClickHandler(ClickEventArgs args)
        {
            if (args.Item.Id == "Disputes_Grid_pdfexport")
            {
                await DisputesGrid!.ExportToPdfAsync();
            }
            if (args.Item.Text == L["TituloExpandir"])
            {
                await DisputesGrid!.ExpandAllDetailRowAsync();
            }
            if (args.Item.Text == L["TituloRecolher"])
            {
                await DisputesGrid!.CollapseAllDetailRowAsync();
            }
        }

        protected async Task DisputeDoubleClickHandler(RecordDoubleClickEventArgs<DisputaVM> args)
        {
            if (args.RowData is null) return;

            if (args.RowData.Estado == 1)
                await EditDispute(args.RowData);
            else
                ViewDispute(args.RowData);
        }

        protected void NewDispute()
        {
            ErrorMessage = null;
            IsNew = true;
            IsReadOnlyDispute = false;
            EditModel = new DisputaVM { DataInicio = DateTime.Today, Estado = 1 };

            if (FracaoIdQuery.HasValue)
            {
                var lease = Leases.FirstOrDefault(l => l.ID_Fracao == FracaoIdQuery.Value && l.Ativo);
                if (lease is not null)
                {
                    EditModel.Id_Arrendamento = lease.Id;
                    EditModel.Id_Fracao = lease.ID_Fracao;
                }
            }
            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
        }

        protected void ViewDispute(DisputaVM disputa)
        {
            ErrorMessage = null;
            IsNew = false;
            IsReadOnlyDispute = true;
            EditModel = Copy(disputa);
            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
        }

        protected Task EditDispute(DisputaVM disputa)
        {
            ErrorMessage = null;
            IsNew = false;
            IsReadOnlyDispute = false;
            EditModel = Copy(disputa);
            _disputaSnapshot = DirtyState.Snapshot(EditModel);
            ShowDialog = true;
            return Task.CompletedTask;
        }

        protected async Task SaveAsync()
        {
            if (IsReadOnlyDispute) return;

            ErrorMessage = null;
            try
            {
                EditModel.DataInicio = EditModel.DataInicio.Date;
                EditModel.DataInicioArrendamento = LeaseOf(EditModel.Id_Arrendamento)?.Data_Inicio.Date;

                var passos = IsNew ? new List<DisputaPassoVM>() : GetPassos(EditModel.Id);
                EditModel.DataPrimeiroPasso = passos.Count > 0 ? passos.Min(p => p.Data).Date : null;
                EditModel.DataUltimoPasso = passos.Count > 0 ? passos.Max(p => p.Data).Date : null;

                if (!Validate(ValidationService.ValidateDisputeEntries(EditModel)))
                    return;

                if (IsNew)
                {
                    var existing = await DisputasService.GetAtivaByFracao(EditModel.Id_Fracao);
                    if (existing is not null) { ErrorMessage = L["JaExisteLitigioAberto"]; return; }

                    var id = await DisputasService.Insert(EditModel);
                    ShowDialog = false;
                    await LoadAsync();
                    Selected = Disputas?.FirstOrDefault(d => d.Id == id);
                    if (ToastObj != null)
                        await ToastObj.ShowAsync(new ToastModel { Title = L["TituloLitigios"], Content = L["LitigioCriadoSucesso"], CssClass = "e-toast-success" });
                }
                else
                {
                    await DisputasService.Update(EditModel);
                    ShowDialog = false;
                    await LoadAsync();
                    Selected = Disputas?.FirstOrDefault(d => d.Id == EditModel.Id);
                    if (ToastObj != null)
                        await ToastObj.ShowAsync(new ToastModel { Title = L["TituloLitigios"], Content = L["LitigioGuardadoSucesso"], CssClass = "e-toast-success" });
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        protected void OpenNewPasso(DisputaVM disputa)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            IsNewPasso = true;
            EditPasso = new DisputaPassoVM
            {
                Id_Disputa = disputa.Id,
                Data = DateTime.Today,
                DataInicioDisputa = disputa.DataInicio.Date
            };
            _passoSnapshot = DirtyState.Snapshot(EditPasso);
            ShowPassoDialog = true;
        }

        protected void OpenEditPasso(DisputaVM disputa, DisputaPassoVM passo)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            IsNewPasso = false;
            EditPasso = new DisputaPassoVM
            {
                Id = passo.Id,
                Id_Disputa = passo.Id_Disputa,
                Data = passo.Data,
                Descricao = passo.Descricao,
                DataInicioDisputa = disputa.DataInicio.Date
            };
            _passoSnapshot = DirtyState.Snapshot(EditPasso);
            ShowPassoDialog = true;
        }

        protected async Task SavePassoAsync()
        {
            if (EditPasso is null) return;

            ErrorMessage = null;
            try
            {
                EditPasso.Data = EditPasso.Data.Date;
                EditPasso.DataInicioDisputa = DisputaDoPasso?.DataInicio.Date;

                if (!Validate(ValidationService.ValidatePassoEntries(EditPasso)))
                    return;

                if (IsNewPasso)
                    await DisputasService.InsertPasso(EditPasso);
                else
                    await DisputasService.UpdatePasso(EditPasso);

                await LoadPassosAsync(EditPasso.Id_Disputa);
                ShowPassoDialog = false;
                if (ToastObj != null)
                    await ToastObj.ShowAsync(new ToastModel { Title = L["Passos"], Content = L["PassoGuardado"], CssClass = "e-toast-success" });
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        protected void AskDeletePasso(DisputaVM disputa, DisputaPassoVM passo)
        {
            ErrorMessage = null;
            DisputaDoPasso = disputa;
            PassoToDelete = passo;
            ShowDeletePassoDialog = true;
        }

        protected async Task ConfirmDeletePasso()
        {
            if (PassoToDelete is null) return;

            ErrorMessage = null;
            try
            {
                await DisputasService.DeletePasso(PassoToDelete.Id);
                await LoadPassosAsync(PassoToDelete.Id_Disputa);
                ShowDeletePassoDialog = false;
                PassoToDelete = null;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                ShowDeletePassoDialog = false;
            }
        }

        protected void CancelDeletePasso()
        {
            ShowDeletePassoDialog = false;
            PassoToDelete = null;
        }

        protected void OpenResolve(DisputaVM disputa)
        {
            ErrorMessage = null;
            Selected = disputa;
            ResolveDate = DateTime.Today;
            ResolveResultado = 1;
            _resolveDateSnapshot = ResolveDate;
            _resolveResultadoSnapshot = ResolveResultado;
            ShowResolveDialog = true;
        }

        protected async Task ConfirmResolveAsync()
        {
            if (Selected is null) return;

            var disputaId = Selected.Id;
            ErrorMessage = null;
            try
            {
                var validationModel = Copy(Selected);
                validationModel.DataResolucao = ResolveDate.Date;
                validationModel.DataUltimoPasso = GetPassos(disputaId).Count > 0
                    ? GetPassos(disputaId).Max(p => p.Data).Date
                    : null;

                if (!Validate(ValidationService.ValidateResolutionEntries(validationModel)))
                    return;

                await DisputasService.Resolve(disputaId, ResolveDate.Date, ResolveResultado);
                ShowResolveDialog = false;
                await LoadAsync();
                Selected = Disputas?.FirstOrDefault(d => d.Id == disputaId);
                if (ToastObj != null)
                    await ToastObj.ShowAsync(new ToastModel { Title = L["TituloLitigios"], Content = L["LitigioResolvidoSucesso"], CssClass = "e-toast-success" });
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
        }

        // ---------- dirty state ----------

        protected bool IsDisputeDirty =>
            ShowDialog && !IsReadOnlyDispute && DirtyState.HasChanges(EditModel, _disputaSnapshot);

        protected bool IsPassoDirty =>
            ShowPassoDialog && DirtyState.HasChanges(EditPasso, _passoSnapshot);

        protected bool IsResolveDirty =>
            ShowResolveDialog &&
            (ResolveDate.Date != _resolveDateSnapshot.Date || ResolveResultado != _resolveResultadoSnapshot);

        protected bool HasUnsavedChanges =>
            ShowDirtyWarning || IsDisputeDirty || IsPassoDirty || IsResolveDirty;

        protected bool CheckDirtyForNavigation() => HasUnsavedChanges;

        protected void CloseDialog() => RequestClose(CloseTarget.Disputa);
        protected void ClosePassoDialog() => RequestClose(CloseTarget.Passo);
        protected void CloseResolve() => RequestClose(CloseTarget.Resolve);

        private void RequestClose(CloseTarget target)
        {
            var dirty = target switch
            {
                CloseTarget.Disputa => IsDisputeDirty,
                CloseTarget.Passo => IsPassoDirty,
                CloseTarget.Resolve => IsResolveDirty,
                _ => false
            };

            _closeTarget = target;
            if (dirty)
            {
                ShowDirtyWarning = true;
                return;
            }
            CloseTargetNow(target);
        }

        /// <summary>Utilizador confirmou que quer descartar as alterações.</summary>
        protected void DiscardChangesAndClose()
        {
            var target = _closeTarget;
            ShowDirtyWarning = false;
            _closeTarget = CloseTarget.None;

            if (target == CloseTarget.Passo)
                EditPasso = null;
            if (target == CloseTarget.Resolve)
            {
                ResolveDate = _resolveDateSnapshot;
                ResolveResultado = _resolveResultadoSnapshot;
            }
            CloseTargetNow(target);
        }

        /// <summary>Utilizador quer continuar a editar (o diálogo mantém-se aberto).</summary>
        protected void ContinueEditing()
        {
            ShowDirtyWarning = false;
            _closeTarget = CloseTarget.None;
        }

        private void CloseTargetNow(CloseTarget target)
        {
            switch (target)
            {
                case CloseTarget.Disputa:
                    ShowDialog = false;
                    _disputaSnapshot = null;
                    break;
                case CloseTarget.Passo:
                    ShowPassoDialog = false;
                    _passoSnapshot = null;
                    break;
                case CloseTarget.Resolve:
                    ShowResolveDialog = false;
                    break;
            }
        }

        // ---------- validation ----------

        /// <summary>
        /// O Application não referencia o UI: os validators devolvem chaves de recursos e a
        /// tradução é feita aqui, com o <see cref="IStringLocalizer{App}"/> da página.
        /// </summary>
        private bool Validate(List<string> errors)
        {
            if (errors is null)
                return true;

            ValidationErrors = errors.Select(key => L[key].Value).ToList();
            ShowValidationDialog = true;
            return false;
        }

        protected void CloseValidationDialog()
        {
            ShowValidationDialog = false;
            ValidationErrors = null;
        }

        // ---------- letters of the lease ----------

        protected ArrendamentoVM? LeaseOf(int? idArrendamento) =>
            idArrendamento.HasValue ? Leases.FirstOrDefault(l => l.Id == idArrendamento.Value) : null;

        protected bool HasLeaseLetters(ArrendamentoVM? lease) =>
            lease is not null && (lease.EnvioCartaAtrasoRenda || lease.EnvioCartaRevogacao ||
                                  lease.RespostaCartaAtrasoRenda || lease.RespostaCartaRevogacao);

        protected static string DateText(DateTime date) => date == default ? "" : date.ToString("d");

        // ---------- resolve date boundaries ----------

        protected DateTime ResolveMinDate
        {
            get
            {
                if (Selected is null) return DateTime.Today;

                var inicio = Selected.DataInicio.Date;
                var passos = GetPassos(Selected.Id);
                var ultimoPasso = passos.Count > 0 ? passos.Max(p => p.Data).Date : inicio;
                return ultimoPasso > inicio ? ultimoPasso : inicio;
            }
        }

        protected DateTime ResolveMaxDate => DateTime.Today;

        protected string EstadoText(DisputaVM d) => d.Estado == 1 ? L["LitigioAberto"] : L["LitigioResolvido"];
        protected string ResultadoText(DisputaVM d) => d.Resultado == 2 ? L["FicouLivre"] : d.Resultado == 1 ? L["MantemAlugada"] : "";

        private static DisputaVM Copy(DisputaVM source) => new()
        {
            Id = source.Id,
            Id_Fracao = source.Id_Fracao,
            Id_Arrendamento = source.Id_Arrendamento,
            Motivo = source.Motivo,
            Notas = source.Notas,
            DataInicio = source.DataInicio,
            DataResolucao = source.DataResolucao,
            Estado = source.Estado,
            Resultado = source.Resultado,
            FracaoDescricao = source.FracaoDescricao,
            ImovelDescricao = source.ImovelDescricao,
            Id_Imovel = source.Id_Imovel,
            Id_Inquilino = source.Id_Inquilino,
            NomeInquilino = source.NomeInquilino,
            EmLitigio = source.EmLitigio,
            DataInicioArrendamento = source.DataInicioArrendamento,
            DataPrimeiroPasso = source.DataPrimeiroPasso,
            DataUltimoPasso = source.DataUltimoPasso
        };
    }
}
