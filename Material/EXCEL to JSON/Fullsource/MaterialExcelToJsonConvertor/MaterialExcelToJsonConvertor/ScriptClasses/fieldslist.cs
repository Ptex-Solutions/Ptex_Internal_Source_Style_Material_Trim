using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor.ScriptClasses
{
    public class fieldslist
    {
        public int colpostion { get; set; }
        public string sheet { get; set; }
        public string jsonsection { get; set; }
        public string excelfieldName { get; set; }
        public string jsonfieldName { get; set; }
    }
}
