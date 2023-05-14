//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2023
// Software Developers @ kyle.sun 2023
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// QG_GZGL[QG_GZGL]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2023.04.23 15:07</date>
    /// </author>
    /// </summary>
    public class QG_GZGLBll : RepositoryFactory<QG_GZGL>
    {
        public DataTable GetPageList(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"
select * from (
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle,
zhczsj='',
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'
union all
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
zhczsj=(select top 1 CreateDate from OA_LYWZ where applicationId=a.userid order by CreateDate desc),
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23' ) o where (wla>ylwla or wlb>ylwlb or wlc>ylwlc or wld>ylwld or wle>ylwle) ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ( o.username like '%" + keywords + "%' or  o.userid like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListHistory(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"
select * from (
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle,
zhczsj='',
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'
union all
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
zhczsj=(select top 1 CreateDate from OA_LYWZ where applicationId=a.userid order by CreateDate desc),
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23' ) o where (wla=ylwla and wlb=ylwlb and wlc=ylwlc and wld=ylwld and wle=ylwle)");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ( o.username like '%" + keywords + "%' or  o.userid like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable GetPageListRequest(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"
select * from (
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle,
zhczsj='',
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'
union all
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
zhczsj=(select top 1 CreateDate from OA_LYWZ where applicationId=a.userid order by CreateDate desc),
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23' ) o where (wla>ylwla or wlb>ylwlb or wlc>ylwlc or wld>ylwld or wle>ylwle )");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ( o.username like '%" + keywords + "%' or  o.userid like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }



        public DataTable GetPageListRequestHistory(string keywords, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();

            strSql.Append(@"
select * from (
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=wla, 
ylwlb=wlb,
ylwlc=wlc,
ylwld=wld,
ylwle=wle,
zhczsj='',
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate <'2023-04-23'
union all
select a.*,b.code as code,b.ContractStartDate,b.departmentname,  companyname=(select top 1 FullName from Base_Company where CompanyId=b.companyid),
ylwla=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='24f0b769-34dd-4d37-9ebd-59308a542313' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
), 
ylwlb=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='50d28c97-6b39-4c67-9a39-7197652c07ef' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwlc=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='2e22d6b2-c423-41a7-8775-4d3650f541de' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwld=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='49fe05af-4c14-4939-a644-266396c7203c' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
ylwle=(select isnull(sum(m.number),0) sl from OA_LYWZ k 
left join oa_lywzson m on k.id=m.mainid
where k.applicationId = b.userid and m.itemid='5ee0e00f-db4f-40c9-98d6-f6770aa583b5' and m.CreateDate<=dateadd(yyyy,2,a.createdate)
),
zhczsj=(select top 1 CreateDate from OA_LYWZ where applicationId=a.userid order by CreateDate desc),
(select top 1 CreateDate from QG_GZGL where CreateDate<a.CreateDate and userid=a.userid order by CreateDate desc) as zjycslrq,
b.State
from QG_GZGL a 
left join Base_User b on a.userid=b.userid where a.CreateDate >='2023-04-23' ) o where (wla=ylwla and wlb=ylwlb and wlc=ylwlc and wld=ylwld and wle=ylwle) ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(@" AND  ( o.username like '%" + keywords + "%' or  o.userid like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}