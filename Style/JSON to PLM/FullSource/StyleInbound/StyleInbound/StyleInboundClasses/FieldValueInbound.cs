using CommonCL;
using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class FieldValueInbound
    {
        public string FieldName { get; set; }
        public object Value { get; set; }
        public List<BomValuesInbound> Values { get; set; }
        public AttaDetail attValues { get; set; }
    }
}