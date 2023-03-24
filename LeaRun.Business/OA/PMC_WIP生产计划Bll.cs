using LeaRun.Entity.OA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business.OA
{
    public class PMC_WIP生产计划Bll : RepositoryFactory<PMC_WIP生产计划>
    {
        public DataTable GetJsonList(string cpxh, string jgdh, string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder sqlWhere = new StringBuilder();
            if (!string.IsNullOrEmpty(cpxh))
            {
                sqlWhere.Append(" and 产品型号 = '" + cpxh + "'");
            }
            if (!string.IsNullOrEmpty(jgdh))
            {
                sqlWhere.Append(" and 工单号 = '" + jgdh + "'");

                string sql = string.Format(@"set xact_abort ON
declare  @产品型号 varchar(50),@工单号 varchar(20)
DECLARE c1 CURSOR for  
   SELECT 产品型号,工单号 from PMC_WIP生产计划 where 1=1 {0} and (是否关闭 is null or 是否关闭 <> '是') group by 产品型号,工单号
 
            OPEN c1
            FETCH NEXT FROM c1 into @产品型号,@工单号
        WHILE @@FETCH_STATUS=0
        BEGIN
drop table tabTemp
select m.*,
(CASE when LAG(出库汇总) OVER(ORDER BY 工序) is null then 0
 else ABS(LAG(出库汇总) OVER(ORDER BY 工序))-isnull(入库汇总,0) end)
  as '测试' into tabTemp
from (
select *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or 登记类型 = '交班' ) ) as 入库汇总,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存
 from PMC_WIP生产计划 t where 1=1
and 产品型号=@产品型号 and 工单号=@工单号 and (是否关闭 is null or 是否关闭 <> '是')
) m
order by m.工序

update PMC_WIP生产计划
set PMC_WIP生产计划.在制数量=tabTemp.测试 -(isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = PMC_WIP生产计划.生产计划ID and 登记类型 = '调试'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = PMC_WIP生产计划.生产计划ID and 登记类型 = '可疑'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = PMC_WIP生产计划.生产计划ID and 登记类型 = '不合格'),0)) 
from PMC_WIP生产计划 
inner join tabTemp
on PMC_WIP生产计划.生产计划ID=tabTemp.生产计划ID
 
            FETCH NEXT FROM c1 into @产品型号,@工单号
        END
        CLOSE c1
        DEALLOCATE c1", sqlWhere);
                DataFactory.Database().ExecuteBySql(new StringBuilder(sql));
            }



            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(@" 
select top 10  *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试') as 调试件汇总,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑') as 可疑件汇总,
  (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格') as 不合格件汇总,
  在制数量-(isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格'),0)) as zzz,(select COUNT(*) from 锻件排除报警表 where PARTCODE=产品型号 and GX=工序) pcbj
from PMC_WIP生产计划 t where 1=1  ");
                sb.Append(" and 工单号 = '" + keywords + "'");
            }
            else
            {
                sb.Append(@"
select top 10  *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试') as 调试件汇总,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑') as 可疑件汇总,
  (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格') as 不合格件汇总,
  在制数量-(isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑'),0)+isnull((select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格'),0)) as zzz,(select COUNT(*) from 锻件排除报警表 where PARTCODE=产品型号 and GX=工序) pcbj
from PMC_WIP生产计划 t where (是否关闭 is null or 是否关闭 <> '是')  ");
                if (!string.IsNullOrEmpty(cpxh))
                {
                    sb.Append(" and 产品型号 = '" + cpxh + "'");
                }
                if (!string.IsNullOrEmpty(jgdh))
                {
                    sb.Append(" and 工单号 = '" + jgdh + "'");
                }
            }
            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }



        public DataTable GetJsonListWIP(string cpxh, string jgdh, string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sqlWhere = new StringBuilder();
            if (!string.IsNullOrEmpty(cpxh))
            {
                sqlWhere.Append(" and 产品型号 = '" + cpxh + "'");
            }
            if (!string.IsNullOrEmpty(jgdh))
            {
                sqlWhere.Append(" and 工单号 = '" + jgdh + "'");
            }

            List<DbParameter> parameter = new List<DbParameter>();


            StringBuilder sb = new StringBuilder();

            sb.Append(@"
select * from  (
select *, (select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '出') as 出库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总,(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID) as 结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位A') as WIP库位A结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='WIP库位B') as WIP库位B结存,
(select SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and 库位类型='生产库位') as 生产库位结存
from PMC_WIP生产计划 t) s  where 1=1 and (WIP库位A结存 is not  null or WIP库位B结存 is not null )   and (WIP库位A结存 <> '0' or WIP库位B结存 <> '0' )  ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(" and ( 产品型号 like '%" + keywords + "%' or 工单号 like '%" + keywords + "%'  )");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable GBGetJsonListWIP(string cpxh, string jgdh, string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sqlWhere = new StringBuilder();
            if (!string.IsNullOrEmpty(cpxh))
            {
                sqlWhere.Append(" and 产品型号 = '" + cpxh + "'");
            }
            if (!string.IsNullOrEmpty(jgdh))
            {
                sqlWhere.Append(" and 工单号 = '" + jgdh + "'");
            }

            List<DbParameter> parameter = new List<DbParameter>();


            StringBuilder sb = new StringBuilder();

            sb.Append(@"select  * from PMC_WIP生产计划 where 是否关闭 ='是' and 工序='30' ");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(" and ( 产品型号 like '%" + keywords + "%' or 工单号 like '%" + keywords + "%'  )");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable KDGBGetJsonListWIP(string cpxh, string jgdh, string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder sqlWhere = new StringBuilder();
            if (!string.IsNullOrEmpty(cpxh))
            {
                sqlWhere.Append(" and 产品型号 = '" + cpxh + "'");
            }
            if (!string.IsNullOrEmpty(jgdh))
            {
                sqlWhere.Append(" and 工单号 = '" + jgdh + "'");
            }

            List<DbParameter> parameter = new List<DbParameter>();


            StringBuilder sb = new StringBuilder();

            sb.Append(@"  select * from PMC_ProductionGreenLight where CreateDate>'2022-03-01' and kjrpc='1'");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.Append(" and ( itemnum like '%" + keywords + "%' or salenum like '%" + keywords + "%'  )");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        /// <summary>
        /// 异常数据
        /// </summary>
        /// <param name="cpxh"></param>
        /// <param name="jgdh"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetJsonListYC(string cpxh, string jgdh, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();

            StringBuilder sb = new StringBuilder();
            sb.Append(@"select *, (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '调试') as 调试件汇总,
 (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '可疑') as 可疑件汇总,
  (select SUM(登记数量) from 物料_问题物料登记记录 n where n.生产计划ID = t.生产计划ID and 登记类型 = '不合格') as 不合格件汇总
 from PMC_WIP生产计划 t where 1=1 
");
            if (!string.IsNullOrEmpty(cpxh))
            {
                sb.Append(" and 产品型号 = '" + cpxh + "'");
            }
            if (!string.IsNullOrEmpty(jgdh))
            {
                sb.Append(" and 工单号 = '" + jgdh + "'");
            }

            return Repository().FindTablePageBySql(sb.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}
