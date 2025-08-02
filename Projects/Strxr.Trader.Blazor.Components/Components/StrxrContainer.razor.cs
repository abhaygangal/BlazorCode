using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class StrxrContainer
    {
        [Inject]
        private ILogger<StrxrContainer> _logger { get; set; }
        [Inject]
        protected IApplicationState AppState { get; set; }
        [Parameter] public double MinHeight { get; set; }
        [Parameter] public double MaxHeight { get; set; }
        [Parameter] public double MinWidth { get; set; }
        [Parameter] public double MaxWidth { get; set; }
        [Parameter] public double Width { get; set; }
        [Parameter] public double Height { get; set; }
        [Parameter] public RenderFragment? ChildContent { get; set; }

        public string? StyleString =>
            (MinHeight > 0 ? $"min-height: {MinHeight:0}px;" : "") +
            (MinWidth > 0 ? $"min-width: {MinWidth:0}px;" : "") +
            (MaxHeight > 0 ? $"max-height: {MaxHeight:0}px;" : "") +
            (MaxWidth > 0 ? $"max-width: {MaxWidth:0}px;" : "") +
            (Height > 0 ? $"height: {Height:0}px;" : "") +
            (Width > 0 ? $"width: {Width:0}px;" : "");
    }
}
