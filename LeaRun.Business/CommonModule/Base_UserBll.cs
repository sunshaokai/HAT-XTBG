//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2014
// Software Developers @ Learun 2014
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
    /// 用户管理
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.08.11 15:45</date>
    /// </author>
    /// </summary>
    public class Base_UserBll : RepositoryFactory<Base_User>
    {
        public string EmailBuilder(string pre,DataTable dt)
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:11px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #dedede;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
          

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("<table style=\"{0}\">", gridtableStyle);

            sb.Append("<tr style=\" colspan='10' style='font-size:11px' \">");
            sb.AppendFormat("<td colspan='15' style='font-size:11px'><h5 style=\"color:blue\">Hi Team, <br>{0}<br>报到人员基本信息如下：</h5><td>", pre);

            //表头
            sb.Append("<tr style='background-color:gray'>");
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.AppendFormat("<th style=\"{1}\">{0}</th>", dt.Columns[i].Caption, thStyle);
            }
            sb.Append("</tr>");

            //表
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append("<tr >");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    sb.AppendFormat("<td style=\"{1}\">{0}</td>", dt.Rows[i][j], tdStyle);
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");
            sb.Append("<br>");
            sb.Append("<h5 style=\"color:blue\">该邮件为系统自动发送，请勿回复。</h5>");

            return sb.ToString();
        }

        public string GetEmail ( string userId,Base_User base_user,string pre)
        {
            string sqlUser = string.Format(@"select RealName as 姓名,EName as 英文名, CONVERT(varchar(100) ,  EntryTime, 111) as 入职日期,code as 工号, DepartmentName as 部门,PositionClass as 岗位,'' as 职位,CostCenter as 成本中心,Mobile as 联系方式,
							(select RealName from Base_User where UserId=b.Leader)  as 直属主管
                            ,WorkPlace as 工作地点, TimeCard as 'Time Card',workingtime as 工作时间,workingshoes as 工作鞋码,ComputerType as 电脑类型, Email as 邮箱账号 
							from Base_User as b where UserId ='{0}'", userId);
            DataTable userDt = DataFactory.Database().FindTableBySql(sqlUser);

            //获取职位
            if (DataHelper.IsExistRows(userDt))
            {
                string PositionClass = base_user.PositionClass;
                OA_ZWDJ zwdj = DataFactory.Database().FindEntity<OA_ZWDJ>(PositionClass);
                if (zwdj.id != "" && zwdj.id != null)
                {
                    userDt.Rows[0]["岗位"] = zwdj.zw;
                }

                //岗位信息
                List<Base_ObjectUserRelation> postLi = DataFactory.Database().FindList<Base_ObjectUserRelation>(" and userid='" + userId + "' and Category=3");
                string strPost = "";
                foreach (var item in postLi)
                {
                    Base_Post bp = DataFactory.Database().FindEntity<Base_Post>(item.ObjectId);
                    strPost += bp.FullName + "|";
                }
                if (strPost != "")
                {
                    strPost = strPost.TrimEnd('|');
                }
                userDt.Rows[0]["职位"] = strPost;
            }
            return EmailBuilder(pre, userDt);
        }
        
        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageList(string keyword, string state, string CompanyId, string DepartmentId, string ParameterJson, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  ROW_NUMBER()over(order by Code) as xh,*
                            FROM    ( SELECT    u.UserId ,					
                                                u.Code ,					
                                                u.Account ,	
u.entrytime,				
                                                u.RealName ,				
                                                u.Spell,                    
                                                u.Gender ,					
                                                u.Mobile ,					
                                                u.Telephone ,				
                                                u.Email ,	
                                                u.ownEmail,
                                                u.IdentityCardNumber,u.Education,				
                                                u.CompanyId ,u.BankCard,		    
                                                c.FullName AS CompanyName ,	
                                                u.DepartmentId,				
                                                d.FullName AS DepartmentName,
d.Code as cbzx,
                                                e.Duty,                     
                                                u.Enabled ,					
                                                u.LogOnCount ,				
                                                u.LastVisit ,				
                                                u.SortCode,
u.State,u.TurnoverTime,                
                                                u.CreateUserId,				
                                                u.Remark,
u.workingtime,
f.zw,f.zj,
f.xctype	,ispay=(case when k.mainid <> '' then 1 else 0 end)			
                                      FROM      Base_User u
                                                LEFT JOIN Base_Company c ON c.CompanyId = u.CompanyId
                                                LEFT JOIN Base_Department d ON d.DepartmentId = u.DepartmentId
                                                LEFT JOIN Base_Employee e ON e.UserId = u.UserId
left join OA_ZWDJ f on u.PositionClass = f.id
left join base_user_pay k on u.userid=k.mainid
                                    ) T WHERE 1=1 and UserId<>'admin'and RealName<>'保安'");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (RealName LIKE @keyword
                                    OR Account LIKE @keyword
                                    OR Code LIKE @keyword
                                    OR Spell LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            //if (!string.IsNullOrEmpty(CompanyId) && CompanyId != "1")
            //{
            //    strSql.Append(" AND CompanyId = @CompanyId");
            //    parameter.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            //}
            if (!string.IsNullOrEmpty(DepartmentId) && DepartmentId != "")
            {
                strSql.Append(" AND DepartmentId = @DepartmentId");
                parameter.Add(DbFactory.CreateDbParameter("@DepartmentId", DepartmentId));
            }
            if (!string.IsNullOrEmpty(state))
            {
                if (state == "1")
                {
                    strSql.Append(" AND (State = '正式' or State= '试用期' or State= '待入职')");
                }
                else
                {
                    strSql.Append(" AND State = @state");
                    parameter.Add(DbFactory.CreateDbParameter("@state", state));
                }
            }
            else {
                strSql.Append(" AND (State = '正式' or State= '试用期')");
            }
            if (!string.IsNullOrEmpty(ParameterJson))
            {
                List<DbParameter> outparameter = new List<DbParameter>();
                strSql.Append(ConditionBuilder.GetWhereSql(ParameterJson.JonsToList<Condition>(), out outparameter));
                parameter.AddRange(outparameter);
            }
            //关联数据权限
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(" AND ( UserId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
            //    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
            //    strSql.Append(" ) )");
            //}
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 获取用户列表（用于住宿）
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetPageListDorm(string keyword, string state, string CompanyId, string DepartmentId, string ParameterJson, ref JqGridParam jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  ROW_NUMBER()over(order by Code) as xh,*
                            FROM    ( SELECT    u.UserId ,					
                                                u.Code ,					
                                                u.Account ,	u.postname,
u.entrytime,				
                                                u.RealName ,				
                                                u.Spell,                    
                                                u.Gender ,					
                                                u.Mobile ,					
                                                u.Telephone ,				
                                                u.Email ,	
                                                u.ownEmail,
                                                u.IdentityCardNumber,u.Education,				
                                                u.CompanyId ,u.BankCard,		    
                                                c.FullName AS CompanyName ,	
                                                u.DepartmentId,				
                                                d.FullName AS DepartmentName,
d.Code as cbzx,
                                                e.Duty,                     
                                                u.Enabled ,					
                                                u.LogOnCount ,				
                                                u.LastVisit ,				
                                                u.SortCode,
u.State,u.TurnoverTime,                
                                                u.CreateUserId,				
                                                u.Remark,
u.workingtime,
f.zw,f.zj,
f.xctype	,ispay=(case when k.mainid <> '' then 1 else 0 end)		,case when u.IdentityCardNumber ='' then '' else i.name+'-'+q.name end as ssname,p.status as ssstatus,sl=(select count(*) from Base_CommonAccessory where CommonId = u.userid)
                                      FROM      Base_User u
                                                LEFT JOIN Base_Company c ON c.CompanyId = u.CompanyId
                                                LEFT JOIN Base_Department d ON d.DepartmentId = u.DepartmentId
                                                LEFT JOIN Base_Employee e ON e.UserId = u.UserId
left join OA_ZWDJ f on u.PositionClass = f.id
left join base_user_pay k on u.userid=k.mainid
left join dorm.dbo.employee_room p on u.IdentityCardNumber=p.IdentityCardNumber and p.status=1 and u.IdentityCardNumber<>''
left join dorm.dbo.room q on p.room_id = q.id
left join dorm.dbo.building i on p.building_id=i.id
                                    ) T WHERE 1=1 and UserId<>'admin' and IdentityCardNumber not in ('320112196511170419','320421196411294716','320483199112134731','320421196406074727','320483198706174728','320421197301084245','320483198910184229','320483198610054211','320483198910184229','320421196812014711','320483199103294717')");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (RealName LIKE @keyword
                                    OR Account LIKE @keyword
                                    OR Code LIKE @keyword
                                    OR IdentityCardNumber LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
           
            if (!string.IsNullOrEmpty(CompanyId) && CompanyId != "")
            {
                strSql.Append(" AND CompanyId = @CompanyId");
                parameter.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            }
            if (!string.IsNullOrEmpty(DepartmentId) && DepartmentId != "")
            {
                strSql.Append(" AND DepartmentId = @DepartmentId");
                parameter.Add(DbFactory.CreateDbParameter("@DepartmentId", DepartmentId));
            }
            if (!string.IsNullOrEmpty(ParameterJson))
            {
                List<DbParameter> outparameter = new List<DbParameter>();
                strSql.Append(ConditionBuilder.GetWhereSql(ParameterJson.JonsToList<Condition>(), out outparameter));
                parameter.AddRange(outparameter);
            }
          
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        /// <summary>
        /// 判断是否连接服务器
        /// </summary>
        /// <returns></returns>
        public bool IsLinkServer()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT  GETDATE()");
            DataTable dt = Repository().FindTableBySql(strSql.ToString());
            if (dt != null && dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 登陆验证信息
        /// </summary>
        /// <param name="Account">账户</param>
        /// <param name="Password">密码</param>
        /// <param name="result">返回结果</param>
        /// <returns></returns>
        public Base_User UserLogin(string Account, string Password, out string result)
        {
            if (!this.IsLinkServer())
            {
                throw new Exception("服务器连接不上，" + DbResultMsg.ReturnMsg);
            }
            Base_User entity = Repository().FindEntity("Account", Account.Trim().ToLower());
            if (entity != null && entity.UserId != null)
            {
                if (entity.Enabled == 1)
                {
                    string dbPassword = Md5Helper.MD5(DESEncrypt.Encrypt(Password.ToLower(), entity.Secretkey).ToLower(), 32).ToLower();
                    if (dbPassword == entity.Password)
                    {
                        DateTime PreviousVisit = CommonHelper.GetDateTime(entity.LastVisit);
                        DateTime LastVisit = DateTime.Now;
                        int LogOnCount = CommonHelper.GetInt(entity.LogOnCount) + 1;
                        entity.PreviousVisit = PreviousVisit;
                        entity.LastVisit = LastVisit;
                        entity.LogOnCount = LogOnCount;
                        entity.Online = 1;
                        Repository().Update(entity);
                        result = "succeed";
                    }
                    else
                    {
                        result = "error";
                    }
                }
                else
                {
                    result = "lock";
                }
                return entity;
            }
            result = "-1";
            return null;
        }

        public Base_User UserLoginEmail(string Account, out string result)
        {
            if (!this.IsLinkServer())
            {
                throw new Exception("服务器连接不上，" + DbResultMsg.ReturnMsg);
            }
            Base_User entity = Repository().FindEntity("Account", Account.Trim().ToLower());
            if (entity != null && entity.UserId != null)
            {
                if (entity.Enabled == 1 && (entity.State == "正式" || entity.State == "试用期"))
                {
                    DateTime PreviousVisit = CommonHelper.GetDateTime(entity.LastVisit);
                    DateTime LastVisit = DateTime.Now;
                    int LogOnCount = CommonHelper.GetInt(entity.LogOnCount) + 1;
                    entity.PreviousVisit = PreviousVisit;
                    entity.LastVisit = LastVisit;
                    entity.LogOnCount = LogOnCount;
                    entity.Online = 1;
                    Repository().Update(entity);
                    result = "succeed";
                }
                else
                {
                    result = "lock";
                }
                return entity;
            }
            result = "-1";
            return null;
        }
        /// <summary>
        /// 获取用户角色列表
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="UserId">用户Id</param>
        /// <returns></returns>
        public DataTable UserRoleList(string CompanyId, string UserId)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT  r.RoleId ,				
                                    r.Code ,				
                                    r.FullName ,			
                                    r.SortCode ,
                                    r.ldzm ,			
                                    ou.ObjectId			
                            FROM    Base_Roles r
                                    LEFT JOIN Base_ObjectUserRelation ou ON ou.ObjectId = r.RoleId
                                                                            AND ou.UserId = @UserId
                                                                            AND ou.Category = 2
                            WHERE 1 = 1");
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( RoleId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            strSql.Append(" AND r.CompanyId = @CompanyId");
            parameter.Add(DbFactory.CreateDbParameter("@UserId", UserId));
            parameter.Add(DbFactory.CreateDbParameter("@CompanyId", CompanyId));
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        /// <summary>
        /// 选择用户列表
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <returns></returns>
        public DataTable OptionUserList(string keyword)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@"SELECT TOP 50 * FROM ( SELECT    
                                        u.UserId ,
                                        u.Account ,
                                        u.code,
                                        u.RealName ,
                                        u.DepartmentId ,
                                        d.FullName AS DepartmentName,
                                        u.Gender
                                FROM    Base_User u
                                LEFT JOIN Base_Department d ON d.DepartmentId = u.DepartmentId
                                WHERE   u.RealName LIKE @keyword
                                        OR u.Account LIKE @keyword
                                        OR u.Code LIKE @keyword
                                        OR u.Spell LIKE @keyword
                                        OR u.UserId IN (
                                        SELECT  u.UserId
                                        FROM    Base_User u
                                                INNER JOIN Base_ObjectUserRelation oc ON u.UserId = oc.UserId
                                                INNER JOIN dbo.Base_Company c ON c.CompanyId = oc.ObjectId
                                        WHERE   c.FullName LIKE @keyword
                                        UNION
                                        SELECT  u.UserId
                                        FROM    Base_User u
                                                INNER JOIN Base_ObjectUserRelation od ON u.UserId = od.UserId
                                                INNER JOIN Base_Department d ON d.DepartmentId = od.ObjectId
                                        WHERE   d.FullName LIKE @keyword
                                        UNION
                                        SELECT  u.UserId
                                        FROM    Base_User u
                                                INNER JOIN Base_ObjectUserRelation oro ON u.UserId = oro.UserId
                                                INNER JOIN Base_Roles r ON r.RoleId = oro.ObjectId
                                        WHERE   r.FullName LIKE @keyword
                                        UNION
                                        SELECT  u.UserId
                                        FROM    Base_User u
                                                INNER JOIN Base_ObjectUserRelation op ON u.UserId = op.UserId
                                                INNER JOIN Base_Post p ON p.PostId = op.ObjectId
                                        WHERE   p.FullName LIKE @keyword
                                        UNION
                                        SELECT  u.UserId
                                        FROM    Base_User u
                                                INNER JOIN Base_ObjectUserRelation og ON u.UserId = og.UserId
                                                INNER JOIN Base_GroupUser g ON g.GroupUserId = og.ObjectId
                                        WHERE   g.FullName LIKE @keyword )
                            ) a WHERE 1 = 1");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            else
            {
                strSql.Append(@"SELECT TOP 50
                                        u.UserId ,
                                        u.Account ,
                                        u.code ,
                                        u.RealName ,
                                        u.DepartmentId ,
                                        d.FullName AS DepartmentName ,
                                        u.Gender
                                FROM    Base_User u
                                        LEFT JOIN Base_Department d ON d.DepartmentId = u.DepartmentId
                                WHERE   1 = 1");
            }
            if (!ManageProvider.Provider.Current().IsSystem)
            {
                strSql.Append(" AND ( UserId IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
                strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
                strSql.Append(" ) )");
            }
            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
        }
        /// <summary>
        /// 树形 用户列表
        /// </summary>
        /// <returns></returns>
        public DataTable TreeUserList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"SELECT  *
                            FROM    ( SELECT    CompanyId AS Id ,
                                                Code ,
                                                FullName ,
                                                ParentId ,
                                                SortCode ,
                                                '' AS Gender ,
                                                'Company' AS Sort
                                      FROM      Base_Company
                                      UNION
                                      SELECT    DepartmentId AS Id ,
                                                Code ,
                                                FullName ,
                                                CompanyId AS ParentId ,
                                                SortCode ,
                                                '' AS Gender ,
                                                'Department' AS Sort
                                      FROM      Base_Department
                                      UNION
                                      SELECT    UserId AS Id ,
                                                Code ,
                                                RealName ,
                                                DepartmentId AS ParentId ,
                                                SortCode ,
                                                Gender ,
                                                '1' AS Sort
                                      FROM      Base_User
                                    ) T WHERE 1=1");
            //if (!ManageProvider.Provider.Current().IsSystem)
            //{
            //    strSql.Append(" AND ( Id IN ( SELECT ResourceId FROM Base_DataScopePermission WHERE");
            //    strSql.Append(" ObjectId IN ('" + ManageProvider.Provider.Current().ObjectId.Replace(",", "','") + "') ");
            //    strSql.Append(" ) )");
            //}
            strSql.Append("ORDER BY SortCode ASC;");
            return Repository().FindTableBySql(strSql.ToString());
        }
        /// <summary>
        /// flash上传控件专用，解决flash在非ie浏览器中无法获取cookie和sessions的bug
        /// </summary>
        /// <returns></returns>
        public string CStoQ()
        {

            string LoginProvider = ConfigHelper.AppSettings("LoginProvider");
            string CurrentUser;
            string SelectedId;
            string SelectedType;
            string SelectedUserId;
            string formData;

            if (LoginProvider == "Cookie")
            {
                CurrentUser = CookieHelper.GetCookie("LoginUserKey");
                SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
                SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
                SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));
            }
            else
            {
                CurrentUser = SessionHelper.Get("LoginUserKey").ToString();
                SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
                SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
                SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));
            }

            formData = "formData: { LoginUserKey: \"" + CurrentUser + "\","
                       + "SelectedId: \"" + SelectedId + "\","
                       + "SelectedType: \"" + SelectedType + "\","
                       + "SelectedUserId: \"" + SelectedUserId + "\""
                       + "},"
                       ;
            return formData;

        }
        /// <summary>
        /// 获取所有下属(包含自己)
        /// </summary>
        /// <param name="userid">模块查询</param>
        public DataTable GetAllSubordinate(string userid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@userid", userid));
            strSql.Append(@"with leader as
                (
                    select userid  from Base_User
                    where userid = @userid
                    union all
                    select d.userid from leader c inner join Base_User d
                    on c.userid = d.Leader
                )
                select * from leader");

            return  Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());
          
        }

        /// <summary>
        /// 根据生产经理获取所有下属(包含自己)
        /// </summary>
        /// <param name="userid">模块查询</param>
        public DataTable GetAllSubordinateByLeaderId(string userid)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            parameter.Add(DbFactory.CreateDbParameter("@userid", userid));
            strSql.Append(@"with leader as
                (
                    select userid,code,RealName,DepartmentId  from Base_User
                    where userid = '3B2942F2-66B5-4634-95DC-A99056455011'
                    union all
                    select d.userid,d.code,d.RealName,d.DepartmentId from leader c inner join Base_User d
                    on c.userid = d.Leader where (state='试用期' or state='正式') and d.userid not in ('3B2942F2-66B5-4634-95DC-A99056455011','admin') 
                )
                select *,case when departmentid in ('2ed35538-b563-4750-9adf-41d714f24715','338b0d49-5302-4285-8d40-41c02199fe23','0b798585-55c5-4543-bd0e-16e2a89723f2') then 1 else 0 end as ys  from leader
				where realname not in ('唐尧','保安')
				order by ys desc,code");

            return Repository().FindTableBySql(strSql.ToString(), parameter.ToArray());

        }

        /// <summary>
        /// 获取学历占比信息
        /// </summary>
        /// <returns></returns>
        public DataTable GetYGXLData()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"
drop table xlzbTemp
select * into xlzbTemp from (
select xl=b.FullName ,sl=count(*),bl=0 from base_user a 
left join Base_DataDictionaryDetail b on a.Education = b.Code
left join Base_DataDictionary c on b.DataDictionaryId=c.DataDictionaryId
where (a.Education is not null) and c.Code='Education' and (state='试用期' or state='正式') and inneruser=1
group by b.fullname 
union
select xl='未登记' ,sl=count(*),bl=0 from base_user a 
where (a.Education is null) and (state='试用期' or state='正式') and inneruser=1) t
declare @total int
set @total = (select sum(sl) from xlzbTemp) 
if @total <> 0
	begin
update xlzbTemp set bl=cast(sl as decimal(9,2))/cast(@total as decimal(9,2))*100
end 
select * from xlzbTemp
");

            return Repository().FindTableBySql(strSql.ToString());
        }

        /// <summary>
        /// 获取年龄占比信息
        /// </summary>
        /// <returns></returns>
        public DataTable GetAgeData()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"
select yd=(select count(*) from base_user where DATEDIFF(YEAR,Birthday, GETDATE()) > 20 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 25 and (state='试用期' or state='正式') and inneruser=1),
ed=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 25 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 30 and (state='试用期' or state='正式') and inneruser=1),
sand=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 30 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 35 and (state='试用期' or state='正式') and inneruser=1),
sid=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 35 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 40 and (state='试用期' or state='正式') and inneruser=1),
wd=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 40 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 45 and (state='试用期' or state='正式') and inneruser=1),
ld=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 45 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 50 and (state='试用期' or state='正式') and inneruser=1),
qd=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 50 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 55 and (state='试用期' or state='正式') and inneruser=1),
bd=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 55 and  DATEDIFF(YEAR,Birthday, GETDATE()) < 60 and (state='试用期' or state='正式') and inneruser=1),
jd=(select count(*) from base_user where  DATEDIFF(YEAR,Birthday, GETDATE()) >= 60 and (state='试用期' or state='正式') and inneruser=1)

");

            return Repository().FindTableBySql(strSql.ToString());
        }

        /// <summary>
        /// 获取每个部门人数信息
        /// </summary>
        /// <returns></returns>
        public DataTable GetRSData()
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"with depart as(
                    select *  from Base_Department
                    where CompanyId = '08df9223-2bcb-4780-8347-c8e04969f4c5'
                    union all
                    select d.* from depart c inner join Base_Department d
                    on c.DepartmentId = d.CompanyId
                )
				select * from (	select a.DepartmentId,a.FullName,
rs=isnull((select count(*) from Base_User b left join depart c on b.DepartmentId = c.DepartmentId where c.DepartmentId=a.DepartmentId and (state='试用期' or state='正式') and inneruser=1 group by c.DepartmentId) ,0)
from depart a) as T where rs > 0");

            return Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable GetUsersData()
        {
            return Repository().FindTable();
        }

    }
}