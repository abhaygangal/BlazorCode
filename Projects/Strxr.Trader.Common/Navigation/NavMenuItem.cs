using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trader.Common.Navigation;

namespace Strxr.Trader.Common.Navigation
{
    public class NavMenuItem
    {
        private string _caption;
        public const string RootMenuPath = "ROOT";

        public required string Caption
        {
            get => _caption;
            [MemberNotNull(nameof(_caption))]
            set
            {
                _caption = value;
                if (string.IsNullOrEmpty(PanelCaption))
                {
                    PanelCaption = value;
                }
            }
        }

        public string? PanelCaption { get; set; }
        public required string NavPath { get; set; }
        public required string ParentNavPath { get; set; }
        public string? CssClass { get; set; }
        public string? IconCssClass { get; set; }
        public string? ImageUrl { get; set; }
        public required string NavigationUrl { get; set; }
        public required string Name { get; set; }
        public int Level { get; set; }
        public required NavigationDataAttribute NavDataAttribute { get; set; }
        public List<NavMenuItem> Children { get; set; } = [];
    }
}
