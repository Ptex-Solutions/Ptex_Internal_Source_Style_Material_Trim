using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class Trimextradetails
    {
        public string Subentity { get; set; }
        public List<FieldValue> FieldValues { get; set; }
        public List<SubEntity> SubEntities { get; set; }

    }
}
