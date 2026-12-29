using System;
using System.Collections.Generic;
using System.Text;

namespace AccessSpecifiers1.Logics
{
    public class CMath
    {
        public void Add(int  x, int y)
        {
            Console.WriteLine($"Additon: {x + y}");
        }
        
        private void Sub(int x , int y)
        {
            Console.WriteLine($"Subtraction: {x - y}");
        }

        protected void Mul(int x, int y)
        {
            Console.WriteLine($"Multiplication: {x*y}");
        }

        internal void  Div(int x, int y)
        {
            Console.WriteLine($"Division: {x / y}");
        }

        protected internal void Sq(int x)
        {
            Console.WriteLine($"Square: {x * x}");
        }

        public void forSub(int x, int y)
        {
            Sub(x, y);
        }

    }


}
