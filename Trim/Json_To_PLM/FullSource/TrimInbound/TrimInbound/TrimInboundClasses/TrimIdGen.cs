using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimInbound.TrimInboundClasses
{
   public class TrimIdGen
    {

        public string Season { get; set; }
        public string Division { get; set; }

        [JsonProperty("Trim Category")]
        public string TrimCategory { get; set; }

        [JsonProperty("Material Type")]
        public string MaterialType { get; set; }
    }
}
