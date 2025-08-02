using Microsoft.AspNetCore.Components.WebView;
using Microsoft.AspNetCore.Components.WebView.Wpf;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Docking;
using log4net.Repository.Hierarchy;
using Microsoft.Extensions.DependencyInjection;
using Strxr.Trader.Common;
using Microsoft.Web.WebView2.Core;
using Microsoft.Extensions.Logging;

namespace Strxr.Trader.WPF.Hybrid
{
    /// <summary>
    /// Interaction logic for WebViewContainer.xaml
    /// </summary>
    public partial class WebViewContainer : System.Windows.Controls.UserControl
    {
        private readonly ILogger _logger;
        private readonly WebViewParams _viewParams;
        public string WebViewContainerId { get; init; }

        public WebViewContainer(IApplicationState appState, IServicesHelper serviceHelper, WebViewParams viewParams)
        {
            InitializeComponent();
            WebViewContainerId = Guid.NewGuid().ToString("D");
            _logger = serviceHelper.LoggerFactory.CreateLogger(this.GetType().ToString());
            _viewParams = viewParams;
            //Get the web view factory instance
            Resources.Add("services", serviceHelper.ServiceProvider);
            WpfWebViewContainer.BlazorWebViewInitialized += BlazorWebViewInitialized;
            WpfWebViewContainer.UrlLoading += Handle_UrlLoading;
            WpfWebViewContainer.HostPage = viewParams.HostPage;
            WpfWebViewContainer.StartPath = viewParams.StartPath;
            WpfWebViewContainer.RootComponents.Add(new RootComponent
            {
                Selector = viewParams.Selector,
                ComponentType = viewParams.ComponentType,
                Parameters = viewParams.Parameters
            });

        }


        private async void BlazorWebViewInitialized(object sender, BlazorWebViewInitializedEventArgs e)
        {
            //WpfWebViewContainer.WebView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false;
            string scriptpart1 = @"window.onload = function() { console.log('Document created and script executed');";
            string scriptPart2 = $"window.registerContainer('{WebViewContainerId}');";
            string scriptPart3 = "};";
            string script = string.Concat(scriptpart1, scriptPart2, scriptPart3);
            if (WpfWebViewContainer.WebView is { CoreWebView2: not null, IsInitialized: true })
            {
                await WpfWebViewContainer.WebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(script);
            }
            else
            {
                _logger.LogWarning($"Something went wrong while registering container Id Blazor web view with view type : {_viewParams.ComponentType}");
            }
        }

        private void Handle_UrlLoading(object sender, UrlLoadingEventArgs urlLoadingEventArgs)
        {
            if (urlLoadingEventArgs.Url.Host != "0.0.0.0")
            {
                urlLoadingEventArgs.UrlLoadingStrategy =
                    UrlLoadingStrategy.OpenInWebView;
            }
        }

        public async void TriggerClosing()
        {
            if (WpfWebViewContainer.WebView is { CoreWebView2: not null, IsInitialized: true })
            {
                await WpfWebViewContainer.WebView.CoreWebView2.ExecuteScriptAsync($"window.triggerPanelClose('{WebViewContainerId}');");
            }
            else
            {
                _logger.LogWarning($"Something went wrong while send close request Blazor web view with view type : {_viewParams.ComponentType}");
            }
        }
    }
}

