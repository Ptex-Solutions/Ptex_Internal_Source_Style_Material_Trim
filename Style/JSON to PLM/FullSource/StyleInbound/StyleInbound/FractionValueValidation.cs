using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class FractionValueValidation
    {
        public string fractionValueCheck(string fractionValue)
        {
            string[] split = fractionValue.Split(new char[] { ' ', '/' });

            if (split.Length == 2 || split.Length == 3)
            {
                int a, b;

                if (int.TryParse(split[0], out a) && int.TryParse(split[1], out b))
                {
                    return "ValidFractionValue";
                    ////if (split.Length == 2)
                    ////{
                    ////    return (decimal)a / b;
                    ////}

                    ////int c;

                    ////if (int.TryParse(split[2], out c))
                    ////{
                    ////    return a + (decimal)b / c;
                    ////}
                }
                else
                {
                    return "InvalidFractionValue";
                }
            }
            else if (split.Length == 1)
            {
                return "ValidFractionValue";
            }
            return "";
        }
    }
}
