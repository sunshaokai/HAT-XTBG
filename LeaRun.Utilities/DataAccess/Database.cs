using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities.DataAccess
{
    public class Database
    {
        public DbHelper _DbHelper = null; 
        public DbHelper DbHelper
        {
            get
            {
                if (_DbHelper == null)
                {
                    _DbHelper = new DbHelper();
                }
                return _DbHelper;
            }
        }

        public DbOperator _DbOperator = null;
        public DbOperator DbOperator
        {
            get
            {
                if (_DbOperator == null)
                {
                    _DbOperator = new DbOperator();
                }
                return _DbOperator;
            }
        }

    }
}
