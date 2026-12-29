using AccessSpecifiers1.Logics;
using System.Security.Cryptography.X509Certificates;
namespace AccessSpecifiers1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            CMath c = new CMath();
            c.Add(3, 4);
            //c.Sub(4, 3); //private method
            c.forSub(5, 2);

            //c.Mul(5,6); //protected method
            child ch = new child();
            ch.wrapperdemo();
            c.Div(6, 3);
            c.Sq(6);
            

        }

        public class child : CMath
        {
            //wrapper method
            public void wrapperdemo()
            {
                base.Mul(5, 6);

            }
        }

    }
}
