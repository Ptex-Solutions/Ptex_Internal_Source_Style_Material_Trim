using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleExcelToJsonConvertor.StyleInboundClasses
{
    public class StyleMeasurementSamples
    {
        public List<FieldValue> FieldValues { get; set; }
        public List<NestedSubEntity> subEntities { get; set; }
    }
}
