using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleBOM
    {
        public List<FieldValue> FieldValues { get; set; }
        //public List<SubEntityInbound> SubEntities { get; set; }
        public List<NestedSubEntity> subEntities { get; set; }
    }
}