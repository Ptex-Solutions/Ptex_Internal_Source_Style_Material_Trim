using System.Collections.Generic;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleColorway
    {
        public string Code { get; set; }
        public List<FieldValue> FieldValues { get; set; }
        public List<object> colorContent { get; set; }
    }
}