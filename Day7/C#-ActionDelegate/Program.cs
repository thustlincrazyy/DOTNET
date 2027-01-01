namespace C__ActionDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region calling method with predicate delegate
            //Action<int> del = Demo.Check;
            //Action<int> del = x => Demo.Check(x);
            //del(100);
            #endregion

            #region anonymous method + action delegate
            //Action del = delegate() 
            //{
            //    Console.WriteLine("Hello");
            //};
            //del();
            #endregion

            #region anonymous method + action + lamdaexpression
            //Action del = () => { Console.WriteLine("Heya"); };
            //del();
            #endregion

            #region generic action
            //Action<int> del = (x) => { Console.WriteLine(x*100); };
            //del(8);
            #endregion

        }
    }
}
