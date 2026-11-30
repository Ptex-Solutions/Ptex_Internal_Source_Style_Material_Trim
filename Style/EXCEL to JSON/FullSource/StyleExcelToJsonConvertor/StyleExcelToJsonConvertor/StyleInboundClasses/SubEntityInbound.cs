using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class SubEntityInbound
    {
        public string subEntity { get; set; }
        public List<FieldValue> fieldValues { get; set; }
    }
}