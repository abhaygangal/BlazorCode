using Blazored.FluentValidation;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Services.Authentication;
using Strxr.Trader.Blazor.Components.Services.Cache;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Blazor.Components.ViewModels.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components.Trading
{
    public partial class OptionChainsViewer<TCacheType> 
    {
        [Parameter]
        public TCacheType CacheType { get; set; }
        public string? Symbol { get; set; }

        private TaskCompletionSource<bool>? _tcs;
        private IOptionChainCacheProvider<TCacheType>? _cacheProvider;
        private bool PopupVisible { get; set; }
        public string HeaderText { get; set; } = "Option Chains";

        private void OnCancelClick(MouseEventArgs obj)
        {
            _cacheProvider.Dispose();
            _cacheProvider = null;
            PopupVisible = false;
            InvokeAsync(StateHasChanged);
            _tcs.SetResult(false);
        }

        private async void OnOkClick(MouseEventArgs obj)
        {
            _cacheProvider.Dispose();
            _cacheProvider = null;
            //Close the popup
            PopupVisible = false;
            InvokeAsync(StateHasChanged);
            _tcs.SetResult(true);
        }

        public Task<bool> ShowAsync(string symbol)
        {
            _cacheProvider =  new OptionChainCacheProvider("AAPL") as IOptionChainCacheProvider<TCacheType>;
            _cacheProvider.GetAndSubscribe();
            PopupVisible = true;
            HeaderText = $"Option Chains - {symbol}";
            InvokeAsync(StateHasChanged);

            _tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return _tcs.Task;
        }

    }
}
