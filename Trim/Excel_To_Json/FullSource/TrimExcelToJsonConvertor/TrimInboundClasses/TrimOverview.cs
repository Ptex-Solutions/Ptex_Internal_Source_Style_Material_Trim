using System.Collections.Generic;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class TrimOverview
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntity> SubEntities { get; set; }
    }
}