using MulticastDelegate.Logics;

namespace MulticastDelegate
{
    public delegate void MyEventManager();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFunction af = new AnnualFunction();

            //del is a multicast delegator
            MyEventManager del = new MyEventManager(af.Welcome);
            del += af.Speech;
            Console.WriteLine("Is special Guest here??");
            bool isHere = Convert.ToBoolean(Console.ReadLine());
            if (isHere)
            {
                del += af.GuestSpeech;
            }
            else
            {
                del -= af.GuestSpeech;
            }
           
            del += af.Dance;
            del += af.WrapUp;

            //invoking
            del();
        }
    }
}
