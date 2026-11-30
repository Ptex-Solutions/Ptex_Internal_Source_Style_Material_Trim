using CommonCL;

namespace TrimInbound.TrimInboundClasses
{
    public class FieldValueInbound
    {
        public string FieldName { get; set; }
        public object Value { get; set; }
        public AttaDetail attValues { get; set; }
    }
}