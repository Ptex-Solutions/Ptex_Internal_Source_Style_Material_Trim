using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleColorway
    {
        public string Code { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<ColorContent> colorContent { get; set; }
    }
}