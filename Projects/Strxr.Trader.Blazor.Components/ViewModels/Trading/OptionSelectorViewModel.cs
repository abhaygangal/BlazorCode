using Microsoft.Extensions.Logging;
using Strxr.Trader.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public class OptionSelectorViewModel : StrxrViewModelBase
    {
        private readonly ILogger<OptionSelectorViewModel> _logger = CommonStaticHelper.ServicesHelper.LoggerFactory.CreateLogger<OptionSelectorViewModel>();
    }
}
