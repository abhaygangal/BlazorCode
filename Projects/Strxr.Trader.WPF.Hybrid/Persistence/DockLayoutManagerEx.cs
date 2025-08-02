using DevExpress.Xpf.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.WPF.Hybrid.Persistence
{
    public class DockLayoutManagerEx : DockLayoutManager
    {
        protected override ISerializationController CreateSerializationController()
        {
            return new CustomSerializationController(this);
        }
        protected internal virtual CustomPanel CreateCustomPanel()
        {
            return new CustomPanel();
        }
    }
}
