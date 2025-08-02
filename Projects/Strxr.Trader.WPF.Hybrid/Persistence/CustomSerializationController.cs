using DevExpress.Xpf.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Utils.Serializing.Helpers;

namespace Strxr.Trader.WPF.Hybrid.Persistence
{
    public class CustomSerializationController(DockLayoutManager container) : SerializationController(container)
    {
        protected override BaseLayoutItem CreateItemByType(XtraPropertyInfo info, string typeStr)
        {
            return typeStr == nameof(CustomPanel)
                ? ((DockLayoutManagerEx)Container).CreateCustomPanel()
                : base.CreateItemByType(info, typeStr);
        }
    }
}
