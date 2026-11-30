using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleInboundInfo
    {
        public List<FieldValue> fieldValues { get; set; }
        public List<SubEntityInbound> subEntities { get; set; }
    }
}
