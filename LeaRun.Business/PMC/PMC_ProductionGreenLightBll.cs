//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// PMC_ProductionGreenLight[生产绿灯]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.20 11:13</date>
    /// </author>
    /// </summary>
    public class PMC_ProductionGreenLightBll : RepositoryFactory<PMC_ProductionGreenLight>
    {
        public DataTable GetPageList(string keywords, string condition, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            if (jqgridparam.sidx == "prioritylevel")
            {
                jqgridparam.sidx = "CONVERT(int,prioritylevel)";
            }
            List<DbParameter> parameter = new List<DbParameter>();
            string nas = "  ";
            string para = "";
            if (keywords != "" && keywords != null)
            {
                nas = "and itemnum like '%" + keywords + "%' or salesord like '%" + keywords + "%'";
            }
            if (!string.IsNullOrEmpty(condition))
            {
                if (condition == "排产不满足")
                {
                    nas += " and pcft = 0";
                }
                else if (condition == "排产满足")
                {
                    nas += " and pcft = 1";
                }
                else if (condition == "已关闭开灯")
                {
                    para = " and state = '1'";
                }
                else if (condition == "工单完成")
                {
                    para = " and state = '2'";
                }
                else if (condition == "工单中断")
                {
                    para = " and state = '3'";
                }
                else if (condition == "工单失败")
                {
                    para = " and state = '4'";
                }
            }
            if (para == "")
            {
                para = " and state <> '1'";
            }
            strSql.AppendFormat(@"select id,salesord,custemname,TimeDS,itemnum,khjq,jlsl,tsjs,yjtime,process,Ordertype,Prioritylevel,SaleNum,qdkdremark,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qadpmcremark,kjrpcremark,gnggremark,
	sta,mat,equ,pfm,gg,env,saf,dra,pro,ddj,gyf,mbo,jmq,xxd,qdk,qadc,zhs,
	staff,materials,equipment,pfmea,gng,environment,safety,drawing,procedures,ddjqad,gyfb,mbom,jmqad,xdd,qdkd,qadpmc,kjrpc,pcft,gngg
	 from (
select id,salesord,custemname,TimeDS,itemnum,khjq,jlsl,tsjs,yjtime,process,Ordertype,Prioritylevel,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,gnggremark,kjrpcremark,
(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(equipmentendtime,GETDATE()))/60,0)) as zhs,
			(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(qdkdendtime,GETDATE()))/60,0)) as qdk,
	 (SELECT isnull( DATEDIFF( Minute,isnull( stafftime,null),isnull( staffendtime,GETDATE()))/60,0)) as sta,
	  (SELECT isnull( DATEDIFF( Minute,isnull( materialstime,null),isnull( materialsendtime,GETDATE()))/60,0)) as mat,
	  (SELECT isnull( DATEDIFF( Minute,isnull( equipmenttime,null),isnull( equipmentendtime,GETDATE()))/60,0)) as equ,
	  (SELECT isnull( DATEDIFF( Minute,isnull( pfmeatime,null),isnull( pfmeaendtime,GETDATE()))/60,0)) as pfm,
	(SELECT isnull( DATEDIFF( Minute,isnull( gngtime,null),isnull( gngendtime,GETDATE()))/60,0)) as gg,
	(SELECT isnull( DATEDIFF( Minute,isnull( gnggtime,null),isnull( gnggendtime,GETDATE()))/60,0)) as ggn,
	    (SELECT isnull( DATEDIFF( Minute,isnull( environmenttime,null),isnull( environmenttime,GETDATE()))/60,0)) as env,
	    (SELECT isnull( DATEDIFF( Minute,isnull( safetytime,null),isnull( safetyendtime,GETDATE()))/60,0)) as saf,
	    (SELECT isnull( DATEDIFF( Minute,isnull( drawingtime,null),isnull( drawingendtime,GETDATE()))/60,0)) as dra,
	    (SELECT isnull( DATEDIFF( Minute,isnull( procedurestime,null),isnull( proceduresendtime,GETDATE()))/60,0)) as pro,
	    (SELECT isnull( DATEDIFF( Minute,isnull( ddjqadtime,null),isnull(ddjqadendtime,GETDATE()))/60,0)) as ddj,
		(SELECT isnull( DATEDIFF( Minute,isnull( gyfbtime,null),isnull(gyfbendtime,GETDATE()))/60,0)) as gyf,
		(SELECT isnull( DATEDIFF( Minute,isnull( mbomtime,null),isnull(mbomendtime,GETDATE()))/60,0)) as mbo,
		(SELECT isnull( DATEDIFF( Minute,isnull( jmqadtime,null),isnull(jmqadendtime,GETDATE()))/60,0)) as jmq,
		(SELECT isnull( DATEDIFF( Minute,isnull( xddtime,null),isnull(xddendtime,GETDATE()))/60,0)) as xxd,
		(SELECT isnull( DATEDIFF( Minute,isnull( qadpmctime,null),isnull(qadpmcendtime,GETDATE()))/60,0)) as qadc,
		(SELECT isnull( DATEDIFF( Minute,isnull( kjrpctime,null),isnull(kjrpcendtime,GETDATE()))/60,0)) as kjrpcc,
 case when (select staffALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
  	 case    when staff=1 and (select staff from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when staff=1 and (select staff from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when staff=0  then 0  --红
		  when staff=1 and (select staff from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end  END as staff,
		  case when (select materialsALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when materials=1 and (select materials from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when materials=1 and (select materials from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when materials=0  then 0  --红
		  when materials=1 and (select materials from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as materials,
		  case when (select equipmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 	  case    when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when equipment=0  then 0  --红
		  when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as equipment,
		  case when (select pfmeaALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
       case    when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when pfmea=0  then 0  --红
		  when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as pfmea,
		  case when (select gngALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when gng=1 and (select gng from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gng=1 and (select gng from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gng=0  then 0  --红
		  when gng=1 and (select gng from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gng,
		  case when (select gnggALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		        case    when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gngg=0  then 0  --红
		  when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gngg,
		  case when (select environmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when environment=1 and (select environment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when environment=1 and (select environment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when environment=0  then 0  --红
		  when environment=1 and (select environment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as environment,	
		  case when (select safetyALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when safety=1 and (select safety from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when safety=1 and (select safety from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when safety=0  then 0  --红
		  when safety=1 and (select safety from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as safety,
		  case when (select drawingALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
         case    when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when drawing=0  then 0  --红
		  when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as drawing,
		  case when (select proceduresALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		       case    when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when procedures=0  then 0  --红
		  when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as procedures,
		  case when (select ddjqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when ddjqad=0  then 0  --红
		  when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as ddjqad,
		  case when (select gyfbALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gyfb=0  then 0  --红
		  when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gyfb,
		  case when (select mbomALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when mbom=0  then 0  --红
		  when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as mbom,
		  case when (select jmqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when jmqad=0  then 0  --红
		  when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as jmqad,
		  case when (select xddALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when xdd=0  then 0  --红
		  when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as xdd,
		  case when (select qdkdALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qdkd=0  then 0  --红
		  when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qdkd,
		  case when (select qadpmcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qadpmc=0  then 0  --红
		  when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qadpmc,
case when (select kjrpcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when kjrpc=0  then 0  --红
		  when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as kjrpc,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1     and tc.pfmea =1  and tc.gng=1    and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1 and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'     and cf.pfmea ='已同意'  and cf.gng='已同意'    and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意' and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意'  and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1 {1} ) gt where 1=1  {0}", nas, para);
            //strSql.Append("order by salesord desc , process asc");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }


        public DataTable GetPageListTo(string keywords, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string nas = "  ";
            if (keywords != "")
            {
                nas = "and itemnum like '%" + keywords + "%'";
            }
            strSql.AppendFormat(@"select id,salesord,custemname,TimeDS,itemnum,yjtime,process,Ordertype,Prioritylevel,SaleNum,qdkdremark,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qadpmcremark,kjrpcremark,gnggremark,
	sta,mat,equ,pfm,gg,env,saf,dra,pro,ddj,gyf,mbo,jmq,xxd,qdk,qadc,zhs,
	staff,materials,equipment,pfmea,gng,environment,safety,drawing,procedures,ddjqad,gyfb,mbom,jmqad,xdd,qdkd,qadpmc,kjrpc,pcft,gngg
	 from (
select id,salesord,custemname,TimeDS,itemnum,yjtime,process,Ordertype,Prioritylevel,SaleNum,staffremark,materialsremark,equipmentremark,pfmearemark,
	gngremark,environmentremark,safetyremark,drawingremark,proceduresremark,ddjqadremark,gyfbremark,mbomremark,jmqadremark,xddremark,qdkdremark,qadpmcremark,gnggremark,kjrpcremark,
(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(equipmentendtime,GETDATE()))/60,0)) as zhs,
			(SELECT isnull( DATEDIFF( Minute,isnull( qdkdtime,null),isnull(qdkdendtime,GETDATE()))/60,0)) as qdk,
	 (SELECT isnull( DATEDIFF( Minute,isnull( stafftime,null),isnull( staffendtime,GETDATE()))/60,0)) as sta,
	  (SELECT isnull( DATEDIFF( Minute,isnull( materialstime,null),isnull( materialsendtime,GETDATE()))/60,0)) as mat,
	  (SELECT isnull( DATEDIFF( Minute,isnull( equipmenttime,null),isnull( equipmentendtime,GETDATE()))/60,0)) as equ,
	  (SELECT isnull( DATEDIFF( Minute,isnull( pfmeatime,null),isnull( pfmeaendtime,GETDATE()))/60,0)) as pfm,
	(SELECT isnull( DATEDIFF( Minute,isnull( gngtime,null),isnull( gngendtime,GETDATE()))/60,0)) as gg,
	(SELECT isnull( DATEDIFF( Minute,isnull( gnggtime,null),isnull( gnggendtime,GETDATE()))/60,0)) as ggn,
	    (SELECT isnull( DATEDIFF( Minute,isnull( environmenttime,null),isnull( environmenttime,GETDATE()))/60,0)) as env,
	    (SELECT isnull( DATEDIFF( Minute,isnull( safetytime,null),isnull( safetyendtime,GETDATE()))/60,0)) as saf,
	    (SELECT isnull( DATEDIFF( Minute,isnull( drawingtime,null),isnull( drawingendtime,GETDATE()))/60,0)) as dra,
	    (SELECT isnull( DATEDIFF( Minute,isnull( procedurestime,null),isnull( proceduresendtime,GETDATE()))/60,0)) as pro,
	    (SELECT isnull( DATEDIFF( Minute,isnull( ddjqadtime,null),isnull(ddjqadendtime,GETDATE()))/60,0)) as ddj,
		(SELECT isnull( DATEDIFF( Minute,isnull( gyfbtime,null),isnull(gyfbendtime,GETDATE()))/60,0)) as gyf,
		(SELECT isnull( DATEDIFF( Minute,isnull( mbomtime,null),isnull(mbomendtime,GETDATE()))/60,0)) as mbo,
		(SELECT isnull( DATEDIFF( Minute,isnull( jmqadtime,null),isnull(jmqadendtime,GETDATE()))/60,0)) as jmq,
		(SELECT isnull( DATEDIFF( Minute,isnull( xddtime,null),isnull(xddendtime,GETDATE()))/60,0)) as xxd,
		(SELECT isnull( DATEDIFF( Minute,isnull( qadpmctime,null),isnull(qadpmcendtime,GETDATE()))/60,0)) as qadc,
		(SELECT isnull( DATEDIFF( Minute,isnull( kjrpctime,null),isnull(kjrpcendtime,GETDATE()))/60,0)) as kjrpcc,
 case when (select staffALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
  	 case    when staff=1 and (select staff from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when staff=1 and (select staff from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when staff=0  then 0  --红
		  when staff=1 and (select staff from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end  END as staff,
		  case when (select materialsALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when materials=1 and (select materials from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when materials=1 and (select materials from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when materials=0  then 0  --红
		  when materials=1 and (select materials from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as materials,
		  case when (select equipmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 	  case    when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when equipment=0  then 0  --红
		  when equipment=1 and (select equipment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as equipment,
		  case when (select pfmeaALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
       case    when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when pfmea=0  then 0  --红
		  when pfmea=1 and (select pfmea from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as pfmea,
		  case when (select gngALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when gng=1 and (select gng from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gng=1 and (select gng from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gng=0  then 0  --红
		  when gng=1 and (select gng from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gng,
		  case when (select gnggALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		        case    when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gngg=0  then 0  --红
		  when gngg=1 and (select gngg from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gngg,
		  case when (select environmentALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when environment=1 and (select environment from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when environment=1 and (select environment from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when environment=0  then 0  --红
		  when environment=1 and (select environment from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as environment,	
		  case when (select safetyALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
      case    when safety=1 and (select safety from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when safety=1 and (select safety from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when safety=0  then 0  --红
		  when safety=1 and (select safety from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as safety,
		  case when (select drawingALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
         case    when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when drawing=0  then 0  --红
		  when drawing=1 and (select drawing from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as drawing,
		  case when (select proceduresALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		       case    when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when procedures=0  then 0  --红
		  when procedures=1 and (select procedures from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as procedures,
		  case when (select ddjqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when ddjqad=0  then 0  --红
		  when ddjqad=1 and (select ddjqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as ddjqad,
		  case when (select gyfbALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
		  case    when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when gyfb=0  then 0  --红
		  when gyfb=1 and (select gyfb from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as gyfb,
		  case when (select mbomALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
 case    when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when mbom=0  then 0  --红
		  when mbom=1 and (select mbom from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as mbom,
		  case when (select jmqadALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when jmqad=0  then 0  --红
		  when jmqad=1 and (select jmqad from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as jmqad,
		  case when (select xddALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when xdd=0  then 0  --红
		  when xdd=1 and (select xdd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as xdd,
		  case when (select qdkdALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qdkd=0  then 0  --红
		  when qdkd=1 and (select qdkd from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qdkd,
		  case when (select qadpmcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when qadpmc=0  then 0  --红
		  when qadpmc=1 and (select qadpmc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as qadpmc,
case when (select kjrpcALL from PMC_ProStateALL where b.id=Sid) = 0 THEN 4 ELSE 
case    when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='已同意'  then 1 --绿
		 when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='审批中' then 3--黄
		  when kjrpc=0  then 0  --红
		  when kjrpc=1 and (select kjrpc from PMC_ProState where b.id=Sid )='不同意' then 2--红
		  else 0 --红
		  end end as kjrpc,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1     and tc.pfmea =1  and tc.gng=1    and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1 and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'     and cf.pfmea ='已同意'  and cf.gng='已同意'    and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意' and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意'  and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1 ) gt where 1=1   and pcft!=1  {0} ", nas);
            //if (keywords!="")
            //{
            //    strSql.AppendFormat(@" AND (salesord LIKE '%{0}%'
            //                        OR itemnum LIKE '%{0}%'
            //                        OR process LIKE '%{0}%'
            //                        OR processdesc LIKE '%{0}%')", keywords);
            //}
            strSql.Append("order by salesord desc , process asc");
            DataTable List = DataFactory.Database().FindTableBySql(strSql.ToString());
            for (int i = 0; i < List.Rows.Count; i++)
            {
                if (List.Rows[i]["khjq"].ToString() != "" && List.Rows[i]["khjq"].ToString() != "nbsp;")
                {
                    List.Rows[i]["khjq"] = Convert.ToDateTime(List.Rows[i]["khjq"]).ToString("yy/MM/dd");
                }
                if (List.Rows[i]["yjtime"].ToString() != "" && List.Rows[i]["yjtime"].ToString() != "nbsp;")
                {
                    List.Rows[i]["yjtime"] = Convert.ToDateTime(List.Rows[i]["yjtime"]).ToString("yy/MM/dd");
                }
            }
            return List;
        }


        public DataTable JSGetPageList(string keywords, string condition, string worss, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string sqlUpdate = "update PMC_ProductionGreenLight set khjq=null where khjq='&nbsp;'";
            DataFactory.Database().ExecuteBySql(new StringBuilder(sqlUpdate));
            string sqlstr = "";
            if (worss != "" && worss != null)
            {
                sqlstr = " and (cpxh like '%" + worss + "%' or gdh like '%" + worss + "%') ";
            }
            strSql.AppendFormat(@"			
		select  id,cpxh,gdh,发起,MFGState,QAState,MLTState,PMCState,FINState,state,op04,op05,op20,op30,op40,op50,jhrq,jhsl from (
		select distinct id,cpxh,gdh,发起,MFGState,QAState,MLTState,PMCState,FINState,state,isnull((select (select isnull( SUM(进出数量),0) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='4'),0) op04,isnull((select top 1 (select isnull( SUM(进出数量),0) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='5'),0) op05,isnull((select top 1 (select isnull( SUM(进出数量),0) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='20'),0) op20,isnull((select top 1 (select isnull( SUM(进出数量),0) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='30'),0) op30,isnull((select top 1(select isnull( SUM(进出数量),0) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='40'),0) op40,isnull((select top 1 (select  SUM(进出数量) from PMC_WIP进出登记记录 n where n.生产计划ID = t.生产计划ID and ( 登记类型 = '入' or  登记类型 = '交班')) as 入库汇总
	from PMC_WIP生产计划 t where 1=1  and 产品型号=cpxh and 工单号=gdh and 工序='50'),0) op50,(	select ( RIGHT('0'+CAST( Year(khjq) AS nvarchar(50)),4)+'-'+RIGHT('0'+CAST( MONTH(khjq) AS nvarchar(50)),2)+'-'+RIGHT('0'+CAST( day(khjq) AS nvarchar(50)),2)) khjq from PMC_ProductionGreenLight where itemnum=cpxh and SaleNum=gdh)jhrq,
	(select jlsl from PMC_ProductionGreenLight where itemnum=cpxh and SaleNum=gdh) jhsl  from Base_HSXTGDB where 1=1 and finstate is null  {0}
	) t", sqlstr);
            //strSql.Append("order by salesord desc , process asc");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable XSBJZTist(string keywords, string condition, string worss, ref JqGridParam jqgridparam)
        {
            jqgridparam.sidx += ",客户交期";
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string sqlstr = "";
            if (worss != "" && worss != null)
            {
                sqlstr = " and (汉捷件码 like '%" + worss + "%' or 销售单号 like '%" + worss + "%') ";
            }
            strSql.AppendFormat(@" select ROW_NUMBER() OVER(ORDER BY 客户交期)  as  '序号' ,* from 销售项目进度表 where ( id  in(select id from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null  )) or id in(select id from FLow_报价明细 where 汉捷PC not in (select 汉捷PC from Base_FolwGL)   )) {0} ", sqlstr);
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable JSGetPageListTo(ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.AppendFormat(@"select * from Base_HSXTGDB where 1=1 ");
            //strSql.Append("order by salesord desc , process asc");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable ZBWJShow(string KeyValue,ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string sqlstr="";
             if (KeyValue != "" && KeyValue != null)
            {
                sqlstr = " and (cpxh like '%" + KeyValue + "%' or gdh like '%" + KeyValue + "%') ";
            }
            strSql.AppendFormat(@"select *,'' fj from (
				--开灯结束表
				select cpxh,gdh,(case when finstate='1' then '已完结' else '关灯中' end) zt,CreateDate,1 id  from Base_HSXTGDB where  发起='1'
				union
				--核数表
	        select distinct 产品型号 cpxh,工单号 gdh, case when (	 select count(*) from PMC_WIP进出登记记录 b where a.生产计划ID in (b.生产计划ID)  )>0 then '生产中' else '等待中' end zt,计划日期 CreateDate,2 id from PMC_WIP生产计划 a where (是否关闭 is null or  是否关闭='否' or 是否关闭='') and 计划日期 is not null and 工序='4'
				--生产开灯表
				union
				select itemnum,salesord,zt,CreateDate,3 id
	 from (
select itemnum,salesord,'开灯中' zt,CreateDate,
case when  ( select tc.id from PMC_ProductionGreenLight tc
inner join PMC_ProState cf on tc.id=cf.Sid
where tc.staff=1 and tc.materials=1  and tc.equipment=1     and tc.pfmea =1  and tc.gng=1    and tc.environment=1   and tc.safety=1   and tc.drawing=1
and tc.procedures=1  and tc.ddjqad=1 and tc.gyfb=1 and tc.mbom=1 and tc.jmqad=1 and tc.qdkd=1 and  tc.xdd=1 and tc.qadpmc=1 and tc.kjrpc=1 and tc.gngg=1
 and cf.staff='已同意' and cf.materials='已同意'  and cf.equipment='已同意'     and cf.pfmea ='已同意'  and cf.gng='已同意'    and cf.environment='已同意'   and cf.safety='已同意'   and cf.drawing='已同意'
and cf.procedures='已同意'  and cf.ddjqad='已同意' and cf.gyfb='已同意' and cf.mbom='已同意' and cf.jmqad='已同意' and cf.xdd='已同意' and cf.qdkd='已同意' and cf.qadpmc='已同意' and cf.kjrpc='已同意'  and cf.gngg='已同意' and tc.id=b.id
  )!='' then 1 else 0 end as pcft
	  from [dbo].[PMC_ProductionGreenLight] b where 1=1  and state <> '1' ) gt where 1=1  and pcft = 0 
				) t where zt='已完结' {0}  ",sqlstr);
            
            //strSql.Append("order by salesord desc , process asc");
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}