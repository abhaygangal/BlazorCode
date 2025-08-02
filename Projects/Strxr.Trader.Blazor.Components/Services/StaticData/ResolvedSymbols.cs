using System.Collections.ObjectModel;

namespace Strxr.Trader.Blazor.Components.Services.StaticData
{
    public static class ResolvedSymbols
    {
        private static readonly HashSet<string> SymbolsHashSet = [];
        private static readonly object SyncLock = new();

        public static ObservableCollection<string> SymbolsList { get; } = [];

        public static bool SymbolExists(string symbol)
        {
            lock (SyncLock)
            {
                return SymbolsHashSet.Contains(symbol);
            }
        }

        public static void AddSymbol(string symbol)
        {
            lock (SyncLock)
            {
                if (SymbolsHashSet.Add(symbol))
                {
                    SymbolsList.Add(symbol);
                }
            }
        }


    }
}
