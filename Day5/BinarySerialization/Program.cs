using GenericCollections;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace BinarySerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp e1 = new Emp(101, "Tej");
            Emp e2 = new Emp(102, "Sneha");
            Emp e3 = new Emp(103, "adii");
            Emp e4 = new Emp(104, "shubham");

            String Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day5\BinarySerialization\Data\data1.txt";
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
            ////binary pen
            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(fs, e1);
            //bf.Serialize(fs, e2);

            //fs.Close();

            //Console.WriteLine("Done!"); 
            #endregion


            #region Deserializable
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File Doesn't Exists");
            //}

            //BinaryFormatter bf = new BinaryFormatter();


            //Emp emp1 = bf.Deserialize(fs) as Emp;
            //Emp emp2 = bf.Deserialize(fs) as Emp;

            //fs.Close();
            //Console.WriteLine($"{emp1.disp1()}, {emp2.disp1()}"); 
            #endregion
        }
    }
}
