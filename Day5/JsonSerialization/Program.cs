using GenericCollections;
using System.Text.Json;
using System.Text.Json.Nodes;


namespace XMLSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp e1 = new Emp(101, "Tej");
            Emp e2 = new Emp(102, "Sneha");
            Emp e3 = new Emp(103, "adii");
            Emp e4 = new Emp(104, "shubham");

            string Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day5\JsonSerialization\Data\data1.xml";

            FileStream fs = null;

            #region JSON Serialization
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(Filepath, FileMode.Create, FileAccess.Write);
            //}

            //JsonSerializer.Serialize<Emp>(fs, e1);

            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region JSON DeSerialization
            if (File.Exists(Filepath))
            {
                fs = new FileStream(Filepath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exisits!");
            }

            Emp e = JsonSerializer.Deserialize<Emp>(fs);

            fs.Close();
            Console.WriteLine($"{e.disp1()}");
            #endregion



        }
    }
}
