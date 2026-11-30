using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
    public class NestedSubEntity
    {
        public string subEntity { get; set; }
        public List<FieldValue> fieldValues { get; set; }
        public List<SubEntityInbound> subEntities { get; set; }
    }
}
