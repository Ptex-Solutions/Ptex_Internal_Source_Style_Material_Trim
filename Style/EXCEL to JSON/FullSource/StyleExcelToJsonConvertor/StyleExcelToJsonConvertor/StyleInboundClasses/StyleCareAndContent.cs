using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleCareAndContent
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}