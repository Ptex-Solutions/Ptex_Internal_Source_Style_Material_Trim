using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class EnumCollections
    {
        public enum colorTypesEnum
        {
            Single = 1,
            Combination = 2,
            Print = 3,
            NoColor = 4
        }

        public enum IsDefault
        {
            YES = 1,
            NO = 0
        }

        public enum OperationalStatus
        {
            Active = 1,
            Inactive = 2
        }

        public enum GradeRuleFormat
        {
            Absolute = 3,
            Relative = 2
        }

        public enum CostingCostingStatus
        {
            Active = 1,
            Inactive = 2,
            InConceptStatus = 106,
            Approved = 107

        }

        public enum CostingDisplay
        {
            AllSuppliers = 0,
            ActiveSuppliers = 1,
            InactiveSuppliers = 2
        }

        public enum CostIsMainVersion
        {
            True = 1,
            False = 0,

        }

        public enum StyleCostIsActive
        {
            True = 1,
            False = 0,

        }
        public enum StyleCostIsLock
        {
            True = 1,
            False = 0,
        }

        public enum CostingIsForQuotation
        {
            True = 1,
            False = 0,
        }

        public enum CostingIsForActive
        {
            YES = 1,
            NO = 0,
        }

        public enum CostingIsForPreferred
        {
            YES = 1,
            NO = 0,
        }

        public enum CostingIsForlocked
        {
            YES = 1,
            NO = 0,
        }

        //public enum CostLeadTimeUOM
        //{
        //    Hours = 1,
        //    Days = 2,
        //    Weeks = 3
        //}

        //public enum ExchRateType
        //{
        //    Actual = 1,
        //    Budget = 2,
        //    Simulated = 3
        //}


        public enum componentTypeBOM
        {
            Material = 1,
            Trim = 2,
            Style = 3
        }

        public enum CostIndicatorTypeBOM
        {
            True = 1,
            False = 0,

        }


        public enum MeasurementView
        {
            Metric = 1,
            [Description("Imperial Decimal")]
            Imperial_Decimal = 2,
            [Description("Imperial Fraction")]
            Imperial_Fraction = 3
        }

        public enum ToleranceFormat
        {
            [Description("+ & - Columns")]
            PlusAndMinusColumns = 1,

            [Description("+- Columns")]
            PlusMinusColumns = 2
        }

    }
}
