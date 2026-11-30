using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleInboundRoot
    {
        public StyleInboundInfo StyleInboundInfo { get; set; }
        public StyleOverview2 StyleOverview2 { get; set; }
        public IList<StyleCharacteristics> StyleCharacteristics { get; set; }
        public IList<StyleColorway> StyleColorway { get; set; }
        public IList<StyleSizeRanges> StyleSizeRanges { get; set; }
        public IList<StyleMeasurement> StyleMeasurement { get; set; }
        public IList<StyleMeasurementSamples> StyleMeasurementSamples { get; set; }
        public IList<StyleBOM> StyleBOM { get; set; }
        public IList<StyleCareAndContent> StyleCareAndContent { get; set; }
        public StyleCosting StyleCosting { get; set; }
        public IList<StyleSampleRequest> StyleSampleRequests { get; set; }
    }
}
