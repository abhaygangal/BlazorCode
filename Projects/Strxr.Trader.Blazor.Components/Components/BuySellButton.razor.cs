using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class BuySellButton
    {
        [Parameter] public string BuySellValue { get; set; } = BasketConstants.Buy;
        [Parameter] public EventCallback<string> BuySellValueChanged { get; set; }

        private string? _currentBuySellValue;

        private string ButtonClass => _currentBuySellValue == BasketConstants.Buy
            ? "dxbl-btn dxbl-btn-success dxbl-btn-standalone buy-sell-btn"
            : "dxbl-btn dxbl-btn-danger dxbl-btn-standalone buy-sell-btn";

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            if (_currentBuySellValue == null || _currentBuySellValue != BuySellValue)
            {
                _currentBuySellValue = BuySellValue;
            }
        }

        private async Task ToggleValue()
        {
            if (_currentBuySellValue == BasketConstants.Buy)
            {
                _currentBuySellValue = BasketConstants.Sell;
            }
            else
            {
                _currentBuySellValue = BasketConstants.Buy;
            }

            await BuySellValueChanged.InvokeAsync(_currentBuySellValue);
        }
    }
}

