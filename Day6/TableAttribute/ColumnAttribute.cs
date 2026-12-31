using System;
using System.Collections.Generic;
using System.Text;

namespace TableAttributeLib
{
	[AttributeUsage(AttributeTargets.Property)]
    public class ColumnAttribute : Attribute
    {
		private string _ColumnName;

		public string ColumnName
		{
			get { return _ColumnName; }
			set { _ColumnName = value; }
		}

		private string _ColumnType;

		public string ColumnType
		{
			get { return _ColumnType; }
			set { _ColumnType = value; }
		}

	}
}
