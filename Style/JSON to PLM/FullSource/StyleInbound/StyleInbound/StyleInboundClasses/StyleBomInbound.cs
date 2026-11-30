using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleBomInbound
    {
        public int Key { get; set; }
        public string RowVersionText { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}