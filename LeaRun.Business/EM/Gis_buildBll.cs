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
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Gis_build[Gis地图]
    /// </summary>
    public class Gis_buildBll : RepositoryFactory<Gis_build>
    {
        public List<Gis_build> GetList(string id)
        {
            StringBuilder WhereSql = new StringBuilder();
            if (id == null || id == "" || id == "0")
            {
                WhereSql.Append(@" ORDER BY buildsort ASC");
            }
            else
            {
                WhereSql.Append(@"and mapid='" + id + "' ORDER BY buildsort ASC");
            }

            return Repository().FindList(WhereSql.ToString());
        }

        public DataTable GetTable(string fl)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select * from Gis_build a where 1=1");
            if (!string.IsNullOrEmpty(fl))
            {
                strSql.Append(" and a.parentid='" + fl + "'");
            }

            return Repository().FindTableBySql(strSql.ToString());
        }

        public List<Gis_build> GetListDropList(string mapid, string buildType)
        {
            StringBuilder WhereSql = new StringBuilder();
            WhereSql.Append(@"and parentid='" + mapid + "' and buildtype='" + buildType + "' ORDER BY buildsort ASC");
            // return Repository().FindList(WhereSql.ToString());
            var hashtable = new Hashtable();

            List<Gis_build> lgb = Repository().FindList(WhereSql.ToString());
            List<Gis_build> li = new List<Gis_build>();
            for (int i = 0; i < lgb.Count; i++)
            {
                if (!hashtable.ContainsKey(lgb[i].id))
                {
                    hashtable.Add(lgb[i].id, lgb[i].buildname);
                    li.Add(lgb[i]);
                }
            }
            return li;
        }

        /// <summary>
        /// 获取所有有报警的楼宇信息
        /// </summary>
        /// <returns></returns>
        public DataTable GetMapListByAlarm()
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"select a.*,b.buildx,b.buildy from [dbo].[EM_AJLB] a left join Gis_build b on a.AJLY=b.id where buildx is not null and buildy is not null");
            strSql.Append(@"select a.id,a.buildname,a.buildx,a.buildy from Gis_build a left join  [dbo].[EM_AJLB] b on b.AJLY=a.id
where ajbm is not null group by a.id,a.buildname,a.buildx,a.buildy");
            return Repository().FindTableBySql(strSql.ToString());
        }

        /// <summary>
        /// 根据楼宇id获取所有该楼宇的报警信息
        /// </summary>
        /// <param name="ajly"></param>
        /// <returns></returns>
        public DataTable GetAlarmData(string ajly)
        {
            StringBuilder strSql = new StringBuilder();
            //strSql.Append(@"select * from [dbo].[EM_AJLB] where AJLY='"+ajly+"'");
            if (ajly == "")
            {
                strSql.Append(@"select zbas=(select count(*) from EM_AJLB),zb=(cast(count(*) as float)/cast((select count(*) from EM_AJLB) as float)) ,
bybas=(select count(*) from EM_AJLB where Month(AJSJ) = MONTH(GETDATE()) and year(AJSJ)=YEAR(GETDATE())
),
 byjas =(select count(*) from EM_AJLB m LEFT JOIN EM_AJCL n on m.AJBM = n.ajbm where Month(AJSJ) = MONTH(GETDATE()) 
 and year(AJSJ)=YEAR(GETDATE()) and n.isdeal='1' ),
 bnbas =(select count(*) from EM_AJLB where year(AJSJ)=YEAR(GETDATE()) ),
 bnjas =(select count(*) from EM_AJLB m LEFT JOIN EM_AJCL n on m.AJBM = n.ajbm where  year(AJSJ)=YEAR(GETDATE()) 
 and n.isdeal='1') from [dbo].[EM_AJLB] a left join Gis_build b 
 on a.AJLY=b.id");
            }
            else
            {
                strSql.Append(@"select count(*) as bas,zbas=(select count(*) from EM_AJLB),zb=(cast(count(*) as float)/cast((select count(*) from EM_AJLB) as float)) ,
bybas=(select count(*) from EM_AJLB where Month(AJSJ) = MONTH(GETDATE()) and year(AJSJ)=YEAR(GETDATE()) AND AJLY='" + ajly + "'),byjas =(select count(*) from EM_AJLB m LEFT JOIN EM_AJCL n on m.AJBM = n.ajbm where Month(AJSJ) = MONTH(GETDATE()) and year(AJSJ)=YEAR(GETDATE()) and n.isdeal='1' AND AJLY='" + ajly + "'),bnbas =(select count(*) from EM_AJLB where year(AJSJ)=YEAR(GETDATE()) AND AJLY='" + ajly + "'),bnjas =(select count(*) from EM_AJLB m LEFT JOIN EM_AJCL n on m.AJBM = n.ajbm where  year(AJSJ)=YEAR(GETDATE()) and n.isdeal='1' AND AJLY= '" + ajly + "') from [dbo].[EM_AJLB] a left join Gis_build b on a.AJLY=b.id where AJLY= '" + ajly + "'");

            }
            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetAlarmChartData(string all, string ajly)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"

create table #Tmp
(
    ID   int IDENTITY (1,1)     not null,
    name                varchar(50),   
   sl int
);

DECLARE @ID VARCHAR(36)
SET @ID = '7197ccfb-f01d-437f-9059-f4b821ebf2e1'
;WITH T AS
(
  SELECT ID , parentid , NAME 
  FROM Base_SXZD
  WHERE ID = @ID
  UNION ALL
  SELECT A.ID , A.parentid , A.NAME 
  FROM Base_SXZD AS A JOIN T AS B ON A.parentid = B.id
)
insert into #Tmp
select name=(select name from Base_SXZD where id='7197ccfb-f01d-437f-9059-f4b821ebf2e1'),sl = sum(m.sl) from (
select a.id, a.name,count(b.id) as sl from T a
left join EM_ajlb b on a.id = b.ajlxid
" + GetIfWhere(all, ajly) + @"
group by a.id,a.name) m


SET @ID = '5090a923-3c1a-4628-95ae-12edf10d41ae'
;WITH T AS
(
  SELECT ID , parentid , NAME 
  FROM Base_SXZD
  WHERE ID = @ID
  UNION ALL
  SELECT A.ID , A.parentid , A.NAME 
  FROM Base_SXZD AS A JOIN T AS B ON A.parentid = B.id
)
insert into #Tmp
select name=(select name from Base_SXZD where id='5090a923-3c1a-4628-95ae-12edf10d41ae'),sl = sum(m.sl) from (
select a.id, a.name,count(b.id) as sl from T a
left join EM_ajlb b on a.id = b.ajlxid
" + GetIfWhere(all, ajly) + @"
group by a.id,a.name) m


SET @ID = '91322101-c2cb-47bd-91ce-69418722d835'
;WITH T AS
(
  SELECT ID , parentid , NAME 
  FROM Base_SXZD
  WHERE ID = @ID
  UNION ALL
  SELECT A.ID , A.parentid , A.NAME 
  FROM Base_SXZD AS A JOIN T AS B ON A.parentid = B.id
)
insert into #Tmp
select name=(select name from Base_SXZD where id='91322101-c2cb-47bd-91ce-69418722d835'),sl = sum(m.sl) from (
select a.id, a.name,count(b.id) as sl from T a
left join EM_ajlb b on a.id = b.ajlxid
" + GetIfWhere(all, ajly) + @"
group by a.id,a.name) m

select ID,name, isnull(sl,0) as ajsl from #Tmp
drop table #Tmp");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public string GetIfWhere(string all, string ajly)
        {
            if (all == "0")
            {
                return "";
            }
            else
            {
                return "WHERE b.AJLY = '" + ajly + "'";
            }
        }
    }
}