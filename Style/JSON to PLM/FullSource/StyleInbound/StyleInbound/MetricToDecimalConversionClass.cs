using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class MetricToDecimalConversionClass
    {
        public string metricToDecimal(decimal metricValue)
        {
            decimal fixedValue = 2.54M;
            decimal decimalValue = metricValue / fixedValue;

            string value = String.Format("{0:0.000000000000000}", decimalValue);
            return value;
        }



    }
}
