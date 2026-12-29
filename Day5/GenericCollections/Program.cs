namespace GenericCollections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EmpObj
            //Emp e1 = new Emp(101, "Tej");
            //Emp e2 = new Emp(102, "Sneha");
            //Emp e3 = new Emp(103, "adii");
            //Emp e4 = new Emp(104, "shubham"); 
            #endregion

            #region ListofInteger
            //List<int> list = new List<int>();
            //list.Add(10);
            //list.Add(20);
            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //} 
            #endregion

            #region ListofEmp
            //List<Emp> elist = new List<Emp>();
            //elist.Add(e1);
            //elist.Add(e2);
            //elist.Add(e3);
            //elist.Add(e4);
            //for (int i = 0; i < elist.Count; i++)
            //{
            //    elist[i].disp();
            //}
            #endregion

            #region StackofEmp
            //Stack<Emp> st = new Stack<Emp>(); 
            //st.Push(e1);
            //st.Push(e2);
            //st.Push(e3);
            //st.Push(e4);
            //int len = st.Count;
            //for (int i = 0; i < len; i++)
            //{
            //    st.ElementAt(i).disp();
            //}
            #endregion

            #region QueueofEmp
            //Queue<Emp> qu = new Queue<Emp>();
            //qu.Enqueue(e1);
            //qu.Enqueue(e2);
            //qu.Enqueue(e3);
            //qu.Enqueue(e4);
            //int len = qu.Count;
            //foreach (Emp e in qu)
            //{
            //    e.disp();
            //} 
            #endregion

            #region DictonaryofEmp
            ////hashtable cannot be generic : kese bhi keys values daal sakte hai and its replacement in generic is dict
            //Dictionary<int, Emp> edict = new Dictionary<int, Emp>();
            //edict.Add(1, e1);
            //edict.Add(2, e2);
            //edict.Add(3, e3);
            //edict.Add(4, e4);
            //foreach (int e in edict.Keys)
            //{
            //   Console.WriteLine($"Key: {e}");
            //   Console.WriteLine($"Value: {edict[e].disp1()}");
            //} 
            #endregion



        }
    }
}
