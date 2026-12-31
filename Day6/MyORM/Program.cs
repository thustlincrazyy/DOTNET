using TableAttributeLib;
using System.Reflection;
namespace MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day6\Book\bin\Debug\net10.0\BookLib.dll";
            Assembly ass = Assembly.LoadFrom(path);
            Type[] alltypes = ass.GetTypes();
            for (int i = 0; i < alltypes.Length; i++)
            { 
                Type t = alltypes[i];
                string query = "CREATE TABLE ";
                Attribute[] allattributes = t.GetCustomAttributes().ToArray();
                for (int j = 0; j < allattributes.Length; j++) 
                {
                    Attribute attr = allattributes[j];
                    if(attr is TableAttribute)
                    {
                        TableAttribute ta = attr as TableAttribute;
                        query = query + ta.TableName + "(";
                    }
                }

                PropertyInfo[] properties = t.GetProperties();
                for(int j=0;  j < properties.Length; j++)
                {
                    PropertyInfo prop = properties[j];
                    Attribute[] propattr = prop.GetCustomAttributes().ToArray();
                    for(int k=0; k<propattr.Length; k++)
                    {
                        Attribute attr = propattr[i];
                        if(attr is ColumnAttribute)
                        {
                            ColumnAttribute c = attr as ColumnAttribute;
                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }
                }
                query = query.TrimEnd(',') + ")";

                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50))"
                Console.WriteLine(query);

                string filePath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day6\MyORM\SQLDATA\sqlquery.sql";

                File.WriteAllText(filePath, query);
                Console.WriteLine("done");
            }
        }
    }
}
