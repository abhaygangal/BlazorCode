using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace Strxr.Trader.Blazor.Components.Components.Dialogs
{
    public partial class MultiLineParagraph
    {
        [Parameter]
        public string[] Lines
        {
            get => _lines;
            set
            {
                _lines = value;
                if (_currentLines != value)
                {
                    _currentLines = value;
                    _renderView = true;
                }
            }
        }

        private string[] _currentLines;
        private string[] _lines = [];
        private bool _renderView = false;

        protected override bool ShouldRender()
        {
            if (_renderView)
            {
                _renderView = false;
                return true;
            }
            return false;
        }
    }
}
