using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleMeasurement
    {
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> subEntities { get; set; }
    }
}