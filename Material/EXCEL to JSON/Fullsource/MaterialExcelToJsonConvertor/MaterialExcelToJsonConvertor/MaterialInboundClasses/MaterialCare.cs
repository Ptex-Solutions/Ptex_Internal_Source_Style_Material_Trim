using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
   public  class MaterialCare
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}
