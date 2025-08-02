using System.ComponentModel;
using System.Windows;
using CommunityToolkit.Mvvm.Messaging;
using DevExpress.Xpf.Docking;
using Strxr.Trader.Common.EventAggregator;

namespace Strxr.Trader.WPF.Hybrid.Persistence
{
    public class CustomPanel : LayoutPanel
    {
        public static readonly DependencyProperty WebViewTypeProperty =
            DependencyProperty.Register("WebViewType", typeof(string), typeof(CustomPanel), new PropertyMetadata(null));

        private bool _closeRequestedFromBlazor = false;
        private WebViewContainer _webViewcontainer;
        private string _webViewContainerId;

        protected override void OnLoaded()
        {
            base.OnLoaded();
            if (Content is WebViewContainer)
            {
                _webViewcontainer = Content as WebViewContainer;
                _webViewContainerId = _webViewcontainer.WebViewContainerId;
                WeakReferenceMessenger.Default.Register<CloseRequestedFromBlazor, string>(this, _webViewContainerId,
                    CloseRequestHandler);
            }
        }

        protected override void OnUnloaded()
        {
            WeakReferenceMessenger.Default.Unregister<CloseRequestedFromBlazor, string>(this, _webViewContainerId);
            base.OnUnloaded();
        }

        private void CloseRequestHandler(object recipient, CloseRequestedFromBlazor message)
        {
            _closeRequestedFromBlazor = true;
            var manager = DockLayoutManager.GetDockLayoutManager(this);
            manager.DockController.Close(this);
        }

        [DevExpress.Utils.Serializing.XtraSerializableProperty]
        public string WebViewType
        {
            get => (string)GetValue(WebViewTypeProperty);
            set => SetValue(WebViewTypeProperty, value);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (_closeRequestedFromBlazor)
            {
                base.OnClosing(e);
            }
            else
            {
                if (Content is WebViewContainer container)
                {
                    container.TriggerClosing();
                }

                e.Cancel = true;
            }
        }

    }
}
