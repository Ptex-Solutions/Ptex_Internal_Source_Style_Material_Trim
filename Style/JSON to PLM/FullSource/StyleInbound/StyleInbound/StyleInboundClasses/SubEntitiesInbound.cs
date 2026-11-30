using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class SubEntitiesInbound
    {
        public string SubEntity { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntitiesInbound> SubEntities { get; set; }
    }
}