using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata;

namespace Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String path = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\Day6\CMath\bin\Debug\net10.0\CMath.dll";
            Assembly ass = Assembly.LoadFrom(path);
            Type[] alltypes = ass.GetTypes();
            for (int i = 0; i < alltypes.Length; i++)
            {
                Type type = alltypes[i];
                //Console.WriteLine(type.Name);

                object dynamicobj = ass.CreateInstance(type.FullName);

                MethodInfo[] allmethods = type.GetMethods();
                for (int j = 0; j < allmethods.Length; j++)
                {
                    MethodInfo method = allmethods[j];
                    string methodsignature = " "; 
                    methodsignature = methodsignature + method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] parameters = method.GetParameters();
                    for (int k = 0; k < parameters.Length; k++)
                    { 
                        ParameterInfo param = parameters[k];
                        methodsignature = methodsignature + param.ParameterType.ToString() + " " + param.Name + ",";
                     }

                    methodsignature = methodsignature.TrimEnd(',');
                    methodsignature = methodsignature + ")";
                    Console.WriteLine(methodsignature);

                    object[] InputArgs = new object[parameters.Length];
                    for (int l = 0; l < parameters.Length; l++)
                    { 
                        ParameterInfo parameter = parameters[l];
                        InputArgs[l] = Convert.ChangeType(Console.ReadLine(), parameter.ParameterType);
                    }

                    object? result = type.InvokeMember(
                            method.Name,
                            BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod,
                            null,
                            dynamicobj, 
                            InputArgs
                        );

                    Console.WriteLine($"Result of {method.Name} = {result.ToString()}");

                }


            }
            
        }
    }
}
