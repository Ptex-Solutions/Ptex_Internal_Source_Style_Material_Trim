using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleCosting
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<NestedSubEntity> subEntities { get; set; }
    }
}