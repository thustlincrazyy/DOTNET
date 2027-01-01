using System;
using System.Collections.Generic;
using System.Text;

namespace MySelect_Where
{
    public static class MyClass
    {
        public static List<Emp> MySelect(this IEnumerable<Emp> arr)
        {
            List<Emp> lst = new List<Emp>();

            foreach (var item in arr)
            {
                lst.Add(item);
            }

            return lst;
        }
        public static IEnumerable<Emp> MyWhere(this IEnumerable<Emp> arr, Func<Emp, bool> predicate)
        {
            List<Emp> filretedEmpData = new List<Emp>();
            foreach (var emp in arr)
            {
                if (predicate(emp))
                {
                    filretedEmpData.Add(emp);
                }
            }
            return filretedEmpData;
        }
    }
}
