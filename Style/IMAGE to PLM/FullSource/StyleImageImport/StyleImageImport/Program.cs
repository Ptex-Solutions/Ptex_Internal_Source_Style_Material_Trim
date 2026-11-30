using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleImageImport
{
    public class Program
    {
        public static void Main(string[] args)
        {
            FetchStyleId fetch = new FetchStyleId();
            fetch.fetchStyleID();
        }
    }
}
