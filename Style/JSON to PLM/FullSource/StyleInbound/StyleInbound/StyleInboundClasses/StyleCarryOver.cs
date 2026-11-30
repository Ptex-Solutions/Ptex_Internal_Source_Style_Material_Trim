using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleCarryOver
    {
        public string TaskId { get; set; }
        public List<CustomData> CustomData { get; set; }
        public int Sequence { get; set; }
        public string Schema { get; set; }
    }
}
