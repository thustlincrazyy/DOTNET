using System;
using System.Collections.Generic;
using System.Text;

namespace GenericDelegate.Logics
{
    internal class Demo
    {

        public void Show<T>(T arg)
        {
            Console.WriteLine($"{arg}");
        }

        public T3 Trial<T1, T2, T3, T4>(T1 x1, T2 x2, T3 x3, T4 x4)
        {
            Console.WriteLine($"{x1}, {x2}, {x3}, {x4}");
            return x3;
        }
        public void disp<T1, T2, T3, T4>(in T1 x1, in T2 x2, in T3 x3, out T4 x4)

        {
            x4=default(T4);
            Console.WriteLine($"{x1}, {x2}, {x3}, {x4}");
        }
    }
}
    