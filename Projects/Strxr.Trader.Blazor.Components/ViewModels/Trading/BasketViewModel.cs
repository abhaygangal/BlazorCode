using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using DevExpress.Blazor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Components.Dialogs;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Services.Cache.DataStore;
using Strxr.Trader.Blazor.Components.Services.StaticData;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Collections;
using Strxr.Trader.Common.FileServices;
using Strxr.Trader.Common.Json;
using Strxr.Trader.Common.Helpers;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Blazor.Components.Services.Kafka;
using System.Diagnostics;
using System.Reactive.Concurrency;
using CommunityToolkit.Mvvm.Messaging;
using Strxr.Trader.Common.EventAggregator;
using Timer = System.Timers.Timer;

namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public class BasketViewModel : StrxrViewModelBase
    {
        private readonly ILogger<BasketViewModel> _logger = CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<BasketViewModel>();
        private readonly KafkaConnectionManager _kafkaConnector = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<KafkaConnectionManager>();
        private readonly BasketOrdersService _basketOrderDs = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<BasketOrdersService>();
        private readonly StaticDataService _staticDs = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<StaticDataService>();
        private readonly FactoryHelper _factoryHelper = CommonStaticHelper.ServicesHelper.ServiceProvider.GetRequiredService<FactoryHelper>(); 
        private readonly IApplicationState _appState = CommonStaticHelper.ApplicationState;
        private int? _basketTranId;
        private int? _basketId;
        private string? _basketName;
        private string? _basketAction;
        private string? _location;
        private bool _coverLongStkPositions;
        private bool _coverShortStkPositions;
        private bool _sellCoveredCalls;
        private bool _buyProtectivePuts;
        private string? _sellCallsStrikeSelectionStrategy = BasketConstants.DeltaOptWriteStrategy;
        private string? _buyPutsStrikeSelectionStrategy = BasketConstants.DeltaOptWriteStrategy;
        private int? _sellCallsNearestExpirationDays = BasketConstants.SellCallsNearestExpirationDefault;
        private int? _buyPutsNearestExpirationDays = BasketConstants.BuyPutsNearestExpirationDefault;
        private decimal? _sellCallsStrikeNearestToDelta = BasketConstants.SellCallsNearestToDeltaDefault;
        private decimal? _buyPutsStrikeNearestToDelta = BasketConstants.BuyPutsNearestToDeltaDefault;
        private bool _closeAllPositions;
        private int? _version;
        private bool _sellCallsDeltaEditEnabled;
        private bool _sellPutsDeltaEditEnabled;
        private bool _sellCallsDaysEditEnabled;
        private bool _sellPutsDaysEditEnabled;
        private bool _dbBasketSelectionEnabled = true;
        private bool _fileBasketSelectionEnabled;

        private string _basketSource = BasketConstants.DataSourceDefault;
        private string _excelFileText;
        private ObservableCollection<FileName> _excelFilesSource = [];
        private FileName? _selectedExcelFile;
        private ObservableCollection<BasketViewModel> _dbBasketSource = [];
        private BasketViewModel? _selectedDbBasket;
        [JsonIgnore]
        public AsyncRelayCommand LoadBasketCmd { get; private set; }
        [JsonIgnore]
        public RelayCommand BrowseBasketCmd { get; private set; }
        [JsonIgnore]
        public AsyncRelayCommand SaveBasketTemplateCmd { get; private set; }
        [JsonIgnore]
        public AsyncRelayCommand SaveBasketToDbCmd { get; private set; }
        [JsonIgnore]
        public AsyncRelayCommand AddOrderCmd { get; private set; }
        [JsonIgnore]
        public AsyncRelayCommand<OrderViewModel?> DeleteOrderCmd { get; private set; }
        [JsonIgnore]
        public RelayCommand ClearOrdersCmd { get; private set; }
        [JsonIgnore]
        public AsyncRelayCommand AddMatchingOptionsCmd { get; private set; }

        private IToastNotificationService _toastService;
        private string _blazorComponentId;
        private DialogService _dlgService;
        private string _dbBasketText;
        private System.Timers.Timer? _marketDataTimer;
        private bool _ignoreTimerTicks;

        [JsonIgnore]
        public ObservableDictionaryCollection<OrderViewModel> BasketOrders { get; private set; } = [];

        [JsonPropertyName("basketTranId")]
        public int? BasketTranId
        {
            get => _basketTranId;
            set => SetProperty(ref _basketTranId, value);
        }

        [JsonPropertyName("basketId")]
        public int? BasketId
        {
            get => _basketId;
            set => SetProperty(ref _basketId, value);
        }

        [JsonPropertyName("basketName")]
        public string? BasketName
        {
            get => _basketName;
            set => SetProperty(ref _basketName, value);
        }

        [JsonPropertyName("basketAction")]
        public string? BasketAction
        {
            get => _basketAction;
            set => SetProperty(ref _basketAction, value);
        }

        [JsonPropertyName("location")]
        public string? Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("coverLongStkPositions")]
        public bool CoverLongStkPositions
        {
            get => _coverLongStkPositions;
            set => SetProperty(ref _coverLongStkPositions, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("coverShortStkPositions")]
        public bool CoverShortStkPositions
        {
            get => _coverShortStkPositions;
            set => SetProperty(ref _coverShortStkPositions, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("sellCoveredCalls")]
        public bool SellCoveredCalls
        {
            get => _sellCoveredCalls;
            set
            {
                if (SetProperty(ref _sellCoveredCalls, value))
                {
                    SellCallsDeltaEditEnabled = (SellCallsStrikeSelectionStrategy == BasketConstants.DeltaOptWriteStrategy) && value;
                    SellCallsDaysEditEnabled = value;
                }
            }
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("buyProtectivePuts")]
        public bool BuyProtectivePuts
        {
            get => _buyProtectivePuts;
            set
            {
                if (SetProperty(ref _buyProtectivePuts, value))
                {
                    SellPutsDeltaEditEnabled = (BuyPutsStrikeSelectionStrategy == BasketConstants.DeltaOptWriteStrategy) && value;
                    SellPutsDaysEditEnabled = value;
                }
            } 
        }

        [JsonPropertyName("sellCallsStrikeSelectionStrategy")]
        public string? SellCallsStrikeSelectionStrategy
        {
            get => _sellCallsStrikeSelectionStrategy;
            set
            {
                if (SetProperty(ref _sellCallsStrikeSelectionStrategy, value))
                {
                    SellCallsDeltaEditEnabled = (value == BasketConstants.DeltaOptWriteStrategy) && SellCoveredCalls;
                }
            }
        }

        [JsonPropertyName("buyPutsStrikeSelectionStrategy")]
        public string? BuyPutsStrikeSelectionStrategy
        {
            get => _buyPutsStrikeSelectionStrategy;
            set
            {
                if (SetProperty(ref _buyPutsStrikeSelectionStrategy, value))
                {
                    SellPutsDeltaEditEnabled = (value == BasketConstants.DeltaOptWriteStrategy) && BuyProtectivePuts;
                }
            }
        }

        [JsonPropertyName("sellCallsNearestExpirationDays")]
        public int? SellCallsNearestExpirationDays
        {
            get => _sellCallsNearestExpirationDays;
            set => SetProperty(ref _sellCallsNearestExpirationDays, value);
        }

        [JsonPropertyName("buyPutsNearestExpirationDays")]
        public int? BuyPutsNearestExpirationDays
        {
            get => _buyPutsNearestExpirationDays;
            set => SetProperty(ref _buyPutsNearestExpirationDays, value);
        }

        [JsonPropertyName("sellCallsStrikeNearestToDelta")]
        public decimal? SellCallsStrikeNearestToDelta
        {
            get => _sellCallsStrikeNearestToDelta;
            set => SetProperty(ref _sellCallsStrikeNearestToDelta, value);
        }

        [JsonPropertyName("buyPutsStrikeNearestToDelta")]
        public decimal? BuyPutsStrikeNearestToDelta
        {
            get => _buyPutsStrikeNearestToDelta;
            set => SetProperty(ref _buyPutsStrikeNearestToDelta, value);
        }

        [JsonConverter(typeof(BooleanYNConverter))]
        [JsonPropertyName("closeAllPositions")]
        public bool CloseAllPositions
        {
            get => _closeAllPositions;
            set => SetProperty(ref _closeAllPositions, value);
        }

        [JsonPropertyName("version")]
        public int? Version
        {
            get => _version;
            set => SetProperty(ref _version, value);
        }

        [JsonIgnore]
        public bool SellCallsDeltaEditEnabled
        {
            get => _sellCallsDeltaEditEnabled;
            set => SetProperty(ref _sellCallsDeltaEditEnabled, value);
        }

        [JsonIgnore]
        public bool SellPutsDeltaEditEnabled
        {
            get => _sellPutsDeltaEditEnabled;
            set => SetProperty(ref _sellPutsDeltaEditEnabled, value);
        }
        [JsonIgnore]
        public string BasketSource
        {
            get => _basketSource;
            set
            {
                if (SetProperty(ref _basketSource, value))
                {
                    FileBasketSelectionEnabled = value == BasketConstants.BasketFileSource;
                    DbBasketSelectionEnabled = value == BasketConstants.BasketDbSource;
                }

            }
        }

        [JsonIgnore]
        public string ExcelFileText
        {
            get => _excelFileText;
            set => SetProperty(ref _excelFileText, value);
        }

        [JsonIgnore]
        public ObservableCollection<FileName> ExcelFilesSource
        {
            get => _excelFilesSource;
            set => SetProperty(ref _excelFilesSource, value);
        }

        [JsonIgnore]
        public FileName? SelectedExcelFile
        {
            get => _selectedExcelFile;
            set => SetProperty(ref _selectedExcelFile, value);
        }

        [JsonIgnore]
        public ObservableCollection<BasketViewModel> DbBasketSource
        {
            get => _dbBasketSource;
            set => SetProperty(ref _dbBasketSource, value);
        }

        [JsonIgnore]
        public BasketViewModel? SelectedDbBasket
        {
            get => _selectedDbBasket;
            set
            {
                SetProperty(ref _selectedDbBasket, value);
            }
        }

        [JsonIgnore]
        public string DbBasketText
        {
            get => _dbBasketText;
            set => SetProperty(ref _dbBasketText, value);
        }

        [JsonIgnore]
        public bool SellCallsDaysEditEnabled
        {
            get => _sellCallsDaysEditEnabled;
            set => SetProperty(ref _sellCallsDaysEditEnabled, value); 
        }

        [JsonIgnore]
        public bool SellPutsDaysEditEnabled
        {
            get => _sellPutsDaysEditEnabled;
            set => SetProperty(ref _sellPutsDaysEditEnabled, value);
        }

        [JsonIgnore]
        public bool DbBasketSelectionEnabled
        {
            get => _dbBasketSelectionEnabled;
            set => SetProperty(ref _dbBasketSelectionEnabled, value);
        }

        [JsonIgnore]
        public bool FileBasketSelectionEnabled
        {
            get => _fileBasketSelectionEnabled;
            set => SetProperty(ref _fileBasketSelectionEnabled, value);
        }

        public BasketViewModel()
        {
            _marketDataTimer = new Timer(1000);
            _marketDataTimer.Elapsed += UpdateMarketData;
            LoadBasketCmd = new AsyncRelayCommand(OnLoadBasket);
            BrowseBasketCmd = new RelayCommand(OnBrowse);
            SaveBasketTemplateCmd = new AsyncRelayCommand(OnSaveBasketTemplate);
            SaveBasketToDbCmd = new AsyncRelayCommand(OnSaveBasketToDb);
            AddOrderCmd = new AsyncRelayCommand(OnAddOrder);
            DeleteOrderCmd = new AsyncRelayCommand<OrderViewModel?>(OnDeleteOrder);
            ClearOrdersCmd = new RelayCommand(OnClearOrders);
            AddMatchingOptionsCmd = new AsyncRelayCommand(OnAddMatchingOptions);
            FileName.GetFilesFromFolder(AppConstants.CsvBaseFolder).ForEach((f) => ExcelFilesSource.Add(f));
        }

        private void UpdateMarketData(object? sender, System.Timers.ElapsedEventArgs e)
        {
            if (_ignoreTimerTicks) return;
            _logger.LogInformation("Timer Ticked .......................................");
            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                foreach (var order in BasketOrders)
                {
                    order.MarketDataTickHandler();
                }
            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation($"Market Data update executed in {stopwatch.ElapsedMilliseconds} ms.");

            }            
            //WeakReferenceMessenger.Default.Send(new MarketDataUpdateTickEvent()
            //{
            //    SenderId = null,
            //    PublishDateTime = DateTime.Now,
            //    EventData = null
            //});
        }

        private void UpdateMarketData(object? state)
        {
        }

        public async void Init(DialogService dlgService, IToastNotificationService toastService,
            string blazorComponentId)
        {
            _dlgService = dlgService;
            _toastService = toastService;
            _blazorComponentId = blazorComponentId;
            await RefreshBaskets();
        }

        private async Task<bool> RefreshBaskets(string? basketName = null)
        {
            DbBasketSource.Clear();
            var latestBaskets = await _basketOrderDs.GetLatestBaskets();
            if (latestBaskets is { ResponseStatus: ResponseModelStatus.Success, Response: not null })
            {
                foreach (var basket in latestBaskets.Response)
                {
                    DbBasketSource.Add(basket);
                    if (!string.IsNullOrEmpty(basketName) && basket.BasketName == basketName)
                    {
                        SelectedDbBasket = basket;
                    }
                }

                return true;
            }

            return false;
        }

        private async void OnBrowse()
        {
            var csvFile = CommonStaticHelper.ApplicationState.FileDialogService.OpenFileAsync().Result;
            if (!string.IsNullOrEmpty(csvFile))
            {
                //Add the file to dropdown if it's not there.
                var targetFileName = _excelFilesSource.FirstOrDefault(f =>
                    string.Equals(f.FullName, csvFile, StringComparison.CurrentCultureIgnoreCase));
                if (targetFileName == null)
                {
                    var csvFileName = new FileName(csvFile);
                    _excelFilesSource.Add(csvFileName);
                    _selectedExcelFile = csvFileName;
                }
                else
                {
                    _selectedExcelFile = _excelFilesSource[_excelFilesSource.IndexOf(targetFileName)];
                }

                //Load the file
                OnLoadBasket();
            }
        }

        private string GetFileNameFromDropdown()
        {
            if (_selectedExcelFile == null && string.IsNullOrEmpty(_excelFileText))
            {
                _toastService.ShowWarning(CommonStaticHelper.ApplicationState, $"No file selected. Please select some file.");
                return string.Empty;
            }

            var fullFileName = _selectedExcelFile == null ? _excelFileText : _selectedExcelFile.FullName;
            if (string.IsNullOrEmpty(Path.GetDirectoryName(fullFileName)))
            {
                fullFileName = Path.Combine(AppConstants.CsvBaseFolder, fullFileName);
            }

            //If the file name does not have extension, make it a CSV file
            if (string.IsNullOrEmpty(Path.GetExtension(fullFileName)))
            {
                fullFileName = fullFileName + ".csv";
            }

            if (Path.GetExtension(fullFileName).ToUpper() != ".CSV")
            {
                _toastService.ShowWarning(CommonStaticHelper.ApplicationState,
                    $"The selected file is not CSV file. Please select some CSV file.");
                return string.Empty;
            }
            return fullFileName;
        }

        private async Task OnLoadBasket()
        {
            if (BasketSource == BasketConstants.BasketDbSource)
            {
                if (SelectedDbBasket == null)
                {
                    _toastService.ShowWarning(CommonStaticHelper.ApplicationState, $"Please select some basket to continue");
                }
                await LoadBasketFromDb(SelectedDbBasket);
                return;
            }
            var fileToImport = GetFileNameFromDropdown();
            //Import if user has selected proper file
            if (!string.IsNullOrEmpty(fileToImport))
            {
                if (!File.Exists(fileToImport))
                {
                    _toastService.ShowWarning(CommonStaticHelper.ApplicationState, $"File {fileToImport} does not exist");
                    return;
                }

                var importedOrders = CommonStaticHelper.ApplicationState.CsvDataService.ImportFromCsv<OrderViewModel>(fileToImport);
                if (importedOrders.Count > 0)
                {
                    ClearBasketOrders();
                    foreach (var item in importedOrders)
                    {
                        //This is very important. else service will never receive ClientOrderId
                        await AddBasketOrderItem(item);
                    }
                    _toastService.ShowSuccess(CommonStaticHelper.ApplicationState, $"Successfully loaded {importedOrders.Count} orders from file {fileToImport}");
                }
                else
                {
                    _toastService.ShowInfo(CommonStaticHelper.ApplicationState, $"No data found in file {fileToImport}");
                }
            }
        }

        private async Task AddBasketOrderItem(OrderViewModel? item, int insertAt = -1)
        {
            item ??= _factoryHelper.CreateInstance<OrderViewModel>();

            if (!string.IsNullOrEmpty(item.ContractSymbol) && !ResolvedSymbols.SymbolExists(item.ContractSymbol))
            {
                await _staticDs.GetContractDetails(item.ContractSymbol);
            }

            item.ServiceClientOrderId = item.ClientOrderId;
            item.Init(_dlgService, _toastService);
            if (insertAt == -1)
            {
                BasketOrders.Add(item);
            }
            else
            {
                BasketOrders.Insert(insertAt, item);
            }
        }

        private async Task OnSaveBasketTemplate()
        {
            bool selectedFromDialog = _selectedExcelFile == null;
            var fileToExport = _selectedExcelFile == null ? CommonStaticHelper.ApplicationState.FileDialogService.SaveFileAsync().Result : GetFileNameFromDropdown();
            if (!string.IsNullOrEmpty(fileToExport))
            {
                //Don't show confirmation if file was selected from dialog
                if (File.Exists(fileToExport) && !selectedFromDialog)
                {
                    bool dialogResult = await _dlgService.ShowConfirmationAsync("Confirmation",
                        [$"This operation will overwrite file {fileToExport}", "Are you sure? Please confirm."],
                        ConfirmationType.YesNo);
                    if (dialogResult)
                    {
                        SaveBasketTemplate(fileToExport);
                    }
                }
                else
                {
                    SaveBasketTemplate(fileToExport);
                }
            }
        }
        private async Task<bool> OnSaveBasketToDb()
        {
            try
            {
                string basketName = GetBasketNameForCurrentBasket();
                BasketName = basketName;
                BasketAction = BasketId == null ? BasketConstants.BasketActionNew : BasketConstants.BasketActionModify;
                var savedBasket = await _basketOrderDs.SaveBasket(this);
                var saveOrdersSuccess = false;
                var saveBasketSuccess = savedBasket is { ResponseStatus: ResponseModelStatus.Success, Response: not null };
                //Save orders if any
                if (saveBasketSuccess)
                {
                    CopyFromInstance(savedBasket.Response);
                    //Save orders
                    if (BasketOrders.Count > 0)
                    {
                        UpdateOrderActions(OrderNonCrudActions.None);
                        var savedOrders = await _basketOrderDs.ProcessOrders(BasketOrders.ToList());
                        saveOrdersSuccess = savedOrders is
                            { ResponseStatus: ResponseModelStatus.Success, Response: not null };
                        foreach (var order in savedOrders.Response)
                        {
                            if (BasketOrders.TryGetItem(order.ClientOrderId, out var basketOrderItem))
                            {
                                basketOrderItem?.CopyFromInstance(order);
                            }
                        }
                    }
                }

                //Refresh basket list
                await RefreshBaskets(BasketName);
                //Refresh UI
                OnNotifyStateChanged();

                if (saveBasketSuccess && saveOrdersSuccess)
                {
                    _toastService.ShowSuccess(CommonStaticHelper.ApplicationState, $"Successfully saved basket {BasketName} to database");

                }
                else
                {
                    _toastService.ShowWarning(CommonStaticHelper.ApplicationState, $"Failed to save basket {BasketName} to database");
                }

                return saveBasketSuccess && saveOrdersSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to save basket {BasketName} to database", ex);
                _toastService.ShowError(CommonStaticHelper.ApplicationState, $"Failed to save basket {BasketName} to database");
                return false;
            }
        }

        private void UpdateOrderActions(OrderNonCrudActions nonCrudAction)
        {
            foreach (var order in BasketOrders)
            {
                if (nonCrudAction == OrderNonCrudActions.None)
                {
                    order.OrderAction = order.OrderId == null
                        ? BasketConstants.OrderActionNew
                        : BasketConstants.OrderActionModify;
                }

                order.BasketId = BasketId;
                order.BasketTranId = BasketTranId;
                order.ClientBasketName =
                    string.IsNullOrEmpty(BasketName) ? GetBasketNameForCurrentBasket() : BasketName;
            }
        }

        private string GetBasketNameForCurrentBasket()
        {
            string defaultFileName =
                $"Basket_{CommonStaticHelper.ApplicationState.JwtTokenString.ToTokenClaims().CognitoUser}_{DateTime.Now.ToString("yyyyMMddHHmmss")}";
            if (!string.IsNullOrEmpty(BasketName))
            {
                return BasketName;
            }
            //If BasketName is null then follow default basket name resolution strategy
            if (SelectedDbBasket != null)
            {
                return SelectedDbBasket.BasketName ?? defaultFileName;
            }
            if (!string.IsNullOrEmpty(DbBasketText))
            {
                return DbBasketText;
            }
            if (SelectedExcelFile != null)
            {
                return SelectedExcelFile.FileNameOnly != null
                    ? SelectedExcelFile.FileNameOnly.Replace(".csv", "")
                    : defaultFileName;
            }
            if (!string.IsNullOrEmpty(ExcelFileText))
            {
                return ExcelFileText;
            }

            return defaultFileName;
        }

        private void SaveBasketTemplate(string fileToExport)
        {
            bool success = CommonStaticHelper.ApplicationState.CsvDataService.ExportToCsv(fileToExport, BasketOrders.ToList());
            if (success)
            {
                _toastService.ShowSuccess(CommonStaticHelper.ApplicationState, $"Basket file {fileToExport} saved successfully");
            }
            else
            {
                _toastService.ShowError(CommonStaticHelper.ApplicationState, $"Failed to save basket to file {fileToExport}");
            }
        }
        private async Task<bool> LoadBasketFromDb(BasketViewModel? basketToLoad)
        {
            if (basketToLoad?.BasketId == null)
            {
                return false;
            }
            try
            {
                var loadOrdersSuccess = false;
                var basketFromDb = await _basketOrderDs.GetBasketDetailsForId(basketToLoad.BasketId.Value);
                var loadBasketSuccess = basketFromDb is { ResponseStatus: ResponseModelStatus.Success, Response: not null };
                if (loadBasketSuccess)
                {
                    CopyFromInstance(basketFromDb.Response);
                    //Load orders
                    var orderListForBasket = await _basketOrderDs.GetOrdersByBasketId(basketToLoad.BasketId.Value);
                    loadOrdersSuccess = orderListForBasket is { ResponseStatus: ResponseModelStatus.Success, Response: not null };
                    if (loadOrdersSuccess)
                    {
                        //Clear orders list
                        ClearBasketOrders();
                        foreach (var order in orderListForBasket.Response)
                        {
                            //This is very important. else service will never receive ClientOrderId
                            await AddBasketOrderItem(order);
                        }
                    }
                }

                //Refresh UI
                OnNotifyStateChanged();
                _marketDataTimer.Start();

                if (loadBasketSuccess && loadOrdersSuccess)
                {
                    _toastService.ShowSuccess(CommonStaticHelper.ApplicationState, $"Successfully loaded basket {BasketName} from database");
                }
                else
                {
                    _toastService.ShowWarning(CommonStaticHelper.ApplicationState, $"Failed to load basket {BasketName} from database");
                }

                return loadBasketSuccess && loadOrdersSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to load basket {BasketName} from database", ex);
                _toastService.ShowError(CommonStaticHelper.ApplicationState, $"Failed to load basket {BasketName} from database");
                return false;
            }
        }

        private void OnClearOrders()
        {
            ClearBasketOrders();
        }

        private void ClearBasketOrders()
        {
            foreach (var order in BasketOrders)
            {
                order.Dispose();
            }

            BasketOrders.Clear();
        }

        private async Task OnDeleteOrder(OrderViewModel? orderToDelete)
        {
            if (orderToDelete == null) return;
            //If item is part of any basket. Remove from the basket and then delete locally
            if (orderToDelete.BasketId != null)
            {
                var oldOrderAction = orderToDelete.OrderAction;
                orderToDelete.OrderAction = BasketConstants.OrderActionDelete;
                var deleteOrder = await _basketOrderDs.ProcessOrders([orderToDelete]);
                if (deleteOrder is { ResponseStatus: ResponseModelStatus.Success, Response: not null })
                {
                    orderToDelete.Dispose();
                    BasketOrders.Remove(orderToDelete);
                }
                else
                {
                    //Revert change in order action
                    orderToDelete.OrderAction = oldOrderAction;
                    _toastService.ShowError(CommonStaticHelper.ApplicationState,
                        $"Failed to delete order from Basket {BasketName}");
                }
            }
            else
            {
                BasketOrders.Remove(orderToDelete);
            }
        }

        private async Task OnAddMatchingOptions()
        {
            _ignoreTimerTicks = true;
            //Make sure the basket is saved.
            try
            {
                if (BasketId == null)
                {
                    await SaveBasketToDbCmd.ExecuteAsync(null);
                }

                Dictionary<string, List<OrderViewModel>> matchedOptions = [];
                foreach (var order in BasketOrders)
                {
                    if (string.IsNullOrEmpty(order.ContractSymbol) ||
                        order.ContractSecType != BasketConstants.SecTypeStock) continue;
                    //Add order key key to map
                    matchedOptions.Add(order.ClientOrderId, []);
                    //Add Nearest puts
                    if (BuyProtectivePuts)
                    {
                        var getPutsResponse = await _basketOrderDs.GetNearestPuts(order.ContractSymbol, BasketId.Value);
                        if (getPutsResponse is
                            { ResponseStatus: ResponseModelStatus.Success, Response: not null })
                        {
                            var itemToAdd = new OrderViewModel
                            {
                                ContractSymbol = getPutsResponse.Response.Symbol,
                                ContractSecType = getPutsResponse.Response.SecType,
                                BuySell = BasketConstants.Buy,
                                Quantity = 1,
                                ContractStrikePrice = getPutsResponse.Response.Strike,
                                ContractLastTradeDateOrMonth = getPutsResponse.Response.LastTradeDateOrContractMonth,
                                ContractPutCall = getPutsResponse.Response.Right,
                                OptionChainId = getPutsResponse.Response.OptionKey
                            };
                            matchedOptions[order.ClientOrderId].Add(itemToAdd);
                        }
                    }

                    //Add Nearest puts
                    if (SellCoveredCalls)
                    {
                        var getCallsResponse =
                            await _basketOrderDs.GetNearestCalls(order.ContractSymbol, BasketId.Value);
                        if (getCallsResponse is
                            { ResponseStatus: ResponseModelStatus.Success, Response: not null })
                        {
                            var itemToAdd = new OrderViewModel
                            {
                                ContractSymbol = getCallsResponse.Response.Symbol,
                                ContractSecType = getCallsResponse.Response.SecType,
                                BuySell = BasketConstants.Sell,
                                Quantity = 1,
                                ContractStrikePrice = getCallsResponse.Response.Strike,
                                ContractLastTradeDateOrMonth = getCallsResponse.Response.LastTradeDateOrContractMonth,
                                ContractPutCall = getCallsResponse.Response.Right,
                                OptionChainId = getCallsResponse.Response.OptionKey
                            };
                            matchedOptions[order.ClientOrderId].Add(itemToAdd);
                        }
                    }
                }

                //Add fetched options to Order List
                foreach (var orderKey in matchedOptions.Keys)
                {
                    var insertIndex = GetIndexToInsert(orderKey);
                    foreach (var order in matchedOptions[orderKey])
                    {
                        await AddBasketOrderItem(order, insertIndex);
                    }
                }

            }
            finally
            {
                _ignoreTimerTicks = false;
            }
        }

        private int GetIndexToInsert(string orderKey)
        {
            BasketOrders.TryGetIndex(orderKey, out var insertAt);
            if (insertAt == -1) return insertAt;
            //Item should be inserted after the order key
            insertAt++;
            //if we are at the end or beyond the end, return -1
            if (insertAt >= BasketOrders.Count) insertAt = -1;
            return insertAt;
        }

        private async Task OnAddOrder()
        {
            await AddBasketOrderItem(null);
        }

        public override void Dispose()
        {
            _marketDataTimer?.Stop();
            if (_marketDataTimer != null)
            {
                _marketDataTimer.Elapsed -= UpdateMarketData;
                _marketDataTimer?.Dispose();
            }
            _marketDataTimer = null;
            _kafkaConnector.ClearTopicsForComponent(_blazorComponentId);
            ClearBasketOrders();
            base.Dispose();
        }
    }

}
