using CompanyAtrributeLib;

namespace EmpLib
{
    [Serializable]
    [Company(companyname = "Teja")]
    public class Emp
    {
        private int _id;

        [Developer(developername="Tejaswini")]
        public int id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _name;

        [Developer(developername = "Shweta")]
        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        private string _add;

        [Developer(developername = "Sandeep")]
        public string add
        {
            get { return _add; }
            set { _add = value; }
        }

    }
}
