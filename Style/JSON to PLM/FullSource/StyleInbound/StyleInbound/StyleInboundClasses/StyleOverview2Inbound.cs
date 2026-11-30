using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleOverview2Inbound
    {
        public string key { get; set; }
        public List<object> fieldValues { get; set; }
        public List<SubEntityInbound> subentities { get; set; }
        public string RowVersionText { get; set; }
    }
}