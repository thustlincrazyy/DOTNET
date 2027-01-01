using System;
using System.Collections.Generic;
using System.Text;

namespace Connected_Layer.models
{
    public class IET
    {
        

        public IET()
                {
                    
                }
        

        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }

        public void disp()
        {
            Console.WriteLine($"Id:{Id} --> I am {Name} and I'm currently working as {Role}");
        }
    }
}
