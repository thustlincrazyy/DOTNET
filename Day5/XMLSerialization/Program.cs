using GenericCollections;
using System.Xml.Serialization;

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

            string Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day5\XMLSerialization\Data\data1.xml";

            FileStream fs = null;

            #region Serializable
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(Filepath, FileMode.Create, FileAccess.Write);
            //}

            //XmlSerializer xs = new XmlSerializer(typeof(Emp));
            //xs.Serialize(fs, e1);

            //fs.Close();
            //Console.WriteLine("Done!!"); 
            #endregion

            #region Deserializable
            //if (File.Exists(Filepath)) 
            //{
            //    fs = new FileStream(Filepath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exisits!");
            //}


            //XmlSerializer xs = new XmlSerializer(typeof(Emp));
            //// Model Binding
            //Emp e = xs.Deserialize(fs) as Emp;

            //fs.Close();
            //Console.WriteLine($"{e.disp1()}");
            #endregion



        }
    }
}
