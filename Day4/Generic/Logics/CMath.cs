using System;
using System.Collections.Generic;
using System.Text;

namespace Generic.Logics
{
    internal class CMath
    {
        public void Swap<T>(ref T x, ref T y)
        {
            T temp;
            temp = x;
            x = y; 
            y = temp;

        }
        public T Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;
            //T sum = x + y;
            return x1 + y1;
        }

        internal void Calculate(in double r, out double area, out double circumference)
        {
            area = 3.14 * r * r;
            circumference = 2 * 3.14 * r;
        }

        public (string fnm, string lnm) GetName(string fullname)
        {
            string[] names = fullname.Split("/");
            string firstNAme = names[0];
            string lastNAme = names[1];
            return (firstNAme, lastNAme);

            //return names;
        }

        public void GreetPlayers(int x, params string[] player_names)
        {
            Console.WriteLine($"X = {x}");
            for (int i = 0; i < player_names.Length; i++)
            {
                Console.WriteLine($"Hello, {player_names[i]} !");
            }
        }
    }
}
