namespace C__ObjectInitializer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region oldway
            //Person person1 = new Person(10);
            //Console.WriteLine(person1.PId);
            //Person person2 = new Person(10, 123456);
            //Console.WriteLine($"{person2.PId} {person2.City} {person2.PhNo}");
            //Person person3 = new Person(10, "Pune", 123456678);
            //Console.WriteLine($"{person3.PId} {person3.City} {person3.PhNo}");
            #endregion

            #region ObjectInitializer
            Person person1 = new Person() { City = "Mumbai", PId = 11 };
            Console.WriteLine(person1.PId);

            Person person2 = new Person() { City = "Pune", PhNo = 98765443 };
            Console.WriteLine($"{person2.PId} {person2.City} {person2.PhNo}");

            Person person3 = new Person() { PId = 34, City = "Pune", PhNo = 98765443 };
            Console.WriteLine($"{person3.PId} {person3.City} {person3.PhNo}");
            #endregion
        }
    }
}
