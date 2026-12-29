using Collections.Logics;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Array 
            ////int[] arr = new int[5] {1,2,3,4,5};
            //int[] arr = new int[3];
            //arr[0] = 1;
            //arr[1] = 2;

            //for(int i=0; i<arr.Length; i++){
            //    Console.WriteLine(arr[i]);
            //} 

            //string[] sarr = new string[3];
            //sarr[0] = "adii";
            //sarr[1] = "pojo";

            //for (int i = 0; i < sarr.Length; i++)
            //{
            //    Console.WriteLine(sarr[i]);
            //}
            #endregion


            #region Object Array
            ////Non Generic : internally everything is saved in object format
            //object[] objarr = new object[3];
            //objarr[0] = 1; // ref = primitive datatype --> autoboxing
            //objarr[1] = "Kapure"; //ref = ref --> typecasting

            //Emp e = new Emp();
            //e.id = 101;
            //e.ename = "Tejaswini";

            //objarr[2] = e;

            //for (int i = 0; i < objarr.Length; i++)
            //{
            //    //Console.WriteLine(objarr[i]); // it will only handel primit datatype not userdefined datatype
            //    object obj = objarr[i];
            //    if (obj is int)
            //    {
            //        int x = Convert.ToInt32(obj);
            //        Console.WriteLine(x);
            //    }
            //    if (obj is string)
            //    {
            //        string str = Convert.ToString(obj);
            //        Console.WriteLine(str);
            //    }
            //    if (obj is Emp)
            //    {
            //        Emp ee = obj as Emp;
            //        ee.disp();
            //    }
            //} 
            #endregion


            Emp e = new Emp();
            e.id = 101;
            e.ename = "Tejaswini";

            #region Array List

            //ArrayList alist = new ArrayList();
            //alist.Add(e);
            //alist.Add(1);
            //alist.Add("Hello");
            //for (int i = 0; i < alist.Count; i++)
            //{ 
            //    object obj = alist[i];
            //    if (obj is int)
            //    {
            //        int x = Convert.ToInt32(obj);
            //        Console.WriteLine(x);
            //    }
            //    if (obj is string)
            //    {
            //        string str = Convert.ToString(obj);
            //        Console.WriteLine(str);
            //    }
            //    if (obj is Emp)
            //    {
            //        Emp ee = obj as Emp;
            //        ee.disp();
            //    }
            //} 
            #endregion

            #region Stack
            //    Stack st = new Stack();
            //    st.Push(e);
            //    st.Push(1);
            //    st.Push("Hi");
            //    int len = st.Count;
            //    for(int i=0; i<len; i++)
            //    {
            //        //Console.WriteLine(st.Pop());
            //        object obj = st.Pop();
            //        if (obj is int)
            //        {
            //            int x = Convert.ToInt32(obj);
            //            Console.WriteLine(x);
            //        }
            //        if (obj is string)
            //        {
            //            string str = Convert.ToString(obj);
            //            Console.WriteLine(str);
            //        }
            //        if (obj is Emp)
            //        {
            //            Emp ee = obj as Emp;
            //            ee.disp();
            //        }
            //    }
            //} 
            #endregion

            #region Queue
            //Queue qu = new Queue();
            //qu.Enqueue(e);
            //qu.Enqueue(1);
            //qu.Enqueue("Hehe");
            //int len = qu.Count;
            //for (int i = 0; i < len; i++)
            //{
            //    object obj = qu.Dequeue();
            //    if (obj is int)
            //    {
            //        int x = Convert.ToInt32(obj);
            //        Console.WriteLine(x);
            //    }
            //    if (obj is string)
            //    {
            //        string str = Convert.ToString(obj);
            //        Console.WriteLine(str);
            //    }
            //    if (obj is Emp)
            //    {
            //        Emp ee = obj as Emp;
            //        ee.disp();
            //    }
            //} 
            #endregion

            #region Hashtable
            Hashtable ht = new Hashtable();
            ht.Add(1, 1);
            ht.Add(2, "Hello");
            ht.Add(3, e);
            ////print values
            //for (int i = 0; i <= ht.Count; i++) 
            //{
            //    //Console.WriteLine(ht[i]);
            //    object obj = ht[i];
            //    if (obj is int)
            //    {
            //        int x = Convert.ToInt32(obj);
            //        Console.WriteLine(x);
            //    }
            //    if (obj is string)
            //    {
            //        string str = Convert.ToString(obj);
            //        Console.WriteLine(str);
            //    }
            //    if (obj is Emp)
            //    {
            //        Emp ee = obj as Emp;
            //        ee.disp();
            //    }
            //}

            ////print keys
            //foreach (var key in ht.Keys)
            //{
            //    Console.WriteLine($"Key = {key}");
            //}

            ////print values
            //foreach(var val in ht.Values)
            //{

            //        object obj = val; 
            //        if (obj is int)
            //        {
            //            int x = Convert.ToInt32(obj);
            //            Console.WriteLine(x);
            //        }
            //        if (obj is string)
            //        {
            //            string str = Convert.ToString(obj);
            //            Console.WriteLine(str);
            //        }
            //        if (obj is Emp)
            //        {
            //            Emp ee = obj as Emp;
            //            ee.disp();
            //        }
            //    } 
            #endregion

               



        }
    }
}
