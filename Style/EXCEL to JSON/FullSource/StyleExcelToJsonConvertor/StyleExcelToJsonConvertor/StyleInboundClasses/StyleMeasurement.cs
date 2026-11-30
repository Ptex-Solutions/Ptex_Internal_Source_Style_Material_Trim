using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleMeasurement
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<NestedSubEntity> subEntities { get; set; }
    }
}