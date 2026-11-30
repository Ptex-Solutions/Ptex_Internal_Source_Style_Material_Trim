using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaterialExcelToJsonConvertor
{
    public class EnumCollection
    {
        public enum colorTypesEnum
        {
            Single = 1,
            Combination = 2,
            Print = 3,
            NoColor = 4
        }
        //public enum exchangeRateType
        //{
        //    ACTUAL = 1,
        //    BUDGET = 2,
        //    SIMULATED = 3
        //}

        public enum componentType
        {
            Material = 1,
            Trim = 2,
            Style = 3
        }
        
        public enum Ismain
        {
            Yes = 1,
            No = 0,
        }

        public enum CompositionIndicatorType
        {
            True = 1,
            False = 0,
        }
        public enum CriticalMaterialType
        {
            Yes = 1,
            No = 0,
        }
        public enum MainLineType
        {
            True = 1,
            False = 0,
        }
        
        public enum FromLibraryType
        {
            Yes = 1,
            No = 0,
        }
        
        public enum SetAsMainSupplierType
        {
            True = 1,
            False = 0,
        }
        
        public enum ExtendedFieldTypeEnum
        {
            Text = 1,
            Number = 2,
            Date = 3,
            Dropdown = 4,
        }

        //public enum ExtendedFieldActiveTypeEnum
        //{
        //    yes = 3861,
        //    No = 3862,
        //}

        public enum OperationalStatus
        {
            Active = 1,
            Inactive = 2
        }
    }
}
