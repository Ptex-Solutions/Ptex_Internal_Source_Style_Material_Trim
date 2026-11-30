using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
    public class MaterialExtendedfield
    {
        //public List<FieldValue> FieldValues { get; set; }
        //public List<SubEntityInbound> SubEntities { get; set; }

        public string Number { get; set; }
        public string FieldName { get; set; }
        public string FieldValue { get; set; }

    }
}
