using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class SectionHeader
    {
        [Parameter] public RenderFragment? ChildContent { get; set; }
    }
}
