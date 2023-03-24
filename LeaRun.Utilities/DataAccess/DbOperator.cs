using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Utilities.DataAccess
{
    public class DbOperator
    {
        public string Select<T>()
            where T :new ()
        {
            Type type = typeof(T);
            PropertyInfo[] props = type.GetProperties();
            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT ");

            for (int i = 0; i < props.Length; i++)
            {
                sb.Append(props[i].Name);
                if (i < props.Length - 1)
                {
                    sb.Append(",");
                }
            }
            
            sb.Append(" FROM "+type.Name+" t");

            return sb.ToString();
        }
    }
}
