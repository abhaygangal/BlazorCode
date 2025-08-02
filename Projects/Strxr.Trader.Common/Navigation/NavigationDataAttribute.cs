using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trader.Common.Navigation
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class NavigationDataAttribute : Attribute
    {
        private string? _menuPath;
        private string? _webMenuPath;

        public string? MenuPath
        {
            get => _menuPath;
            set
            {
                _menuPath = value;
                if (string.IsNullOrEmpty(WebMenuPath))
                {
                    WebMenuPath = value;
                }
            }
        }

        public string? WebMenuPath
        {
            get => _webMenuPath;
            set
            {
                _webMenuPath = value;
                if (string.IsNullOrEmpty(MenuPath))
                {
                    MenuPath = value;
                }
            }
        }

        public required string RouteTemplate { get; set; }
        public bool HideMenuOnWeb { get; set; }
        public bool HideMenuOnDesktop { get; set; }
        public bool IsModalOnDesktop { get; set; }
        public bool IsModalOnWeb { get; set; }
        public string? CssClass { get; set; }
        public string? IconCssClass { get; set; }
        public string? ImageUrl { get; set; }


        public NavigationDataAttribute(string routeTemplate)
        {
            RouteTemplate = routeTemplate;
        }

        public NavigationDataAttribute(string routeTemplate, string menuPath)
        {
            RouteTemplate = routeTemplate;
            MenuPath = menuPath;
        }
    }
}
