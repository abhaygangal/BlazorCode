using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class DataActionButton<T>
    {
        [Parameter]
        public T Data { get; set; }

        [Parameter]
        public string Caption { get; set; }

        [Parameter]
        public EventCallback<T> OnClick { get; set; }

        [Parameter]
        public bool Disabled { get; set; }
        [Parameter] 
        public EventCallback<bool> DisabledChanged { get; set; }

        private string _buttonClass = "dxbl-btn dxbl-btn-primary dxbl-btn-standalone";

        private bool _disabled;

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            if (_disabled != Disabled)
            {
                _disabled = Disabled;
                UpdateButtonClass();
            }
        }

        private void UpdateButtonClass()
        {
            _buttonClass = !_disabled ? "dxbl-btn dxbl-btn-primary dxbl-btn-standalone" : "dxbl-btn dxbl-btn-secondary dxbl-btn-standalone";
        }

        private async void HandleClick()
        {
            if (OnClick.HasDelegate)
            {
                await OnClick.InvokeAsync(Data);
            }
        }
    }
}
