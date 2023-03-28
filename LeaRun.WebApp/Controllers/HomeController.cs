using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using Microsoft.AspNet.SignalR;

using System.Data.Common;
using System.Text;
using LeaRun.WebApp.Hubs;
using LeaRun.Entity.EntityModel;
using System.IO;
using LeaRun.Utilities.Base.Model;

namespace LeaRun.WebApp.Controllers
{
    public class HomeController : Controller
    {
        //protected static IHubContext NotifyHubContext = GlobalHost.ConnectionManager.GetHubContext<NotifyHub>();

        public Base_ModuleBll base_modulebll = new Base_ModuleBll();
        Base_ModulePermissionBll base_modulepermissionbll = new Base_ModulePermissionBll();
        /// <summary>
        /// 初始化页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Login");
        }
        /// <summary>
        /// 搜索页面
        /// </summary>
        /// <returns></returns>
        public ActionResult SearchIndex()
        {
            return View();
        }

        #region 聊天模块

        Base_UserBll userBll = new Base_UserBll();
        Base_ChatMessageBll ChatBll = new Base_ChatMessageBll();
        public ActionResult GetUsers()
        {
            try
            {
                DataTable users = new DataTable();
                //users = DataFactory.Database().FindTableBySql("select DepartmentName,RealName,Gender,Code,zp from Base_User where State!='已离职' and DepartmentId!= 'null' order by DepartmentId ");
                //users = ChatBll.GetUserData("admin|"+ ManageProvider.Provider.Current().Code.Trim());
                users = ChatBll.GetUserData("admin|"+ ManageProvider.Provider.Current().Code.Trim());
                List<UserData> userDate = ChatHub.ConnectedUsers;
                List<FriendGroup> data = new List<FriendGroup>();

                FriendGroup friend = new FriendGroup();
                friend.name = "好友列表";
                friend.nums = users.Rows.Count;
                friend.id = 1;  // group id 
                List<UserInfo> usersInfo = new List<UserInfo>();

                //得到未读消息
                DataTable msg = DataFactory.Database().FindTableBySql("select * from Base_ChatMessage where isread=0 order by CreateDate desc");

                int msgNum = 0;

                foreach (DataRow item in users.Rows)
                {
                    UserInfo user = new UserInfo();
                    //检测是否在线
                    foreach (var row in userDate)
                    {
                        if(row.code == item["code"].ToString())
                        {
                            user.id = row.id;
                        }
                    }
                    user.name = item["realname"].ToString();
                    user.face = item["zp"].ToString();
                    user.code = item["code"].ToString();
                    //查询是否有未读消息
                   var msglist = msg.AsEnumerable()
                        .Where(m=>m.Field<string>("fromid") == user.code && m.Field<string>("toid") == ManageProvider.Provider.Current().Code)
                        //.Where(m=>m.Field<string>("toid") == ManageProvider.Provider.Current().Code)
                        .Select(m => new
                        {
                            message = m.Field<string>("message"),
                        }).ToList();
                    msgNum += msglist.Count;
                    user.notReadNum = msglist.Count.ToString();
                    if (user.id != null)
                    {
                        usersInfo.Insert(0, user);
                    }
                    else
                    {
                        usersInfo.Add(user);
                    }
                    
                }

                /*
                foreach (var row in userDate)
                {
                    UserInfo info = new UserInfo();
                    info.id = row.id;
                    info.name = row.name;
                    info.face = row.photo;
                    usersInfo.Add(info);
                }
                */
                friend.item = usersInfo;
                data.Add(friend);



                var Json = new
                {
                    selfCode = ManageProvider.Provider.Current().Code,
                    status = "1",
                    msg = "ok",
                    data = data,
                    msgNum = msgNum,
                };

                return Content(Json.ToJson());
            }
            catch (Exception )
            {
                return null;
            }
        }

        /// <summary>
        /// 得到历史消息
        /// </summary>
        /// <param name="receiveId">接收id</param>
        /// <returns></returns>
        public ActionResult GetHistory(string code)
        {
            try
            {
                DateTime datetime = DateTime.Now;
                datetime = datetime.AddDays(-7d);
                string sql = string.Format(@"select * from (select * from  Base_ChatMessage where fromid='{0}' and toid='{1}' and CreateDate>'{2}') as a union 
                        select * from(select * from Base_ChatMessage where fromid = '{1}' and toid = '{0}' and CreateDate>'{2}') as b
                        order by CreateDate desc", code, ManageProvider.Provider.Current().Code,datetime.ToString("s"));
                List<Base_ChatMessage> msgList = DataFactory.Database().FindListBySql<Base_ChatMessage>(sql);
                //update
                StringBuilder sqlBuilder = new StringBuilder();
                sqlBuilder.AppendFormat("update Base_ChatMessage set isread={2} where fromid='{0}'and toid='{1}'",code, ManageProvider.Provider.Current().Code, 1);
                DataFactory.Database().ExecuteBySql(sqlBuilder);
                return Json(msgList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception )
            {
                return null;
            }
        }

        
        public ActionResult GetCurrentUser()
        {
            try
            {
                var user = new
                {
                    face = ManageProvider.Provider.Current().zp
                };
                return Json(user.ToJson(), JsonRequestBehavior.AllowGet);

            }
            catch
            {
                return Content("异常！");
            }
        }
        
        public ActionResult SetIsRead(string fromid,string toid,int isread)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendFormat("update Base_ChatMessage set isread={2} where fromid='{0}'and toid='{1}'",fromid,toid,isread);
            DataFactory.Database().ExecuteBySql(sql);
            return Content("1111");
        }

        public ActionResult Upload(string basestr)
        {
            try
            {
                FileProperty fileproperty = new FileProperty();
                System.Drawing.Bitmap bitmap =  ChatBll.Base64StringToImage(basestr.Split(',')[1]);
                //例如：/Resource/Document/Email/20130913/43CA215D947F8C1F1DDFCED383C4D706.jpg
                string fileGuid = CommonHelper.GetGuid;
                string FileEextension = Path.GetExtension("test1");
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");

                string virtualPath = string.Format("~/Resource/Document/Common/GGZY/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPath);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    bitmap.Save(fullFileName +".bmp");
                    fileproperty.Id = fileGuid;
                    fileproperty.Eextension = FileEextension;
                    fileproperty.CreateDate = DateTime.Now;
                    fileproperty.Path = virtualPath + ".bmp";
                }
                return Content(fileproperty.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        

        /// <summary>
        /// 用户好友分组
        /// </summary>
        public class FriendGroup
        {
            public string name { get; set; }
            public int nums { get; set; }
            public int id { get; set; }
            public List<UserInfo> item { get; set; }
        }

        /// <summary>
        /// 用户
        /// </summary>
        public class UserInfo
        {
            public string id { get; set; }
            public string name { get; set; }
            public string face { get; set; }
            public string code { get; set; }

            public string notReadNum { get; set; }

        }

        #endregion

        public ActionResult DepartmentSelect()
        {
            return View();
        }
        /// <summary>
        /// 移动端部门选择
        /// </summary>
        /// <returns></returns>
        public ActionResult MDepartmentSelect()
        {
            return View();
        }
        public ActionResult LeaderDepartmentSelect()
        {
            return View();
        }
        public ActionResult LeaderDtDepartmentSelect()
        {
            return View();
        }
        public ActionResult MainFrame()
        {
            return View();
        }
        public void GetMenuCache()
        {
            ViewBag.menu2 = false;
            ViewBag.menu7 = false;
            ViewBag.menu8 = false;
            ViewBag.menu9 = false;
            ViewBag.menu10 = false;
            ViewBag.menu11 = false;//宿管系统
            ViewBag.menu12 = false;//综合系统
            ViewBag.menu13 = false;//能源MES系统
            List<string> menuDic = RedisCache.RedisCacheManage.GetInstance().LoadDBMenuCache();
            if (menuDic.Contains("2"))
            {
                ViewBag.menu2 = true;
            }
            if (menuDic.Contains("7"))
            {
                ViewBag.menu7 = true;
            }
            if (menuDic.Contains("8"))
            {
                ViewBag.menu8 = true;
            }
            if (menuDic.Contains("9"))
            {
                ViewBag.menu9 = true;
            }
            if (menuDic.Contains("10"))
            {
                ViewBag.menu10 = true;
            }
            if (menuDic.Contains("11"))
            {
                ViewBag.menu11 = true;
            }
            if (menuDic.Contains("12"))
            {
                ViewBag.menu11 = true;
            }
            if (menuDic.Contains("13"))
            {
                ViewBag.menu13 = true;
            }
            if (ManageProvider.Provider.Current().IsSystem)
            {
                ViewBag.menu2 = true;
                ViewBag.menu7 = true;
                ViewBag.menu8 = true;
                ViewBag.menu9 = true;
                ViewBag.menu10 = true;
                ViewBag.menu11 = true;
                ViewBag.menu12 = true;
                ViewBag.menu13 = true;
            }
        }
        [HttpGet]
        /// <summary>
        /// 代办流程数量
        /// </summary>
        /// <returns></returns>
        public string DepartmentSelectName(string id)
        {
            string DepartmentSelectName = "";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                DepartmentSelectName = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    DepartmentSelectName = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    DepartmentSelectName = DepartmentEntity.FullName;
                }

            }
            else
            {
                DepartmentSelectName = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }
            if (string.IsNullOrEmpty(DepartmentSelectName))
            {
                DepartmentSelectName = "请选择部门！";
            }
            return DepartmentSelectName;
        }
        /// <summary>
        /// 访问模块，写入系统菜单Id
        /// </summary>
        /// <param name="ModuleId">模块id</param>
        /// <param name="ModuleName">模块名称</param>
        /// <returns></returns>
        public ActionResult SetModuleId(string ModuleId, string ModuleName)
        {
            string _ModuleId = DESEncrypt.Encrypt(ModuleId);
            CookieHelper.WriteCookie("ModuleId", _ModuleId);
            if (!string.IsNullOrEmpty(ModuleName))
            {
                Base_SysLogBll.Instance.WriteLog(ModuleId, OperationType.Visit, "1", ModuleName);
            }
            return Content(_ModuleId);
        }

        /// <summary>
        /// 离开tab事件
        /// </summary>
        /// <param name="ModuleId">模块id</param>
        /// <param name="ModuleName">模块名称</param>
        /// <returns></returns>
        public ActionResult SetLeave(string ModuleId, string ModuleName)
        {
            Base_SysLogBll.Instance.WriteLog(ModuleId, OperationType.Leave, "1", ModuleName);
            return Content(ModuleId);
        }

        #region 后台首页-开始菜单
        /// <summary>
        /// 开始菜单UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult StartIndex()
        {
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + " - "+ ManageProvider.Provider.Current().DepartmentCode + "）";
            return View();
        }
        /// <summary>
        /// 开始-欢迎首页
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult StartPanel()
        {
            return View();
        }
        /// <summary>
        /// 加载开始菜单
        /// </summary>
        /// <returns></returns>
        public ActionResult LoadStartMenu()
        {
            string ObjectId = ManageProvider.Provider.Current().ObjectId;
            List<Base_Module> list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1);
            return Content(list.ToJson().Replace("&nbsp;", ""));
        }
        #endregion

        #region 后台首页-手风琴菜单
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult AccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GateWayAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult MESAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult NYMESAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }

        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult StartPlatformIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        [LoginAuthorize]
        public ActionResult StartPlatformWebIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult MainAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }

        public ActionResult SetHomeConfig()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            ViewBag.Const = ManageProvider.Provider.Current().DepartmentName + "（" + ManageProvider.Provider.Current().DepartmentCode + "）";
            //if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            //{
            //    ViewBag.DepartmentSelect = 0;
            //    ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            //    return View();
            //}
            ViewBag.DepartmentSelect = 1;
            //string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            //string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            //string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            //if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            //{

            //    if (SelectedType == "Company")
            //    {
            //        RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
            //        Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
            //        ViewBag.Department = CompanyEntity.FullName;
            //    }
            //    else if (SelectedType == "Department")
            //    {
            //        RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
            //        Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
            //        ViewBag.Department = DepartmentEntity.FullName;
            //    }

            //}
            //else
            //{
            ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            //}
            return View();
        }

        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult OaAccordionIndex()
        {
            GetMenuCache();
            ViewBag.CurrentUser = ManageProvider.Provider.Current();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult CompanyAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }

        /// <summary>
        /// 天眼系统
        /// </summary>
        /// <returns></returns>
        public ActionResult TYAccordionIndex()
        {
            //GetMenuCache();
            return View();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult HRAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }

        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult EMAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult DormAccordionIndex()
        {
            //TimerTasks stimetask = new TimerTasks();
            //stimetask.GetFWOAData("");
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult ZHAccordionIndex()
        {
            //TimerTasks stimetask = new TimerTasks();
            //stimetask.GetFWOAData("");
            GetMenuCache();
            return SetHomeConfig();
        }
        /// <summary>
        /// 手风琴UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult DocAccordionIndex()
        {
            GetMenuCache();
            return SetHomeConfig();
        }

        /// <summary>
        /// 个人桌面
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult OAPersonalAccordionIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        /// <summary>
        /// 领导桌面
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult OALeaderAccordionIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        /// <summary>
        /// PM领导桌面
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult LeaderAccordionIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        /// <summary>
        /// PM领导桌面_系统首页（只是暂时使用，后续领导桌面做成单页模式）
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult LeaderDtAccordionIndex()
        {
            ViewBag.UserId = ManageProvider.Provider.Current().UserId;
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            if (ConfigHelper.AppSettings("DepartmentSelect") != "1")
            {
                ViewBag.DepartmentSelect = 0;
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
                return View();
            }
            ViewBag.DepartmentSelect = 1;
            string SelectedId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedId"));
            string SelectedType = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedType"));
            string SelectedUserId = RequestHelper.UrlDecode(CookieHelper.GetCookie("SelectedUserId"));

            if (!string.IsNullOrEmpty(SelectedUserId) && !string.IsNullOrEmpty(SelectedType) && !string.IsNullOrEmpty(SelectedId))
            {

                if (SelectedType == "Company")
                {
                    RepositoryFactory<Base_Company> repositoryfactory = new RepositoryFactory<Base_Company>();
                    Base_Company CompanyEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = CompanyEntity.FullName;
                }
                else if (SelectedType == "Department")
                {
                    RepositoryFactory<Base_Department> repositoryfactory = new RepositoryFactory<Base_Department>();
                    Base_Department DepartmentEntity = repositoryfactory.Repository().FindEntity(SelectedId);//获取没更新之前实体对象
                    ViewBag.Department = DepartmentEntity.FullName;
                }

            }
            else
            {
                ViewBag.Department = ManageProvider.Provider.Current().CompanyName + "-" + ManageProvider.Provider.Current().DepartmentName;
            }

            return View();
        }

        /// <summary>
        /// 手风琴-欢迎首页
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult AccordionPage()
        {
            return View();
        }

        /// <summary>
        /// 加载手风琴菜单
        /// </summary>
        /// <returns></returns>
        public ActionResult LoadAccordionMenu(string id)
        {

            string ObjectId = ManageProvider.Provider.Current().ObjectId;
            List<Base_Module> list = new List<Base_Module>();
            if (!string.IsNullOrEmpty(id) && id!= "undefined")
                list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1 && (t.SystemType == id));
            else if(ManageProvider.Provider.Current().IsSystem)
                list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1);
            return Content(list.ToJson().Replace("&nbsp;", ""));
        }

        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ActionResult SearchView(string name)
        {
            try
            {
                DataTable ListData = base_modulepermissionbll.SearchView(name);
                var JsonData = new
                {
                    rows = ListData,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 加载手风琴菜单
        /// </summary>
        /// <returns></returns>
        public ActionResult MainLoadAccordionMenu(string id)
        {

            string ObjectId = ManageProvider.Provider.Current().ObjectId;
            List<Base_Module> list = new List<Base_Module>();
            if (!string.IsNullOrEmpty(id))
                list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1 && (t.SystemType == id || t.SystemType == "0"));
            else
                list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1);
            return Content(list.ToJson().Replace("&nbsp;", ""));
        }
        #endregion

        #region 后台首页-无限树菜单
        /// <summary>
        /// 无限树UI
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult TreeIndex()
        {
            ViewBag.Account = ManageProvider.Provider.Current().Account + "（" + ManageProvider.Provider.Current().UserName + "）";
            return View();
        }
        /// <summary>
        /// 无限树-欢迎首页
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult TreePage()
        {
            return View();
        }
        /// <summary>
        /// 加载无限树菜单
        /// </summary>
        /// <returns></returns>
        public ActionResult LoadTreeMenu(string ModuleId)
        {
            string ObjectId = ManageProvider.Provider.Current().ObjectId;
            List<Base_Module> list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_Module item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                List<Base_Module> childnode = list.FindAll(t => t.ParentId == item.ModuleId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                if (item.Category == "页面")
                {
                    tree.Attribute = "Location";
                    tree.AttributeValue = item.Location;
                }
                tree.id = item.ModuleId;
                tree.text = item.FullName;
                tree.value = item.ModuleId;
                tree.isexpand = false;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = item.ParentId;
                tree.img = item.Icon != null ? "/Content/Images/Icon16/" + item.Icon : item.Icon;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson(ModuleId));
        }
        #endregion

        #region 快捷方式设置
        /// <summary>
        /// 快捷方式设置
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult Shortcuts()
        {
            return View();
        }
        /// <summary>
        /// 快捷方式 返回菜单模块树JSON
        /// </summary>
        /// <returns></returns>
        public ActionResult ShortcutsModuleTreeJson()
        {
            Base_ShortcutsBll base_shortcutsbll = new Base_ShortcutsBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            List<Base_Module> ShortcutList = base_shortcutsbll.GetShortcutList(UserId);
            string ObjectId = ManageProvider.Provider.Current().ObjectId;
            List<Base_Module> list = base_modulepermissionbll.GetModuleList(ObjectId).FindAll(t => t.Enabled == 1);
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_Module item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                tree.id = item.ModuleId;
                tree.text = item.FullName;
                tree.value = item.ModuleId;
                if (item.Category == "页面")
                {
                    tree.checkstate = ShortcutList.FindAll(t => t.ModuleId == item.ModuleId).Count == 0 ? 0 : 1;
                    //tree.checkstate = item["objectid"].ToString() != "" ? 1 : 0;
                    tree.showcheck = true;
                }
                tree.isexpand = true;
                tree.complete = true;
                tree.hasChildren = list.FindAll(t => t.ParentId == item.ModuleId).Count > 0 ? true : false;
                tree.parentId = item.ParentId;
                tree.img = item.Icon != null ? "/Content/Images/Icon16/" + item.Icon : item.Icon;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 快捷方式列表返回JSON
        /// </summary>
        /// <returns></returns>
        public ActionResult ShortcutsListJson()
        {
            Base_ShortcutsBll base_shortcutsbll = new Base_ShortcutsBll();
            string UserId = ManageProvider.Provider.Current().UserId;
            List<Base_Module> ShortcutList = base_shortcutsbll.GetShortcutList(UserId);
            return Content(ShortcutList.ToJson());
        }
        /// <summary>
        /// 快捷方式设置 提交保存
        /// </summary>
        /// <param name="ModuleId"></param>
        /// <returns></returns>
        public ActionResult SubmitShortcuts(string ModuleId)
        {
            try
            {
                Base_ShortcutsBll base_shortcutsbll = new Base_ShortcutsBll();
                string UserId = ManageProvider.Provider.Current().UserId;
                int IsOk = base_shortcutsbll.SubmitForm(ModuleId, UserId);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "设置成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 技术支持
        /// <summary>
        /// 技术支持
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SupportPage()
        {
            //NotifyHubContext.Clients.Group(ManageProvider.Provider.Current().Account).addNewMessageToPage(ManageProvider.Provider.Current().Account, "rrrrrrr"); ;
            return View();
        }
        #endregion

        #region 关于我们
        /// <summary>
        /// 关于我们
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult AboutPage()
        {
            return View();
        }
        #endregion

        #region 个性化皮肤设置
        /// <summary>
        /// 个性化皮肤设置
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SkinIndex()
        {
            return View();
        }
        /// <summary>
        /// 个性化皮肤设置
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SkinIndexNew()
        {
            return View();
        }
        /// <summary>
        /// 切换主题
        /// </summary>
        /// <param name="UItheme"></param>
        /// <returns></returns>
        public ActionResult SwitchTheme(string UItheme)
        {
            CookieHelper.WriteCookie("UItheme", UItheme, 43200);
            return Content("1");
        }
        #endregion

        //[LoginAuthorize]
        //public ActionResult Chat()
        //{
        //    return View();
        //}


        /// <summary>
        /// 推送消息（计划延迟开始）
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SetMessageNotify(string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                StringBuilder strSql = new StringBuilder();
                DataTable dt = database.FindTableBySql("select * from task where warning_days is null and zrr is not null");
                if (dt.Rows.Count > 0)
                {
                    int uid = 0;
                    var html = "";
                    html += "<table class='form' style='margin:10px 4px 4px 4px;'>";//<tr><td>项目名称</td><td>任务名称</td></tr>
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string zrr = dt.Rows[i]["zrr"].ToString();
                        string[] userArray = zrr.Substring(0).Split(',');
                        for (int j = 0; j < userArray.Length; j++)
                        {
                            if (userArray[j] == UserId)
                            {
                                if (dt.Rows[i]["start_date"] != DBNull.Value && dt.Rows[i]["end_date"] != DBNull.Value && dt.Rows[i]["percent_done"] != DBNull.Value)
                                {
                                    if (DateTime.Today > (DateTime)dt.Rows[i]["start_date"] && DateTime.Today <= (DateTime)dt.Rows[i]["end_date"] && (int)dt.Rows[i]["percent_done"] == 0)
                                    {
                                        uid += 1;
                                        //DataTable dt1 = database.FindTableBySql("select * from PM_Plan u inner join PM_ProjecInfo c on c.ptid=u.ptid where u.planid='" + dt.Rows[i]["pid"] + "'");
                                        DataTable dt1 = database.FindTableBySql(@"select * from ( select u.planid,u.ptid,c.pname as pname from PM_Plan u left join PM_ProjecInfo c on c.ptid = u.ptid where u.planid='" + dt.Rows[i]["pid"] + "') T where 1=1");
                                        string pname = dt1.Rows[0]["pname"].ToString();
                                        string name = dt.Rows[i]["name"].ToString();
                                        html += "<tr><td>" + pname + "</td><td>" + name + "</td></tr>";
                                    }
                                }
                                break;
                            }
                        }
                    }
                    html += "</table>";
                    if (uid > 0)//没有计划延迟则不推送
                    {
                        int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, ManageProvider.Provider.Current().Account, "<p class='color_red'>下列计划延迟开始：</p>", html, "Self");
                    }
                }

                return Content(new JsonMessage { Success = true, Code = "1", Message = "消息推送成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "消息推送失败，错误：" + ex.Message }.ToString());
            }
        }
        OA_SWJBBll oa_SwjbBll = new OA_SWJBBll();
        public ActionResult GetTasksInfo()
        {
            string id = ManageProvider.Provider.Current().UserId;
            try
            {
                DataTable dt = oa_SwjbBll.GetTasksInfo(id);
                var Json = new
                {
                    rows = dt
                };
                return Content(Json.ToJson());
            }
            catch (Exception )
            {
                return null;
            }
        }
        public ActionResult selectto()
        {
            try
            {
                string sql = string.Format(@"select * from Base_快速查询 where userid='{0}'", ManageProvider.Provider.Current().UserId);
                DataTable dts = DataFactory.Database().FindTableBySql(sql);
                //dts.Rows[0]["text"] = dts.Rows[0]["text"].ToString().Replace('/', ',');
                var jsonData = new
                {
                    rows = dts
                };
                return Content(jsonData.ToJson());
            }
            catch (Exception)
            {
                return null;
            }
        }

        public ActionResult selectUser(string id)
        {
            string sql = string.Format(@"select * from Base_Module where ModuleId='{0}'", id);
            DataTable dts = DataFactory.Database().FindTableBySql(sql);
            if (dts.Rows.Count>0)
            {
                string ssq = string.Format(@" select * from  Base_快速查询  where manid='{0}' and userid='{1}'",id, ManageProvider.Provider.Current().UserId);
                DataTable list= DataFactory.Database().FindTableBySql(ssq);
                if (list.Rows.Count>0)
                {
                    return Content(new JsonMessage { Success = false, Code = "-1", Message = "请勿重复添加！" }.ToString());
                }

                string sqls = string.Format(@" insert into Base_快速查询 values('{0}','{1}','{2}','{3}','{4}')",
Guid.NewGuid().ToString(),id, dts.Rows[0]["Location"].ToString(), dts.Rows[0]["Fullname"].ToString(), ManageProvider.Provider.Current().UserId);
                DataFactory.Database().FindTableBySql(sqls);
            }
            return Content(new JsonMessage { Success = false, Code = "1", Message = "添加成功！" }.ToString());
        }

        public ActionResult GetLocationUrl(string ModuleId)
        {
            try
            {
                Base_Module bm = base_modulebll.GetModuleByModuleId(ModuleId);
                var Json = new
                {
                    rows = bm
                };
                return Content(Json.ToJson());
            }
            catch (Exception)
            {
                return null;
            }
        }
        public ActionResult Online() {
            StringBuilder sb = new StringBuilder();
            string UserId = ManageProvider.Provider.Current().UserId;
            DataFactory.Database().FindTableBySql(string.Format("UPDATE [dbo].[Base_User] SET  Online = '0' where UserId='{0}'", UserId));
            return null;
        }
    }
}
