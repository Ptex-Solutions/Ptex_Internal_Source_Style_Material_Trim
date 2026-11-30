using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimInbound.TrimInboundClasses
{
    public class TrimExtradetails
    {
        public int Key { get; set; }
        public string Subentity { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }


    }
}
