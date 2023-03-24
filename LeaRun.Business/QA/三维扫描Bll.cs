using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Business.QA
{
    public class 三维扫描Bll : RepositoryFactory<三维扫描台账>
    {

        public DataTable Getdata(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from 三维扫描台账 where 1=1  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                // sb.AppendFormat(@" and (SupplierName like '%{0}%' or SupplierCode like '%{0}%' or ItemName like '%{0}%' or LeadTime like '%{0}%' or Fuel like '%{0}%')", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable SGetdata(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from QA_检具表 where 1=1  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and 产品件码 like '%{0}%' ", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable STGetdata(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select * from QA_检具表To where 1=1  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and sid ='{0}'", keywords);
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            Type type = typeof(AI_智能检测核数系统对标);
            PropertyInfo[] props = type.GetProperties();

            sb.Append(@"   select * from AI_智能检测核数系统对标 ");
            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }

        public DataTable GetPageListToS(string keywords, ref JqGridParam jqgridparam)
        {
            string txt = "";
            StringBuilder sb = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string sql = string.Format(@"select 料盘 from AI_智能检测核数系统对标");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string[] sz = dt.Rows[i]["料盘"].ToString().Split(',');
                if (i == dt.Rows.Count - 1)
                {
                    for (int j = 0; j < sz.Length; j++)
                    {
                        if (j == sz.Length - 1)
                        {
                            txt += "'" + sz[j] + "'";
                        }
                        else
                        {
                            txt += "'" + sz[j] + "',";
                        }

                    }
                }
                else
                {
                    for (int j = 0; j < sz.Length; j++)
                    {
                        txt += "'" + sz[j] + "',";
                    }
                }

            }
            Type type = typeof(AI_智能检测核数系统对标);
            PropertyInfo[] props = type.GetProperties();
            if (txt == "")
            {
                sb.Append(@"     select * from (
  select distinct 料盘号 from AI_智能检测核数系统 ) t  ");
            }
            else
            {
                sb.Append(@"     select * from (
  select distinct 料盘号 from AI_智能检测核数系统 where 料盘号 not in ( " + txt + ")) t  ");
            }

            DataTable List = Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
            return List;
        }
    }
}
