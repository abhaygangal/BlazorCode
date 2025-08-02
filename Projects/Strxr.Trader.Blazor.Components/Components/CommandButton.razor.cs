using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components.Web;

namespace Strxr.Trader.Blazor.Components.Components
{
    public partial class CommandButton
    {
        private bool _renderView = false;
        private ICommand? _command;
        private string _btnCssClass;
        private string _buttonText;
        private ButtonRenderStyle _renderStyle;
        private bool _isEnabled;

        [Parameter]
        public ICommand? Command
        {
            get => _command;
            set
            {
                if (_command != value)
                {
                    //Existing value is not null. Unsubscribe
                    if (_command != null)
                    {
                        _command.CanExecuteChanged -= OnCanExecuteChanged;
                    }
                    _command = value;
                    _renderView = true;
                    //Current value is not null. Subscribe
                    if (_command != null)
                    {
                        _command.CanExecuteChanged += OnCanExecuteChanged;

                    }
                }
            }
        }

        private void OnCanExecuteChanged(object? sender, EventArgs e)
        {
            IsEnabled = Command != null && Command.CanExecute(null);
        }

        [Parameter]
        public string BtnCssClass
        {
            get => _btnCssClass;
            set
            {
                if (_btnCssClass != value)
                {
                    _btnCssClass = value;
                    _renderView = true;
                }
            }
        }

        [Parameter]
        public string ButtonText
        {
            get => _buttonText;
            set
            {
                if (_buttonText != value)
                {
                    _buttonText = value;
                    _renderView = true;
                }
            }
        }

        [Parameter]
        public ButtonRenderStyle RenderStyle
        {
            get => _renderStyle;
            set
            {
                if (_renderStyle != value)
                {
                    _renderStyle = value;
                    _renderView = true;
                }
            }
        }

        [Parameter]
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    _renderView = true;
                }
            }
        }

        private void OnCommandClick(MouseEventArgs obj)
        {
            Command?.Execute(null);
        }

        protected override bool ShouldRender()
        {
            return _renderView;
        }
    }
}
