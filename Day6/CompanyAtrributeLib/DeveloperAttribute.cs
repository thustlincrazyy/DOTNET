using System;
using System.Collections.Generic;
using System.Text;

namespace CompanyAtrributeLib
{
	[AttributeUsage(AttributeTargets.Property)]
    public class DeveloperAttribute : Attribute
    {
		private string _developername;

		public string developername
		{
			get { return _developername; }
			set { _developername = value; }
		}

	}
}
