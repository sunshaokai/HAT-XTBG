using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.DirectoryServices;
using System.Diagnostics;

namespace LeaRun.WebApp.Controllers
{
    /// <summary>
    /// 登录控制器
    /// </summary>
    public class LoginController : Controller
    {
        /// <summary>
        /// 调试日志
        /// </summary>
        public static LeaRun.Utilities.LogHelper log = LeaRun.Utilities.LogFactory.GetLogger("LoginController");

        Base_UserBll base_userbll = new Base_UserBll();
        Base_ObjectUserRelationBll base_objectuserrelationbll = new Base_ObjectUserRelationBll();
        /// <summary>
        /// 默认页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Default()
        {
            return View();
        }
        /// <summary>
        /// 登录视图
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            //是否显示部门选择框
            if (ConfigHelper.AppSettings("DepartmentSelect") == "1")
            {
                ViewBag.DepartmentSelect = 1;
            }
            else
            {
                ViewBag.DepartmentSelect = 0;
            }

            return View();
        }
        public ActionResult OAIndex()
        {
            return View();
        }
        public ActionResult LoginIndex()
        {
            return View();
        }
        /// <summary>
        /// 德龙登录
        /// </summary>
        /// <returns></returns>
        public ActionResult DLLoginIndex()
        {
            return View();
        }
        public ActionResult ReLoginIndex()
        {
            return View();
        }

        public static string GetPage(string url)
        {
            HttpWebRequest request = null;
            HttpWebResponse response = null;
            StreamReader reader = null;
            try
            {
                request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "www.csddt.com";
                request.Timeout = 20000;
                request.AllowAutoRedirect = false;
                response = (HttpWebResponse)request.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK && response.ContentLength < 1024 * 1024)
                {
                    reader = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("GB2312"));
                    string html = reader.ReadToEnd();
                    return html;
                }
            }
            catch { }
            finally
            {
                if (response != null)
                {
                    response.Close();
                    response = null;
                }
                if (reader != null)
                    reader.Close();
                if (request != null)
                    request = null;
            }
            return string.Empty;
        }
        /// <summary>
        /// 生成验证码
        /// </summary>
        /// <returns></returns>
        public ActionResult VerifyCode()
        {
            int codeW = 80;
            int codeH = 22;
            int fontSize = 16;
            string chkCode = string.Empty;
            //颜色列表，用于验证码、噪线、噪点 
            Color[] color = { Color.Black, Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Brown, Color.Brown, Color.DarkBlue };
            //字体列表，用于验证码 
            string[] font = { "Times New Roman", "Verdana", "Arial", "Gungsuh", "Impact" };
            //验证码的字符集，去掉了一些容易混淆的字符 
            char[] character = { '2', '3', '4', '5', '6', '8', '9', 'a', 'b', 'd', 'e', 'f', 'h', 'k', 'm', 'n', 'r', 'x', 'y', 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'J', 'K', 'L', 'M', 'N', 'P', 'R', 'S', 'T', 'W', 'X', 'Y' };
            Random rnd = new Random();
            //生成验证码字符串 
            for (int i = 0; i < 4; i++)
            {
                chkCode += character[rnd.Next(character.Length)];
            }
            //写入Session、验证码加密
            Session["session_verifycode"] = Md5Helper.MD5(chkCode.ToLower(), 16);
            //创建画布
            Bitmap bmp = new Bitmap(codeW, codeH);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            //画噪线 
            for (int i = 0; i < 1; i++)
            {
                int x1 = rnd.Next(codeW);
                int y1 = rnd.Next(codeH);
                int x2 = rnd.Next(codeW);
                int y2 = rnd.Next(codeH);
                Color clr = color[rnd.Next(color.Length)];
                g.DrawLine(new Pen(clr), x1, y1, x2, y2);
            }
            //画验证码字符串 
            for (int i = 0; i < chkCode.Length; i++)
            {
                string fnt = font[rnd.Next(font.Length)];
                Font ft = new Font(fnt, fontSize);
                Color clr = color[rnd.Next(color.Length)];
                g.DrawString(chkCode[i].ToString(), ft, new SolidBrush(clr), (float)i * 18 + 2, (float)0);
            }
            //将验证码图片写入内存流，并将其以 "image/Png" 格式输出 
            MemoryStream ms = new MemoryStream();
            try
            {
                bmp.Save(ms, ImageFormat.Png);
                return File(ms.ToArray(), @"image/Gif");
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                g.Dispose();
                bmp.Dispose();
            }
        }
        /// <summary>
        /// 登录验证
        /// </summary>
        /// <param name="Account">账户</param>
        /// <param name="Password">密码</param>
        /// <returns></returns>
        public ActionResult CheckLogin(string Account, string Password, string Token)
        {
            string Msg = "";
            try
            {
                IPScanerHelper objScan = new IPScanerHelper();
                string IPAddress = NetHelper.GetIPAddress();
                objScan.IP = IPAddress;
                objScan.DataPath = Server.MapPath("~/Resource/IPScaner/QQWry.Dat");
                string IPAddressName = objScan.IPLocation();
                string outmsg = "";
                VerifyIPAddress(Account, IPAddress, IPAddressName, Token);
                string CurrentPassword = ConfigHelper.AppSettings("CurrentPassword");
                //系统管理员,密码在system.config中
                if (Account == ConfigHelper.AppSettings("CurrentUserName") && CurrentPassword !="")
                {
                     
                    if (CurrentPassword == Password)
                    {
                        IManageUser imanageuser = new IManageUser();
                        imanageuser.UserId = "admin";
                        imanageuser.Account = "admin";
                        imanageuser.UserName = "超级管理员";
                        imanageuser.Gender = "男";
                        imanageuser.Code = "admin";
                        imanageuser.LogTime = DateTime.Now;
                        Base_User buser = DataFactory.Database().FindEntity<Base_User>(imanageuser.UserId);

                        //imanageuser.CompanyId = "系统";
                        //imanageuser.DepartmentId = "系统";
                        imanageuser.CompanyId = buser.CompanyId;
                        imanageuser.CompanyName = DataFactory.Database().FindEntity<Base_Company>(buser.CompanyId).FullName;
                        imanageuser.DepartmentId = buser.DepartmentId;
                        imanageuser.DepartmentName = DataFactory.Database().FindEntity<Base_Department>(buser.DepartmentId).FullName;
                        if (string.IsNullOrEmpty(imanageuser.CompanyId))
                        {
                            imanageuser.CompanyId = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.CompanyName))
                        {
                            imanageuser.CompanyName = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.DepartmentId))
                        {
                            imanageuser.DepartmentId = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.DepartmentName))
                        {
                            imanageuser.DepartmentName = "系统";
                        }
                        imanageuser.IPAddress = IPAddress;
                        imanageuser.Leader = buser.Leader;
                        imanageuser.IPAddressName = IPAddressName;
                        imanageuser.IsSystem = true;
                        ManageProvider.Provider.AddCurrent(imanageuser);
                        //对在线人数全局变量进行加1处理
                        //HttpContext rq = System.Web.HttpContext.Current;
                        //rq.Application["OnLineCount"] = (int)rq.Application["OnLineCount"] + 1;
                        Msg = "3";//验证成功

                        // --调用工作流登录接口,写入登录信息--开始
                        //string SID = BP.WF.Dev2Interface.Port_Login("admin");
                        // --调用工作流登录接口,写入登录信息--结束

                        Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "1", "登陆成功、IP所在城市：" + IPAddressName);
                    }
                    else
                    {
                        return Content("4");
                    }
                }
                else 
                {
                    Base_User base_user = base_userbll.UserLogin(Account, Password, out outmsg);
                    switch (outmsg)
                    {
                        case "-1":      //账户不存在
                            Msg = "-1";
                            Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户不存在、IP所在城市：" + IPAddressName);
                            break;
                        case "lock":    //账户锁定
                            Msg = "2";
                            Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户锁定、IP所在城市：" + IPAddressName);
                            break;
                        case "error":   //密码错误
                            Msg = "4";
                            Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "密码错误、IP所在城市：" + IPAddressName);
                            break;
                        case "succeed": //验证成功
                            IManageUser imanageuser = new IManageUser();
                            imanageuser.UserId = base_user.UserId;
                            imanageuser.Account = base_user.Account;
                            imanageuser.UserName = base_user.RealName;
                            imanageuser.Gender = base_user.Gender;
                            imanageuser.Password = base_user.Password;
                            imanageuser.Code = base_user.Code;
                            imanageuser.Secretkey = base_user.Secretkey;
                            imanageuser.Leader = base_user.Leader;
                            imanageuser.LogTime = DateTime.Now;
                            imanageuser.CompanyId = base_user.CompanyId;
                            imanageuser.CompanyName = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId).FullName;
                            imanageuser.DepartmentId = base_user.DepartmentId;
                            imanageuser.DepartmentCode = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).Code;
                            imanageuser.DepartmentName = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).FullName;
                            imanageuser.ObjectId = base_objectuserrelationbll.GetObjectId(imanageuser.UserId);
                            imanageuser.IPAddress = IPAddress;
                            imanageuser.totalYear = base_user.totalYear;
                            imanageuser.IPAddressName = IPAddressName;
                            imanageuser.Email = base_user.Email;
                            DataTable dtPost = DataFactory.Database().FindTableBySql(@"select a.userid,a.RealName,c.FullName from Base_User a
left join Base_ObjectUserRelation b on a.UserId = b.UserId
left join Base_Post c on c.PostId = b.ObjectId
where b.Category=3 and a.UserId = '"+base_user.UserId+"'");
                            foreach (DataRow dr in dtPost.Rows)
                            {
                                imanageuser.PostName = dr["FullName"].ToString();
                            }

                            //系统管理员
                            if (Account == ConfigHelper.AppSettings("CurrentUserName"))
                            {
                                imanageuser.IsSystem = true;
                            }
                            else
                            {
                                imanageuser.IsSystem = false;
                            }
                            
                            ManageProvider.Provider.AddCurrent(imanageuser);
                            //对在线人数全局变量进行加1处理
                            //HttpContext rq = System.Web.HttpContext.Current;
                            //rq.Application["OnLineCount"] = (int)rq.Application["OnLineCount"] + 1;
                            Msg = "3";//验证成功

                            //DataTable dt = base_userbll.UserRoleList(base_user.CompanyId, base_user.UserId);
                            DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + base_user.UserId + "'and ou.Category = 2 where 1=1");
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (dr["ldzm"].ToString() == "进度管理")//领导桌面  进对应的，  无 则不进领导桌面
                                {
                                    Msg = "5";//进领导桌面
                                    break;
                                }
                                //后续加更多类别领导桌面，判断条件进相应领导桌面
                            }

                            // --调用工作流登录接口,写入登录信息--开始
                            //string SID = BP.WF.Dev2Interface.Port_Login(base_user.Account);
                            // --调用工作流登录接口,写入登录信息--结束

                            Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "1", "登陆成功、IP所在城市：" + IPAddressName);
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Msg = ex.Message;
            }
            return Content(Msg);
        }


        /// <summary>
        /// 登录验证
        /// </summary>
        /// <param name="Account">账户</param>
        /// <param name="Password">密码</param>
        /// <returns></returns>
        public ActionResult CheckLoginDomain(string Account, string Password,string Pwd, string Token)
        {
            Stopwatch watch = CommonHelper.TimerStart();
            string Msg = "";
            try
            {
                IPScanerHelper objScan = new IPScanerHelper();
                string IPAddress = NetHelper.GetIPAddress();
                objScan.IP = IPAddress;
                objScan.DataPath = Server.MapPath("~/Resource/IPScaner/QQWry.Dat");
                string IPAddressName = objScan.IPLocation();
                string outmsg = "";
                VerifyIPAddress(Account, IPAddress, IPAddressName, Token);
                string CurrentPassword = ConfigHelper.AppSettings("CurrentPassword");
                //系统管理员,密码在system.config中
                if (Account == ConfigHelper.AppSettings("CurrentUserName") && CurrentPassword != "")
                {
                    #region 管理员
                    if (CurrentPassword == Password)
                    {
                        IManageUser imanageuser = new IManageUser();
                        imanageuser.UserId = "admin";
                        imanageuser.Account = "admin";
                        imanageuser.UserName = "超级管理员";
                        imanageuser.Gender = "男";
                        imanageuser.Code = "admin";
                        imanageuser.LogTime = DateTime.Now;
                        Base_User buser = DataFactory.Database().FindEntity<Base_User>(imanageuser.UserId);

                        //imanageuser.CompanyId = "系统";
                        //imanageuser.DepartmentId = "系统";
                        imanageuser.CompanyId = buser.CompanyId;
                        imanageuser.CompanyName = DataFactory.Database().FindEntity<Base_Company>(buser.CompanyId).FullName;
                        imanageuser.DepartmentId = buser.DepartmentId;
                        imanageuser.DepartmentName = DataFactory.Database().FindEntity<Base_Department>(buser.DepartmentId).FullName;
                        if (string.IsNullOrEmpty(imanageuser.CompanyId))
                        {
                            imanageuser.CompanyId = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.CompanyName))
                        {
                            imanageuser.CompanyName = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.DepartmentId))
                        {
                            imanageuser.DepartmentId = "系统";
                        }
                        if (string.IsNullOrEmpty(imanageuser.DepartmentName))
                        {
                            imanageuser.DepartmentName = "系统";
                        }
                        imanageuser.IPAddress = IPAddress;
                        imanageuser.IPAddressName = IPAddressName;
                        imanageuser.IsSystem = true;
                        ManageProvider.Provider.AddCurrent(imanageuser);
                        //对在线人数全局变量进行加1处理
                        //HttpContext rq = System.Web.HttpContext.Current;
                        //rq.Application["OnLineCount"] = (int)rq.Application["OnLineCount"] + 1;
                        Msg = "3";//验证成功

                        // --调用工作流登录接口,写入登录信息--开始
                        //string SID = BP.WF.Dev2Interface.Port_Login("admin");
                        // --调用工作流登录接口,写入登录信息--结束

                        Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "1", "登陆成功、IP所在城市：" + IPAddressName);
                    }
                    else
                    {
                        return Content("4");
                    }
                    #endregion
                }
                else
                {
                    #region 域账户登录
                    bool isDomainUser = IsAuthenticated(Account, Pwd);
                    if (isDomainUser)
                    {
                        Base_User base_user = base_userbll.UserLoginEmail(Account, out outmsg);
                        switch (outmsg)
                        {
                            case "-1":      //账户不存在
                                Msg = "-1";
                                Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户不存在、IP所在城市：" + IPAddressName);
                                break;
                            case "lock":    //账户锁定
                                Msg = "2";
                                Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户锁定、IP所在城市：" + IPAddressName);
                                break;
                            case "error":   //密码错误
                                Msg = "4";
                                Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "密码错误、IP所在城市：" + IPAddressName);
                                break;
                            case "succeed": //验证成功
                                IManageUser imanageuser = new IManageUser();
                                imanageuser.UserId = base_user.UserId;
                                imanageuser.Account = base_user.Account;
                                imanageuser.UserName = base_user.RealName;
                                imanageuser.Gender = base_user.Gender;
                                imanageuser.Password = base_user.Password;
                                imanageuser.Code = base_user.Code;
                                imanageuser.Secretkey = base_user.Secretkey;
                                imanageuser.LogTime = DateTime.Now;
                                imanageuser.CompanyId = base_user.CompanyId;
                                imanageuser.CompanyName = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId).FullName;
                                imanageuser.DepartmentId = base_user.DepartmentId;
                                imanageuser.DepartmentCode = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).Code;
                                imanageuser.DepartmentName = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).FullName;
                                imanageuser.ObjectId = base_objectuserrelationbll.GetObjectId(imanageuser.UserId);
                                imanageuser.IPAddress = IPAddress;
                                imanageuser.Email = base_user.Email;
                                imanageuser.totalYear = base_user.totalYear;
                                imanageuser.zp = base_user.zp;
                                imanageuser.IPAddressName = IPAddressName;
                                DataTable dtPost = DataFactory.Database().FindTableBySql(@"select a.userid,a.RealName,c.FullName from Base_User a
left join Base_ObjectUserRelation b on a.UserId = b.UserId
left join Base_Post c on c.PostId = b.ObjectId
where b.Category=3 and a.UserId = '" + base_user.UserId + "'");
                                foreach (DataRow dr in dtPost.Rows)
                                {
                                    imanageuser.PostName = dr["FullName"].ToString();
                                }

                                //系统管理员
                                if (Account == ConfigHelper.AppSettings("CurrentUserName") || ConfigHelper.AppSettings("CurrentUserNameSon").Contains(Account))
                                {
                                    imanageuser.IsSystem = true;
                                }
                                else
                                {
                                    imanageuser.IsSystem = false;
                                }

                                ManageProvider.Provider.AddCurrent(imanageuser);
                                //对在线人数全局变量进行加1处理
                                //HttpContext rq = System.Web.HttpContext.Current;
                                //rq.Application["OnLineCount"] = (int)rq.Application["OnLineCount"] + 1;
                                Msg = "3";//验证成功

                                //DataTable dt = base_userbll.UserRoleList(base_user.CompanyId, base_user.UserId);
                                DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + base_user.UserId + "'and ou.Category = 2 where 1=1");
                                foreach (DataRow dr in dt.Rows)
                                {
                                    if (dr["ldzm"].ToString() == "进度管理")//领导桌面  进对应的，  无 则不进领导桌面
                                    {
                                        Msg = "5";//进领导桌面
                                        break;
                                    }
                                    //后续加更多类别领导桌面，判断条件进相应领导桌面
                                }

                                // --调用工作流登录接口,写入登录信息--开始
                                //string SID = BP.WF.Dev2Interface.Port_Login(base_user.Account);
                                // --调用工作流登录接口,写入登录信息--结束

                                Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "1", "登陆成功、IP所在城市：" + IPAddressName);
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        Msg = "5";
                        Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "当前域账户被锁定，请联系ISS管理员进行解锁！" + IPAddressName);
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Msg = ex.Message;
            }
            string time = CommonHelper.TimerEnd(watch);
            return Content(Msg);
        }


        public ActionResult CheckLoginEmail(string Account)
        {
            string Msg = "";
            try
            {
                //IPScanerHelper objScan = new IPScanerHelper();
                //string IPAddress = NetHelper.GetIPAddress();
                //objScan.IP = IPAddress;
                //objScan.DataPath = Server.MapPath("~/Resource/IPScaner/QQWry.Dat");
                //string IPAddressName = objScan.IPLocation();
                string outmsg = "";
                
                    Base_User base_user = base_userbll.UserLoginEmail(Account, out outmsg);
                    switch (outmsg)
                    {
                        case "-1":      //账户不存在
                            Msg = "-1";
                            //Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户不存在、IP所在城市：" + IPAddressName);
                            break;
                        case "lock":    //账户锁定
                            Msg = "2";
                            //Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "账户锁定、IP所在城市：" + IPAddressName);
                            break;
                        case "error":   //密码错误
                            Msg = "4";
                            //Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "-1", "密码错误、IP所在城市：" + IPAddressName);
                            break;
                        case "succeed": //验证成功
                            IManageUser imanageuser = new IManageUser();
                            imanageuser.UserId = base_user.UserId;
                            imanageuser.Account = base_user.Account;
                            imanageuser.UserName = base_user.RealName;
                            imanageuser.Gender = base_user.Gender;
                            imanageuser.Password = base_user.Password;
                            imanageuser.Code = base_user.Code;
                            imanageuser.Secretkey = base_user.Secretkey;
                            imanageuser.LogTime = DateTime.Now;
                            imanageuser.CompanyId = base_user.CompanyId;
                            imanageuser.CompanyName = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId).FullName;
                            imanageuser.DepartmentId = base_user.DepartmentId;
                            imanageuser.DepartmentCode = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).Code;
                            imanageuser.DepartmentName = DataFactory.Database().FindEntity<Base_Department>(base_user.DepartmentId).FullName;
                            imanageuser.ObjectId = base_objectuserrelationbll.GetObjectId(imanageuser.UserId);
                            //imanageuser.IPAddress = IPAddress;
                            imanageuser.totalYear = base_user.totalYear;
                            //imanageuser.IPAddressName = IPAddressName;
                            DataTable dtPost = DataFactory.Database().FindTableBySql(@"select a.userid,a.RealName,c.FullName from Base_User a
left join Base_ObjectUserRelation b on a.UserId = b.UserId
left join Base_Post c on c.PostId = b.ObjectId
where b.Category=3 and a.UserId = '" + base_user.UserId + "'");
                            foreach (DataRow dr in dtPost.Rows)
                            {
                                imanageuser.PostName = dr["FullName"].ToString();
                            }

                            //系统管理员
                            if (Account == ConfigHelper.AppSettings("CurrentUserName"))
                            {
                                imanageuser.IsSystem = true;
                            }
                            else
                            {
                                imanageuser.IsSystem = false;
                            }

                            ManageProvider.Provider.AddCurrent(imanageuser);
                            //对在线人数全局变量进行加1处理
                            //HttpContext rq = System.Web.HttpContext.Current;
                            //rq.Application["OnLineCount"] = (int)rq.Application["OnLineCount"] + 1;
                            Msg = "3";//验证成功

                            //DataTable dt = base_userbll.UserRoleList(base_user.CompanyId, base_user.UserId);
                            //DataTable dt = DataFactory.Database().FindTableBySql(@"select r.RoleId,r.Code,r.FullName,r.SortCode,r.ldzm,ou.ObjectId from Base_Roles r inner join Base_ObjectUserRelation ou on ou.ObjectId=r.RoleId and ou.UserId='" + base_user.UserId + "'and ou.Category = 2 where 1=1");
                            //foreach (DataRow dr in dt.Rows)
                            //{
                            //    if (dr["ldzm"].ToString() == "进度管理")//领导桌面  进对应的，  无 则不进领导桌面
                            //    {
                            //        Msg = "5";//进领导桌面
                            //        break;
                            //    }
                            //    //后续加更多类别领导桌面，判断条件进相应领导桌面
                            //}

                            // --调用工作流登录接口,写入登录信息--开始
                            //string SID = BP.WF.Dev2Interface.Port_Login(base_user.Account);
                            // --调用工作流登录接口,写入登录信息--结束

                            //Base_SysLogBll.Instance.WriteLog(Account, OperationType.Login, "1", "登陆成功、IP所在城市：" + IPAddressName);
                            break;
                        default:
                            break;
                    }
            }
            catch (Exception ex)
            {
                Msg = ex.Message;
            }
            return Content(Msg);
        }

        /// <summary>
        /// 验证强迫退出 下线
        /// </summary>
        /// <returns></returns>
        public ActionResult CheckForceOutLogin()
        {
            return null;
        }
        /// <summary>
        /// 同账号不允许重复登录
        /// </summary>
        /// <param name="Account">账户</param>
        /// <returns></returns>
        public bool CheckOnLine(string Account)
        {
            if (!CommonHelper.GetBool(ConfigHelper.AppSettings("CheckOnLine")))
            {
                return true;
            }
            ArrayList list = Session["OnLineList"] as ArrayList;
            if (list == null)
            {
                list = new ArrayList();
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (Account == (list[i] as string))
                {
                    //已经登录了，提示错误信息 
                    return false;
                }
            }
            Session.Add("OnLineList", list.Add(Account));
            return true;
        }
        /// <summary>
        /// 安全退出
        /// </summary>
        /// <returns></returns>
        public ActionResult OutLogin()
        {
            try
            {
                string UserId = ManageProvider.Provider.Current().UserId;
                //更改数据库用户表在线状态
                Base_User entity = new Base_User();
                entity.UserId = UserId; entity.Online = 0;
                base_userbll.Repository().Update(entity);
                //清空当前登录用户信息

                Session.Abandon();  //取消当前会话
                Session.Clear();    //清除当前浏览器所有Session

                // --调用工作流退出登录接口--开始
                //BP.WF.Dev2Interface.Port_SigOut();
                // --调用工作流退出登录接口--结束
                ManageProvider.Provider.EmptyCurrent();
            }
            catch (Exception)
            {


            }


            return Content("1");
        }
        /// <summary>
        /// IP限制验证
        /// </summary>
        /// <param name="Account"></param>
        /// <param name="IPAddress"></param>
        /// <param name="IPAddressName"></param>
        /// <param name="OpenId"></param>
        public void VerifyIPAddress(string Account, string IPAddress, string IPAddressName, string OpenId)
        {
            if (ConfigHelper.AppSettings("VerifyIPAddress") == "true")
            {
                List<DbParameter> parameter = new List<DbParameter>();
                parameter.Add(DbFactory.CreateDbParameter("@IPAddress", IPAddress));
                parameter.Add(DbFactory.CreateDbParameter("@IPAddressName", IPAddressName));
                parameter.Add(DbFactory.CreateDbParameter("@OpenId", DESEncrypt.Decrypt(OpenId)));
                int IsOk = DataFactory.Database().ExecuteByProc("[Login].dbo.[PROC_verify_IPAddress]", parameter.ToArray());
            }
        }

        private bool IsAuthenticated(string username, string pwd)
        {
            string strPath = "LDAP://OU=People,DC=herm-archer,DC=com";
            string domain = "herm-archer.com";
            String domainAndUsername = domain + @"\" + username;
         
            DirectoryEntry entry = new DirectoryEntry(strPath, domainAndUsername, pwd);
            try
            {
                DirectorySearcher search = new DirectorySearcher(entry);
                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();
                if (null == result)
                {
                    return false;
                }
            }
            catch (Exception )
            {
                return false;
            }
            return true;
        }

        #region 自定义分页测试
        public ActionResult testdata()
        {
            return View();
        }
        #endregion
    }
}
