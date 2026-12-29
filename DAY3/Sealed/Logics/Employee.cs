using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Sealed.Logics
{
    public class Employee : Person
    {
        String dept;
        public Employee(String nm,String d):base(nm)
        {
            dept = d;
        }

        public sealed override void Disp()
        {
            Console.WriteLine($"hi {name} from dept {dept}");
        }
    }
}
