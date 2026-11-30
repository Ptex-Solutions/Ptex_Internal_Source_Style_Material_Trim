using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
   public class materialColors
    {
        //public string Code { get; set; }
        //public string Name { get; set; }
        public List<FieldValue> FieldValues { get; set; }
        public List<object> colorContent { get; set; }
    }
}
