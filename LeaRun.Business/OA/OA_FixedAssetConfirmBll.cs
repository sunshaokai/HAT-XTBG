//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_FixedAssetConfirm[OA_FixedAssetConfirm]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.29 10:46</date>
    /// </author>
    /// </summary>
    public class OA_FixedAssetConfirmBll : RepositoryFactory<OA_FixedAssetConfirm>
    {

        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageListPrint(string keyword, string FlowID, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"    drop table tb 
                                select t.部门名称,c.FACName as 物资名称,t.数量 into tb from 
                                (
                                    select b.FullName as 部门名称,a.MaterialName as 产品, sum(a.MaterialCount) as 数量 from OA_FixedAssetConfirm a
									left join base_user u on a.CreateUserId = u.userid
                                    left join Base_Department b on u.DepartmentId = b.DepartmentId 
									left join OA_FixedAsset m on a.mainid=m.id
                                    LEFT JOIN ND179Rpt f  ON m.id = f.keyvalue
                                    where f.wfsta = 1
                                    group by b.FullName, a.MaterialName
                                ) t
                                left join OA_FixedAssetCatalog c on t.产品 = c.Id

                                --使用stuff()

                                DECLARE @sql VARCHAR(8000)

                                SET @sql=''  --初始化变量 @sql

                                SELECT @sql= @sql+',' + 物资名称 FROM tb GROUP BY 物资名称 --变量多值赋值

                                SET @sql= STUFF(@sql,1,1,'')--去掉首个','

                                SET @sql='select * from tb pivot (max(数量) for 物资名称 in ('+@sql+'))a'

                                exec(@sql)

								select * from OA_FixedAssetConfirm


				");

            DataTable ListData = Repository().FindDataSetBySql(strSql.ToString()).Tables[0];
            return ListData;
        }

        public DataTable GetPageList(string keyword, string FlowID, string StartTime, string EndTime, string ParameterJson, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
           
            strSql.Append(@"select a.*,b.FullName as faconfirmdepartname,f.wfsta,f.oid,f.flowendnode,f.wfstate
,k.FK_Flow,k.FK_Node,k.FID,k.AtPara,k.FlowName,k.WorkID,ActionType=(select top 1 l.ActionType from ND" + FlowID + @"Track l where f.OID=l.WorkID order by rdt desc),c.FACName as materialnamedisplay from [dbo].[OA_FixedAssetConfirm] a
left join Base_Department b on a.FAConfirmDepartId = b.DepartmentId 
left join OA_FixedAssetCatalog c on a.MaterialName=c.Id
LEFT JOIN ND" + FlowID + "Rpt f  ON a.FAConfirmId = f.keyvalue " +
                            " left join WF_GenerWorkFlow k on f.oid = k.workid WHERE 1=1 and a.CreateUserId = '" + ManageProvider.Provider.Current().UserId + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND FAConfirmDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND FAConfirmDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (FAConfirmDate LIKE @keyword
                                    OR MaterialName LIKE @keyword
                                    OR MaterialCount LIKE @keyword
                                    OR SpecificationRequirements LIKE @keyword
                                    OR UnitPrice LIKE @keyword
                                    )");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            DataTable ListData = Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        /// <summary>
        /// 获取明细列表
        /// </summary>
        /// <returns></returns>
        public List<OA_FixedAssetCatalog> GetDataJsonByCode()
        {
            StringBuilder WhereSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            return DataFactory.Database().FindList<OA_FixedAssetCatalog>(WhereSql.ToString(), parameter.ToArray());
        }

        /// <summary>
        /// 获取工作项具体内容列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string year)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select  fylb=(CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '1'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '2'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '3'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '4'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '5'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '6'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '7'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '8'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '9'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '10'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '11'),0)/10000 AS VARCHAR(50))+','+
CAST(ISNULL((select cgje = sum(isnull(MaterialCount,0)*isnull(UnitPrice,0)) from OA_FixedAsset a 
left join OA_FixedAssetConfirm b on a.id = b.mainid
where year(FAConfirmDate)='" + year + @"' and month(FAConfirmDate) = '12'),0)/10000 AS VARCHAR(50)))
");

            DataTable ListData = Repository().FindDataSetBySql(strSql.ToString()).Tables[0];
            return ListData;
        }
    }
}