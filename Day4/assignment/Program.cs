#region in out
//namespace assignment
//{
//    internal class Program
//    {
//        public delegate void MyDelegate(in int a, out int result);
//        public static void Square(in int a, out int result)
//        {
//            result = a * a;
//        }

//        static void Main(string[] args)
//        {
//            int x = 5;
//            int ans;

//            // Create delegate object
//            MyDelegate del = new MyDelegate(Square);

//            // Invoke delegate
//            del(in x, out ans);

//            Console.WriteLine("Input: " + x);
//            Console.WriteLine("Result: " + ans);
//        }
//    }
//} 

#endregion

namespace assignment
{
    internal class Program
    {
        // Delegate declaration
        public delegate void MyDelegate(params int[] arr);

        // Method definition
        public static void Addition(params int[] arr)
        {
            int sum = 0;

            foreach (int i in arr)
            {
                sum += i;
            }

            Console.WriteLine("Sum: " + sum);
        }

        static void Main(string[] args)
        {
            // Create delegate object
            MyDelegate del = new MyDelegate(Addition);

            // Invoke delegate
            del(10, 20);
            del(10, 20, 30);
            del(10, 20, 30, 40);
            del();
        }
    }
}