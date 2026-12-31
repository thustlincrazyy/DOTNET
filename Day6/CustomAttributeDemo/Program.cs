using CompanyAtrributeLib;
using System.Reflection;
using System.Text.Json.Serialization;

namespace CustomAttributeDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day6\EmpLib\bin\Debug\net10.0\EmpLib.dll";

            Assembly ass = Assembly.LoadFrom(path);
            Type[] alltypes = ass.GetTypes();
            for (int i = 0; i < alltypes.Length; i++)
            { 
                Type type = alltypes[i];
                Attribute[] allattributes = type.GetCustomAttributes().ToArray();
                for (int j = 0; j < allattributes.Length; j++)
                {
                    Attribute attr = allattributes[j];
                    if(attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Type {type.FullName} is serializable!!");
                    }
                    if(attr is CompanyAttribute)
                    {
                        CompanyAttribute ca = attr as CompanyAttribute;
                        Console.WriteLine($"This type {type.FullName} is developed and belongs to {ca.companyname}");
                    }

                }
                    
                PropertyInfo[] allproperties = type.GetProperties();
                for(int j = 0;j < allproperties.Length; j++)
                {
                    PropertyInfo prop = allproperties[j];
                    Attribute[] allattributes2 = prop.GetCustomAttributes().ToArray();
                    for(int k=0; k < allattributes2.Length; k++)
                    {
                        Attribute attr = allattributes2[k];
                        if (attr is DeveloperAttribute)
                        {
                            DeveloperAttribute d = attr as DeveloperAttribute;
                            Console.WriteLine($"Developer Name = {d.developername}");
                        }
                    }
                }


            }

        }
    }
}
