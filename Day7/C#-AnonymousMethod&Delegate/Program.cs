using System.Reflection.Metadata.Ecma335;
using static C__AnonymousMethod_Delegate.Program;

namespace C__AnonymousMethod_Delegate
{
    internal class Program
    {
        public delegate bool MyDelegate(int x);
        static void Main(string[] args)
        {
            #region Normal call to Method
            //Demo d = new Demo();
            //bool res = d.Check(10);
            //Console.WriteLine(res); 
            #endregion

            #region Call to Method via Delegate
            //MyDelegate d = new MyDelegate(Demo.Check);
            //bool res = d(100);
            //Console.WriteLine(res);
            #endregion

            #region Delegate Holding Method Body --> anonymous method
            //int x = 0;
            //MyDelegate d = delegate (int x)
            //{
            //    return x > 10;
            //};
            //bool res = d(x);
            //Console.WriteLine(res);
            #endregion

            #region Delegate wid Lambda Expression 
            //MyDelegate del = (x) => x > 10;
            //bool res = del(10);
            //Console.WriteLine(res);
            #endregion



        }
    }
}
