using System.Collections.Generic;

namespace TrimInbound.TrimInboundClasses
{
    public class TrimSizeRange
    {
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}