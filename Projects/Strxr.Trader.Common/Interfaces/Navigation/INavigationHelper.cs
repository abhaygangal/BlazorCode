using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Interfaces.Navigation
{
    public interface INavigationHelper
    {
        void PopulateNavDataComponentTypes(IEnumerable<Type> typesWithNavigationData);
    }
}
