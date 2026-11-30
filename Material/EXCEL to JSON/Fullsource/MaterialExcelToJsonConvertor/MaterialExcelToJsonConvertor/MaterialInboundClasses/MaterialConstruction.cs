using System.Collections.Generic;

namespace MaterialExcelToJsonConvertor.MaterialInboundClasses
{
    public class MaterialConstruction
    {
        public List<FieldValue> fieldValues { get; set; }
        public List<SubEntityInbound> subEntities { get; set; }
    }
}