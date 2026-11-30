using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleInboundInfo
    {
        public List<FieldValueInbound> fieldValues { get; set; }
        public List<SubEntityInbound> subEntities { get; set; }
    }
}