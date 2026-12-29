using System;
using System.Collections.Generic;
using System.Text;
using Logger.Logics;
namespace Logger.Logics
{
    public abstract class Database
    {
        protected abstract void DoInsert();

        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        public abstract String GetDatabaseName();

        private Loggerr _loggerr = new Loggerr();
        public void Insert()
        {
            DoInsert();
            _loggerr.Log($"Insert ops done with {GetDatabaseName()}");
        }
        public void Update()
        {
            DoUpdate();
            _loggerr.Log($"Update ops done with {GetDatabaseName()}");
        }
        public void Delete()
        {
            DoDelete();
            _loggerr.Log($"Delete ops done with {GetDatabaseName()}");
        }

    }
}
