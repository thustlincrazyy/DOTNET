namespace C__CollectionInitializer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region old way
            //int[] arr = new int[3];
            //arr[0] = 11;
            //arr[1] = 12;
            //arr[2] = 13; 

            #endregion


            #region IntArrayInitialization
            int[] arr = new int[] { 11, 12, 13, 14 };
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            #endregion


            #region CollectionInitializer + ObjectInitializer

            //List<Person> persons = new List<Person>() {
            //new Person(){ PId = 11, City = "Pune", PhNo = 1234},
            //new Person(){ PId = 12, City = "Patana", PhNo =  34567},
            // new Person(){ PId = 13, City = "Mumbai", PhNo = 341234},
            //new Person(){ PId = 14, City = "Kerala", PhNo =  347853567},
            //};

            //foreach (Person p in persons)
            //{
            //    Console.WriteLine($"{p.PId} {p.City} {p.PhNo}");
            //} 
            #endregion





        }
    }
}
