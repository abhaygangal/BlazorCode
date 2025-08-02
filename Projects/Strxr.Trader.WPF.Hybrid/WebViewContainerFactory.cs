using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Xpf.Docking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Blazor.Components.Components;
using Strxr.Trader.Blazor.Components.Pages.Trader;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Interfaces.Navigation;
using Strxr.Trader.Common.Interfaces.Routing;
using Strxr.Trader.Common.Routing;
using Size = System.Windows.Size;
using System.Text.RegularExpressions;
using DevExpress.Utils;
using DevExpress.Xpf.Layout.Core;
using System.Windows.Media.Animation;
using Strxr.Trader.WPF.Hybrid.Persistence;

namespace Strxr.Trader.WPF.Hybrid
{
    public class WebViewContainerFactory : IWebViewContainerFactory
    {
        private readonly IApplicationState _appState;
        private readonly IServicesHelper _serviceHelper;
        private readonly ILogger<WebViewContainerFactory> _logger;
        private DockLayoutManager _layoutManager;
        public WebViewContainerFactory(IApplicationState appState, IServicesHelper serviceHelper)
        {
            _appState = appState;
            _serviceHelper = serviceHelper;

            _logger = serviceHelper.LoggerFactory.CreateLogger<WebViewContainerFactory>();
        }

        public WebViewContainer CreateViewFromParams(WebViewParams viewParams)
        {
            return new WebViewContainer(_appState, _serviceHelper, viewParams);
        }

        public bool CreateStandAloneViewFromRoute(string route)
        {
            if (_layoutManager == null)
            {
                //try to get layout group one more time
                _layoutManager = _appState.MainDockLayoutManager as DockLayoutManager;
                if (_layoutManager == null)
                {
                    _logger.LogError(
                        $"Not able to create component for route {route}. Was not able to resolve the Docking layout manager.");
                    return false;
                }
            }

            FloatGroup floatGroup = new FloatGroup
            {
                FloatSize = new Size(1200, 900)
            };
            string assemblyQualifiedName = _appState
                .TemplateBasePathToTypeMap[RoutingHelper.GetBasePathFromTemplate(route)].AssemblyQualifiedName;
            string typeNameWithoutVersion = Regex.Replace(assemblyQualifiedName, @", Version=\d+.\d+.\d+.\d+, Culture=\w+, PublicKeyToken=\w+", "");
            CustomPanel layoutPanel = new CustomPanel
            {
                AllowClose = true,
                AllowFloat = true,
                AllowHide = false,
                AllowDrag = true,
                WebViewType = typeNameWithoutVersion
            };
            floatGroup.Items.Add(layoutPanel);
            _layoutManager.FloatGroups.Add(floatGroup);


            layoutPanel.Content = CreateViewFromParams(BuildWebViewParams(route));

            return true;
        }

        public WebViewParams BuildWebViewParams()
        {
            return new WebViewParams()
            {
                HostPage = @"wwwroot\index.html",
                StartPath = "/TraderHome",
                Selector = "#app",
                ComponentType = typeof(AppHome),
                Parameters = null
            };
        }

        public WebViewParams BuildWebViewParams(Type componentType, Dictionary<string, object> routeParams = null)
        {
            return new WebViewParams()
            {
                HostPage = @"wwwroot\index.html",
                StartPath = "/TraderHome",
                Selector = "#app",
                ComponentType = componentType,
                Parameters = routeParams
            };
        }
        public WebViewParams BuildWebViewParams(string routeTemplate, Dictionary<string, object> routeParams = null)
        {
            return new WebViewParams()
            {
                HostPage = @"wwwroot\index.html",
                StartPath = "/TraderHome",
                Selector = "#app",
                ComponentType = _appState.TemplateBasePathToTypeMap[RoutingHelper.GetBasePathFromTemplate(routeTemplate)],
                Parameters = routeParams
            };
        }

    }
}
