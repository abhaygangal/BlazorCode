using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Serialization;
using DevExpress.Xpf.Docking;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.WPF.Hybrid.Persistence;
using Microsoft.Extensions.Logging;


namespace Strxr.Trader.WPF.Hybrid
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        const string LayoutPath = "layout.xml";
        const string App = "StrxrTrader";
        private readonly IWebViewContainerFactory _webViewFactory;
        private readonly ILogger _logger;

        public MainWindow(IApplicationState appState, IServicesHelper serviceHelper)
        {
            InitializeComponent();

            _logger = serviceHelper.LoggerFactory.CreateLogger(this.GetType().ToString());

            DXSerializer.AddStartSerializingHandler(MainDockManager, new RoutedEventHandler(OnStartSerializing));
            DXSerializer.AddEndDeserializingHandler(MainDockManager, new EndDeserializingEventHandler(OnEndDeserializing));

            AppMenu.Visibility = appState.AppSettings.ShowContainerNavigation ? Visibility.Visible : Visibility.Collapsed;
            _webViewFactory = serviceHelper.ServiceProvider.GetRequiredService<IWebViewContainerFactory>();
            //Store layout Manager in App State
            appState.MainDockLayoutManager = MainDockManager;
            appState.HomeLayoutGroup = HomeGroup;
            _webViewFactory = serviceHelper.ServiceProvider.GetRequiredService<IWebViewContainerFactory>();
            var viewParams = _webViewFactory.BuildWebViewParams();
            HomePanel.WebViewType = viewParams.ComponentType.FullName;

            HomePanel.Content = _webViewFactory.CreateViewFromParams(viewParams);
        }

        private void OnStartSerializing(object sender, RoutedEventArgs e)
        {
            var items = MainDockManager.GetItems().OfType<CustomPanel>().ToList();
            foreach (var panel in items)
            {
                var a = panel.WebViewType;
            }
        }


        private void OnEndDeserializing(object sender, EndDeserializingEventArgs e)
        {
            var items = MainDockManager.GetItems().OfType<CustomPanel>().ToList();
            foreach (var panel in items)
            {
                 var webViewType = panel.WebViewType;
                panel.Content = _webViewFactory.CreateViewFromParams(_webViewFactory.BuildWebViewParams(Type.GetType(webViewType)));
            }
        }
        private void basketTrade_Click(object sender, ItemClickEventArgs e)
        {
            _webViewFactory.CreateStandAloneViewFromRoute($"/{e.Item.Name}");
        }

        private void priceLadder_Click(object sender, ItemClickEventArgs e)
        {
            var a = new ThemedWindow();
            a.ShowDialog();
            //a.ShowDialog();
            //_webViewFactory.CreateStandAloneViewFromRoute($"/{e.Item.Name}");
        }

        private void SaveLayout(object sender, ItemClickEventArgs e)
        {
            MainDockManager.SaveLayoutToXml(LayoutPath);
        }

        private void RestoreLayout(object sender, ItemClickEventArgs e)
        {
            MainDockManager.RestoreLayoutFromXml(LayoutPath);
        }
    }
}