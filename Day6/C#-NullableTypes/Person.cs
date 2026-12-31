using System;
using System.Collections.Generic;
using System.Text;

namespace C__NullableTypes
{
    public class Person
    {
        private int _PId;
        private string _City;
        private long? _PhNo;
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
        public long? PhNo
        {
            set { _PhNo = value; }
            get { return _PhNo; }
        }
    }

}
