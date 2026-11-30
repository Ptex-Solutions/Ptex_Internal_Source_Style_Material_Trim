using System.Collections.Generic;

namespace StyleInbound.StyleInboundClasses
{
    public class BomValuesInbound
    {
        public bool IsMain { get; set; }
        public int SamTotal { get; set; }
        public string RowVersionText { get; set; }
        public string Name { get; set; }
        public int CurrencyId { get; set; }
        public int StyleId { get; set; }
        public int StatusId { get; set; }
        public List<object> StyleBOLOperation { get; set; }
        public int PricePerPiece { get; set; }
        public int Id { get; set; }
        public string StyleName { get; set; }
        public string RowVersion { get; set; }
    }
}