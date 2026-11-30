using System.Collections.Generic;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
    public class SubEntityInbound
    {
        public string subEntity { get; set; }
        public List<FieldValue> fieldValues { get; set; }
    }
}