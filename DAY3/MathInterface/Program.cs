using MathInterface.Logics;
namespace MathInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            IX ix = new CMath();

            Console.WriteLine(ix.add(3, 4));
            Console.WriteLine(ix.sub(6, 3));

            IY iy = new CMath();

            Console.WriteLine(iy.add(3, 4));
            Console.WriteLine(iy.mul(8, 9));





        }
    }
}
