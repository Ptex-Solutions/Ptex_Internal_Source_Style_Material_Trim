using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleSizeRangeInbound
    {
        public int Key { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}