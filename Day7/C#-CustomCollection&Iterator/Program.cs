using System.Collections;
using System.Diagnostics;

namespace C__CustomCollection_Iterator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ArrayList is not generic
            //ArrayList arr = new ArrayList() { 10, 20, 30, 40, 50 };
            ////var is of type object
            //foreach (var item in arr) 
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region MyCustomCollection
            //MyCustomCollection mcc = new MyCustomCollection();
            //mcc.Add("Thu");
            //foreach (var item in mcc)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Generic MyCustomCollection
            MyClass<int> mycls = new MyClass<int>();
            mycls.Add(1);
            mycls.Add(2);
            foreach (var item in mycls)
            {
                Console.WriteLine(item);
            }
            #endregion

        }
    }
}
