using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimExcelToJsonConvertor.TrimInboundClasses
{
    public class TrimInboundRoot
    {
        public TrimOverview TrimOverview { get; set; }
        public List<TrimColorway> TrimColorway { get; set; }
        public List<TrimSizeRange> TrimSizeRange { get; set; }
        //public List<Trimcare> trimcare { get; set; }
        public List<Trimcare> TrimWashCare { get; set; }
        //public List<Trimextradetails> Trimextradetails { get; set; }
        public List<Trimextradetails> ExtraDetails { get; set; }
    }
}
