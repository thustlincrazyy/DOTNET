namespace C__AutoProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
             Emp emp = new Emp() { Id = 1, Name = "Hugh Jackman", Sal = null};
             Console.WriteLine(emp.disp());
        }
    }
}
