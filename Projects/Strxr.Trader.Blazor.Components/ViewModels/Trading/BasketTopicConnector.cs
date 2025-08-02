namespace Strxr.Trader.Blazor.Components.ViewModels.Trading
{
    public class BasketTopicConnector
    {
        private readonly Dictionary<string,HashSet<string>> _stockTopicToOrderMap = new ();
        private readonly Dictionary<string, HashSet<string>> _optionTopicToOrderMap = new();
        private readonly HashSet<string> _stockOrders = new HashSet<string>();
        private readonly HashSet<string> _optionOrders = new HashSet<string>();
        private readonly object _syncLock = new();

        public void SubscribeToStockUpdates(string clientOrderId, string symbol)
        {
            lock (_syncLock)
            {
                //Check if same order has options subscription
                if (_optionOrders.Contains(clientOrderId))
                {
                    _optionOrders.Remove(clientOrderId);
                    //Remove from topic map
                    _optionTopicToOrderMap[symbol].Remove(clientOrderId);
                }
                //Add order to stock subscription
                _stockOrders.Add(symbol);
                if (!_stockTopicToOrderMap.ContainsKey(symbol))
                {
                    _stockTopicToOrderMap.Add(symbol, new HashSet<string>());
                }
                _stockTopicToOrderMap[symbol].Add(clientOrderId);
            }
        }
        public void SubscribeToOptionUpdates(string clientOrderId, string symbol)
        {
            lock (_syncLock)
            {
                //Check if same order has options subscription
                if (_stockOrders.Contains(clientOrderId))
                {
                    _stockOrders.Remove(clientOrderId);
                    //Remove from topic map
                    _stockTopicToOrderMap[symbol].Remove(clientOrderId);
                }
                //Add order to stock subscription
                _optionOrders.Add(symbol);
                if (!_optionTopicToOrderMap.ContainsKey(symbol))
                {
                    _optionTopicToOrderMap.Add(symbol, new HashSet<string>());
                }
                _optionTopicToOrderMap[symbol].Add(clientOrderId);
            }
        }

        public void RemoveOrderSubscriptions(string clientOrderId, string symbol)
        {
            lock (_syncLock)
            {
                _stockOrders.Remove(clientOrderId);
                _optionOrders.Remove(clientOrderId);
                if (_stockTopicToOrderMap.ContainsKey(symbol))
                {
                    _stockTopicToOrderMap[symbol].Remove(clientOrderId);
                }
                if (_optionTopicToOrderMap.ContainsKey(symbol))
                {
                    _optionTopicToOrderMap[symbol].Remove(clientOrderId);
                }
            }
        }

        public List<string> GetStockOrderSubscriptions(string symbol)
        {
            lock (_syncLock)
            {
                return _stockTopicToOrderMap.TryGetValue(symbol, out var value) ? [.. value] : [];
            }
        }
        public List<string> GetOptionOrderSubscriptions(string symbol)
        {
            lock (_syncLock)
            {
                return _optionTopicToOrderMap.TryGetValue(symbol, out var value) ? [.. value] : [];
            }
        }
    }
}
