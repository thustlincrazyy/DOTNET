namespace CompanyAtrributeLib
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CompanyAttribute : Attribute
    {
		private string _companyname;

		public string companyname
		{
			get { return _companyname; }
			set { _companyname = value; }
		}
	}
}
