using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class Trimcare
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}
