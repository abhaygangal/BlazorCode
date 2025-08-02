using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using Strxr.Trader.Common.Trackable;

namespace Strxr.Trader.Blazor.Components.ViewModels
{
    public class StrxrViewModelBase : TrackableBase
    {
        public event EventHandler? NotifyStateChanged;

        // Method to raise the event
        protected virtual void OnNotifyStateChanged()
        {
            NotifyStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
