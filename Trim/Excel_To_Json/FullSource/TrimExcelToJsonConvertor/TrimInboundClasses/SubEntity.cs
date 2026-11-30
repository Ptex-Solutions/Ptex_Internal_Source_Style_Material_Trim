using System.Collections.Generic;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class SubEntity
    {
        public string subEntity { get; set; }
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntity> SubEntities { get; set; }
    }
}