//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using LeaRun.DataAccess;
using System.Data.Common;
using System;

namespace LeaRun.Business
{
    /// <summary>
    /// 考评模板
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.13 11:02</date>
    /// </author>
    /// </summary>
    public class PM_AssessTemplateBll : RepositoryFactory<PM_AssessTemplate>
    {
        public List<PM_AssessTemplateDetail> GetAssessTemplateDetailList(string atid)
        {
            string WhereSql = " AND atid = @atid Order By tcnumber ASC";
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@atid", atid));
            return DataFactory.Database().FindList<PM_AssessTemplateDetail>(WhereSql, parameter.ToArray());
        }
        //public int SubmitDetailForm(PM_AssessTemplateDetail entity, string KeyValue)
        //{


        //    try
        //    {
        //        IDatabase database = DataFactory.Database();
        //        //DbTransaction isOpenTrans = database.BeginTrans();
        //        //database.Insert(entity, isOpenTrans);
        //        database.FindEntity<PM_AssessTemplateDetail>(KeyValue);
        //        int IsOk = 0;
        //        string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
        //        if (!string.IsNullOrEmpty(KeyValue))
        //        {
        //            PM_AssessTemplateDetail Oldentity = database.FindEntity<PM_AssessTemplateDetail>(KeyValue); ;//获取没更新之前实体对象
        //            entity.Modify(KeyValue);
        //            IsOk = database.Update(entity);
        //            //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
        //        }
        //        else
        //        {
        //            entity.Create();
        //            IsOk = database.Insert(entity);

        //           // this.WriteLog(IsOk, entity, null, KeyValue, Message);
        //        }
        //        return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
        //        return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
        //    }

            
        //}
    }
}