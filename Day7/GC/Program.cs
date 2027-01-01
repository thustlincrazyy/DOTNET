namespace GC
{
    internal class Program
    {
        static void Main(string[] args)

        {
            //Demo demo = new Demo();
            //demo.Show();

            ////demo.Dispose();

            //FileStream fs = new FileStream();
            //StreamWriter writer = new StreamWriter(fs);

            ////writer.Close();
            ////fs.Close();
            ///

            //using block

            using (Demo demo = new Demo())
            {
                demo.Show();
            }
            //using (FileStream fs = new FileStream())
            //{
            //    using (StreamWriter  writer = new StreamWriter() )
            //    {
            //        writer.WriteLine();
            //        writer.Flush();
            //        //writer.Close();
            //    }
            //    //fs.Close();
            //}

            Console.ReadKey();
        }
    }

    public class Demo : IDisposable
    {

        public void Show()
        {
            Console.WriteLine("Show method output");
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose gets called");
            System.GC.SuppressFinalize(this);
        }

        //~Demo()
        //{
        //    Console.WriteLine("Destructor gets called");
        //}
    }
}