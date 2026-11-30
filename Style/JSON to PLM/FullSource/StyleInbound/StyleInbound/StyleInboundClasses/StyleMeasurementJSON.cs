using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleMeasurementJSON
    {
        public string subEntity { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntitiesInbound> SubEntities { get; set; }
    }
}
