//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// PM_PlanTemplete[计划模板]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.04 18:19</date>
    /// </author>
    /// </summary>
    public class PM_PlanTempleteBll : RepositoryFactory<PM_PlanTemplete>
    {
        public DataTable GetList(string id)
        {            
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select a.*, b.fullname ptypename from  PM_PlanTempleteDetail a left join Base_DataDictionaryDetail b on a.ptype = b.code and b.DataDictionaryid='75c6976b-a9e3-429e-a117-34c3ab7a3cfd' where ptid=@id order by id");
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@id", id));
            //return DataFactory.Database().FindListBySql<PM_PlanTempleteDetail>(strSql.ToString(), parameter.ToArray());
            return DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }

        /// <summary>
        /// 保存计划模版
        /// </summary>
        /// <param name="dt">模版</param>
        /// <returns></returns>
        public bool SaveTaskTemplate(DataTable dt,string ptid)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            StringBuilder sbDelete_Module = new StringBuilder("delete from PM_PlanTempleteDetail where ptid = @ptid ");
            try
            {
                database.ExecuteBySql(sbDelete_Module, parameter.ToArray(), isOpenTrans);
                database.BulkInsert("PM_PlanTempleteDetail", dt, isOpenTrans);
                database.Commit();
            }
            catch (Exception)
            {

                database.Rollback();
                return false;
            }
            
            return true;
        }
  

    }
}