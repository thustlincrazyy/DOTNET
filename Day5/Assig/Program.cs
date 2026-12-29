using Assig.Logics;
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
            Book b1 = new Book(105, "riya");
            Book b2 = new Book(106, "pojo");

            List<object> lst = new List<object>();
            lst.Add(e1);
            lst.Add(e2);
            lst.Add(e3);
            lst.Add(e4);
            lst.Add(b1);
            lst.Add(b2);


            string Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day5\Assig\Data\data1.xml";

            FileStream fs = null;

            #region Serializable
            //if (File.Exists(Filepath))
            //{
            //    fs = new FileStream(Filepath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(Filepath, FileMode.Create, FileAccess.
            //    Write);
            //}

            ////XmlSerializer xs = new XmlSerializer(typeof(Emp));
            ////xs.Serialize(fs, lst);

            //XmlSerializer xs = new XmlSerializer(
            //typeof(List<object>), new Type[] { typeof(Emp), typeof(Book) });

            //xs.Serialize(fs, lst);

            //fs.Close();
            //Console.WriteLine("Done!!"); 
            #endregion

            #region Deserializable
            

            if (File.Exists(Filepath))
            {
                fs = new FileStream(Filepath, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exist!");
                return;
            }

            XmlSerializer xs = new XmlSerializer(
                typeof(List<object>),
                new Type[] { typeof(Emp), typeof(Book) }
            );

            List<object> lst1 = xs.Deserialize(fs) as List<object>;

            fs.Close();

            foreach (object obj in lst1)
            {
                if (obj is Emp e)
                {
                    Console.WriteLine(e.disp1());
                }
                else if (obj is Book b)
                {
                    Console.WriteLine(b.disp1());
                }
            }

           
            #endregion


        }
    }
}
