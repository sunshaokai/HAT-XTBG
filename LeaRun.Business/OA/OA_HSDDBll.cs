//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
//=====================================================================================
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// HR_AFPIPGZB[HR_AFPIPGZB]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 17:04</date>
    /// </author>
    /// </summary>
    public class OA_HSDDBLL : RepositoryFactory<OA_HSDD>
    {
        public DataTable GetRyzbData(string keywords, ref JqGridParamDataAccess jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sql = new StringBuilder();
            sql.Append(@"delete from ShipTemp
insert into ShipTemp
select * from ( 
 SELECT a.QtyRequired,a.Price,
                a.Site,b.CrAcct,b.CrSubAcct,b.DrCostCtr,b.DrProject,a.Dated,
                a.EffDate,a.TransType,a.Trans,a.Line,b.Amt,
                b.GLRef,a.OrdNbr,a.ItemNum,a.LocQtyChange,a.ShipType 
                FROM QADProd.dbo.InvTransHist a 
                INNER JOIN QADProd.dbo.InvTransactGLDet b ON a.Trans=b.Transact
                WHERE b.Amt<>0 and a.Dated > '2018-01-01'
)  as t
");
            DataFactory.Database("MYOA_SqlServer").ExecuteBySql(sql);
            sb.Append(@"
select 销售订单,下单量,行号,件码,
发货日期,预计交货日期,是否延迟,
发货数量,单价,收入,物料成本,人工成本,附加成本,管理成本,转包成本,单位成本合计,标准成本,标准毛利,标准毛利率,采购成本差异,生产使用量差异,
  --'' as 生产效率差, 
 标准毛利+采购成本差异+生产使用量差异  as 实际毛利,
 CAST((单价-物料成本)*发货数量 as DECIMAL(9,2)) as 贡献毛利,
   CAST((标准毛利+采购成本差异+生产使用量差异)/收入*100 as DECIMAL(9,2)) as 实际毛利率
  --'' as 制图成本, '' as 期间费用, '' as 实际利润 
  from (

select 销售订单,下单量,行号,件码,
--升级行号,升级件码,,项目
发货日期,预计交货日期,是否延迟,发货数量,单价,收入,物料成本,人工成本,附加成本,管理成本,转包成本,单位成本合计,标准成本,标准毛利=(收入-标准成本)
,case when isnull(收入,0) = 0 then 0 else CAST((收入-标准成本)/收入 as DECIMAL(9,2)) end as 标准毛利率, 
采购成本差异=(select top 1 总采购成本差异 from dbo.GetCGCYZCBFun(u.销售订单,u.行号,getdate())),
 --计划差异=(select 计划差异 from dbo.GetCGCYZCBFun(u.销售订单,u.行号,getdate())),
  生产使用量差异=(
  select CAST(sum(scsylcy)*u.下单量/(select QtyCompleted from QADProd.dbo.WorkOrdMaster where ItemNum=u.件码 and SalesJob=u.销售订单) as DECIMAL(9,2)) as zh from (
SELECT (QtyIssued-QtyRequired/QtyOrded*RctQty)*(select CostTotal from QADProd.dbo.CostSimulationTotalDetail
where ItemNum=a.ItemNum and CostSet='Standard' and site ='8020') as scsylcy
                FROM QADProd.dbo.WorkOrdDetail a
                INNER JOIN QADProd.dbo.WorkOrdMaster b ON a.Domain=b.Domain AND a.ID=b.ID 
				WHERE 
				b.WorkOrd=(select NextLotSerial from QADProd.dbo.WorkOrdMaster where ItemNum=u.件码 and SalesJob=u.销售订单) and b.ItemNum=u.件码
				) as t
  
  )
 from (
select a.SalesOrd as 销售订单,
(
select CAST(sum(QtyRequired) as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ORD-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum = b.ItemNum 
)
 as 下单量,b.Line as 行号,b.ItemNum as 件码,(
SELECT top 1  k.Line FROM ShipTemp k
      WHERE k.TransType='CN-SHIP' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'  
	  order by k.EffDate desc 
) as 升级行号,(
SELECT top 1  k.ItemNum FROM ShipTemp k
      WHERE k.TransType='CN-SHIP' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'  
	  order by k.EffDate desc 
) as 升级件码,
(
  SELECT top 1  k.EffDate FROM ShipTemp k
      WHERE k.TransType='CN-SHIP' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'  
	  order by k.EffDate desc           
				) as 发货日期,a.DueDate as 预计交货日期,
case when (
   SELECT top 1  k.EffDate FROM ShipTemp k
      WHERE k.TransType='CN-SHIP' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'  
	  order by k.EffDate desc         
				) > a.DueDate then '延迟' else '正常' end as 是否延迟,
'' as 项目, 

(
select top 1 CAST(ABS(LocQtyChange) as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 发货数量,
(
select top 1 CAST(Material as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 物料成本,
(
select top 1 CAST(Labor as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 人工成本,
(
select top 1 CAST(Burden as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 附加成本,
(
select top 1 CAST(Overhead as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 管理成本,
(
select top 1 CAST(Subcontract as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 转包成本,
(
select top 1 CAST(Material+Burden+Labor+Overhead+Subcontract as DECIMAL(9,2)) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as 单位成本合计,
(
  SELECT top 1  CAST(k.Price as DECIMAL(9,2)) FROM ShipTemp k
      WHERE k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum = b.ItemNum 
	  order by k.EffDate desc            
)  as 单价,
 CAST((
 (
select top 1 ABS(LocQtyChange) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum = b.ItemNum                   
)
*
( SELECT top 1  k.Price FROM ShipTemp k
      WHERE k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum = b.ItemNum   
	  order by k.EffDate desc   
	  )
)  as DECIMAL(9,2)) as 收入,
 CAST((select CostTotal from QADProd.dbo.CostSimulationTotalDetail
where ItemNum=b.ItemNum and CostSet='Standard' and site ='8020') *
 (
   select top 1 ABS(LocQtyChange) from QADProd.dbo.InvTransHist k where  k.TransType='ISS-SO' and k.OrdNbr=a.SalesOrd and k.ItemNum like left(b.ItemNum,7)+'%'                  
) as DECIMAL(9,2)) 
 as 标准成本

  from T_QAD_SalesOrdMaster a 
left join T_QAD_SalesOrdDetail b on a.SalesOrd=b.SalesOrd 
where  a.Marks=1 AND b.ItemNum NOT LIKE 'B%' and a.DueDate > '2018-01-01'
) as u
where 发货数量>=下单量 and 单价 is not null AND 下单量 <>0
--and 销售订单='18081701'

) as p
");
            if (!string.IsNullOrEmpty(keywords))
            {
                sb.AppendFormat(@" and (销售订单 like '%{0}%' or 下单量 like '%{0}%' or 行号 like '%{0}%' or 件码 like '%{0}%' or 升级件码 like '%{0}%' or 发货日期 like '%{0}%' or 是否延迟 like '%{0}%')", keywords);
            }
            
            return DataFactory.Database("MYOA_SqlServer").FindTablePageBySql(sb.ToString(),null, ref jqgridparam);

        }
    }
}