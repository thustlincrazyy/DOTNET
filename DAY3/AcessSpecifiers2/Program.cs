using AccessSpecifiers1.Logics;
namespace AcessSpecifiers2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            CMath c = new CMath();
            c.Add(1, 2);

            AdvMath advMath = new AdvMath();
            advMath.wrapperdemo();
        }

        public class AdvMath : CMath
        {
            public void wrapperdemo()
            {
                base.Add(1, 2);
                base.Mul(1, 2);
                base.Sq(2);
            }

        }
        
    }
}
