using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace C__CustomCollection_Iterator
{
    public class MyClass<T> : IEnumerable<T>
    {
        List<T> lst = new List<T>();
        public void Add(T val)
        {
            lst.Add(val);
        }
        public IEnumerator<T> GetEnumerator()
        {
            for(int i = 0;i<lst.Count; i++)
            {
                yield return lst[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
