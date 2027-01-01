using System;
using System.Collections.Generic;
using System.Text;

namespace C__ExtensionMethods
{
    public static class Demo
    {
        public static bool validateemail(this string email)
        {
            return email.Contains("@");
        }

        
        
    }
}
