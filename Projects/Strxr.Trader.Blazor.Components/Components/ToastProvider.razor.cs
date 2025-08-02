using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial  class ToastProvider
    {
        [Inject] 
        protected IApplicationState AppState { get; set; }

        [Inject] 
        protected IToastNotificationService ToastService { get; set; }

    }
}
