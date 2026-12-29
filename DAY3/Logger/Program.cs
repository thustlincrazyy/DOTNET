using Logger.Logics;
namespace Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            //MySqlServer mysql = new MySqlServer();
            //mysql.Insert();

            //OracleServer osr = new OracleServer();
            //osr.Insert();

            Console.WriteLine("Enter your choice: 1. MySql, 2. Oracle");
            int choice = Convert.ToInt32(Console.ReadLine());

            DatabaseFactory factory = new DatabaseFactory();
            Database db = factory.GetSomeDatabase(choice);

            Console.WriteLine("Enter your choice: 1. Insert, 2. Update 3. Delete");
            int c = Convert.ToInt32(Console.ReadLine());


            if (db == null)
                Console.WriteLine("Invalid Db choice!");
            else if (c == 1)
                db.Insert();
            else if (c == 2)
                db.Update();
            else if (c == 3)
                db.Delete();
            else
                Console.WriteLine("Invalid Opts Choice");
        }
    }
}
