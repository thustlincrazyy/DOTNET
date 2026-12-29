using System;
using System.Collections.Generic;
using System.Text;

namespace Collections.Logics
{
    internal class Emp
    {
		private int _id;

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

		public void disp()
		{
			Console.WriteLine($"ID: {id}, NAME: {ename}");
		}


	}
}
