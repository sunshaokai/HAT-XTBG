using Aspose.Words.Lists;
using HAWebMvc.DaoNAdo;

using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// 权限操作控制器
    /// </summary>
    public class PermissionController : Controller
    {
        Base_ModulePermissionBll base_modulepermissionbll = new Base_ModulePermissionBll();
        Base_ButtonPermissionBll base_buttonpermissionbll = new Base_ButtonPermissionBll();
        Base_ViewPermissionBll base_viewpermissionbll = new Base_ViewPermissionBll();
        Base_ObjectUserRelationBll base_objectuserrelationbll = new Base_ObjectUserRelationBll();
        Base_ModuleBll base_modulebll = new Base_ModuleBll();
        Base_DataScopePermissionBll base_datascopepermissionbll = new Base_DataScopePermissionBll();

        #region 分配权限
        /// <summary>
        /// 分配权限
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult AllotPermission()
        {
            return View();
        }
        /// <summary>
        /// 加载模块 返回树JSON
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// <returns></returns>
        public ActionResult ModuleTree(string ObjectId, string Category)
        {
            DataTable dt = base_modulepermissionbll.GetList(ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow item in dt.Rows)
                {
                    string ModuleId = item["moduleid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "ParentId = '" + ModuleId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = item["moduleid"].ToString();
                    tree.text = item["fullname"].ToString();
                    tree.value = item["moduleid"].ToString();
                    tree.checkstate = item["objectid"].ToString() != "" ? 1 : 0;
                    tree.showcheck = true;
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    tree.parentId = item["parentid"].ToString();
                    tree.img = item["icon"].ToString() != null ? "/Content/Images/Icon16/" + item["icon"].ToString() : item["icon"].ToString();
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 加载按钮
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// <returns></returns>
        public ActionResult ButtoneList(string ObjectId, string Category)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = base_buttonpermissionbll.GetList(ObjectId, Category);
            foreach (DataRow dr in dt.Rows)
            {
                string strchecked = "";
                if (!string.IsNullOrEmpty(dr["objectid"].ToString()))//判断是否选中
                {
                    strchecked = "selected";
                }
                sb.Append("<li title=\"" + dr["fullname"] + "\" moduleid=\"" + dr["moduleid"] + "\" style='display:none;' class=\"" + strchecked + "\">");
                sb.Append("<a class=\"disabled Category_" + dr["category"] + "\" id=\"" + dr["buttonid"] + "|" + dr["moduleid"] + "\"><img src=\"../../Content/Images/Icon16/" + dr["icon"] + "\">" + dr["fullname"] + "</a><i></i>");
                sb.Append("</li>");
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 加载视图
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// <returns></returns>
        public ActionResult ViewList(string ObjectId, string Category)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = base_viewpermissionbll.GetList(ObjectId, Category);
            foreach (DataRow dr in dt.Rows)
            {
                string strchecked = "";
                if (!string.IsNullOrEmpty(dr["objectid"].ToString()))//判断是否选中
                {
                    strchecked = "selected";
                }
                sb.Append("<li title=\"" + dr["showname"] + "\" moduleid=\"" + dr["moduleid"] + "\" style='display:none;' class=\"" + strchecked + "\">");
                sb.Append("<a class=\"disabled\" id=\"" + dr["viewid"] + "|" + dr["moduleid"] + "\"><img src=\"../../Content/Images/Icon16/tag_blue.png\">" + dr["showname"] + "</a><i></i>");
                sb.Append("</li>");
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 权限授权提交事件
        /// </summary>
        /// <param name="ModuleId">访问权限值</param>
        /// <param name="ModuleButtonId">操作权限值</param>
        /// <param name="ViewDetailId">视图权限值</param>
        /// <param name="ObjectId">对象ID</param>
        /// <param name="Category">分类</param>
        /// <returns></returns>
        public ActionResult AuthorizedSubmit(string ModuleId, string ModuleButtonId, string ViewDetailId, string ObjectId, string Category)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                List<DbParameter> parameter = new List<DbParameter>();
                parameter.Add(DbFactory.CreateDbParameter("@ObjectId", ObjectId));
                parameter.Add(DbFactory.CreateDbParameter("@Category", Category));
                #region 访问
                string[] arrayModuleId = ModuleId.Split(',');
                StringBuilder sbDelete_Module = new StringBuilder("delete from Base_ModulePermission where ObjectId = @ObjectId AND Category=@Category");
                database.ExecuteBySql(sbDelete_Module, parameter.ToArray(), isOpenTrans);
                int index = 1;
                foreach (var item in arrayModuleId)
                {
                    if (item.Length > 0)
                    {
                        Base_ModulePermission entity = new Base_ModulePermission();
                        entity.ModulePermissionId = CommonHelper.GetGuid;
                        entity.ObjectId = ObjectId;
                        entity.Category = Category;
                        entity.ModuleId = item;
                        entity.SortCode = index;
                        entity.Create();
                        database.Insert(entity, isOpenTrans);
                        index++;
                    }
                }
                #endregion

                #region 操作
                string[] arrayModuleButtonId = ModuleButtonId.Split(',');
                StringBuilder sbDelete_Button = new StringBuilder("delete from Base_ButtonPermission where ObjectId = @ObjectId AND Category=@Category");
                database.ExecuteBySql(sbDelete_Button, parameter.ToArray(), isOpenTrans);
                index = 1;
                foreach (var item in arrayModuleButtonId)
                {
                    if (item.Length > 0)
                    {
                        string[] stritem = item.Split('|');
                        Base_ButtonPermission entity = new Base_ButtonPermission();
                        entity.ButtonPermissionId = CommonHelper.GetGuid;
                        entity.ObjectId = ObjectId;
                        entity.Category = Category;
                        entity.ModuleButtonId = stritem[0];
                        entity.ModuleId = stritem[0];
                        entity.SortCode = index;
                        entity.Create();
                        database.Insert(entity, isOpenTrans);
                        index++;
                    }
                }
                #endregion

                #region 视图
                string[] arrayViewDetailId = ViewDetailId.Split(',');
                StringBuilder sbDelete_View = new StringBuilder("delete from Base_ViewPermission where ObjectId = @ObjectId AND Category=@Category");
                database.ExecuteBySql(sbDelete_View, parameter.ToArray(), isOpenTrans);
                index = 1;
                foreach (var item in arrayViewDetailId)
                {
                    if (item.Length > 0)
                    {
                        string[] stritem = item.Split('|');
                        Base_ViewPermission entity = new Base_ViewPermission();
                        entity.ViewPermissionId = CommonHelper.GetGuid;
                        entity.ObjectId = ObjectId;
                        entity.Category = Category;
                        entity.ViewId = stritem[0];
                        entity.ModuleId = stritem[1];
                        entity.SortCode = index;
                        entity.Create();
                        database.Insert(entity, isOpenTrans);
                        index++;
                    }
                }
                #endregion
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 分配权限 批量
        #endregion

        #region 分配用户
        /// <summary>
        /// 根据部门Id加载用户视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult AllotUser()
        {
            return View();
        }
        /// <summary>
        /// 根据公司Id/部门Id加载用户视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult AllotMember()
        {
            return View();
        }
        public ActionResult AndElsePosition()
        {
            return View();
        }
        /// <summary>
        /// 根据公司Id加载用户列表
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// <returns></returns>
        public ActionResult MemberList(string CompanyId, string DepartmentId, string ObjectId, string Category)
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = base_objectuserrelationbll.GetList(CompanyId, DepartmentId, ObjectId, Category);
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";
                    if (!string.IsNullOrEmpty(item["objectid"].ToString()))//判断是否选中
                    {
                        strchecked = "selected";
                    }
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" id=\"" + item["userid"] + "\" title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "'><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }

        /// <summary>
        /// 质量内部过程检验表单，选择人员
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="bindType">绑定人员</param>
        /// <returns></returns>
        public ActionResult GetQASelectUsers(string KeyValue, string BindType)
        {
            StringBuilder sb = new StringBuilder();
            string mmSQL = @"SELECT a.*,
departcode=(select b.Code from Base_Department b where a.departmentid=b.departmentid)
FROM Base_User a where RealName in (
'刘刚',
'蔡冬飞',
'潘留富',
'蒋志烨',
'郑红',
'权昭君',
'王庆',
'杨青',
'周珈成',
'李世龙',
'钱律',
'曾林康',
'袁奇',
'杭焱斌',
'杨文兴',
'高宏杰',
'陈桂平',
'鲍冬梅',
'吴天笑',
'姜亚云',
'王磊'
) order by a.sortcode asc";
            DataTable mmDT_责任人 = DataFactory.Database().FindTableBySql(mmSQL);

            mmSQL = @"SELECT a.*,
departcode=(select b.Code from Base_Department b where a.departmentid=b.departmentid)
FROM Base_User a where RealName in (
'杨邑',
'薛慧颖',
'张星',
'谢冰',
'吴斯炜'
) order by a.sortcode asc";
            DataTable mmDT_检验员 = DataFactory.Database().FindTableBySql(mmSQL);


            mmSQL = string.Format(@"select * from 质检_内部过程检验 where 质检_内部过程检验ID = '{0}'", KeyValue);
            DataTable mmDT_已选人 = DataFactory.Database().FindTableBySql(mmSQL);
            List<string> selectedList = new List<string>();
            if (DataHelper.IsExistRows(mmDT_已选人))
            {
                if (BindType == "责任人" && mmDT_已选人.Rows[0]["责任人"]!=DBNull.Value)
                {
                    string[] users_责任人 = mmDT_已选人.Rows[0]["责任人"].ToString().Split(',');
                    foreach (string item in users_责任人)
                    {
                        selectedList.Add(item);
                    }
                }
                if (BindType == "检验员" && mmDT_已选人.Rows[0]["检验员"] != DBNull.Value)
                {
                    string[] users_检验员 = mmDT_已选人.Rows[0]["检验员"].ToString().Split(',');
                    foreach (string item in users_检验员)
                    {
                        selectedList.Add(item);
                    }
                }
            }
            
            if (BindType == "责任人" && DataHelper.IsExistRows(mmDT_责任人))
            {
                foreach (DataRow item in mmDT_责任人.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";

                    if (selectedList.Contains(item["realName"].ToString()))
                    {
                        strchecked = "selected";
                    }
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" mobile=\"" + item["mobile"] + "\" CodeProduct=\"" + item["ControlCode"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            if (BindType == "检验员" && DataHelper.IsExistRows(mmDT_检验员))
            {
                foreach (DataRow item in mmDT_检验员.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";

                    if (selectedList.Contains(item["realName"].ToString()))
                    {
                        strchecked = "selected";
                    }
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" mobile=\"" + item["mobile"] + "\" CodeProduct=\"" + item["ControlCode"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }


            return Content(sb.ToString());
        }

        public ActionResult MemberListAll()//获取所有用户
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = base_objectuserrelationbll.GetListAll();

            List<string> selectedList = null;
            if (Request["TaskID"] != null && Request["IdControl"] != null)
            {
                string mmSQL = "select * from S_TimerTask where id = '" + Request["TaskID"].ToString() + "'";
                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                if (mmDT != null && mmDT.Rows.Count > 0 && mmDT.Rows[0][Request["IdControl"]] != DBNull.Value)
                {
                    string MessageUsers = mmDT.Rows[0][Request["IdControl"].ToString()].ToString();
                    string[] MessageUsersList = MessageUsers.Split(',');
                    selectedList = new List<string>();
                    foreach (string item in MessageUsersList)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            selectedList.Add(item);
                        }

                    }
                }

            }

            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";

                    if (selectedList != null && selectedList.Contains(item["userid"].ToString()))//判断是否选中
                    {
                        strchecked = "selected";
                    }
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    //sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" postname=\"" + item["postname"] + "\" mobile=\"" + item["mobile"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" mobile=\"" + item["mobile"] + "\" CodeProduct=\"" + item["ControlCode"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");

                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }

        public ActionResult MemberListAllContainLZ()//获取所有用户包含已离职人员
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = base_objectuserrelationbll.GetListAllContainYLZ();
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";

                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" mobile=\"" + item["mobile"] + "\" CodeProduct=\"" + item["ControlCode"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");

                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 获取自己部门的人员信息
        /// </summary>
        /// <returns></returns>
        public ActionResult MemberListAllDepartment()//获取所有用户
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = base_objectuserrelationbll.GetListAllDepartment();
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";
                    //if (!string.IsNullOrEmpty(item["objectid"].ToString()))//判断是否选中
                    //{
                    //    strchecked = "selected";
                    //}
                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" postname=\"" + item["postname"] + "\" mobile=\"" + item["mobile"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 添加用户 - 提交事件
        /// </summary>
        /// <param name="UserId">选中用户ID: 1,2,3,4,5,6</param>
        /// <param name="ObjectId"></param>
        /// <param name="Category"></param>
        /// <returns></returns>
        public ActionResult AuthorizedMember(string UserId, string ObjectId, string Category)
        {
            try
            {
                string[] array = UserId.Split(',');
                int IsOk = base_objectuserrelationbll.BatchAddMember(array, ObjectId, Category);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }

        /// <summary>
        /// 添加用户 - 提交事件
        /// </summary>
        /// <param name="UserId">选中用户ID: 1,2,3,4,5,6</param>
        /// <param name="ObjectId"></param>
        /// <param name="Category"></param>
        /// <returns></returns>
        public ActionResult BatchAddObjectMember(string UserId, string ObjectId, string Category)
        {
            try
            {
                string[] array = ObjectId.Split(',');
                int IsOk = base_objectuserrelationbll.BatchAddObjectNotDelete(UserId, array, Category);
                //2018/11/12新添加发送邮件部分
                /*  Base_User base_user = new Base_User();
                  base_user  = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + UserId + "'");
                  //待发送到的人
                 Base_UserBll base_userbll = new Base_UserBll();

                  string content = base_userbll.GetEmail(UserId, base_user, "下列即将入有所延迟，请注意，谢谢！");
                  List<string> mailsTo = new List<string>();
                  mailsTo.Add("Lewis.Wei@herm-archer.com");
                  if (true)
                  {
                      HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, null, null, null, "游遍全世界", content);

                      return Content(new JsonMessage { Success = true, Code = "1", Message = "延迟" }.ToString());

                  }*/
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功。" }.ToString());


            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        public ActionResult ClearPostInfo(string UserId, string Category)
        {
            try
            {
                base_objectuserrelationbll.ClearPostInfo(UserId, Category);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 分配用户角色 批量
        /// <summary>
        /// 分配用户角色 批量
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult AllotMemberRoleBatch()
        {
            return View();
        }
        #endregion

        #region 分配用户岗位 批量
        /// <summary>
        /// 分配用户岗位 批量
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult AllotMemberPostBatch()
        {
            return View();
        }
        #endregion
        #region  选择兼职岗位
        public ActionResult AndElsePositionBatchEdit(string userid)
        {
            ViewBag.userid = userid;

            return View();
        }
        #endregion
        #region 各阶层数据列表
        //根据部门查岗位列表
        public ActionResult AllPostList(string DepartmentId)
        {
            List<Base_Post> postList = new List<Base_Post>();
            postList = DataFactory.Database().FindListBySql<Base_Post>("select * from Base_Post b ,Base_Department d  where b.DepartmentId=d.DepartmentId  and b.DepartmentId='" + DepartmentId.Trim() + "'");
            var json = new
            {
                rows = postList
            };
            return Content(json.ToJson());
        }
        #endregion
        #region 数据范围
        /// <summary>
        /// 数据范围
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult ScopePermission()
        {
            return View();
        }
        /// <summary>
        /// 加载授权项目
        /// </summary>
        /// <returns></returns>
        /* old   _ScopePermission 中引用
        public ActionResult ScopeAuthorizedProject()
        {
            StringBuilder sbHtml = new StringBuilder();
            List<Base_Module> list = base_modulebll.GetList().FindAll(t => t.DataScope == 1);
            int index = 0;
            string leftselected = "class=\"leftselected\"";
            foreach (Base_Module entity in list)
            {
                if (index > 0)
                    leftselected = "";
                sbHtml.Append("<li>");
                sbHtml.Append("    <div ModuleId=\"" + entity.ModuleId + "\"  " + leftselected + ">");
                sbHtml.Append("        <img src=\"../../Content/Images/Icon16/" + entity.Icon + "\"><span>" + entity.FullName + "</span>");
                sbHtml.Append("    </div>");
                sbHtml.Append("</li>");
                index++;
            }
            return Content(sbHtml.ToString());
            //StringBuilder sbJson = new StringBuilder();
            //List<Base_Module> list = base_modulebll.GetList().FindAll(t => t.DataScope == 1);
            //if (list.Count > 0 )
            //{
            //    foreach (Base_Module entity in list)
            //    {
            //        sbJson.Append("{");
            //        sbJson.Append("\"id\":\"" + entity.ModuleId + "\",");
            //        sbJson.Append("\"text\":\"" + entity.FullName + "\",");
            //        sbJson.Append("\"value\":\"" + entity.Code + "\",");
            //        sbJson.Append("\"isexpand\":true,");
            //        sbJson.Append("\"img\":\"/Content/Images/Icon16/" + entity.Icon + "\",");
            //        sbJson.Append("\"hasChildren\":false");
            //        sbJson.Append("},");
            //    }
            //    sbJson = sbJson.Remove(sbJson.Length - 1, 1);
            //}
            //StringBuilder strJson = new StringBuilder();
            //strJson.Append("[{");
            //strJson.Append("\"id\":\"0\",");
            //strJson.Append("\"text\":\"授权项目\",");
            //strJson.Append("\"value\":\"0\",");
            //strJson.Append("\"isexpand\":true,");
            //strJson.Append("\"img\":\"/Content/Images/Icon16/change_password.png\",");
            //strJson.Append("\"hasChildren\":true,");
            //strJson.Append("\"ChildNodes\":[" + sbJson + "]");
            //strJson.Append("}]");
            //return Content(strJson.ToString());
        }
        */
        public ActionResult ScopeAuthorizedProject()//new
        {
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            List<Base_Module> list = base_modulebll.GetModuleList().FindAll(t => t.DataScope == 1);
            Base_Module bm_entity = base_modulebll.Repository().FindEntity("9f8ce93a-fc2d-4914-a59c-a6b49494108f");//快速开发平台
            list.Add(bm_entity);

            string[] bmid = { "b29cabd8-ffb6-4d34-9d08-ee1dba2b5b6b", "e84c0fca-d912-4f5c-a25e-d5765e33b0d2", "cef74b80-24a5-4d77-9ede-bbbc75cdb431", "eb0c4d65-4757-4892-b2e9-35882704e592", "b863d076-37bb-45aa-8318-37942026921e", "58e86c4c-8022-4d30-95d5-b3d0eedcc878", "fea829f4-fe24-4c5c-9b91-6da2b9e87fee" };//公司管理,部门管理,角色管理,岗位管理,用户组管理,用户管理,组织架构
                                                                                                                                                                                                                                                                                                                       //for (int i = 0; i < bmid.Length; i++)
                                                                                                                                                                                                                                                                                                                       //{
                                                                                                                                                                                                                                                                                                                       //    Base_Module _entity = base_modulebll.Repository().FindEntity(bmid[i]);
                                                                                                                                                                                                                                                                                                                       //    list.Remove(_entity);//特殊的模块显示特殊的数据范围，无法批量修改。去除特殊模块。
                                                                                                                                                                                                                                                                                                                       //}
                                                                                                                                                                                                                                                                                                                       //List<Base_Module> _list = base_modulebll.GetModuleList().FindAll(t => t.ParentId == "6f757aee-0bcc-406d-938e-fa2a3043dc68");//基础资料
                                                                                                                                                                                                                                                                                                                       //foreach (Base_Module entity in _list)
                                                                                                                                                                                                                                                                                                                       //{
                                                                                                                                                                                                                                                                                                                       //    list.Remove(entity);//无效
                                                                                                                                                                                                                                                                                                                       //}

            foreach (Base_Module entity in list)
            {
                if (bmid.Contains(entity.ModuleId))
                {
                    continue;
                }
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = entity.ModuleId;
                tree.text = entity.FullName;
                tree.value = entity.ModuleId;
                tree.checkstate = 0;
                tree.showcheck = true;
                tree.isexpand = true;
                tree.complete = true;
                tree.img = entity.Icon != null ? "/Content/Images/Icon16/" + entity.Icon : "/Content/Images/Icon16/application_view_icons.png";
                if (entity.ModuleId != "9f8ce93a-fc2d-4914-a59c-a6b49494108f")
                {
                    tree.hasChildren = false;
                    tree.parentId = "9f8ce93a-fc2d-4914-a59c-a6b49494108f";
                }
                else
                {
                    tree.hasChildren = true;
                    tree.parentId = "0";
                }

                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 授权提交事件
        /// </summary>
        /// <param name="ScopeType">范围类型:1-显示设置；2-条件设置</param>
        /// <param name="ModuleId">模块Id</param>
        /// <param name="ResourceId">对什么资源Id</param>
        /// <param name="ObjectId">对象ID</param>
        /// <param name="Category">分类</param>
        /// <returns></returns>
        /* old   _ScopePermission 中引用
        public ActionResult ScopeAuthorizedSubmit(string ScopeType, string ModuleId, string ResourceId, string ObjectId, string Category)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                Hashtable htDelete = new Hashtable(); 
                htDelete["ModuleId"] = ModuleId; 
                htDelete["ObjectId"] = ObjectId; 
                htDelete["Category"] = Category;
                database.Delete("Base_DataScopePermission", htDelete, isOpenTrans);
                string[] arrayResourceId = ResourceId.Split(',');
                int index = 1;
                foreach (var item in arrayResourceId)
                {
                    if (item.Length > 0)
                    {
                        Base_DataScopePermission entity = new Base_DataScopePermission();
                        entity.DataScopePermissionId = CommonHelper.GetGuid;
                        entity.ObjectId = ObjectId;
                        entity.Category = Category;
                        entity.ModuleId = ModuleId;
                        entity.ResourceId = item;
                        entity.ScopeType = ScopeType;
                        entity.SortCode = index;
                        entity.Create();
                        database.Insert(entity, isOpenTrans);
                        index++;
                    }
                }
                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        */
        public ActionResult ScopeAuthorizedSubmit(string ScopeType, string ModuleId, string ResourceId, string ObjectId, string Category)//new
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                string[] arrayModuleId = ModuleId.Split(',');
                foreach (var _item in arrayModuleId)
                {
                    if (_item.Length > 0)
                    {
                        Hashtable htDelete = new Hashtable();
                        htDelete["ModuleId"] = _item;
                        htDelete["ObjectId"] = ObjectId;
                        htDelete["Category"] = Category;
                        database.Delete("Base_DataScopePermission", htDelete, isOpenTrans);
                        string[] arrayResourceId = ResourceId.Split(',');
                        int index = 1;
                        foreach (var item in arrayResourceId)
                        {
                            if (item.Length > 0)
                            {
                                Base_DataScopePermission entity = new Base_DataScopePermission();
                                entity.DataScopePermissionId = CommonHelper.GetGuid;
                                entity.ObjectId = ObjectId;
                                entity.Category = Category;
                                entity.ModuleId = _item;
                                entity.ResourceId = item;
                                entity.ScopeType = ScopeType;
                                entity.SortCode = index;
                                entity.Create();
                                database.Insert(entity, isOpenTrans);
                                index++;
                            }
                        }
                    }
                }

                database.Commit();
                return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }

        #region 公司管理
        /// <summary>
        /// 加载公司
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeCompanyList(string ObjectId, string Category)
        {
            string ModuleId = "b29cabd8-ffb6-4d34-9d08-ee1dba2b5b6b";
            //DataTable DataList = base_datascopepermissionbll.GetScopeCompanyList(ModuleId, ObjectId, Category);
            DataTable DataList = base_datascopepermissionbll.GetScopeDepartmentList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow item in DataList.Rows)
                {
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid = '" + item["companyid"].ToString() + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = item["companyid"].ToString();
                    tree.text = item["fullname"].ToString();
                    tree.value = item["code"].ToString();
                    tree.checkstate = item["objectid"].ToString() != "" ? 1 : 0;
                    tree.showcheck = true;
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    tree.parentId = item["parentid"].ToString();
                    if (item["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    TreeList.Add(tree);
                }
            }
            else
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = "";
                tree.text = "<span style='color:red'>没有找到您要的相关数据...</span>";
                tree.value = "";
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = false;
                tree.parentId = "0";
                tree.img = "/Content/Images/Icon32/database_red.png";
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion

        #region 部门管理
        /// <summary>
        /// 加载部门
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeDepartmentList(string ObjectId, string Category, string ModuleId = "e84c0fca-d912-4f5c-a25e-d5765e33b0d2")
        {
            //string ModuleId = "e84c0fca-d912-4f5c-a25e-d5765e33b0d2";
            if (string.IsNullOrEmpty(ModuleId))
            {
                ModuleId = "e84c0fca-d912-4f5c-a25e-d5765e33b0d2";
            }

            DataTable DataList = base_datascopepermissionbll.GetScopeDepartmentList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                // 手动加上根节点id（如果DataList中不包含根节点id）
                int addCompanyId = 1;
                foreach (DataRow row in DataList.Rows)
                {
                    if (row["parentid"].ToString() == "0")
                    {
                        addCompanyId = 0;
                        break;
                    }
                }
                if (addCompanyId == 1)
                {
                    DataTable dt = DataFactory.Database().FindTableBySql(@"select CompanyId,CompanyId AS DepartmentId,Code,FullName,ParentId,SortCode,'Company' AS Sort from Base_Company where ParentId='0'");
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = DataList.NewRow();
                        row["companyid"] = dt.Rows[0]["companyid"].ToString();
                        row["departmentid"] = dt.Rows[0]["departmentid"].ToString();
                        row["code"] = dt.Rows[0]["code"].ToString();
                        row["fullname"] = dt.Rows[0]["fullname"].ToString();
                        row["parentid"] = dt.Rows[0]["parentid"].ToString();
                        row["sortcode"] = dt.Rows[0]["sortcode"].ToString();
                        row["sort"] = dt.Rows[0]["sort"].ToString();
                        DataList.Rows.Add(row);
                    }
                }
                //

                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        if (row["sort"].ToString() == "Company")
                        {
                            continue;
                        }
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion

        #region 角色管理
        /// <summary>
        /// 加载角色
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeRoleList(string ObjectId, string Category)
        {
            string ModuleId = "cef74b80-24a5-4d77-9ede-bbbc75cdb431";
            DataTable DataList = base_datascopepermissionbll.GetScopeRoleList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string RoleId = row["roleid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + RoleId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        if (row["sort"].ToString() == "Company")
                        {
                            continue;
                        }
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = RoleId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Roles")
                    {
                        tree.img = "/Content/Images/Icon16/role.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion

        #region 岗位管理
        /// <summary>
        /// 加载岗位
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopePostList(string ObjectId, string Category)
        {
            string ModuleId = "eb0c4d65-4757-4892-b2e9-35882704e592";
            DataTable DataList = base_datascopepermissionbll.GetScopePostList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string PostId = row["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + PostId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        if (row["sort"].ToString() == "Company" || row["sort"].ToString() == "Department")
                        {
                            continue;
                        }
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = PostId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    else if (row["sort"].ToString() == "Post")
                    {
                        tree.img = "/Content/Images/Icon16/outlook_new_meeting.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion

        #region 用户组管理
        /// <summary>
        /// 加载岗位
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeUserGroupList(string ObjectId, string Category)
        {
            string ModuleId = "b863d076-37bb-45aa-8318-37942026921e";
            DataTable DataList = base_datascopepermissionbll.GetScopeUserGroupList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string PostId = row["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + PostId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        if (row["sort"].ToString() == "Company" || row["sort"].ToString() == "Department")
                        {
                            continue;
                        }
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = PostId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    else if (row["sort"].ToString() == "UserGroup")
                    {
                        tree.img = "/Content/Images/Icon16/group_gear.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion

        #region 用户管理
        /// <summary>
        /// 加载用户
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeUserList(string ObjectId, string Category)
        {
            string ModuleId = "58e86c4c-8022-4d30-95d5-b3d0eedcc878";
            DataTable DataList = base_datascopepermissionbll.GetScopeUserList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string PostId = row["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + PostId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        if (row["sort"].ToString() == "Company" || row["sort"].ToString() == "Department")
                        {
                            continue;
                        }
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = PostId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    else if (row["sort"].ToString() == "User")
                    {
                        if (row["gender"].ToString() == "男")
                        {
                            tree.img = "/Content/Images/Icon16/user_green.png";
                        }
                        else if (row["gender"].ToString() == "女")
                        {
                            tree.img = "/Content/Images/Icon16/user_female.png";
                        }
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion


        #region 项目管理
        /// <summary>
        /// 加载项目
        /// <param name="ObjectId">对象主键</param>
        /// <param name="Category">对象分类:1-部门2-角色3-岗位4-群组5-项目</param>
        /// </summary>
        /// <returns></returns>
        public ActionResult ScopeProjectList(string ObjectId, string Category, string ModuleId = "f26a64be-e9e7-48c9-bd10-320c9c7f6227")
        {
            //string ModuleId = "e84c0fca-d912-4f5c-a25e-d5765e33b0d2";
            if (string.IsNullOrEmpty(ModuleId))
            {
                ModuleId = "f26a64be-e9e7-48c9-bd10-320c9c7f6227";

            }

            DataTable DataList = base_datascopepermissionbll.GetScopeProjectList(ModuleId, ObjectId, Category);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string DepartmentId = row["departmentid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + DepartmentId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    else
                    {
                        //if (row["sort"].ToString() == "Company")
                        //{
                        //    continue;
                        //}
                    }
                    if (row["parentid"].ToString() != "0")
                    {
                        tree.checkstate = row["objectid"].ToString() != "" ? 1 : 0;
                        tree.showcheck = true;
                    }
                    tree.id = DepartmentId;
                    tree.text = row["fullname"].ToString();
                    tree.value = row["code"].ToString();
                    tree.parentId = row["parentid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.hasChildren = hasChildren;
                    if (row["parentid"].ToString() == "0")
                    {
                        tree.img = "/Content/Images/Icon16/molecule.png";
                    }
                    else if (row["sort"].ToString() == "Company")
                    {
                        tree.img = "/Content/Images/Icon16/hostname.png";
                    }
                    else if (row["sort"].ToString() == "Department")
                    {
                        tree.img = "/Content/Images/Icon16/chart_organisation.png";
                    }
                    else if (row["sort"].ToString() == "Project")
                    {
                        tree.img = "/Content/Images/Icon16/qip_at_home.png";
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion
        #endregion

        #region 数据范围 批量
        #endregion

        #region 查看拥有权限
        /// <summary>
        /// 查看拥有成员 返回树JSON
        /// </summary>
        /// <param name="ObjectId"></param>
        /// <returns></returns>
        public ActionResult LookObjectUserList(string ObjectId)
        {
            StringBuilder sb = new StringBuilder();
            List<Base_User> ListData = base_objectuserrelationbll.GetUserList(ObjectId);
            if (ListData.Count > 0)
            {
                foreach (Base_User item in ListData)
                {
                    string Genderimg = "user_female.png";
                    if (item.Gender.ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    sb.Append("<li class=\"selected\">");
                    sb.Append("<a id=\"" + item.UserId + "\" title='工号：" + item.UserId + "\r\n账户：" + item.Account + "' style=\"height:37px;\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item.RealName + "</a><i></i>");
                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 查看拥有模块权限 返回树JSON
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <returns></returns>
        public ActionResult LookModulePermission(string ObjectId)
        {
            //如果ObjectId为空。自动获取当前登录用户拥有权限
            if (string.IsNullOrEmpty(ObjectId))
            {
                ObjectId = ManageProvider.Provider.Current().ObjectId;
            }
            DataTable dt = base_modulepermissionbll.GetModulePermission(ObjectId);
            string obj = ManageProvider.Provider.Current().ObjectId;
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow item in dt.Rows)
                {
                    string ModuleId = item["moduleid"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "ParentId = '" + ModuleId + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = item["moduleid"].ToString();
                    tree.text = item["fullname"].ToString();
                    tree.value = item["moduleid"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    tree.parentId = item["parentid"].ToString();
                    switch (tree.img = item["level"].ToString().Trim())
                    {
                        case "1":
                            tree.img = "/Content/Scripts/tree/images/icons/add.png";
                            break;
                        case "2":
                            tree.img = "/Content/Images/Icon16/file_extension_qbw.png";
                            break;
                        case "3":
                            tree.img = "/Content/Images/Icon16/file_extension_qxd.png";
                            break;
                        case "4":
                            tree.img = "/Content/Images/Icon16/file_extension_htm.png";
                            break;
                        default:

                            tree.img = item["icon"].ToString() != null ? "/Content/Images/Icon16/" + item["icon"].ToString() : item["icon"].ToString();
                            break;
                    }

                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 查看拥有按钮权限 返回树JSON
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <returns></returns>
        public ActionResult LookButtonePermission(string ObjectId)
        {
            //如果ObjectId为空。自动获取当前登录用户拥有权限
            if (string.IsNullOrEmpty(ObjectId))
            {
                ObjectId = ManageProvider.Provider.Current().ObjectId;
            }
            DataTable dt = base_buttonpermissionbll.GetButtonePermission(ObjectId);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow item in dt.Rows)
                {
                    string text = "";
                    if (item["Sort"].ToString() == "按钮")
                    {
                        if (item["Category"].ToString() == "1")
                        {
                            text = item["fullname"].ToString() + "（工具栏）";
                        }
                        else if (item["Category"].ToString() == "2")
                        {
                            text = item["fullname"].ToString() + "（右击栏）";
                        }
                    }
                    else
                    {
                        text = item["fullname"].ToString();
                    }
                    string id = item["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "ParentId = '" + id + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = item["id"].ToString();
                    tree.text = text;
                    tree.value = item["id"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    tree.parentId = item["parentid"].ToString();

                    switch (tree.img = item["level"].ToString().Trim())
                    {
                        case "0":
                            //按钮
                            tree.img = "/Content/Scripts/tree/images/icons/view.png";
                            break;
                        case "1":
                            tree.img = "/Content/Scripts/tree/images/icons/add.png";
                            break;
                        case "2":
                            tree.img = "/Content/Images/Icon16/file_extension_qbw.png";
                            break;
                        case "3":
                            tree.img = "/Content/Images/Icon16/file_extension_qxd.png";
                            break;
                        default:
                            tree.img = item["icon"].ToString() != null ? "/Content/Images/Icon16/" + item["icon"].ToString() : item["icon"].ToString();
                            break;
                    }


                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 查看拥有视图权限 返回树JSON
        /// </summary>
        /// <param name="ObjectId">对象主键</param>
        /// <returns></returns>
        public ActionResult LookViewPermission(string ObjectId)
        {
            //如果ObjectId为空。自动获取当前登录用户拥有权限
            if (string.IsNullOrEmpty(ObjectId))
            {
                ObjectId = ManageProvider.Provider.Current().ObjectId;
            }
            DataTable dt = base_viewpermissionbll.GetViewPermission(ObjectId);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(dt))
            {
                foreach (DataRow item in dt.Rows)
                {
                    string id = item["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(dt, "ParentId = '" + id + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    TreeJsonEntity tree = new TreeJsonEntity();
                    tree.id = item["id"].ToString();
                    tree.text = item["fullname"].ToString();
                    tree.value = item["id"].ToString();
                    tree.isexpand = true;
                    tree.complete = true;
                    tree.hasChildren = hasChildren;
                    tree.parentId = item["parentid"].ToString();
                    tree.img = item["icon"].ToString() != "" ? "/Content/Images/Icon16/" + item["icon"].ToString() : "/Content/Images/Icon16/tag_blue.png";
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        #endregion


        #region 单独的选择人员

        public ActionResult MemberListAllTo(string sum)//获取所有用户
        {
            StringBuilder sb = new StringBuilder();
            DataTable ListData = base_objectuserrelationbll.GetListAll();
            if (ListData != null && ListData.Rows.Count != 0)
            {
                foreach (DataRow item in ListData.Rows)
                {
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    string strchecked = "";
                    //if (!string.IsNullOrEmpty(item["objectid"].ToString()))//判断是否选中
                    //{
                    //    strchecked = "selected";
                    //}
                    string msg = "";
                    if (OA_show(item["realname"].ToString(), sum) == "")
                    {
                        msg = "暂无";
                    }
                    else
                    {
                        msg = OA_show(item["realname"].ToString(), sum);
                    }

                    sb.Append("<li class=\"" + item["departmentid"] + " " + strchecked + "\">");
                    //sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" postname=\"" + item["postname"] + "\" mobile=\"" + item["mobile"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "</a><i></i>");
                    sb.Append("<a class=\"a_" + strchecked + "\" departmentid=\"" + item["departmentid"] + "\" departmentname=\"" + item["departmentname"] + "\" departmentcode=\"" + item["departcode"] + "\" mobile=\"" + item["mobile"] + "\" CodeProduct=\"" + item["ControlCode"] + "\" id=\"" + item["userid"] + "\" code=\"" + item["code"] + "\"  title='工号：" + item["code"] + "\r\n账户：" + item["account"] + "\r\n今日请假：" + msg + " ' username=\"" + item["realname"] + "\"  email=\"" + item["email"] + "\"><img src=\"/Content/Images/Icon16/" + Genderimg + "\">" + item["realname"] + "【" + msg + "】" + "</a><i></i>");

                    sb.Append("</li>");
                }
            }
            return Content(sb.ToString());
        }

        private const string MyOaConnStr = "server=10.2.50.27;database=MYOA;uid=sa;pwd=H@tDat3;";
        public string OA_show(string name, string nusm)
        {
            string sqlHeaders = @"SELECT a.ID,a.UserName,a.Email,a.DeptId,b.DeptName 
                FROM dbo.S_User a INNER JOIN dbo.S_Department b
                ON a.DeptId=b.ID
                WHERE a.Marks='1' AND a.State IN('1','2') AND a.IsHeader='1'";
            DateTime dat = DateTime.Now;
            int max = 0;
            while (max < 30)
            {
                dat = dat.AddDays(1);
                max++;
            }


            string word = dat.ToString("yyyy-MM-dd");
            string time = DateTime.Now.ToString("yyyy-MM-dd");
            string sqlData = @"
select * from (
select *,SUBSTRING(rename,charindex('(',rename)+1,charindex(')',rename)-charindex('(',rename)-1)  Name from (
SELECT  dp.EDeptName ,u.EUserName + ' ('+ u.UserName + ')' rename  ,  dp.ID DeptId,   u.Header ,
                fp.item52 WorkNum , fp.item35 StartDay,  fp.item18 EndDay ,case when fp.item97<=8 then fp.item97 when  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)=8 then  item97/(DATEDIFF(DAY,ITEM35,ITEM18)+1)
				else item97   end as item97 ,
				DATEDIFF(DAY, CAST(item35 AS DATE), CAST(item18 AS DATE)) + 1 AllRest , 
                CASE WHEN DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 < 0 
                THEN 0
                ELSE DATEDIFF(DAY, CAST(item35 AS DATE), GETDATE()) + 1 
                END YetDays ,
                fp.item39 RestType , fp.ITEM82 ApprovalType
                FROM    FlowProd.dbo.ART00091374030279573_Ins fp
                INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = fp.item52  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
                WHERE   ( ITEM82 in ('主管审批通过','人事确认通过','人事确定餐补完成')) 
                AND DATEDIFF(DAY, GETDATE(), CAST(item18 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item35 AS DATE)) <= 21 
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=ITEM113 )),item54 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from(
SELECT a.item54,a.InsID,a.item55,a.item33,ITEM113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)) from  FlowProd.dbo.ART00191428915005800_Ins a 
  left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
   where DATEDIFF(DAY, GETDATE(), CAST(a.ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(a.item33 AS DATE)) <= 21 
   ) t
union all
select EDeptName=(select EDeptName from MYOA.dbo.S_Department where ID=(	select DeptId from MYOA.dbo.S_User where WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName) )),Name,DeptId,Header,WorkNum=(select WorkNum from MYOA.dbo.S_User where FlowProd.DBO.GET_ZNSTR(Name)like UserName),StartDay,EndDay,item97,item99,allrest,RestType,ApprovalType from(

 select '' EDeptName,value1 Name,InsID DeptId,'' Header,ITEM113 WorkNum,ITEM33 StartDay,ITEM33 EndDay,item97,'' item99,'' allrest,'外公务外出' RestType,'人事餐补确认' ApprovalType  from  (
SELECT *
FROM(
    SELECT a.InsID,a.ITEM55,a.item33,a.item113,item97=(CONVERT(decimal, case when a.item63='' then CONVERT(decimal, datediff(hour,'2019-12-11 '+a.item46+':'+ a.item48  ,'2019-12-11 '+a.item50+':'+ a.item52 )) else a.item63  end)),[value] = CONVERT(xml,'<root><v>' + REPLACE(item122, ';', '</v><v>') + '</v></root>') FROM  FlowProd.dbo.ART00191428915005800_Ins a
	 left join  FlowProd.dbo.ART00361547694259986_Ins b on a.item6=b.item86 left join  FlowProd.dbo.ART00351547692453069_Ins c on a.item6=c.item102 
	 where item122!=''

)A
OUTER APPLY(
    SELECT value1 = N.v.value('.', 'varchar(100)') FROM A.[value].nodes('/root/v') N(v)
)B ) s  where DATEDIFF(DAY, GETDATE(), CAST(ITEM33 AS DATE)) >= 0 AND DATEDIFF(DAY, GETDATE(), CAST(item33 AS DATE)) <= 21  ) t
union all
   select 
   dp.EDeptName , u.EUserName + ' ('+ u.UserName + ')' Name ,  dp.ID DeptId,   u.Header ,
    ITEM2 as WorkNum, ITEM11 as  StartDay,ITEM11 as EndDay,ITEM12 as item97,
	1 as AllRest, 1 as YetDays,
	'调休' as RestType,'人事确认通过' as ApprovalType
                                            from FlowProd.dbo.ART00421513684172713ITEM57 ins
											INNER JOIN MYOA.dbo.S_User u ON u.WorkNum = ins.item2  AND ( u.[State] = '1'  OR u.[State] = '2' ) AND u.Marks = 1
                INNER JOIN MYOA.dbo.S_Department dp ON dp.ID = u.DeptId AND dp.Marks = 1 
											 where (
          SELECT State FROM FlowProd.dbo.task c
  
          where tskid = (
          select TskID from FlowProd.dbo.task b where TskID = (
  
          select top 1 TskID from FlowProd.dbo.Task_ArtIns a where ins.InsID = a.InsID order by TskID desc
          )
        ))= 'complete'  and (issf is null or  issf ='') and ITEM11!='2000-01-01' and ITEM11>='" + time.Replace('-', '/') + @"' and ITEM11<='" + word.Replace('-', '/') + @"' and item12<>0   ) t  ) k where name='" + name + "'  ORDER BY EDeptName,Name,StartDay ";

            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, MyOaConnStr);
            DataTable restDt = dam.ExecuteQueryTable(sqlData);
            DataTable dtHeaders = dam.ExecuteQueryTable(sqlHeaders);
            DataTable excelDt = new DataTable();
            excelDt.Columns.Add("DeptName", typeof(string));
            excelDt.Columns.Add("Name", typeof(string));
            excelDt.Columns.Add("WorkNum", typeof(string));


            for (int i = 0; i < 30; i++)
            {
                excelDt.Columns.Add(i.ToString(), typeof(string));
            }

            DateTime today = DateTime.Now.Date;
            DataRow dr = excelDt.NewRow();
            dr["DeptName"] = "部门";
            dr["Name"] = "姓名";
            dr["WorkNum"] = "工号";
            for (int i = 0; i < 30; i++)
            {
                string times = today.AddDays(i).ToString("MM/dd") + "(" + CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(today.AddDays(i).DayOfWeek).Substring(2, 1) + ")";

                dr[i.ToString()] = times;

            }
            excelDt.Rows.Add(dr);
            DataTable dpExDt = new DataTable();

            GetExcelTable(restDt, excelDt);
            if (excelDt.Rows.Count > 0)
            {
                string html = "";
                for (int i = 0; i < excelDt.Rows.Count; i++)
                {
                    if (excelDt.Rows[i][1].ToString() == name)
                    {
                        DateTime d1 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                        DateTime d2 = Convert.ToDateTime(DateTime.Now.AddDays(Convert.ToInt32(nusm)).ToString("yyyy-MM-dd"));
                        int days = (d2 - d1).Days;
                        string sds = excelDt.Rows[i]["" + days + ""].ToString();
                        html = excelDt.Rows[i]["" + days + ""].ToString();
                    }
                }
                return html == "--" ? "暂无" : html;
            }
            return "暂无";
        }
        private void GetExcelTable(DataTable restDt, DataTable excelDt)
        {
            DateTime today = DateTime.Now.Date;
            string tmpName = string.Empty;
            DataRow dr = null;
            int num = 0;
            foreach (DataRow restDr in restDt.Rows)
            {
                if (string.IsNullOrEmpty(tmpName) || !tmpName.Equals(restDr["Name"].ToString()))
                {
                    if (dr != null)
                    {
                        excelDt.Rows.Add(dr);
                    }
                    dr = excelDt.NewRow();
                    dr["DeptName"] = restDr["EDeptName"].ToString();
                    dr["Name"] = restDr["Name"].ToString();
                    dr["WorkNum"] = restDr["WorkNum"].ToString();

                    double istime = Convert.ToDouble(restDr["item97"].ToString());
                    double sum = Convert.ToDouble(restDr["item97"].ToString());

                    for (int i = 0; i < 30; i++)
                    {
                        string isname = restDr["RestType"].ToString().Substring(0, 1);


                        string text = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        if (text != "--")
                        {
                            if (Convert.ToDouble(istime) > 8)
                            {
                                if ((istime - (8 * num)) >= 8)
                                {
                                    sum = 8;
                                    num++;
                                }
                                else
                                {
                                    sum = istime - (8 * num);
                                    num = 0;
                                }
                            }
                        }
                        dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? sum.ToString() + "（" + isname + "）" : "--";
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓").Replace("按", "调");

                    }
                    tmpName = restDr["Name"].ToString();
                }
                else
                {
                    DateTime nsd = Convert.ToDateTime(restDr["StartDay"]);
                    int diffDays = new TimeSpan(nsd.Ticks - today.Ticks).Days;

                    for (int i = diffDays; i < 30; i++)
                    {
                        double istime = Convert.ToDouble(restDr["item97"].ToString());
                        string isname = restDr["RestType"].ToString().Substring(0, 1);
                        string oldType = dr[i.ToString()].ToString();
                        if (!oldType.Equals("--") && !string.IsNullOrEmpty(oldType))
                        {
                            dr[i.ToString()] = oldType + "," + (IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? restDr["item97"].ToString() + "（" + isname + "）" : "--");
                        }
                        else
                        {
                            dr[i.ToString()] = IsRestDay(today.AddDays(i), restDr["StartDay"].ToString(), restDr["EndDay"].ToString()) ? restDr["item97"].ToString() + "（" + isname + "）" : "--";
                        }
                        dr[i.ToString()] = dr[i.ToString()].ToString().Replace("去", "清仓");
                    }
                }
            }
            if (dr != null)
            {
                excelDt.Rows.Add(dr);
            }
        }
        private bool IsRestDay(DateTime today, string start, string end)
        {
            bool flg = false;
            DateTime startDay = Convert.ToDateTime(start);
            DateTime endDay = Convert.ToDateTime(end);
            if (today.CompareTo(startDay) >= 0 && today.CompareTo(endDay) <= 0)
            {
                flg = true;
            }
            return flg;
        }
        private string GetStrTable(DataTable excelDt)
        {
            string tableStyle = @"style='border:1px solid black;border-collapse:collapse;'";
            string headStyle = @"style='border:1px solid black;text-align:center; background-color:#77DDFF;padding: 0 5px;font-weight: bold;'";
            string tdStyle = @"style='border:1px solid black;text-align:center;padding: 0 5px;'";
            StringBuilder strTable = new StringBuilder();
            strTable.AppendFormat("<table {0}>", tableStyle);
            DataAccessManager dam = DataAccessFactory.Create(DBType.DBSqlServer, MyOaConnStr);
            string strSql = "select ConfigurationValue from S_System_Configuration where ID='201810101105010032' or ID='201810101105010033'";
            DataTable restDt = dam.ExecuteQueryTable(strSql.ToString());
            //DateTime dtDecide = Convert.ToDateTime(strDate);
            //string strChange = dtDecide.ToString("MM/dd");
            Hashtable ht = new Hashtable();
            for (int i = 0; i < excelDt.Rows.Count; i++)
            {
                var dr = excelDt.Rows[i];
                //if (excelDt.Rows[i])
                //{
                //    continue;
                //}
                var style = tdStyle;
                if (i == 0)
                {
                    style = headStyle;
                }
                strTable.Append("<tr>");
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["DeptName"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["Name"]);
                strTable.AppendFormat("<td {0}>{1}</td>", style, dr["WorkNum"]);
                int m = 1;

                for (int k = 0; k < 30; k++)
                {
                    if (m == 23)
                    {
                        break;
                    }
                    if (ht.Contains(k.ToString()))
                    {
                        continue;
                    }
                    string dsds = dr[k.ToString()].ToString();
                    string Hr = "";
                    int num = 0;
                    if (dsds.Contains("一") || dsds.Contains("二") || dsds.Contains("三") || dsds.Contains("四") || dsds.Contains("五") || dsds.Contains("六") || dsds.Contains("日"))
                    {
                        string Rat = DateTime.Now.ToString("yyyy/") + dr[k.ToString()].ToString().Substring(0, 5);
                        string time = Convert.ToDateTime(Rat).ToString("yyyy-MM-dd");
                        string sqls = string.Format(@"select * from [10.2.50.32].YZDB_LJQXTBGZS.[dbo].S_SelectionDate where HrTime = '{0}'", time);
                        DataTable rows = dam.ExecuteQueryTable(sqls);

                        if (rows.Rows.Count > 0)
                        {
                            Hr = rows.Rows[0]["State"].ToString();
                        }
                        num = rows.Rows.Count;
                    }


                    //if (!dr[k.ToString()].ToString().Contains("六") && !dr[k.ToString()].ToString().Contains("日"))
                    //{
                    if (!Hr.Contains("法定"))
                    {
                        if (!restDt.Rows[0][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            DateTime tvy = DateTime.Now;
                            string vyt = "2019-10-07";
                            string gyname = dr[k.ToString()].ToString();
                            if (tvy < Convert.ToDateTime(vyt))
                            {
                                if (k == 1 || k == 2 || k == 3 || k == 4 || k == 7)
                                {
                                    m++;
                                }
                                else
                                {
                                    strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                    m++;
                                }
                            }
                            else
                            {
                                string abc = dr[k.ToString()].ToString();
                                strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                                m++;
                            }
                        }



                    }
                    else
                    {
                        if (restDt.Rows[1][0].ToString().Contains(dr[k.ToString()].ToString().Split('(')[0]))
                        {
                            string abc = dr[k.ToString()].ToString();
                            strTable.AppendFormat("<td {0}>{1}</td>", style, dr[k.ToString()]);
                            m++;
                        }
                        else
                        {
                            if (!ht.Contains(k.ToString()))
                            {
                                excelDt.Columns.Remove(k.ToString());
                                ht.Add(k.ToString(), k.ToString());
                            }
                        }
                    }
                }
                strTable.Append("</tr>");
            }
            strTable.Append(@"</table>");

            return strTable.ToString();
        }
        #endregion
    }
}
