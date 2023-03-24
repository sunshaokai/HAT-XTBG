using LeaRun.Business;
using LeaRun.Business.HR;
using LeaRun.Entity;
using LeaRun.Entity.HR;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;


namespace LeaRun.WebApp.Areas.HR.Controllers
{
    public class HR_DrwendController : PublicController<OA_Schedule>
    {
        //
        // GET: /HR/HR_Drwend/

        public ActionResult DisplaySchedule(string id)
         {
            //ViewBag.IsDepart = id;
            //ViewBag.UserName = ManageProvider.Provider.Current().UserName;
            return View();
        }

        public void Insert(string selectdate,string state)
        {
            StringBuilder sb = new StringBuilder();
            string id= System.Guid.NewGuid().ToString();
            sb.AppendFormat(@" insert into S_SelectionDate(id,HrTime,State) values('{0}','{1}','{2}')", id, selectdate, state);
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
        }
        public void Delect(string selectdate)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" delete S_SelectionDate where HrTime='{0}'", selectdate);
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
        }
        public void Update(string selectdate,string state,string id)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" update S_SelectionDate set State='{1}' where HrTime='{0}'", selectdate,state);
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
        }

        public ActionResult Select(string selectdate,string time)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" select HrTime,State from (
select  HrTime,State from S_SelectionDate) a where convert(varchar(7),HrTime,120)='{0}'
", time);
            DataTable Listdata = DataFactory.Database().FindTableBySql(sb.ToString());
            List<string> name = new List<string>();
            var json = new
            {
                row = Listdata
            };

            return Content(json.ToJson());
        }
        public ActionResult GetScheduleAllInfo(string type, string isDepart)
        {
            
                    DataTable dt = GetPageList(isDepart); 
           
            return Content(dt.ToJson());
        }

        public DataTable GetPageList(string isDepart)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            string departId = ManageProvider.Provider.Current().DepartmentId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
                strSql.Append(@"select * from S_SelectionDate");
            
            //部门日程有问题的
             if (isDepart == "1")
            {
                strSql.Append(@" declare @departid varchar(36)
 set @departid = (select departmentid from Base_User where userid='" + UserId + @"')
select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b on a.CreateUserId = b.UserId where IsDepart=" + isDepart + "  and b.DepartmentId=@departid");
            }
             if (isDepart == "3")
            {
                strSql.Append(@"select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b
on a.CreateUserId = b.UserId where a.CreateUserId='" + UserId + "' or a.DepartmentId='" + departId + "'");
            }
            //单位活动
             if (isDepart == "4")
            {
                strSql.Append(@"select a.*,b.RealName from [dbo].[OA_Schedule] a
left join Base_User b on a.CreateUserId = b.UserId where IsDepart=" + isDepart);
            }
            return DataFactory.Database().FindDataSetBySql(strSql.ToString()).Tables[0];
        }

    }
}
