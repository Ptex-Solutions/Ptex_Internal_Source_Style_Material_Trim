using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class DecimalToMetricConversionClass
    {
        public string decimalToMetric(decimal decimalValue)
        {
            decimal fixedValue = 2.54M;
            decimal MetricValue = decimalValue * fixedValue;

            //string value = String.Format("{0:0.000000000000000}", decimalValue);
            return Convert.ToString(MetricValue);
        }
    }
}
