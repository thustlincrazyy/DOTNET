using Generic.Logics;

namespace Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int p=10, q=20;
            Console.WriteLine($"Before --> P : {p}, Q : {q}");
            CMath cmath = new CMath();
            cmath.Swap<int>(ref p, ref q);
            Console.WriteLine($"After --> P : {p}, Q : {q}");

            double n11 = 20.2, n21 = 10.2;
            double sum1 = cmath.Add<double>(n11, n21);
            Console.WriteLine($"Double / Sum = {sum1}");

            double r = 5, area = 0, circumference = 0;
            cmath.Calculate(in r, out area, out circumference);
            Console.WriteLine($"With radius {r}, Area = {area}, Circumference = {circumference} ");

            #region Tuples collection
            //string name = "Hugh/Jackman";
            //var (fnm, lnm) = cmath.GetName(name);
            //Console.WriteLine($"Hello, {fnm} {lnm} !"); 
            #endregion

            #region Params keyword demo
            ////string[] nm = new string[] { "Tom", "JAck"};
            ////cmath.GreetPlayers(nm);
            //cmath.GreetPlayers(10,"Tom");
            //cmath.GreetPlayers(20,"Tom", "Jack");
            //cmath.GreetPlayers(30,"Tom", "Jack", "David");
            #endregion

        }
    }
}
