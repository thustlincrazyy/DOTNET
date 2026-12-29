using Microsoft.VisualBasic;

namespace Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Emp e = new Emp();
            e._id = 101;
            e._name = "Tejaswini Kapure";
            Console.WriteLine($"My id is {e._id} and name is {e._name}");
        }

        public class Emp
        {
            int id;

            //setter and getter
            public int _id
            {
                set
                {
                   id = value;
                }
                get
                {
                    return id;
                }
            }
            string name;

            public string _name
            {
                set
                {
                    //we can also do confditonal set 
                    if (value == "Tejaswini Kapure")
                    {
                        name = value;
                    }
                }

                get
                {
                    return name;
                }
            }
        }
    }
}
