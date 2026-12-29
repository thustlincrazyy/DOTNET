using GenericDelegate.Logics;
using System.Security.Cryptography.X509Certificates;
namespace GenericDelegate
{
    public delegate void MyDelegate<T>(T x);
    public delegate T3 MyDelegate2<T1,T2,T3,T4>(T1 x1, T2 x2, T3 x3, T4 x4);
    public delegate void MyDelegate3<T1, T2, T3, T4>(in T1 x1, in T2 x2, in T3 x3, out T4 x4);
    internal class Program
    {
        static void Main(string[] args)
        {
            Demo d = new Demo();
            MyDelegate<string> del = new MyDelegate<string>(d.Show);
            del("Tejaswini");

            MyDelegate<int> del2 = new MyDelegate<int>(d.Show);
            del2(55);

            MyDelegate2<int, float, double, string> del3 = new MyDelegate2<int, float, double, string>(d.Trial);
            double doub = del3(1, 2, 3.33, "hello");
            Console.WriteLine(doub);

            MyDelegate3<int, bool, double, string> del4 = new MyDelegate3<int, bool, double, string> (d.disp);
            int a = 10;
            bool b = true;
            double dd = 5.55;
            string s;
            del4(in a, in b, in dd, out s);
            Console.WriteLine(s);
        }
    }
}
