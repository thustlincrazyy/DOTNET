using Typesofargs.Logics;

namespace Typesofargs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Demo d = new Demo();

            //positional arguments
            // d.disp("pojo", "saraf", "pune");

            //default/optional arguments
            //d.disp("pojo", "saraf");

            //keyword arguments
            d.disp(city: "mumbai", fnm: "teja" , lnm: "kapure");
        }
    }
}
