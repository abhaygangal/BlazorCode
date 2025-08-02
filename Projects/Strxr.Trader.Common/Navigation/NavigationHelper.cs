using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Interfaces.Navigation;
using Strxr.Trader.Common.Interfaces.Routing;
using Strxr.Trader.Common.Navigation;
using Strxr.Trader.Common.Routing;

namespace Trader.Common.Navigation
{
    public class NavigationHelper(IApplicationState appState, IServicesHelper serviceHelper) : INavigationHelper
    {
        private readonly ILogger<NavigationHelper> _logger = serviceHelper.LoggerFactory.CreateLogger<NavigationHelper>();

        public void PopulateNavDataComponentTypes(IEnumerable<Type> typesWithNavigationData)
        {
            foreach (Type navDataType in typesWithNavigationData)
            {
                PopulateNavDataFromType(navDataType);
            }
        }

        private void PopulateNavDataFromType(Type navDataType)
        {
            IEnumerable<NavigationDataAttribute> navDataAttributes = navDataType.GetCustomAttributes<NavigationDataAttribute>();
            foreach (var navDataAttribute in navDataAttributes)
            {
                string? navPath = appState.AppSettings.NavStyle == NavStyle.BrowserApp
                    ? navDataAttribute.WebMenuPath
                    : navDataAttribute.MenuPath;

                bool processNavPath = appState.AppSettings.NavStyle == NavStyle.BrowserApp ? !navDataAttribute.HideMenuOnWeb : !navDataAttribute.HideMenuOnDesktop;
                if (!string.IsNullOrEmpty(navPath) && processNavPath)
                {
                    RegisterMenuItemsFromPath(navPath, navDataAttribute);
                }
            }
        }

        private void RegisterMenuItemsFromPath(string navPath, NavigationDataAttribute navDataAttribute)
        {
            // Add root item first
            var rootItem = new NavMenuItem()
            {
                Name = NavMenuItem.RootMenuPath,
                NavigationUrl = NavMenuItem.RootMenuPath,
                Caption = NavMenuItem.RootMenuPath,
                NavPath = NavMenuItem.RootMenuPath,
                ParentNavPath = NavMenuItem.RootMenuPath,
                NavDataAttribute = navDataAttribute,
                Level = 0
            };
            appState.NavPathToMenuItemMap.Add(NavMenuItem.RootMenuPath, rootItem);
            UpdateLevelToMenuMap(rootItem);
            GenerateMenuItemsFromPath(navPath, navDataAttribute);
        }

        private void UpdateLevelToMenuMap(NavMenuItem item)
        {
            if (!appState.LevelToMenuItemsMap.ContainsKey(item.Level))
            {
                appState.LevelToMenuItemsMap.Add(item.Level, []);
            }
            appState.LevelToMenuItemsMap[item.Level].Add(item);
        }

        private void GenerateMenuItemsFromPath(string navPath, NavigationDataAttribute navDataAttribute)
        {
            var navItems = navPath.Split('\\');
            for (int i = 0; i < navItems.Length; i++)
            {
                string currentPath = navItems[i];
                string fullPath = i == 0 ? navItems[i] : GetNavPathTillCurrentItem(navItems, i);
                string parentPath = i == 0 ? NavMenuItem.RootMenuPath : GetNavPathTillCurrentItem(navItems, i - 1);
                int menuLevel = i + 1;
                var navItem = new NavMenuItem()
                {
                    Name = RoutingHelper.GetBasePathFromTemplate(navDataAttribute.RouteTemplate),
                    NavigationUrl = navDataAttribute.RouteTemplate,
                    Caption = currentPath,
                    NavPath = fullPath,
                    ParentNavPath = parentPath,
                    NavDataAttribute = navDataAttribute,
                    Level = menuLevel,
                    CssClass = navDataAttribute.CssClass,
                    IconCssClass = navDataAttribute.IconCssClass,
                    ImageUrl = navDataAttribute.ImageUrl
                };
                //Check if this is a new menu item. If yes then update the map and update parent
                if (appState.NavPathToMenuItemMap.TryAdd(fullPath, navItem))
                {
                    UpdateLevelToMenuMap(navItem);
                    //Update parent items children collection
                    appState.NavPathToMenuItemMap[navItem.ParentNavPath].Children.Add(navItem);
                }
            }
        }
        private string GetNavPathTillCurrentItem(string[] navItems, int endIndex)
        {
            string returnVal = navItems[0];
            for (int i = 1; i <= endIndex; i++)
            {
                returnVal = returnVal + "\\" + navItems[i];
            }

            return returnVal;
        }
    }
}
