using System;
using System.Collections.Generic;
using System.Text;

namespace TableAttributeLib
{
	[AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute : Attribute
    {
		private string _TableName;

		public string TableName
		{
			get { return _TableName; }
			set { _TableName = value; }
		}

	}
}
