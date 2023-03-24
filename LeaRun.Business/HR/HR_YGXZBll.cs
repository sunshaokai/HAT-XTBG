//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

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
    /// HR_YGXZ[HR_YGXZ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.15 15:47</date>
    /// </author>
    /// </summary>
    public class HR_YGXZBll : RepositoryFactory<HR_YGXZ>
    {

        public DataTable GetPageList(string departid, string username, string year, string month, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.* from HR_YGXZ a left join base_user b on a.userid=b.userid
left join Base_Department c on b.DepartmentId=c.DepartmentId where 1=1 ");
            if (!string.IsNullOrEmpty(departid) && departid != "null")
            {
                strSql.Append(@" AND c.departmentID = '" + departid + "'");
            }
            if (!string.IsNullOrEmpty(year) && year != "null")
            {
                strSql.Append(@" AND a.year = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(month) && month != "null")
            {
                strSql.Append(@" AND a.month = '" + month + "'");
            }
            if (!string.IsNullOrEmpty(username))
            {
                strSql.Append(@" AND a.username like '%" + username + "%'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable CreateYgxzData(string departid, string username, string year, string month, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"drop table xzTemp
select ID_Num = IDENTITY(int, 1, 1),newid() as id,userid,username=realname,year='" + year + @"',month='" + month + @"',cast(isnull(xrzxz,0) as decimal) as jbgz,khgz=cast(isnull((select (addf-offf)*10 from hr_ygjx b  where a.userid=b.userid and year='" + year + @"' and month='" + month + @"'),0) as decimal),bt='0',sbjfjs=cast(isnull(grsbh,0) as decimal),dwyl=cast(isnull(grsbh,0) as decimal) * 0.19,
gryl=cast(isnull(grsbh,0) as decimal) * 0.08,
dwylbx=cast(isnull(grsbh,0) as decimal) * 0.08,
grylbx=cast(isnull(grsbh,0) as decimal) * 0.02+5,
dwsybx=cast(isnull(grsbh,0) as decimal) * 0.01,
grsybx=cast(isnull(grsbh,0) as decimal) * 0.005,
dwgsbx=cast(isnull(grsbh,0) as decimal) * 0.015,
swbx=cast(isnull(grsbh,0) as decimal) * 0.005,
gs='0',
gjjjs=cast(isnull(xrzxz,0) as decimal),
dwgjj= cast(isnull(xrzxz,0) as decimal)*0.12,
grgjj=cast(isnull(xrzxz,0) as decimal)*0.12,
other='0',
sfgz='0'
 into xzTemp from base_user a

 declare @total int
 declare @i int
 declare @userid varchar(36)
 declare @y int 
 declare @m int 
	set @total = (select count(*) from xzTemp)
	set @i = 1
WHILE @i <= @total
BEGIN
set @userid=(select userid from xzTemp where ID_Num=@i)
set @y=(select year from xzTemp where ID_Num=@i)
set @m=(select month from xzTemp where ID_Num=@i)
if not exists(select * from hr_ygxz where year=@y and month =@m and userid=@userid)
insert into hr_ygxz(id, userid, username, year, month, jbgz, khgz, bt, sbjfjs, dwyl, gryl, dwylbx, grylbx, dwsybx, grsybx, dwgsbx, swbx, gs, gjjjs, dwgjj, grgjj, other, sfgz)
select id, userid, username, year, month, jbgz, khgz, bt, sbjfjs, dwyl, gryl, dwylbx, grylbx, dwsybx, grsybx, dwgsbx, swbx, gs, gjjjs, dwgjj, grgjj, other, sfgz from xzTemp where year=@y and month =@m and userid=@userid
set @i = @i + 1
END
select * from hr_ygxz where year='" + year + @"' and month='" + month + @"'

");
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            if (dt != null && dt.Rows.Count>0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string userid = dt.Rows[i]["userid"].ToString();
                    //计算个税
                    Base_User base_user = DataFactory.Database().FindEntity<Base_User>(userid);
                    HR_YGJX hr_ygjx = DataFactory.Database().FindEntityByWhere<HR_YGJX>(" and year=" + year + " and month=" + month + " and userid='" + userid + "'");
                    List<Base_DataDictionaryDetail> base_datadictionarydetail = DataFactory.Database().FindListBySql<Base_DataDictionaryDetail>("select * from Base_DataDictionaryDetail where DataDictionaryId='bfdcb7d7-bd73-4f9c-a0d4-d5983f9ef373'");
                    decimal gs = 0;
                    if (Convert.ToDecimal(base_user.xrzxz) > 3500)
                    {
                        decimal nsgz = Convert.ToDecimal(base_user.xrzxz) - 3500;

                        for (int j = 0; j < base_datadictionarydetail.Count; j++)
                        {
                            string[] strVal = base_datadictionarydetail[j].FullName.Split('-');
                            if (nsgz >= Convert.ToDecimal(strVal[0]) && nsgz < Convert.ToDecimal(strVal[1]))
                            {
                                gs = nsgz * Convert.ToDecimal(strVal[2]) - Convert.ToDecimal(strVal[3]); ;
                            }
                        }
                    }
                    //计算实发工资
                    decimal grsbze = Convert.ToDecimal(dt.Rows[i]["gryl"].ToString()) + Convert.ToDecimal(dt.Rows[i]["grylbx"].ToString()) + Convert.ToDecimal(dt.Rows[i]["grsybx"].ToString());
                    decimal sfgz = Convert.ToDecimal(dt.Rows[i]["jbgz"].ToString())+ Convert.ToDecimal(dt.Rows[i]["khgz"].ToString()) 
                        + Convert.ToDecimal(dt.Rows[i]["bt"].ToString()) + Convert.ToDecimal(dt.Rows[i]["khgz"].ToString())- grsbze-gs- Convert.ToDecimal(dt.Rows[i]["grgjj"].ToString())- Convert.ToDecimal(dt.Rows[i]["other"].ToString());
                    StringBuilder updateSql = new StringBuilder();
                    updateSql.Append("update hr_ygxz set gs='" + gs+ "', sfgz='"+sfgz+ "' where year=" + year + " and month=" + month + " and userid='" + userid + "'");
                    int count = Repository().ExecuteBySql(updateSql);

                }
            }
            return GetPageList(departid, username, year, month, ref jqgridparam);
        }
    }
}