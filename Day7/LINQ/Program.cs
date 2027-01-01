namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] arr = new int[] { 3, 2, 6, 9, 1, 5, 4, 10, 80, 7 };

            var result = (from num in arr
                          where num > 5
                          orderby num descending
                          select num);

            var reult2 = (from num in result
                          where num > 10
                          select num);


            var small = from n in arr where n < 5 select n;
            var squares = from n in small select n * n;

            foreach (var item in squares)
            {
                Console.WriteLine(item);
            }


        }
    }
}
