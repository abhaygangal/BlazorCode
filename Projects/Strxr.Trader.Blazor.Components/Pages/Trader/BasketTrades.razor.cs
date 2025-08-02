using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Blazored.FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Strxr.Trader.Common.Interfaces.Routing;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Routing;
using Strxr.Trader.Blazor.Components.Components;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Strxr.Trader.Common.ExcelServices;
using Strxr.Trader.Common.FileServices;
using CsvHelper.Configuration.Attributes;
using CsvHelper.TypeConversion;
using DevExpress.Blazor.Internal;
using Strxr.Trader.Blazor.Components.Components.Dialogs;
using DevExpress.XtraPrinting.Native;
using Microsoft.Extensions.DependencyInjection;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Collections;

namespace Strxr.Trader.Blazor.Components.Pages.Trader
{
    public class BasketSummary
    {
        public string Description { get; set; } = "Buy orders";
        public string Currency { get; set; } = "USD";

        public decimal FilledOrders { get; set; }
        public decimal TotalOrders { get; set; }
        public decimal PercentOrders { get; set; }
    }

    public class Order
    {
        public string? OrderId { get; set; }
        public string? Account { get; set; }
        public DateTime Time { get; set; }
        public string? Submitter { get; set; }
        public string? OrderRef { get; set; }
        public string? Action { get; set; }
        public string? FinancialInstrument { get; set; }
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Exchange { get; set; }
        public decimal Commission { get; set; }
        public string? ExternalUser { get; set; }
    }

    [Route(RouteConstants.Routes.BasketTrades)]
    public partial class BasketTrades : StrxrBaseComponent
    {
        [Inject]
        private BasketViewModel BasketVm { get; set; }

        public ObservableDictionaryCollection<OrderViewModel> BasketOrders => BasketVm.BasketOrders;
        //ABHAY
        public List<string> UserAccounts { get; set; } =
        [
            "Abhay123",
            "Anthony",
            "Sam345"
        ];

        public string SelectedUser { get; set; } = "Abhay123";
        public decimal BasketLoadMultiplier { get; set; } = 1;
        public ObservableCollection<BasketSummary> BasketSummaries = new ObservableCollection<BasketSummary>()
        {
            new BasketSummary()
            {
                Description = "Buy orders",
                Currency = "USD"
            },
            new BasketSummary()
            {
                Description = "Sell orders",
                Currency = "USD"
            }
        };
        public ObservableCollection<Order> Orders = new ObservableCollection<Order>()
        {
            new Order()
            {
                OrderId = "A12345",
                Account = "Anthony123",
                Time = DateTime.Now,
                Submitter = "Anthonyg",
                OrderRef = "OptTrader",
                Action="BOT",
                FinancialInstrument = "AAPL",
                Symbol = "AAPL",
                Quantity = 10m,
                Price = 214.67m,
                Exchange = "IBKRATS",
                Commission = 0.35m
            }
        };

        private FluentValidationValidator _validator;


        IGrid Grid { get; set; }
        public DxContextMenu BasketContextMenu { get; set; }

        const string ExportFileName = "ExportResult";
        

        void ColumnChooserItem_Click(ToolbarItemClickEventArgs e)
        {
            Grid.ShowColumnChooser();
        }
        async Task ExportXlsxItem_Click()
        {
            await Grid.ExportToXlsxAsync(ExportFileName);
        }
        async Task ExportXlsItem_Click()
        {
            await Grid.ExportToXlsAsync(ExportFileName);
        }
        async Task ExportCsvItem_Click()
        {
            await Grid.ExportToCsvAsync(ExportFileName);
        }

        private void CancelClicked(OrderViewModel order)
        {
            order.IsTransmitDisabled = !order.IsTransmitDisabled;
        }

        private async void OnContextMenu(MouseEventArgs args)
        {
            await BasketContextMenu.ShowAsync(args);
        }

        private async void OnKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "F10" && args.ShiftKey)
                await BasketContextMenu.ShowAsync(ContextMenuPosition.Center);
        }


        protected override async Task<bool> CanCloseView()
        {
            bool dialogResult = await DlgService.ShowConfirmationAsync("Confirmation",
                [$"Are you sure? Please confirm."],
                ConfirmationType.YesNo);

            return dialogResult;
        }

        protected override Task DoInitializationAsync()
        {
            BasketVm.NotifyStateChanged += BasketVm_NotifyStateChanged;
            return base.DoInitializationAsync();
        }

        private void BasketVm_NotifyStateChanged(object? sender, EventArgs e)
        {
            StateHasChanged();
        }

        protected override void DoAfterFirstRender()
        {
            base.DoAfterFirstRender();
            BasketVm.Init(DlgService, ToastService, BlazorComponentId);
        }

        private void OnBrowseClick(MouseEventArgs obj)
        {
            BasketVm.BrowseBasketCmd.Execute(null);
        }

        private async void OnSaveBasketTemplate(MouseEventArgs obj)
        {
            IsLoadingPanelVisible = true;
            try
            {
                await BasketVm.SaveBasketTemplateCmd.ExecuteAsync(null);
            }
            finally
            {
                IsLoadingPanelVisible = false;
                await InvokeAsync(StateHasChanged);
            }
        }

        private async void OnLoadBasket(MouseEventArgs obj)
        {
            IsLoadingPanelVisible = true;
            try
            {
                await BasketVm.LoadBasketCmd.ExecuteAsync(null);
            }
            finally
            {
                IsLoadingPanelVisible = false;
                await InvokeAsync(StateHasChanged);
            }
        }

        private async void OnSaveDbBasket(MouseEventArgs obj)
        {
            IsLoadingPanelVisible = true;
            try
            {
                await BasketVm.SaveBasketToDbCmd.ExecuteAsync(null);
            }
            finally
            {
                IsLoadingPanelVisible = false;
                await InvokeAsync(StateHasChanged);
            }
        }

        private async void OnAddOrderClick(ContextMenuItemClickEventArgs obj)
        {
            await BasketVm.AddOrderCmd.ExecuteAsync(null);
        }

        private async void OnDeleteOrderClick(ContextMenuItemClickEventArgs obj)
        {
            IsLoadingPanelVisible = true;
            try
            {
                await BasketVm.DeleteOrderCmd.ExecuteAsync(Grid.SelectedDataItem as OrderViewModel);
            }
            finally
            {
                IsLoadingPanelVisible = false;
                await InvokeAsync(StateHasChanged);
            }
        }
        private async void OnAddToBasket(MouseEventArgs obj)
        {
            IsLoadingPanelVisible = true;
            try
            {
                await BasketVm.AddMatchingOptionsCmd.ExecuteAsync(null);
            }
            finally
            {
                IsLoadingPanelVisible = false;
                await InvokeAsync(StateHasChanged);
            }
        }

        private void OnClearOrderClick(ContextMenuItemClickEventArgs obj)
        {
            BasketVm.ClearOrdersCmd.Execute(null);
        }

        private void OnEditStart(GridEditStartEventArgs args)
        {
            args.Grid.SelectDataItem(args.DataItem);
        }

        private void OnModelSaving(GridEditModelSavingEventArgs args)
        {
            args.CopyChangesToDataItem();
        }

        private void ValidateGridData(ValidationMessageStoreEventArgs args)
        {
            var order = (OrderViewModel)args.EditModel;
            var validationResult = order.Validate();
            if (!validationResult.IsValid)
            {
                var errorList = validationResult.Errors;
                foreach (var error in errorList)
                {
                    args.AddError(error.PropertyName, error.ErrorMessage);
                }
            }
        }

        private void OnCustomizeDataRowEditor(GridCustomizeDataRowEditorEventArgs args)
        {
            if (args.EditSettings is ITextEditSettings settings)
                settings.ShowValidationIcon = true;
        }

        private void OnCustomizeEditModel(GridCustomizeEditModelEventArgs args)
        {
            if (args.IsNew)
            {
                var editModel = (OrderViewModel)args.EditModel;
                editModel.Validate();
            }
        }

        protected override void DoCleanup()
        {
            BasketVm.Dispose();
            base.DoCleanup();
        }
    }
}
