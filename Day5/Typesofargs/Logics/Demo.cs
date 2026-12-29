using System;
using System.Collections.Generic;
using System.Text;

namespace Typesofargs.Logics
{
    public class Demo
    {
        public void disp(string fnm, string lnm, string city="pune") 
        {
            Console.WriteLine($"Hello {fnm} {lnm} from {city}");
        }
    }
}
