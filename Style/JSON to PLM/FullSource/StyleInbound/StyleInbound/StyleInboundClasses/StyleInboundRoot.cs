using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound.StyleInboundClasses
{
    public class StyleInboundRoot
    {
        public StyleInboundInfo StyleInboundInfo { get; set; }
        public StyleOverview2Inbound StyleOverview2 { get; set; }
        public List<StyleCharacteristic> StyleCharacteristics { get; set; }
        public List<StyleColorway> StyleColorway { get; set; }
        public List<StyleSizeRangeInbound> StyleSizeRanges { get; set; }
        public List<StyleBomInbound> StyleBom { get; set; }
        //public StyleMeaurment StyleMeaurment { get; set; }
        public List<StyleMeasurement> StyleMeasurement { get; set; }

        public List<StyleMeasurementSamples> StyleMeasurementSamples { get; set; }

        //public List<StyleImageInbound> StyleImages { get; set; }

        public Stylecosting Stylecosting { get; set; }

        public List<StylecareAndContent> StylecareAndContent { get; set; }
        public List<StyleRequest> StyleSampleRequests {  get; set; }
    }
}
