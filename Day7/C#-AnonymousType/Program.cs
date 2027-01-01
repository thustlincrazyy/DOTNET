
namespace C__AnonymousType
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //normal way of creating objects using Emp class
            Emp e = new Emp(1, "Tejaswini");

            var v = new { Id=12 , Name="Tejaswini" };
            Console.WriteLine(v.GetType().ToString());

            //anonymous class varies based on properties seq and property name
            var v1 = new { Name = "raj", Id = 90 };
            Console.WriteLine(v1.GetType().ToString());

            var v2 = new { Name = "wini", add = "mumbai" };
            Console.WriteLine(v2.GetType().ToString());

            var v3 = new { Name = "ojas", add = 8 };
            Console.WriteLine(v3.GetType().ToString());
        }
    }
}
