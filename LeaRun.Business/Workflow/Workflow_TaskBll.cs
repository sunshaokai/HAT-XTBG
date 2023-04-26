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
