using GenericCollections;

namespace FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Emp e1 = new Emp(101, "Tej");
            Emp e2 = new Emp(102, "Sneha");
            Emp e3 = new Emp(103, "adii");
            Emp e4 = new Emp(104, "shubham");

            string Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day5\FileIO\Data\data1.txt";
            FileStream fs = null;

            #region To Write:StreamWriter
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(Filepath, FileMode.Create, FileAccess.Write);
            //}

            ////writer pen 
            //StreamWriter writer = new StreamWriter(fs);
            //writer.WriteLine("Hello");
            //writer.WriteLine("Good Eve");
            //writer.WriteLine($"{e1.disp1()}, {e2.disp1()}, {e3.disp1()}, {e4.disp1()}");


            //writer.Flush();
            //writer.Close();
            //fs.Close();
            //Console.WriteLine("Done!");
            #endregion

            #region To Read:StreamReader
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File Doesn't Exists!!");
            //}
            //StreamReader reader = new StreamReader(fs);
            //string data = reader.ReadToEnd();
            //reader.Close();
            //fs.Close();
            //Console.WriteLine(data); 
            #endregion



        }
    }
}
