using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;

namespace Strxr.Trader.Blazor.Components.Components.Dialogs
{
    public enum ConfirmationType
    {
        YesNo,
        OkCancel
    }
    public partial class DialogService : IDisposable
    {
        private static readonly string DefaultHeaderText = "Confirmation";
        private static readonly string[] DefaultMessage = ["Are you Sure"];
        private ConfirmationType _confirmationType = ConfirmationType.YesNo;
        private bool _popupVisible = false;
        private string _headerText = DefaultHeaderText;
        private string[] _messageLines = DefaultMessage;
        private string _primaryCaption = Yes;
        private string _secondaryCaption = No;
        public const string Yes = "Yes";
        public const string No = "No";
        public const string Ok = "Ok";
        public const string Cancel = "Cancel";
        private bool _renderView = false;
        private TaskCompletionSource<bool>? tcs;


        private bool PopupVisible
        {
            get => _popupVisible;
            set
            {
                if (_popupVisible != value)
                {
                    _popupVisible = value;
                    _renderView = true;
                }
            }
        }

        public string HeaderText
        {
            get => _headerText;
            set
            {
                if (_headerText != value)
                {
                    _headerText = value;
                    _renderView = true;
                }
            }
        }

        public string[] MessageLines
        {
            get => _messageLines;
            set
            {
                if (_messageLines != value)
                {
                    _messageLines = value;
                    _renderView = true;
                }
            }
        }

        public string PrimaryCaption
        {
            get => _primaryCaption;
            set
            {
                if (_primaryCaption != value)
                {
                    _primaryCaption = value;
                    _renderView = true;
                }
            }
        }

        public string SecondaryCaption
        {
            get => _secondaryCaption;
            set
            {
                if (_secondaryCaption != value)
                {
                    _secondaryCaption = value;
                    _renderView = true;
                }
            }
        }

        private ConfirmationType ConfirmationType
        {
            get => _confirmationType;
            set
            {
                _confirmationType = value;
                if (value == ConfirmationType.YesNo)
                {
                    PrimaryCaption = Yes;
                    SecondaryCaption = No;
                }
                else
                {
                    PrimaryCaption = Ok;
                    SecondaryCaption = Cancel;
                }
            }
        }

        protected override bool ShouldRender()
        {
            if (_renderView)
            {
                _renderView = false;
                return true;
            }
            return false;
        }

        public void TestDialog(string message)
        {
            MessageLines = [message];
            PopupVisible = true;
            InvokeAsync(StateHasChanged);
        }

        public Task<bool> ShowConfirmationAsync(string message)
        {
            MessageLines = [message];
            PopupVisible = true;
            InvokeAsync(StateHasChanged);

            tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return tcs.Task;
        }

        public Task<bool> ShowConfirmationAsync(string[] messageLines)
        {
            MessageLines = messageLines;
            PopupVisible = true;
            InvokeAsync(StateHasChanged);

            tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return tcs.Task;
        }
        public Task<bool> ShowConfirmationAsync(string headerText, string[] messageLines, ConfirmationType confirmationType = ConfirmationType.YesNo)
        {
            HeaderText = headerText;
            MessageLines = messageLines;
            ConfirmationType = confirmationType;
            PopupVisible = true;
            InvokeAsync(StateHasChanged);

            tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            return tcs.Task;
        }

        private void PrimaryClicked(MouseEventArgs obj)
        {
            PopupVisible = false;
            tcs.SetResult(true);
        }

        private void SecondaryClicked(MouseEventArgs obj)
        {
            PopupVisible = false;
            tcs.SetResult(false);
        }

        public void Dispose()
        {
            tcs = null;
        }
    }
}
