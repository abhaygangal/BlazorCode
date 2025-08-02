using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Interfaces.Navigation;
using Strxr.Trader.Common.Interfaces.Routing;
using Trader.Common.Navigation;

namespace Strxr.Trader.Common.Routing
{
    public class RoutingHelper(IApplicationState appState, IServicesHelper serviceHelper, INavigationHelper navigationHelper) : IRoutingHelper
    {
        private readonly ILogger<RoutingHelper> _logger = serviceHelper.LoggerFactory.CreateLogger<RoutingHelper>();

        public void PopulateRoutesAndNavigation(Router router)
        {
            try
            {
                var assemblies = new List<Assembly> { router.GetType().Assembly };
                foreach (var assembly in router.AdditionalAssemblies)
                {
                    try
                    {
                        assemblies.Add(assembly);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            $"Error while loading referenced assemblies in {router.GetType().Assembly}");
                        throw;
                    }
                }

                IEnumerable<Type> typesWithRoute = assemblies
                    .SelectMany(assembly => assembly.ExportedTypes)
                    .Where(type =>
                        typeof(ComponentBase).IsAssignableFrom(type) &&
                        type.GetCustomAttributes<RouteAttribute>().ToList().Count > 0
                    );
                PopulateRoutableComponentTypes(typesWithRoute);

                IEnumerable<Type> typesWithNavigationData = assemblies
                    .SelectMany(assembly => assembly.ExportedTypes)
                    .Where(type =>
                        typeof(ComponentBase).IsAssignableFrom(type) &&
                        type.GetCustomAttributes<RouteAttribute>().ToList().Count > 0 &&
                        type.GetCustomAttributes<NavigationDataAttribute>().ToList().Count > 0
                    );
                navigationHelper.PopulateNavDataComponentTypes(typesWithNavigationData);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while populating route and Navigation data.");
                throw;
            }
        }

        public void PopulateRoutableComponentTypes(IEnumerable<Type> typesWithRoute)
        {
            foreach (Type routableType in typesWithRoute)
            {
                PopulateRouteDataFromType(routableType);
            }
        }

        private void PopulateRouteDataFromType(Type componentType)
        {
            IEnumerable<RouteAttribute> routeAttributes = componentType.GetCustomAttributes<RouteAttribute>();
            foreach (var routeAttribute in routeAttributes)
            {
                string template = routeAttribute.Template;
                string basePath = GetBasePathFromTemplate(template);
                Dictionary<string, string?> parameters = GetParametersDataFromTemplate(template);

                var routeData = new AppRouteData()
                {
                    Template = template,
                    ComponentType = componentType,
                    PagePath = basePath,
                };

                foreach (var param in parameters)
                {
                    routeData.Parameters.Add(param.Key, param.Value);
                }

                if (!appState.ComponentTypeToRoutesMap.ContainsKey(componentType))
                {
                    appState.ComponentTypeToRoutesMap.Add(componentType, []);
                }
                appState.ComponentTypeToRoutesMap[componentType].Add(routeData);
                appState.RouteTemplateToDataMap.Add(template, routeData);
                appState.AppRoutes.Add(routeData);
                appState.TemplateBasePathToTypeMap.TryAdd(routeData.PagePath, componentType);
            }
        }

        public Dictionary<string, string?> GetParametersDataFromTemplate(string template)
        {
            Dictionary<string, string?> returnVal = new Dictionary<string, string?>();
            if (template.StartsWith("/"))
                template = template.Substring(1);
            string[] parts = template.Split('/');

            for (int i = 1; i < parts.Length; i++)
            {
                if (!(parts[i].StartsWith("{") && parts[i].EndsWith("}")))
                {
                    string errorMessage = $"Invalid part in route template {parts[i]}";
                    _logger.LogError(errorMessage);
                    throw new ArgumentException(errorMessage);
                }

                string routeParamString = parts[i].Replace("{", "").Replace("}", "");
                string[] paramParts = routeParamString.Split(':');
                if (paramParts.Length == 1)
                {
                    returnVal.Add(paramParts[0], null);
                }
                else
                {
                    returnVal.Add(paramParts[0], paramParts[1]);
                }
            }

            return returnVal;
        }

        public static string GetBasePathFromTemplate(string template)
        {
            if (template.StartsWith("/"))
                template = template.Substring(1);
            string[] parts = template.Split('/');
            if (parts.Length == 1)
            {
                return template;
            }
            return parts[0];
        }
    }
}
