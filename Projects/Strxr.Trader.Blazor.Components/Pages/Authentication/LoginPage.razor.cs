using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Blazored.FluentValidation;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Strxr.Trader.Blazor.Components.Models.Http;
using Strxr.Trader.Blazor.Components.Services.Trading;
using Strxr.Trader.Blazor.Components.ViewModels.Authentication;
using Strxr.Trader.Common;
using AuthService = Strxr.Trader.Blazor.Components.Services.Authentication.AuthService;

namespace Strxr.Trader.Blazor.Components.Pages.Authentication
{
    public partial class LoginPage
    {
        private TaskCompletionSource<bool>? tcs;
        private string _passwordTooltip = "Show Text";
        private bool _hideText = true;
        private FluentValidationValidator _validator;
        private string PasswordIconClass { get; set; } = "app-icon app-icon-eye-slash";

        [Inject]
        private AuthService AuthService { get; set; }

        [Inject] 
        private IToastNotificationService ToastService { get; set; }

        [Inject] 
        private IJSRuntime Js { get; set; }
        [Inject]
        public LoginViewModel LoginVm { get; set; }

        [Inject]
        private TradingService _tradeService { get; set; }
        private bool PopupVisible { get; set; }

        private void OnCancelClick(MouseEventArgs obj)
        {
            PopupVisible = false;
            InvokeAsync(StateHasChanged);
            tcs.SetResult(false);
        }

        private async void OnLoginClick(MouseEventArgs obj)
        {
            if (await _validator.ValidateAsync())
            {
                var loginResponse = await AuthService.Login(LoginVm.Username, LoginVm.Password);
                if (loginResponse.ResponseStatus == ResponseModelStatus.Success)
                {
                    //Connect to TWS Server after successful login
                    await _tradeService.ReconnectToTws();
                    //Close the popup
                    PopupVisible = false;
                    InvokeAsync(StateHasChanged);
                    tcs.SetResult(true);
                }
                else
                {
                    //Display error message
                    ToastService.ShowToast(new ToastOptions
                    {
                        ProviderName = "LoginToastProvider",
                        Title = null,
                        Text = loginResponse.ErrorMessage,
                        RenderStyle = ToastRenderStyle.Danger,
                    });
                }
            }
        }

        public Task<bool> ShowLoginFormAsync(string? username = null, string? password =null)
        {
            if (!string.IsNullOrEmpty(username))
            {
                LoginVm.Username = username;
            }
            if (!string.IsNullOrEmpty(password))
            {
                LoginVm.Password = password;
            }
            Js.InvokeVoidAsync("changePasswordVisibility", _hideText); 
            PopupVisible = true;
            InvokeAsync(StateHasChanged);

            tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return tcs.Task;
        }

        private void TogglePasswordVisibility(MouseEventArgs obj)
        {
            _hideText = !_hideText;
            if (_hideText)
            {
                PasswordIconClass = "app-icon app-icon-eye-slash";
                _passwordTooltip = "Show Password";
            }
            else
            {
                PasswordIconClass = "app-icon app-icon-eye";
                _passwordTooltip = "Hide Password";
            }
            Js.InvokeVoidAsync("changePasswordVisibility", _hideText);
        }
    }
}
