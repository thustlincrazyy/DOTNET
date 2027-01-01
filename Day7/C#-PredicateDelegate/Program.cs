namespace C__PredicateDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region calling method with predicate delegate
            //Predicate<int> predicate = new Predicate<int>(Demo.Check);
            //bool result = predicate(100);                           
            //Console.WriteLine(result); 
            #endregion

            #region anonymous method + predicate delegate
            //Predicate<int> predicate = delegate (int x)
            //{
            //    return x % 2==0;
            //};
            //bool result = predicate(100);                           
            //Console.WriteLine(result);
            #endregion

            #region anonymous method + predicate + lamdaexpression
            Predicate<int> predicate = (x) => x%2==0;
            bool result = predicate(7);
            Console.WriteLine(result);
            #endregion


        }
    }
}
