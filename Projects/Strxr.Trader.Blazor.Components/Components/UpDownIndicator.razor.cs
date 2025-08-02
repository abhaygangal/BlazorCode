using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class UpDownIndicator
    {
        private decimal _currentValue;
        [Parameter] public decimal Value { get; set; }
        [Parameter] public EventCallback<decimal> ValueChanged { get; set; }
        private decimal _currentBaseValue;
        [Parameter] public decimal BaseValue { get; set; }
        [Parameter] public EventCallback<decimal> BaseValueChanged { get; set; }

        private string _upDownClass = "dxbl-text";

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            if (_currentValue != Value || _currentBaseValue != BaseValue)
            {
                _currentValue = Value;
                _currentBaseValue = BaseValue;
                UpdateStyle();
            }
        }

        private void UpdateStyle()
        {
            _upDownClass = _currentValue > _currentBaseValue ? "dxbl-text up-down-indicator-up" : _currentValue < _currentBaseValue ? "dxbl-text up-down-indicator-down" : "dxbl-text";
        }
    }
}
