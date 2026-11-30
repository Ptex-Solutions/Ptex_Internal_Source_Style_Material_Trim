using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class SubEntityInbound
    {
        public int Key { get; set; }
        public string SubEntity { get; set; }
        public string Code { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntitiesInbound> SubEntities { get; set; }
    }
}