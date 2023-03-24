//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// PMC_ProductionGreenLightList[ÐÂÉú²úÂÌµÆ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.20 11:13</date>
    /// </author>
    /// </summary>
    public class PMC_ProductionGreenLightListBll : RepositoryFactory<PMC_ProductionGreenLightList>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select *,
ispc=(case 
	when staff=0 then 0
	when materials=0 then 0
	when equipment=0 then 0
	when tooling=0 then 0
	when fixture=0 then 0
	when sop=0 then 0
	when pfmea=0 then 0
	when gng=0 then 0
	when environment=0 then 0
	when safety=0 then 0
	when drawing=0 then 0
	when procedures=0 then 0
	 else 1 
	 end) from [dbo].[PMC_ProductionGreenLightList] where 1=1  ");
            if (keywords!="")
            {
                strSql.AppendFormat(@" AND (salesord LIKE '%{0}%'
                                    OR itemnum LIKE '%{0}%'
                                    OR process LIKE '%{0}%'
                                    OR processdesc LIKE '%{0}%')", keywords);
            }
            strSql.Append("order by salesord desc , process asc");
            DataTable List = DataFactory.Database().FindTableBySql(strSql.ToString());
            return List;
        }
    }
}