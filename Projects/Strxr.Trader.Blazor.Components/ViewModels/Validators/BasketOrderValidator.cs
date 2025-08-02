using FluentValidation;
using Strxr.Trader.Blazor.Components.ViewModels.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Strxr.Trader.Blazor.Components.ViewModels.Trading;

namespace Strxr.Trader.Blazor.Components.ViewModels.Validators
{
    public class BasketOrderValidator : AbstractValidator<OrderViewModel>
    {
        public BasketOrderValidator()
        {
            RuleFor(vm => vm.ContractSymbol).NotNull().NotEmpty().WithName("Symbol");
        }
    }
}
