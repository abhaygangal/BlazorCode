using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace Strxr.Trader.Blazor.Components.ViewModels.Authentication
{
    public class LoginViewModel : StrxrViewModelBase

    {
        public LoginViewModel() 
        {
            SubmitCommand = new RelayCommand(SubmitLoginRequest);
        }


        private string? _username;
        private string? _password;

        public ICommand SubmitCommand { get; private set; } 

        private void SubmitLoginRequest()
        {
            
        }

        public string? Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string? Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }
    }
}
