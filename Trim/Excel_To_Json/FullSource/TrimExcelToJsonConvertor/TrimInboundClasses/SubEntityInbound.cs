using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class SubEntityInbound
    {
        public string subEntity { get; set; }
        public List<FieldValue> fieldValues { get; set; }
    }
}
