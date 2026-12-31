namespace C__Implicit_Var_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static object GetSomething(int ch)
            {
                if (ch == 1)
                {
                    return 10;
                }
                else
                {
                    return "Blah blah blah";
                }
            }
            int ch = 1;
            var result = GetSomething(ch);
            Console.WriteLine(result);

            static (int n, string str) GetData()
            {
                return (45, "Tom");
            }
            var result2 = GetData();
            Console.WriteLine(result2);
            var (n, str) = GetData();
            Console.WriteLine($"{n} , {str}");

            foreach (var ch in str)
            {
                Console.WriteLine(ch);
            }
        }
    }
}
