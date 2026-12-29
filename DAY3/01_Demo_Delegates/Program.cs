using System.Security.Cryptography.X509Certificates;

namespace _01_Demo_Delegates
{
    //Delegates can be called events 
    public delegate void MyDelegate1();
    public delegate void MyDelegate2(int i);
    public delegate void MyDelegate3(string i);
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate1 del1 = new MyDelegate1(show);
            //del1.Invoke();
            del1();

            MyDelegate2 del2 = new MyDelegate2(getInt);
            del2(12);

            MyDelegate3 del3 = new MyDelegate3(getName);
            del3("Riya");
        }
        static void show()
        {
            Console.WriteLine("Hi");
        }
        static void getInt(int i)
        {
            Console.WriteLine($"Id : {i}");
        }

        static void getName(string i)
        {
            Console.WriteLine($"Hello {i}!!");
        }
    }
}
