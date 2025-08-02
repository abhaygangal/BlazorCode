using DevExpress.Blazor;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Common;

namespace Strxr.Trader.Blazor.Components
{
    public static class ComponentExtensions
    {
        public static void ShowInfo(this IToastNotificationService service, IApplicationState appSate, string message,
            string title = "Information")
        {
            service.ShowToast(new ToastOptions
            {
                ProviderName = appSate.ToastProviderName,
                Title = title,
                Text = message,
                RenderStyle = ToastRenderStyle.Info,
            });
        }

        public static void ShowWarning(this IToastNotificationService service, IApplicationState appSate,
            string message,
            string title = "Warning")
        {
            service.ShowToast(new ToastOptions
            {
                ProviderName = appSate.ToastProviderName,
                Title = title,
                Text = message,
                RenderStyle = ToastRenderStyle.Warning,
            });
        }

        public static void ShowError(this IToastNotificationService service, IApplicationState appSate, string message,
            string title = "Error")
        {
            service.ShowToast(new ToastOptions
            {
                ProviderName = appSate.ToastProviderName,
                Title = title,
                Text = message,
                RenderStyle = ToastRenderStyle.Danger,
            });
        }

        public static void ShowSuccess(this IToastNotificationService service, IApplicationState appSate,
            string message,
            string title = "Success")
        {
            service.ShowToast(new ToastOptions
            {
                ProviderName = appSate.ToastProviderName,
                Title = title,
                Text = message,
                RenderStyle = ToastRenderStyle.Success,
            });
        }
    }
}
