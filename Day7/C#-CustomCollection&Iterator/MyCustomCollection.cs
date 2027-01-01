

using System.Collections;

namespace C__CustomCollection_Iterator
{
    public class MyCustomCollection : IEnumerable
    {
        private List<string> days = new List<string> { "Mon", "Tue", "Wed" };

        public void Add(string str)
        {
            days.Add(str);
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < days.Count; i++)
            {
                yield return days[i];
            }
        }
    }

}
