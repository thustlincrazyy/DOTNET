namespace C__FuncDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region calling method with func delegate
            //Func<int, int> del = Demo.sq;
            //int result = del(100);
            //Console.WriteLine(result);
            #endregion

            #region anonymous method + func delegate
            //Func<string> del = delegate ()
            //{
            //    return "Hello";
            //};
            //Console.WriteLine(del());
            #endregion

            #region anonymous method + func + lamdaexpression
            //Func<int,bool> Even = (num) => { return num % 2 == 0; };
            //bool isEven = Even(10);
            //Console.WriteLine(isEven);
            #endregion
          
        }
    }
}
