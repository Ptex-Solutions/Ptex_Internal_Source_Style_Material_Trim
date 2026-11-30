using System.Collections.Generic;

namespace TrimInbound.TrimInboundClasses
{
    public class SubEntityInbound
    {
        public int key { get; set; }
        public string tempKey { get; set; }
        public string subEntity { get; set; }
       
        public List<FieldValueInbound> FieldValues { get; set; }
        public List<SubEntityInbound> SubEntities { get; set; }
    }
}