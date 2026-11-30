using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleImageImport.ImageInboundClasses
{
    public class SubEntitiesInbound
    {
        public string SubEntity { get; set; }
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntitiesInbound> SubEntities { get; set; }
    }
}
