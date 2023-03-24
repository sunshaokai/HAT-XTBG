//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_YGJQWH[员工假期维护]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.18 10:32</date>
    /// </author>
    /// </summary>
    public class OA_YGJQWHBll : RepositoryFactory<OA_YGJQWH>
    {
        public DataTable GetPageList(string year, string keywords, ref JqGridParam jqgridparam)
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            string userid = ManageProvider.Provider.Current().UserId;
            string username = ManageProvider.Provider.Current().UserName;

            strSql.AppendFormat(@"
if exists (select * from (select userid from base_user where State='正式' or State='试用期') tb where userid not in (select userid from OA_YGJQWH where year='{0}'))
        begin
			insert into OA_YGJQWH (id, userid,username, year,nxj,tx,sj, hj, sjq, bj, gx, gs, ycj, qt)
			select newid(),userid,RealName,'{0}',
nxj=((nxj/12*MONTH(GETDATE())*8-
" + GetJQStr("年休假") + @"
 ) ) ,
tx=(
(select isnull(sum(a.yjss),0) from OA_JBLC a LEFT JOIN ND211Rpt f  ON a.id = f.keyvalue 
 left join WF_GenerWorkFlow k on f.oid = k.workid where f.WFSta=1 and a.sqruserid=w.userid)
 -
" + GetJQStr("调休") + @"
 ),
sj=(0-
" + GetJQStr("事假") + @"
),
hj=(0-
" + GetJQStr("婚假") + @"
),
sjq=(0-
" + GetJQStr("丧假") + @"
),
bj=(0-
" + GetJQStr("病假") + @"
),
gx=(0-
" + GetJQStr("公休") + @"
),
gs=(0-
" + GetJQStr("工伤假") + @"
),
ycj=(0-
" + GetJQStr("孕产假") + @"
),
qt=(0-
" + GetJQStr("其他") + @"
)
from base_user w
			 where userid not in (select userid from OA_YGJQWH where year='{0}') and (State='正式' or State='试用期')
		end

--年休假里面的12代表月份8代表一天8小时
update OA_YGJQWH 
set 
nxj = OA_YGJQWHOld.nxj+(((select nxj from base_user where userid=OA_YGJQWH.userid)/12*8-
" + GetJQStrUpdate("年休假") + @"
 ) ),
tx = OA_YGJQWHOld.tx+(
(select isnull(sum(a.yjss),0) from OA_JBLC a LEFT JOIN ND211Rpt f  ON a.id = f.keyvalue 
 left join WF_GenerWorkFlow k on f.oid = k.workid where f.WFSta=1 and a.sqruserid=OA_YGJQWH.userid)
 -
" + GetJQStrUpdate("调休") + @"
 ),sj=(OA_YGJQWHOld.sj-
" + GetJQStrUpdate("事假") + @"
),
hj=(OA_YGJQWHOld.hj-
" + GetJQStrUpdate("婚假") + @"
),
sjq=(OA_YGJQWHOld.sjq-
" + GetJQStrUpdate("丧假") + @"
),
bj=(OA_YGJQWHOld.bj-
" + GetJQStrUpdate("病假") + @"
),
gx=(OA_YGJQWHOld.gx-
" + GetJQStrUpdate("公休") + @"
),
gs=(OA_YGJQWHOld.gs-
" + GetJQStrUpdate("工伤假") + @"
),
ycj=(OA_YGJQWHOld.ycj-
" + GetJQStrUpdate("孕产假") + @"
),
qt=(OA_YGJQWHOld.qt-
" + GetJQStrUpdate("其他") + @"
) 
from OA_YGJQWHOld
where OA_YGJQWH.userid=OA_YGJQWHOld.userid
and OA_YGJQWH.year = '{0}'
", year);
            int success = Repository().ExecuteBySql(strSql);
            StringBuilder sql = new StringBuilder();
                sql.Append("select * from OA_YGJQWH where 1=1 ");
            if (!string.IsNullOrEmpty(year))
            {
                sql.Append(@" and year='" + year + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                sql.Append(@" and username like '%" + keywords + "%'");
            }
            DataTable ListData = Repository().FindTablePageBySql(sql.ToString(), parameter.ToArray(), ref jqgridparam);
            return ListData;
        }

        public string GetJQStr(string type)
        {
            StringBuilder str = new StringBuilder();
            str.Append(@"(
(select isnull(sum(a.gj), 0) from OA_QJLC a LEFT JOIN ND208Rpt f  ON a.id = f.keyvalue
 left join WF_GenerWorkFlow k on f.oid = k.workid where f.WFSta = 1 and a.jb = '" + type + @"' and a.sqruserid = w.userid)
 +
 (select isnull(sum(a.gjxjsj), 0) from OA_XJLC a
  left
                                  join OA_QJLC b on a.qjlcid = b.id
                           
                             LEFT JOIN ND212Rpt f  ON a.id = f.keyvalue
 left join WF_GenerWorkFlow k on f.oid = k.workid

  where f.WFSta = 1 and b.jb = '" + type + @"'  and a.sqruserid = w.userid)
)");
            return str.ToString();
        }

        public string GetJQStrUpdate(string type)
        {
            StringBuilder str = new StringBuilder();
            str.Append(@"(
(select isnull(sum(a.gj), 0) from OA_QJLC a LEFT JOIN ND208Rpt f  ON a.id = f.keyvalue
 left join WF_GenerWorkFlow k on f.oid = k.workid where f.WFSta = 1 and a.jb = '" + type + @"' and a.sqruserid = OA_YGJQWH.userid)
 +
 (select isnull(sum(a.gjxjsj), 0) from OA_XJLC a
  left
                                  join OA_QJLC b on a.qjlcid = b.id
                           
                             LEFT JOIN ND212Rpt f  ON a.id = f.keyvalue
 left join WF_GenerWorkFlow k on f.oid = k.workid

  where f.WFSta = 1 and b.jb = '" + type + @"'  and a.sqruserid = OA_YGJQWH.userid)
)");
            return str.ToString();
        }
    }

   
}