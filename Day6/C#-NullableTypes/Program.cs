namespace C__NullableTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person() { PId = 11, City = "Mumabi"};
            Console.WriteLine($"PID:{p1.PId} CITY:{p1.City} PHONE: {p1.PhNo}");

            #region basic syntax of nullable  
            ////Nullable<double> sal = null;
            //double? sal = 25000.55;
            //Console.WriteLine(sal); 
            #endregion

        }
    }
}
