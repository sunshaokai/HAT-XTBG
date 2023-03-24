//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using LeaRun.DataAccess;


namespace LeaRun.Business
{
    /// <summary>
    /// 工作流
    /// <author>
    ///		<name></name>
    ///		<date></date>
    /// </author>
    /// </summary>
    public class Workflow_TaskBll
    {
        /// <summary>
        /// 获取指定页面已经完成流程
        /// </summary>       
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param>      
        /// <returns>DataTable</returns>
        public DataTable GetFlowCompletePageList(string flowNo, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().Account;

            if (string.IsNullOrEmpty(UserId) || jqgridparam == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(flowNo) || string.IsNullOrWhiteSpace(flowNo) || flowNo == "null")
            {
                flowNo = null;
            }

            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            
            int count = 0;
            DataTable dt = BP.WF.Dev2Interface.DB_FlowComplete(UserId, flowNo, jqgridparam.rows, jqgridparam.page, ref count);
            jqgridparam.records = count;
            return dt;


        }

        /// <summary>
        /// 获取指定页面已经完成流程
        /// </summary>       
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param> 
        /// <param name="ptid">项目id</param>   
        /// <returns>DataTable</returns>
        public DataTable GetFlowCompletePageList(string flowNo, ref JqGridParam jqgridparam, string ptid)
        {
            string UserId = ManageProvider.Provider.Current().Account;

            if (string.IsNullOrEmpty(UserId) || jqgridparam == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(flowNo) || string.IsNullOrWhiteSpace(flowNo) || flowNo == "null")
            {
                flowNo = null;
            }
            if (string.IsNullOrEmpty(ptid) || string.IsNullOrWhiteSpace(ptid) || flowNo == "null")
            {
                ptid = null;
            }
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            //没有流程编号或项目编号，不过滤
            if (flowNo == null || ptid == null)
            {
                return GetFlowCompletePageList(flowNo, ref  jqgridparam);

            }
            strSql.Append(@"SELECT * FROM WF_GenerWorkFlow ,ND" + flowNo + @"Rpt
                            WHERE  WF_GenerWorkFlow.WorkID = ND" + flowNo + @"Rpt.OID 
                             and ( WF_GenerWorkFlow.FK_Flow =" + flowNo + @")  
                             AND  ( WF_GenerWorkFlow.FID =0)  
                             AND  ( WF_GenerWorkFlow.WFState =3)  
                             AND  ( WF_GenerWorkFlow.Emps  LIKE    '%@" + UserId + @"@%' )  ");
            strSql.Append(@" and  ptid = @ptid");
            strSql.Append(@" ORDER BY WF_GenerWorkFlow.RDT DESC");
            parameter.Add(DbFactory.CreateDbParameter("@ptid", ptid));
            RepositoryFactory<Base_User> rsf = new RepositoryFactory<Base_User>();
            DataTable dt2;
            try
            {
                dt2 = rsf.Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            }
            catch (System.Exception)
            {

                dt2 = null;
            }

            return dt2;
            //DataFactory.Database().FindTableBySql(strSql.ToString(), parameter.ToArray());                    

        }

        /// <summary>
        /// 获取指定页面已经完成流程
        /// </summary>       
        /// <param name="flowNo">流程编号</param>
        /// <param name="jqgridparam">jqgrid参数</param>        
        /// <returns>DataTable</returns>
        public DataTable GetFlowCompletePageList(string flowNo, string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().Account;

            if (string.IsNullOrEmpty(UserId) || jqgridparam == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(flowNo) || string.IsNullOrWhiteSpace(flowNo) || flowNo == "null")
            {
                flowNo = null;
            }

            //DataTable dt = BP.WF.Dev2Interface.DB_FlowComplete(UserId, flowNo, 1000000, 1);
            //jqgridparam.records = dt.Rows.Count;
            int count = 0;
            DataTable dt = BP.WF.Dev2Interface.DB_FlowComplete(UserId, flowNo, keywords, jqgridparam.rows, jqgridparam.page, ref count);
            jqgridparam.records = count;
            return dt;

        }


        public DataTable GetAllData(string SwFlowID, string FwFlowID)
        {
            string Account = ManageProvider.Provider.Current().Account;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
          
            strSql.Append(@"SELECT gw='收文',c.Lab as lx, bdtitle,b.RDT,a.StarterName,FK_Flow,WorkID FROM WF_GenerWorkFlow a LEFT JOIN ND" + SwFlowID + @"Rpt b on a.WorkID = b.OID 
 left join Sys_Enum c on b.ShouWenLeiBie=c.IntKey
  left join Sys_EnumMain d on c.EnumKey = d.No

WHERE (1=1) AND ( ( a.FK_Flow ='" + SwFlowID + @"') 
 AND ( a.FID ='0') AND ( a.WFState ='3')  AND ( a.Emps LIKE '%" + Account + @"%' ) and d.No='ShouWenLeiBie' ) 


 union SELECT gw='发文',c.Lab as lx, bdtitle,b.RDT,a.StarterName,FK_Flow,WorkID FROM WF_GenerWorkFlow a LEFT JOIN ND" + FwFlowID + @"Rpt b on a.WorkID = b.OID
  left join Sys_Enum c on b.FaWenLeiXing = c.IntKey
  left join Sys_EnumMain d on c.EnumKey = d.No
  WHERE(1=1) AND ( ( a.FK_Flow ='" + FwFlowID + @"') 
 AND ( a.FID ='0') AND ( a.WFState ='3')  AND ( a.Emps LIKE '%" + Account + "%' ) and d.No = 'FaWenLeiXing') order by RDT desc");
         
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            return ListData;
        }

        public DataTable GetFileList(string WorkID)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"SELECT * FROM Sys_FrmAttachmentDB WHERE RefPKVal='" + WorkID + @"' AND FK_MapData IN(SELECT MAX(FK_MapData) FROM Sys_FrmAttachmentDB WHERE RefPKVal='" + WorkID + @"' GROUP BY UploadGUID)");

            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            return ListData;
        }
    }
}
