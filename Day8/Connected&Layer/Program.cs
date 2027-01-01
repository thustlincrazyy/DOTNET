using Connected_Layer.BLLogic;
using Connected_Layer.models;
using System.Xml.Serialization;

namespace Connected_Layer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = 0;
            IETContext ic = new IETContext();
            do
            {
                Console.WriteLine("""
                1. Show all IET Members
                2. Search Member By Id
                3. Insert Member
                4. Update Member
                5. Delete Member 
                6. Exit
                """);
                Console.WriteLine("Enter Choice");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ic.showall();
                        break;

                    case 2:
                        Console.WriteLine("Enter id: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        ic.showbyid(id);
                        break;

                    case 3:
                        
                        Console.WriteLine("Enter id: ");
                        int idd = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Name: ");
                        string n = Console.ReadLine().ToString();
                        Console.WriteLine("Enter Role: ");
                        string r = Console.ReadLine().ToString();
                        IET e = new IET() { Id = idd, Name = n, Role = r };
                        ic.put(e);
                        break;

                    case 4:
                        Console.WriteLine("Enter id: ");
                        int iddd = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Name: ");
                        string nn = Console.ReadLine().ToString();
                        Console.WriteLine("Enter Role: ");
                        string rr = Console.ReadLine().ToString();
                        IET ee = new IET(){Id= iddd,Name= nn, Role=rr };
                        ic.edit(ee);
                        break;
                    case 5:
                        Console.WriteLine("Enter id: ");
                        int idddd = Convert.ToInt32(Console.ReadLine());
                        ic.remove(idddd);
                        break;
                    case 6:
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;

                }

            } while (choice != 6);
        }
    }
}
