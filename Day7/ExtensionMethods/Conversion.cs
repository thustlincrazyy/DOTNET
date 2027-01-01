
using System;
using System.Collections.Generic;
using System.Text;

namespace C__ExtensionMethods
{
    public static class Conversion
    {
        public static List<T> ConvertToList<T>(this T[] arr)
        {
            return new List<T>(arr);
        }
        public static List<T> ConvertToList<T>(this IEnumerable<T> items)
        {
            return new List<T>(items);
        }
}
}
