using EventAndDelegate.Logics;

namespace EventAndDelegate
{
    public delegate void MyResultManager(int mark);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            s.pass += s.Pass;
            s.fail += s.Fail;
            s.pass += s.Email;
            s.pass += s.SMS;
            s.fail += s.Email;
            s.fail += s.SMS;

            Console.WriteLine("Enter Marks");
            int marks = Convert.ToInt32(Console.ReadLine());
            s.NotifyResult(marks);

        }
    }
}
