using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Business.QA
{
    public class 质检_内部过程检验Bll : RepositoryFactory<质检_内部过程检验>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"SELECT * FROM 质检_内部过程检验 WHERE 1=1");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(" AND 质检日期 = '{0}'",keywords);   


            }





            DataTable List = DataFactory.Database().FindTableBySql(sb.ToString());
            return List;
        }





        public DataTable getdata(string ss)
        {
            DataTable ds = new DataTable();
            StringBuilder br = new StringBuilder();
          
        




            return ds;
        }










    }
}
