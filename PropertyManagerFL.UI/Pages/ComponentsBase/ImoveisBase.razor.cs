using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using PropertyManagerFL.Application.Interfaces.Services.AppManager;
using PropertyManagerFL.Application.Interfaces.Services.Validation;
using PropertyManagerFL.Application.ViewModels.Fracoes;
using PropertyManagerFL.Application.ViewModels.Imoveis;
using PropertyManagerFL.Application.ViewModels.LookupTables;
using PropertyManagerFL.UI.DirtyTracking;
using Syncfusion.Blazor.Grids;
using Syncfusion.Blazor.Notifications;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor.Spinner;
using System.Collections.Immutable;
using static PropertyManagerFL.Application.Shared.Enums.AppDefinitions;


namespace PropertyManagerFL.UI.Pages.ComponentsBase
{

    /// <summary>
    /// Gestão de imóveis
    /// </summary>
    public class ImoveisBase : ComponentBase, IDisposable
    {
        [Inject] public IImovelService propertiesService { get; set; } = default!;
        [Inject] public IFracaoService unitsService { get; set; } = default!;
        [Inject] protected IValidationService validatorService { get; set; } = default!;
        [Inject] public IWebHostEnvironment hostingEnvironment { get; set; } = default!;
        [Inject] public IStringLocalizer<App> L { get; set; } = default!;
        [Inject] public NavigationManager Nav { get; set; } = default!;

        protected IEnumerable<ImovelVM>? properties { get; set; }
        protected IEnumerable<ImovelVM>? allProperties { get; set; }
        protected IEnumerable<FracaoVM>? units { get; set; }
        protected IEnumerable<FracaoVM>? allUnits { get; set; }

        /// <summary>
        /// Mostra também frações alienadas no detalhe.
        /// </summary>
        protected bool ShowAllProperties { get; set; } = true;

        protected bool AlienationDialogVisibility { get; set; }
        protected AlienacaoPreflightVM? AlienationPreflight { get; set; }
        protected AlienarFracaoRequest AlienationRequest { get; set; } = new();
        protected bool AlienationLegalConfirmed { get; set; }
        protected bool AlienationNoUndoConfirmed { get; set; }
        protected string? AlienationTypedName { get; set; }
        protected bool AlienationBusy { get; set; }

        protected IEnumerable<LookupTableVM> AlienationTypes => new List<LookupTableVM>
        {
            new() { Id = 1, Descricao = L["Venda"] },
            new() { Id = 2, Descricao = L["Doacao"] },
            new() { Id = 3, Descricao = L["Permuta"] },
            new() { Id = 4, Descricao = L["Outro"] }
        };
        protected ImovelVM? SelectedProperty { get; set; }
        protected FracaoVM? SelectedUnit { get; set; }
        protected SeguroVM? SelectedPolicy { get; set; }
        protected ImovelVM? OriginalPropertyData { get; set; }
        protected FracaoVM? OriginalUnitData { get; set; }
        protected OpcoesRegisto RecordMode { get; set; }
        protected int PropertyId { get; set; }
        protected int UnitId { get; set; }
        protected string? NewCaption { get; set; }
        protected string? EditCaption { get; set; }
        protected string? DeleteCaption { get; set; }

        protected string? DeletePropertyCaption;
        protected string? DeleteUnitCaption;
        protected bool DeletePropertyVisibility { get; set; }
        protected bool DeleteUnitVisibility { get; set; }

        protected bool AddEditPropertyVisibility { get; set; }
        protected bool AddEditUnitVisibility { get; set; }
        protected bool WarningVisibility { get; set; }
        protected string? WarningMessage { get; set; }

        public DialogEffect Effect = DialogEffect.Zoom;
        protected SfSpinner? SpinnerObj { get; set; }
        protected SfGrid<ImovelVM>? propertiesGridObj { get; set; }
        protected SfGrid<FracaoVM>? unitsObj { get; set; }
        protected SfToast? ToastObj { get; set; }



        protected bool IsDirty = false;

        protected bool CheckDirtyForNavigation()
        {
            return (AddEditPropertyVisibility && DirtyState.HasChanges(SelectedProperty, OriginalPropertyData))
                || (AddEditUnitVisibility && DirtyState.HasChanges(SelectedUnit, OriginalUnitData));
        }
        protected List<string> ValidationsMessages = new();
        public bool ErrorVisibility { get; set; } = false;

        protected Modules modulo { get; set; }
        protected AlertMessageType? alertMessageType = AlertMessageType.Info;

        protected string? ToastTitle;
        protected string? ToastMessage;
        protected string? ToastCss;
        protected string? ToastIcon;

        protected List<NovaImagemFracao>? UnitImages { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ToastTitle = "";
            ToastMessage = "";
            ToastCss = "";
            ToastIcon = "";

            OriginalPropertyData = new();
            OriginalUnitData = new();

            AddEditPropertyVisibility = false;
            AddEditUnitVisibility = false;

            DeletePropertyVisibility = false;
            DeleteUnitVisibility = false;

            WarningVisibility = false;
            WarningMessage = "";

            PropertyId = 0;
            UnitId = 0;

            IsDirty = false;

            await RefreshData();
        }

        protected async Task RefreshData()
        {
            allProperties = (await GetAllProperties()).ToList();
            allUnits = (await unitsService!.GetAll() ?? Enumerable.Empty<FracaoVM>()).ToList();
            ApplyPropertyFilter();

            if (!properties!.Any())
            {
                WarningMessage = L["TituloSemDadosParaMostrar"];
                WarningVisibility = true;
            }
            else
            {
                WarningVisibility = false;
            }
        }

        protected void SetShowAllProperties(bool showAll)
        {
            ShowAllProperties = showAll;
            ApplyPropertyFilter();
            StateHasChanged();
        }

        protected void ApplyPropertyFilter()
        {
            // Imóvel não é unidade de aluguer: mostrar todos (Ativo/Histórico vem da fração/património).
            var source = allProperties ?? Enumerable.Empty<ImovelVM>();
            properties = source.OrderBy(p => p.Id).ToList();
        }

        /// <summary>
        /// Get all properties
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<ImovelVM>> GetAllProperties()
        {
            IEnumerable<ImovelVM>? propertiesList = (await propertiesService!.GetAll())?.ToList();
            if (propertiesList is null)
                return Enumerable.Empty<ImovelVM>();

            propertiesList.OrderByDescending(p => p.Id);
            return propertiesList;
        }
        /// <summary>
        /// Get specific property unit
        /// </summary>
        /// <returns></returns>
        public IEnumerable<FracaoVM> GetProperty_Units(int id)
        {
            var source = allUnits ?? Enumerable.Empty<FracaoVM>();
            return source
                .Where(u => u.Id_Imovel == id && (ShowAllProperties || !u.IsAlienada))
                .OrderBy(u => u.Id)
                .ToList();
        }

        protected async Task PropertyDoubleClickHandler(RecordDoubleClickEventArgs<ImovelVM> args)
        {
            if (args.RowData.IsHistorical)
            {
                await OnViewPropertyClicked(args.RowData);
                return;
            }

            IsDirty = false;
            PropertyId = args!.RowData!.Id;
            modulo = Modules.Imoveis;
            SelectedProperty = await propertiesService!.GetImovel_ById(PropertyId);
            OriginalPropertyData = DirtyState.Snapshot(SelectedProperty);

            AddEditPropertyVisibility = true;
            EditCaption = L["EditMsg"] + " " + L["TituloImovel"];
            RecordMode = OpcoesRegisto.Gravar;
            units = await unitsService!.GetFracoes_Imovel(PropertyId);
        }

        protected async Task ToolbarClickHandler(Syncfusion.Blazor.Navigations.ClickEventArgs args)
        {
            if (args.Item.Id == "Properties_Grid_pdfexport")
            {
                await PdfExport();
            }
            if (args.Item.Text == L["TituloExpandir"])
            {
                await propertiesGridObj!.ExpandAllDetailRowAsync();
            }
            if (args.Item.Text == L["TituloRecolher"])
            {
                await propertiesGridObj!.CollapseAllDetailRowAsync();
            }
        }

        protected List<PdfHeaderFooterContent> FooterContent = new List<PdfHeaderFooterContent>
        {
                new PdfHeaderFooterContent()
                {
                    Type = ContentType.Text, Value = $"Emissão: {DateTime.Now.ToShortDateString()}",
                    Position = new PdfPosition() { X =0, Y = 20
                 },
                 Style = new PdfContentStyle()
                 {
                        TextBrushColor = "#C0C0C0", FontSize = 12 },
                        PageNumberType = PdfPageNumberType.Numeric
                 },
                new PdfHeaderFooterContent()
                {
                    Type = ContentType.PageNumber,
                    PageNumberType = PdfPageNumberType.Numeric,
                    Position = new PdfPosition() { X = 550, Y = 20
                },
                Style = new PdfContentStyle()
                {
                    TextBrushColor = "#000000",
                    FontSize = 12,
                    HAlign = PdfHorizontalAlign.Center }
            }
        };

        protected async Task PdfExport()
        {

            WarningMessage = "";
            WarningVisibility = false;

            PdfExportProperties ExportProperties = new PdfExportProperties();

            PdfTheme Theme = new PdfTheme();

            PdfBorder HeaderBorder = new PdfBorder();
            HeaderBorder.Color = "#C0C0C0";

            PdfThemeStyle HeaderThemeStyle = new PdfThemeStyle()
            {
                FontColor = "#C0C0C0",
                FontName = "Calibri",
                FontSize = 11,
                Bold = true,
                Border = HeaderBorder
            };
            Theme.Header = HeaderThemeStyle;

            PdfThemeStyle RecordThemeStyle = new PdfThemeStyle()
            {
                FontColor = "#000000",
                FontName = "Calibri",
                FontSize = 9
            };
            Theme.Record = RecordThemeStyle;

            PdfThemeStyle CaptionThemeStyle = new PdfThemeStyle()
            {
                FontColor = "#00FF00",
                FontName = "Calibri",
                FontSize = 10,
                Bold = true

            };
            Theme.Caption = CaptionThemeStyle;

            var selectedRecord = await propertiesGridObj!.GetSelectedRecordsAsync();

            int _propertyId;
            string? propertyAddress;
            string? propertyPhoto;
            string? propertyDescription;
            string? propertyCountyParish;
            string? propertyCounty;
            string? propertyDoorNumber;
            string? propertyConstructionYear;
            string? propertyConservationState;
            string? propertyHasElevator;

            if (selectedRecord.Count() > 0)
            {
                _propertyId = selectedRecord.First().Id;
                propertyDescription = selectedRecord.First().Descricao;
                propertyAddress = selectedRecord.First().Morada;
                propertyCountyParish = selectedRecord.First().FreguesiaImovel;
                propertyCounty = selectedRecord.First().ConcelhoImovel;
                propertyDoorNumber = selectedRecord.First().Numero;
                propertyConstructionYear = selectedRecord.First().AnoConstrucao;
                propertyConservationState = selectedRecord.First().EstadoConservacao;
                propertyHasElevator = selectedRecord.First().Elevador ? "Sim" : "Não";
                propertyPhoto = Path.Combine(hostingEnvironment!.WebRootPath, "uploads", "properties", selectedRecord!.First().Foto!);

                byte[] imageArray = File.ReadAllBytes(propertyPhoto);
                string base64ImageRepresentation = Convert.ToBase64String(imageArray);

                List<PdfHeaderFooterContent> PropertyHeaderContent = new List<PdfHeaderFooterContent>
                {
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="RESUMO DO IMÓVEL", Position = new PdfPosition() { X = 220, Y = 0 }, Style = new PdfContentStyle() { TextBrushColor = "#000000", FontSize = 20} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Descrição", Position = new PdfPosition() { X = 300, Y = 50 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Construção", Position = new PdfPosition() { X = 590, Y = 50 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyDescription, Position = new PdfPosition() { X = 300, Y = 65 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value= propertyConstructionYear, Position = new PdfPosition() { X = 590, Y = 65 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },

                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Morada", Position = new PdfPosition() { X = 300, Y = 90 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Porta", Position = new PdfPosition() { X = 590, Y = 90 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyAddress, Position = new PdfPosition() { X = 300, Y = 105 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value= propertyDoorNumber, Position = new PdfPosition() { X = 590, Y = 105 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },

                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Freguesia", Position = new PdfPosition() { X = 300, Y = 130 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Concelho", Position = new PdfPosition() { X = 590, Y = 130 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyCountyParish, Position = new PdfPosition() { X = 300, Y = 145 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyCounty, Position = new PdfPosition() { X = 590, Y = 145 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },

                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Elevador", Position = new PdfPosition() { X = 590, Y = 210 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyHasElevator, Position = new PdfPosition() { X = 590, Y = 225 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },

                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Estado Conservação", Position = new PdfPosition() { X = 590, Y = 250 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878"} },
                     new PdfHeaderFooterContent() { Type = ContentType.Text, Value=propertyConservationState, Position = new PdfPosition() { X = 590, Y = 265 }, Style = new PdfContentStyle() { TextBrushColor = "#000000"} },

                     new PdfHeaderFooterContent()
                     {
                         Type = ContentType.Image,
                         Src = base64ImageRepresentation,
                         Position = new PdfPosition() { X = 20, Y = 50 },
                         Size= new PdfSize()
                         {
                             Height= 150, Width=200
                         }
                     },
                    new PdfHeaderFooterContent() { Type = ContentType.Text, Value="FL Soft Systems", Position = new PdfPosition() { X = 20, Y = 255 }, Style = new PdfContentStyle() { TextBrushColor = "#C67878", FontSize = 15} },
                    new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Rua José Joaquim Marques, 999 9 E", Position = new PdfPosition() { X = 20, Y = 280 }, Style = new PdfContentStyle() { TextBrushColor = "#000000", FontSize = 10} },
                    new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Tel +351 937 111 222", Position = new PdfPosition() { X = 20, Y = 295 }, Style = new PdfContentStyle() { TextBrushColor = "#000000", FontSize = 10} },
                    new PdfHeaderFooterContent() { Type = ContentType.Text, Value="Montijo - Portugal", Position = new PdfPosition() { X = 20, Y = 310 }, Style = new PdfContentStyle() { TextBrushColor = "#000000", FontSize = 10} },
                };

                List<PdfHeaderFooterContent> PropertyFooterContent = new List<PdfHeaderFooterContent>
                {
                    new PdfHeaderFooterContent()
                    {
                        Type = ContentType.Text, Value = $"Emissão: {DateTime.Now.ToShortDateString()}",
                        Position = new PdfPosition() { X =0, Y = 20
                     },
                     Style = new PdfContentStyle()
                     {
                            TextBrushColor = "#C0C0C0", FontSize = 12 },
                            PageNumberType = PdfPageNumberType.Numeric
                     },
                    new PdfHeaderFooterContent()
                    {
                        Type = ContentType.PageNumber,
                        PageNumberType = PdfPageNumberType.Numeric,
                        Position = new PdfPosition() { X = 550, Y = 20
                    },
                    Style = new PdfContentStyle()
                    {
                        TextBrushColor = "#000000",
                        FontSize = 12,
                        HAlign = PdfHorizontalAlign.Center }
                    },
                };

                ExportProperties.Header = new PdfHeader()
                {
                    FromTop = 0,
                    Height = 360,
                    Contents = PropertyHeaderContent
                };

                ExportProperties.Footer = new PdfFooter()
                {
                    Height = 40,
                    Contents = PropertyFooterContent,
                    FromBottom = 5
                };


                var detailDataSource = await unitsService!.GetFracoes_Imovel(_propertyId); // grid detail records (propertyUnits)
                ExportProperties.DataSource = detailDataSource;
            }
            else
            {
                WarningMessage = L["Selecione Imóvel, p.f."];
                WarningVisibility = true;
                return;
            }

            ExportProperties.Theme = Theme;
            ExportProperties.DisableAutoFitWidth = true;
            ExportProperties.IsRepeatHeader = true;
            ExportProperties.HierarchyExportMode = HierarchyExportMode.Expanded;
            ExportProperties.FileName = $"Properties_{DateTime.Now.ToFileTime()}.pdf";

            ExportProperties.Columns = new List<GridColumn>()
            {
                #pragma warning disable BL0005
                new GridColumn(){ Field="Descricao", HeaderText=L["Fração"], TextAlign=TextAlign.Left, Width="200"},
                new GridColumn(){ Field="Andar", HeaderText=L["Andar"],   TextAlign=TextAlign.Center, Width="50"},
                new GridColumn(){ Field="Lado", HeaderText=L["Lado"],   TextAlign=TextAlign.Center, Width="50"},
                new GridColumn(){ Field="ValorRenda", HeaderText=L["Renda"], TextAlign=TextAlign.Right, Width="60"},
                new GridColumn(){ Field="TipoPropriedade", HeaderText=L["Tipo"], TextAlign=TextAlign.Left, Width="150"}
            };

            await propertiesGridObj!.ExportToPdfAsync(ExportProperties);

        }



        /// <summary>
        /// Command buttons handler
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public async Task OnPropertyCommandClicked(CommandClickEventArgs<ImovelVM> args)
        {
            IsDirty = false;
            PropertyId = args!.RowData!.Id;
            modulo = Modules.Imoveis;
            DeletePropertyCaption = "";
            DeleteUnitCaption = "";

            SelectedProperty = await propertiesService!.GetImovel_ById(PropertyId);
            OriginalPropertyData = DirtyState.Snapshot(SelectedProperty);

            DeletePropertyCaption = SelectedProperty.Descricao;

            if (args!.RowData!.IsHistorical)
            {
                ShowInfoAlert(L["TituloImovel"], L["ImovelHistoricoReadOnly"]);
                return;
            }

            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                AddEditPropertyVisibility = true;
                EditCaption = L["EditMsg"] + " " + L["TituloImovel"];
                RecordMode = OpcoesRegisto.Gravar;
                units = await unitsService!.GetFracoes_Imovel(PropertyId);
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                DeleteCaption = L["DeleteMsg"] + " " + L["TituloImovel"];
                DeletePropertyVisibility = true;
            }
        }

        protected async Task UnitDoubleClickHandler(RecordDoubleClickEventArgs<FracaoVM> args)
        {
            if (args.RowData.IsAlienada || args.RowData.EmLitigio)
            {
                if (args.RowData.EmLitigio)
                    ShowInfoAlert(L["TituloFracao"], L["FracaoEmLitigioReadOnly"]);

                await OnViewUnitClicked(args.RowData);
                return;
            }

            IsDirty = false;
            UnitId = args!.RowData!.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = await unitsService!.GetFracao_ById(UnitId);
            SelectedUnit.Apolice = await unitsService.GetApoliceFracao_ById(UnitId);
            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);
            EditCaption = L["EditMsg"] + " " + L["TituloFracao"];
            RecordMode = OpcoesRegisto.Gravar;
            AddEditUnitVisibility = true;
        }

        /// <summary>
        ///  Command handler for editing/deleting property units
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public async Task OnUnitCommandClicked(CommandClickEventArgs<FracaoVM> args)
        {
            IsDirty = false;
            UnitId = args!.RowData!.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = await unitsService!.GetFracao_ById(UnitId);
            SelectedUnit.Apolice = await unitsService.GetApoliceFracao_ById(UnitId);

            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);

            DeleteUnitCaption = SelectedUnit.Descricao;

            if (SelectedUnit.IsAlienada)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoAlienadaReadOnly"]);
                return;
            }
            if (SelectedUnit.EmLitigio)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoEmLitigioReadOnly"]);
                return;
            }

            if (args!.CommandColumn!.Type == CommandButtonType.Edit)
            {
                EditCaption = L["EditMsg"] + " " + L["TituloFracao"];
                RecordMode = OpcoesRegisto.Gravar;
                AddEditUnitVisibility = true;
            }

            if (args.CommandColumn.Type == CommandButtonType.Delete)
            {
                DeleteCaption = L["DeleteMsg"] + " " + L["TituloFracao"];
                DeleteUnitVisibility = true;
            }
        }

        // ---- Ações por template (a alienação não usa command columns) ----

        public async Task OnEditPropertyClicked(ImovelVM property)
        {
            if (property.IsHistorical)
            {
                await OnViewPropertyClicked(property);
                return;
            }

            IsDirty = false;
            PropertyId = property.Id;
            modulo = Modules.Imoveis;
            SelectedProperty = await propertiesService!.GetImovel_ById(PropertyId);
            OriginalPropertyData = DirtyState.Snapshot(SelectedProperty);
            EditCaption = L["EditMsg"] + " " + L["TituloImovel"];
            RecordMode = OpcoesRegisto.Gravar;
            units = await unitsService!.GetFracoes_Imovel(PropertyId);
            AddEditPropertyVisibility = true;
        }

        public async Task OnViewPropertyClicked(ImovelVM property)
        {
            IsDirty = false;
            PropertyId = property.Id;
            modulo = Modules.Imoveis;
            SelectedProperty = await propertiesService!.GetImovel_ById(PropertyId);
            OriginalPropertyData = DirtyState.Snapshot(SelectedProperty);
            EditCaption = L["TituloVisualizarImovel"];
            RecordMode = OpcoesRegisto.Consultar;
            units = await unitsService!.GetFracoes_Imovel(PropertyId);
            AddEditPropertyVisibility = true;
        }

        public void OnDeletePropertyClicked(ImovelVM property)
        {
            if (!property.CanDelete)
            {
                ShowInfoAlert(L["TituloImovel"], L["ImovelComFracoesNaoApagavel"]);
                return;
            }

            IsDirty = false;
            PropertyId = property.Id;
            modulo = Modules.Imoveis;
            SelectedProperty = property;
            DeletePropertyCaption = property.Descricao;
            DeleteCaption = L["DeleteMsg"] + " " + L["TituloImovel"];
            DeletePropertyVisibility = true;
        }

        public async Task OnViewUnitClicked(FracaoVM unit)
        {
            IsDirty = false;
            UnitId = unit.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = await unitsService!.GetFracao_ById(UnitId);
            SelectedUnit.Apolice = await unitsService.GetApoliceFracao_ById(UnitId);
            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);
            EditCaption = L["TituloVisualizarFracao"];
            RecordMode = OpcoesRegisto.Consultar;
            AddEditUnitVisibility = true;
        }

        public void OnViewDisputeForUnit(FracaoVM unit)
        {
            Nav.NavigateTo($"/litigios?fracaoId={unit.Id}");
        }

        public async Task OnEditUnitClicked(FracaoVM unit)
        {
            if (unit.IsAlienada || unit.EmLitigio)
            {
                if (unit.EmLitigio)
                    ShowInfoAlert(L["TituloFracao"], L["FracaoEmLitigioReadOnly"]);
                await OnViewUnitClicked(unit);
                return;
            }

            IsDirty = false;
            UnitId = unit.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = await unitsService!.GetFracao_ById(UnitId);
            SelectedUnit.Apolice = await unitsService.GetApoliceFracao_ById(UnitId);
            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);
            EditCaption = L["EditMsg"] + " " + L["TituloFracao"];
            RecordMode = OpcoesRegisto.Gravar;
            AddEditUnitVisibility = true;
        }

        public void OnDeleteUnitClicked(FracaoVM unit)
        {
            if (unit.EmLitigio)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoEmLitigioReadOnly"]);
                return;
            }
            if (!unit.CanDelete)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoComHistoricoNaoApagavel"]);
                return;
            }

            IsDirty = false;
            UnitId = unit.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = unit;
            DeleteUnitCaption = unit.Descricao;
            DeleteCaption = L["DeleteMsg"] + " " + L["TituloFracao"];
            DeleteUnitVisibility = true;
        }

        public async Task OnAlienateUnitClicked(FracaoVM unit)
        {
            if (unit.EmLitigio)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoEmLitigioReadOnly"]);
                return;
            }
            IsDirty = false;
            UnitId = unit.Id;
            modulo = Modules.Fracoes;
            SelectedUnit = await unitsService!.GetFracao_ById(UnitId);

            AlienationPreflight = await unitsService.GetAlienacaoPreflight(UnitId);
            AlienationRequest = new AlienarFracaoRequest
            {
                Id = UnitId,
                DataAlienacao = DateTime.Today,
                TipoAlienacao = (int)TipoAlienacao.Venda
            };
            AlienationLegalConfirmed = false;
            AlienationNoUndoConfirmed = false;
            AlienationTypedName = string.Empty;

            if (AlienationPreflight is null)
            {
                ShowInfoAlert(L["Alienar"], L["FracaoNaoEncontrada"]);
                return;
            }

            if (AlienationPreflight.HasActiveLease)
            {
                ShowWarningAlert(L["Alienar"], L["AlienacaoContratoAtivo"]);
                return;
            }

            if (AlienationPreflight.HasPendingRents)
            {
                ShowWarningAlert(L["Alienar"], L["AlienacaoLoteTemporario"]);
                return;
            }

            if (AlienationPreflight.HasDebt)
            {
                ShowWarningAlert(L["Alienar"], L["AlienacaoComDivida"]);
                return;
            }

            AlienationDialogVisibility = true;
        }

        protected string AlienationTypeLabel(int? tipo) => tipo switch
        {
            1 => L["Venda"],
            2 => L["Doacao"],
            3 => L["Permuta"],
            4 => L["Outro"],
            _ => string.Empty
        };

        protected string AlienationStateLabel(int? tipo) => tipo switch
        {
            1 => L["Vendida"],
            2 => L["Doada"],
            3 => L["Permutada"],
            4 => L["Transferida"],
            _ => L["ForaDoPatrimonio"]
        };

        protected bool CanConfirmAlienation =>
            AlienationPreflight is not null
            && AlienationPreflight.CanAlienate
            && AlienationLegalConfirmed
            && AlienationNoUndoConfirmed
            && !string.IsNullOrWhiteSpace(AlienationTypedName)
            && string.Equals(AlienationTypedName.Trim(), SelectedUnit?.Descricao?.Trim(), StringComparison.OrdinalIgnoreCase);

        public async Task ConfirmAlienation()
        {
            if (!CanConfirmAlienation || AlienationBusy)
                return;

            AlienationBusy = true;
            try
            {
                var result = await unitsService!.AlienarFracao(AlienationRequest);
                AlienationDialogVisibility = false;

                if (result.Success)
                {
                    ToastTitle = L["Alienar"];
                    ToastCss = "e-toast-success";
                    ToastIcon = "fas fa-check";
                    ToastMessage = L["AlienacaoSucesso"];
                    await RefreshData();

                    StateHasChanged();
                    await Task.Delay(100);
                    await ToastObj!.ShowAsync();
                    return;
                }

                ShowWarningAlert(L["Alienar"], AlienationErrorMessage(result.Code, result.Message));
                StateHasChanged();
            }
            finally
            {
                AlienationBusy = false;
            }
        }

        public void CancelAlienation()
        {
            AlienationDialogVisibility = false;
            AlienationPreflight = null;
            AlienationTypedName = string.Empty;
            AlienationLegalConfirmed = false;
            AlienationNoUndoConfirmed = false;
        }

        private string AlienationErrorMessage(string code, string fallback)
        {
            return code switch
            {
                "ACTIVE_LEASE" => L["AlienacaoContratoAtivo"],
                "HAS_DEBT" => L["AlienacaoComDivida"],
                "PENDING_RENTS" => L["AlienacaoLoteTemporario"],
                "ALREADY_ALIENATED" => L["FracaoAlienadaReadOnly"],
                "INVALID_DATE" => L["AlienacaoDataInvalida"],
                "INVALID_TYPE" => L["AlienacaoTipoInvalido"],
                _ => string.IsNullOrWhiteSpace(fallback) ? L["AlienacaoFalhou"] : fallback
            };
        }

        private void ShowInfoAlert(string title, string message)
        {
            WarningMessage = $"{title}: {message}";
            WarningVisibility = true;
        }

        private void ShowWarningAlert(string title, string message)
        {
            WarningMessage = $"{title}: {message}";
            WarningVisibility = true;
        }

        /// <summary>
        /// Validate and update selected property in the grid (if changed)
        /// </summary>
        /// <returns></returns>
        public async Task SavePropertytData()
        {
            if (RecordMode == OpcoesRegisto.Consultar)
                return;

            IsDirty = false;
            ErrorVisibility = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            if (allProperties?.FirstOrDefault(p => p.Id == SelectedProperty?.Id)?.IsHistorical == true)
            {
                ShowInfoAlert(L["TituloImovel"], L["ImovelHistoricoReadOnly"]);
                return;
            }

            ValidationsMessages = validatorService!.ValidatePropertyEntries(SelectedProperty!);

            if (ValidationsMessages == null)
            {
                if (RecordMode == OpcoesRegisto.Gravar)
                {
                    //CheckIfPropertyData_Changed(); // 08/2022
                    //if (IsDirty) // registo alterado
                    //{
                    //    var updateOk = await propertiesService!.AtualizaImovel(SelectedProperty!.Id, SelectedProperty);
                    //}
                    ToastTitle = L["btnSalvar"] + " " + L["TituloImovel"];

                    // TODO validate insurance and condominium data

                    var updateOk = await propertiesService!.AtualizaImovel(SelectedProperty!.Id, SelectedProperty);
                    if (updateOk)
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = L["SuccessUpdate"];
                        ToastIcon = "fas fa-check";
                    }
                    else
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = L["MSG_ApiError"];
                        ToastIcon = "fas fa-exclamation";
                    }
                }

                else // Insert
                {
                    ToastTitle = L["NewMsg"] + " " + L["TituloImovel"];
                    if (string.IsNullOrEmpty(SelectedProperty!.Foto))
                    {
                        ValidationsMessages = new List<string> { L["Escolha foto da propriedade, p.f."] };
                        ErrorVisibility = true;
                        return;

                    }
                    var insertOk = await propertiesService!.InsereImovel(SelectedProperty!);
                    if (insertOk)
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = L["SuccessUpdate"];
                        ToastIcon = "fas fa-check";
                    }
                    else
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = L["FalhaCriacaoRegisto"];
                        ToastIcon = "fas fa-exclamation";
                    }
                }

                AddEditPropertyVisibility = false;

                StateHasChanged();
                await Task.Delay(100);
                await ToastObj!.ShowAsync();

                await RefreshData();
                await propertiesGridObj!.Refresh();
            }
            else
            {
                //AddEditPropertyVisibility = true;
                ErrorVisibility = true;
                await Task.Delay(100);
                await SpinnerObj!.HideAsync();
            }
        }

        /// <summary>
        /// Save selected unit data
        /// </summary>
        /// <returns></returns>
        public async Task SaveUnitData()
        {
            if (RecordMode == OpcoesRegisto.Consultar)
                return;

            IsDirty = false;
            WarningMessage = string.Empty;
            WarningVisibility = false;

            if (SelectedUnit?.IsAlienada == true)
            {
                ShowInfoAlert(L["TituloFracao"], L["FracaoAlienadaReadOnly"]);
                return;
            }

            ValidationsMessages = validatorService!.ValidateUnitEntries(SelectedUnit!);

            if (ValidationsMessages == null)
            {
                bool success = false;
                if (RecordMode == OpcoesRegisto.Gravar)
                {
                    ToastTitle = L["EditMsg"] + " " + L["TituloFracao"];

                    var unitUpdated = await unitsService!.AtualizaFracao(SelectedUnit!.Id, SelectedUnit);
                    success = unitUpdated;
                    if (unitUpdated)
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = L["SuccessUpdate"];
                        ToastIcon = "fas fa-check";
                    }
                    else
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = L["FalhaGravacaoRegisto"];
                        ToastIcon = "fas fa-exclamation";
                    }
                }

                else // Insert
                {
                    ToastTitle = L["NewMsg"] + " " + L["TituloFracao"];

                    var unitInserted = await unitsService!.InsereFracao(SelectedUnit!);
                    success = unitInserted;
                    if (unitInserted)
                    {
                        ToastCss = "e-toast-success";
                        ToastMessage = L["SuccessUpdate"];
                        ToastIcon = "fas fa-check";
                    }
                    else
                    {
                        ToastCss = "e-toast-danger";
                        ToastMessage = L["FalhaCriacaoRegisto"];
                        ToastIcon = "fas fa-exclamation";
                    }
                }

                AddEditUnitVisibility = false;
                if (success)
                {
                    await RefreshData();
                }

                StateHasChanged();
                await Task.Delay(100);
                await ToastObj!.ShowAsync();

                if (success)
                {
                    await propertiesGridObj!.Refresh();
                }
            }
            else
            {
                //AddEditUnitVisibility = false;
                await Task.Delay(100);
                await SpinnerObj!.HideAsync();
                WarningMessage = $"{ValidationsMessages[0]}";
                ErrorVisibility = true;
            }
        }


        private void CheckIfPropertyData_Changed()
        {
            IsDirty = DirtyState.HasChanges(SelectedProperty, OriginalPropertyData);
        }

        private void CheckIfUnitData_Changed()
        {
            IsDirty = DirtyState.HasChanges(SelectedUnit, OriginalUnitData);
        }

        /// <summary>
        ///  Prepare data to create unit
        /// </summary>
        /// <param name="args"></param>
        public async Task onAddUnit(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            var property = allProperties?.FirstOrDefault(p => p.Id == PropertyId);
            if (property?.IsHistorical == true)
            {
                ShowInfoAlert(L["TituloImovel"], L["ImovelHistoricoReadOnly"]);
                return;
            }

            var livreId = await unitsService!.GetIDSituacao_ByCodigo("LIVRE");
            if (livreId <= 0)
            {
                ShowWarningAlert(L["TituloSituacao"], L["SituacaoLivreEmFalta"]);
                return;
            }

            RecordMode = OpcoesRegisto.Inserir;
            IsDirty = false;
            modulo = Modules.Fracoes;
            NewCaption = L["NewMsg"] + " " + L["TituloFracao"];
            SelectedUnit = new FracaoVM()
            {
                Ativa = true,
                Descricao = "",
                AreaBrutaPrivativa = 0,
                AreaBrutaDependente = 0,
                CasasBanho = 1,
                CozinhaEquipada = false,
                Varanda = true,
                Terraco = false,
                Garagem = false,
                Arrecadacao = true,
                GasCanalizado = true,
                LugarEstacionamento = false,
                Fotos = false,
                Notas = "",
                Tipologia = 1,
                ID_CertificadoEnergetico = 3,
                Matriz = "",
                LicencaHabitacao = "",
                DataEmissaoLicencaHabitacao = DateTime.UtcNow,
                Andar = "",
                Lado = "",
                AnoUltAvaliacao = DateTime.Today.Year.ToString(),
                ValorUltAvaliacao = 0,
                ValorRenda = 0,
                Id_TipoPropriedade = 1,
                Id_Imovel = PropertyId,
                Situacao = livreId,
                Conservacao = 1,
                Apolice = new()
                {
                    Apolice = string.Empty,
                    Notas = string.Empty,
                    Premio = 0
                }
            };
            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);

            AddEditUnitVisibility = true;
        }

        /// <summary>
        /// Prepare record for creation
        /// </summary>
        /// <param name="args"></param>
        public void onAddProperty(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
        {
            RecordMode = OpcoesRegisto.Inserir;
            IsDirty = false;
            modulo = Modules.Imoveis;
            NewCaption = L["NewMsg"] + " " + L["TituloImovel"];

            SelectedProperty = new ImovelVM()
            {
                AnoConstrucao = DateTime.UtcNow.Year.ToString(),
                CodPst = "",
                CodPstEx = "",
                ConcelhoImovel = "",
                Conservacao = 1,
                DataUltimaInspecaoGas = DateTime.UtcNow,
                Descricao = "",
                Elevador = false,
                FreguesiaImovel = "",
                Morada = "",
                Notas = "",
                Numero = ""
            };
            OriginalPropertyData = DirtyState.Snapshot(SelectedProperty);

            AddEditPropertyVisibility = true;
        }


        /// <summary>
        /// Close Add/Edit dialog
        /// </summary>
        protected void CloseEditDialog()
        {
            ErrorVisibility = false;

            switch (modulo)
            {
                case Modules.Imoveis:
                    IsDirty = DirtyState.HasChanges(SelectedProperty, OriginalPropertyData);
                    if (!IsDirty)
                        AddEditPropertyVisibility = false;
                    break;

                case Modules.Fracoes:
                    IsDirty = DirtyState.HasChanges(SelectedUnit, OriginalUnitData);
                    if (!IsDirty)
                        AddEditUnitVisibility = false;
                    break;
            }
        }

        protected void ContinueEdit()
        {
            IsDirty = false;

            switch (modulo)
            {
                case Modules.Imoveis:
                    AddEditPropertyVisibility = true;
                    break;
                case Modules.Fracoes:
                    AddEditUnitVisibility = true;
                    break;
            }
        }

        protected void IgnoreChangesAlert()
        {
            IsDirty = false;
            ErrorVisibility = false;
            switch (modulo)
            {
                case Modules.Imoveis:
                    SelectedProperty = DirtyState.Snapshot(OriginalPropertyData) ?? new ImovelVM();
                    AddEditPropertyVisibility = false;
                    break;
                case Modules.Fracoes:
                    SelectedUnit = DirtyState.Snapshot(OriginalUnitData) ?? new FracaoVM();
                    AddEditUnitVisibility = false;
                    break;
            }
        }

        public async Task ConfirmDeleteYes()
        {
            WarningVisibility = false;
            WarningMessage = "";
            ToastTitle = L["DeleteMsg"] + " " + L["TituloImovel"];

            try
            {
                switch (modulo)
                {
                    case Modules.Imoveis:
                        DeletePropertyVisibility = false;
                        var resultOk = await propertiesService!.ApagaImovel(SelectedProperty!.Id);
                        if (resultOk)
                        {
                            await RefreshData();
                            await propertiesGridObj!.Refresh();
                            ToastCss = "e-toast-success";
                            ToastMessage = L["SuccessUpdate"];
                            ToastIcon = "fas fa-check";

                        }
                        else
                        {
                            ToastCss = "e-toast-danger";
                            ToastMessage = L["Não foi possível concluir operação. Imóvel com frações associadas!"];
                            ToastIcon = "fas fa-exclamation";
                        }
                        break;
                    case Modules.Fracoes:
                        ToastTitle = L["Apagar Fração"];
                        try
                        {
                            // todo - delete images references, insurance and condominium data
                            await unitsService!.ApagaFracao(SelectedUnit!.Id);
                            DeleteUnitVisibility = false;
                            await RefreshData();
                            await propertiesGridObj!.Refresh();
                            ToastCss = "e-toast-success";
                            ToastMessage = L["SuccessUpdate"];
                            ToastIcon = "fas fa-check";
                        }
                        catch (Exception ex)
                        {
                            ToastCss = "e-toast-danger";
                            ToastMessage = L["Não foi possível concluir operação - Erro: {0}", ex.Message];
                            ToastIcon = "fas fa-exclamation";
                        }
                        break;
                }

                StateHasChanged();
                await Task.Delay(100);
                await ToastObj!.ShowAsync();


            }
            catch (Exception exc)
            {
                ToastTitle = L["Imóveis/Frações"];
                ToastCss = "e-toast-danger";
                ToastMessage = L["Erro no módulo de Imóveis/Frações: {0}", exc.Message];
                ToastIcon = "fas fa-exclamation";

                StateHasChanged();
                await Task.Delay(100);
                await ToastObj!.ShowAsync();
            }
        }

        public void ConfirmDeleteNo()
        {
            switch (modulo)
            {
                case Modules.Imoveis:
                    DeletePropertyVisibility = false;
                    break;
                case Modules.Fracoes:
                    DeleteUnitVisibility = false;
                    break;
            }
        }

        public void CloseValidationErrorBox()
        {
            ErrorVisibility = false;

            switch (modulo)
            {
                case Modules.Imoveis:
                    AddEditPropertyVisibility = true;
                    break;
                case Modules.Fracoes:
                    AddEditUnitVisibility = true;
                    break;
            }
        }

        protected async Task HideToast()
        {
            await ToastObj!.HideAsync();
        }

        protected void HandleImagesAdded(List<NovaImagemFracao> unitImages)
        {
            UnitImages = unitImages;
            SelectedUnit!.Imagens = UnitImages;
        }

        protected void HandleUnitModelInitialized()
        {
            // O AddEditFracao normaliza/defaults na abertura; o snapshot do dirty deve refletir o estado pós-init.
            OriginalUnitData = DirtyState.Snapshot(SelectedUnit);
            IsDirty = false;
        }

        public byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            using (var ms = new MemoryStream())
            {
                imageIn.Save(ms, imageIn.RawFormat);
                return ms.ToArray();
            }
        }

        public void Dispose()
        {
            SpinnerObj?.Dispose();
            propertiesGridObj?.Dispose();
            unitsObj?.Dispose(); // grid
            ToastObj?.Dispose();
        }
    }
}
