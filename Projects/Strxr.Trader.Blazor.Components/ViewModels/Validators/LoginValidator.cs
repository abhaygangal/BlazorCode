using FluentValidation;
using Strxr.Trader.Blazor.Components.ViewModels.Authentication;

namespace Strxr.Trader.Blazor.Components.ViewModels.Validators
{
    public class LoginValidator : AbstractValidator<LoginViewModel>
    {
        public LoginValidator()
        {
            RuleFor(vm => vm.Username).NotNull().NotEmpty().WithName("User Name");
            RuleFor(vm => vm.Password).NotNull().NotEmpty();
        }
    }
}
