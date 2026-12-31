using System;
using System.Collections.Generic;
using System.Text;

namespace C__CollectionInitializer
{
    public class Person
    {
        private int _PId;
        private string _City;
        private long _PhNo;
        public int PId
        {
            set { _PId = value; }
            get { return _PId; }
        }
        public string City
        {
            set { _City = value; }
            get { return _City; }
        }
        public long PhNo
        {
            set { _PhNo = value; }
            get { return _PhNo; }
        }

        #region old way to implement overloaded ctors
        //public Person(int id)
        //{
        //    _PId = id;
        //}
        //public Person(string city, long no)
        //{
        //    _City = city;
        //    _PhNo = no;
        //}

        //public Person(int id, long no)
        //{
        //    _PId = id;
        //    _PhNo = no;
        //}
        //public Person(int id, string city, long no)
        //{
        //    _PId = id;
        //    _City = city;
        //    _PhNo = no;
        //}
        #endregion
    }

}
