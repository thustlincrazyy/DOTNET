namespace C__PartialClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //partial classes binded as one class by CLR
            CMath c = new CMath();
            c.Add(10, 20);
            c.Sub(20, 10);
        }
    }
}
