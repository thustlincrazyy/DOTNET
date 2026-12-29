using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GenericCollections
{
	[Serializable]
	public class Emp
    {
        public Emp()
        {
        }
        private int _id;

		[XmlIgnore]
		public int id
		{
			get { return _id; }
			set { _id = value; }
		}

		private string _ename;

	
		public string ename
		{
			get { return _ename; }
			set { _ename = value; }
		}

        public Emp(int id, string name)
        {
            _ename = name;
			_id = id;
        }
        public void disp()
		{
            Console.WriteLine($"ID: {_id}, NAME: {_ename}");
		}
        public string disp1()
        {
			return $"ID: {_id}, NAME: {_ename}";

        }
    }
}
