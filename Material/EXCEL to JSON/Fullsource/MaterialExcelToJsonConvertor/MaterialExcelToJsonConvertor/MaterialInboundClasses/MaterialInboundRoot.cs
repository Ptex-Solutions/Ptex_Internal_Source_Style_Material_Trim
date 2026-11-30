using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
    class MaterialInboundRoot
    {
        public MaterialInfo materialInfo { get; set; }
        public List<materialColors> materialColors { get; set; }
        public MaterialConstruction materialConstruction { get; set; }
        public MaterialYarn materialYarn { get; set; }
        public List<MaterialCare> materialcare { get; set; }
    }
}
