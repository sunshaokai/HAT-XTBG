 select distinct de.Code as 成本中心,'' as 成本中心描述,co.codelevelb as 明细科目代码, co.Category as 描述,
 (select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2018-12-31' and a.Category=co.Category)as '2019全年度总预算金额' 
 , '' as 至报告月累计,'' as '%' , (select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='实际' and a.Category=co.Category) as 本月实际2019年2月
 , (select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2018-01-31'and ModifyDate<'2018-03-01' and AorB='实际' and a.Category=co.Category) as 去年同期2018年2月,
 ( (select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='实际' and a.Category=co.Category)-(select  sum(cast(Amount as decimal)) from 
 OA_CostAccount a where ModifyDate>'2018-01-31'and ModifyDate<'2018-03-01' and AorB='实际' and a.Category=co.Category)) as 差异1金额,
 '' as '差异1%',(select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='预算' and a.Category=co.Category) as 本月预算2019年2月,
  ((select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='预算' and a.Category=co.Category)-(select  sum(cast(Amount as decimal)) from
 OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='实际' and a.Category=co.Category)) as 差异2金额 ,
   (((select  sum(cast(Amount as decimal)) from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='预算' and a.Category=co.Category)-(select  sum(cast(Amount as decimal)) from
 OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='实际' and a.Category=co.Category)) /(select  sum(cast(Amount as decimal)) 
   from OA_CostAccount a where ModifyDate>'2019-01-31'and ModifyDate<'2019-03-01' and AorB='预算' and a.Category=co.Category)) as '差异2%', '' as 差异二原因分析
  from Base_Department  de
 inner join OA_CostAccount  co on co.CostCenter =de.Code
   where de.Code='2800' and co.AorB='预算' 
