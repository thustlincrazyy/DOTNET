using Sealed.Logics;

namespace Sealed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Employee emp = new Employee("tejaswini", "It");
            emp.Disp();
        }
    }

    //public class trytoseal : Employee
    //{
    //    #region Cannot be override coz it is sealed method
    //    //public override void Disp(){
    //    //    Console.WriteLine("Hello");
    //    //} 
    //    #endregion
    //}
}
