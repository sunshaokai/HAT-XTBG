
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Entity.HR;
using LeaRun.Repository;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// 用户管理控制器
    /// </summary>
    public class UserController : PublicController<Base_User>
    {
        //XFJLBll xfjlbll = new XFJLBll();

        Base_UserBll base_userbll = new Base_UserBll();
        Base_CompanyBll base_companybll = new Base_CompanyBll();
        Base_ObjectUserRelationBll base_objectuserrelationbll = new Base_ObjectUserRelationBll();

        public ActionResult IndexNew()
        {
            return View();
        }

        public ActionResult LZIndex()
        {
            return View();
        }
        public ActionResult LZBind(string KeyValue)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            string sql = string.Format(@"select RealName,Gender,Birthday,(select top 1 FullName from Base_Post 
 where PostId=PostName) PostName,Education,(select top 1 FullName from Base_Post 
 where PostId=PostName) zwName,IdentityCardNumber,RegisteredResidence,Mobile,Address,
 ContractStartDate,ContractEndDate,leavingReasons from Base_User where userid='{0}'", KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);

            string name = "离职证明" + DateTime.Now.ToString("yyyyMMddmmss");
            intDic.Add(new int[] { 4, 1 }, dt.Rows[0]["RealName"].ToString());
            intDic.Add(new int[] { 4, 3 }, dt.Rows[0]["Gender"].ToString());
            intDic.Add(new int[] { 4, 5 }, Convert.ToDateTime(dt.Rows[0]["Birthday"]).ToString("yyyy-MM-dd"));
            intDic.Add(new int[] { 4, 7 }, dt.Rows[0]["PostName"].ToString());
            intDic.Add(new int[] { 5, 1 }, dt.Rows[0]["Education"].ToString());
            intDic.Add(new int[] { 5, 3 }, dt.Rows[0]["PostName"].ToString());
            intDic.Add(new int[] { 6, 1 }, dt.Rows[0]["IdentityCardNumber"].ToString());
            intDic.Add(new int[] { 7, 1 }, dt.Rows[0]["RegisteredResidence"].ToString());
            intDic.Add(new int[] { 7, 7 }, dt.Rows[0]["Mobile"].ToString());
            intDic.Add(new int[] { 8, 1 }, dt.Rows[0]["Address"].ToString());
            intDic.Add(new int[] { 9, 2 }, dt.Rows[0]["ContractStartDate"].ToString());
            intDic.Add(new int[] { 9, 5 }, dt.Rows[0]["ContractEndDate"].ToString());
            intDic.Add(new int[] { 13, 0 }, dt.Rows[0]["leavingReasons"].ToString());


            //读取本地模板并复制一份到客户端下载路径
            FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\离职证明.xls");
            string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
            string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\hr\" + name + @".xls";
            newFileInfo.CopyTo(absoluteFileName, true);
            //DeriveExcel.DataToExcel(absoluteFileName, stringDic, null);
            DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "解除劳动证明", intDic, null);
            //使用流向前端响应
            FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
            return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
        }
        public ActionResult LZSubmitUserForm(string KeyValue, Base_User base_user)
        {
            string sqls = string.Format(@"update Base_User set State='{0}',TurnoverTime='{1}',leavingReasons='{2}' where UserId='{3}'", base_user.State, base_user.TurnoverTime, base_user.leavingReasons, KeyValue);
            DataFactory.Database().FindTableBySql(sqls);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "下载成功！" }.ToString());
        }

        #region 文件上传、删除
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="Filedata"></param>
        /// <returns></returns>
        public ActionResult UploadFile(HttpPostedFileBase Filedata)
        {
            try
            {
                FileProperty fileproperty = new FileProperty();
                //没有文件上传，直接返回
                if (Filedata == null || string.IsNullOrEmpty(Filedata.FileName) || Filedata.ContentLength == 0)
                {
                    return HttpNotFound();
                }
                //获取文件完整文件名(包含绝对路径)
                //文件存放路径格式：/Resource/Document/InformationPublish/{日期}/{guid}.{后缀名}
                //例如：/Resource/Document/InformationPublish/20130913/43CA215D947F8C1F1DDFCED383C4D706.jpg
                string fileGuid = CommonHelper.GetGuid;
                long filesize = Filedata.ContentLength;
                string FileEextension = Path.GetExtension(Filedata.FileName);
                string uploadDate = DateTime.Now.ToString("yyyyMMdd");
                string virtualPath = string.Format(ConfigHelper.AppSettings("BaseUrl") + "/Resource/tx/rlzy/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string virtualPathTemp = string.Format("~/Resource/tx/rlzy/{0}/{1}{2}", uploadDate, fileGuid, FileEextension);
                string fullFileName = this.Server.MapPath(virtualPathTemp);
                //创建文件夹，保存文件
                string path = Path.GetDirectoryName(fullFileName);
                Directory.CreateDirectory(path);
                if (!System.IO.File.Exists(fullFileName))
                {
                    Filedata.SaveAs(fullFileName);
                    fileproperty.Id = fileGuid;
                    fileproperty.Name = Filedata.FileName;
                    fileproperty.Eextension = FileEextension;
                    fileproperty.CreateDate = DateTime.Now;
                    fileproperty.Path = virtualPath;
                    fileproperty.Size = SizeHelper.CountSize(filesize);
                }
                return Content(fileproperty.ToJson());
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="Path">路径</param>
        /// <returns></returns>
        public ActionResult DeleteUploadFile(string Path)
        {
            try
            {
                string FilePath = this.Server.MapPath(Path);
                if (System.IO.File.Exists(FilePath))
                    System.IO.File.Delete(FilePath);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion


        #region 用户管理
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult FormHR()
        {
            return View();
        }
        public ActionResult InsertDat()
        {
            return View();
        }
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        public virtual ActionResult HJFormHR()

        {
            if (Request.Params["KeyValue"].ToString() == "")
            {
                DataTable dtU = repositoryfactory.Repository().FindTableBySql(@"
SELECT CompanyId, MAX(Code) + 1 AS WorkNum FROM dbo.Base_User where Code <> 'admin' GROUP BY CompanyId
order by MAX(Code) desc");
                string workNum = "";
                if (dtU != null && dtU.Rows.Count > 0)
                {
                    workNum = dtU.Rows[0]["WorkNum"].ToString();
                }
                ViewBag.Code = workNum;
            }
            
            return View();
        }
        public ActionResult TreeJson()
        {
            DataTable DataList = base_userbll.TreeUserList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            if (DataHelper.IsExistRows(DataList))
            {
                foreach (DataRow row in DataList.Rows)
                {
                    TreeJsonEntity tree = new TreeJsonEntity();
                    string id = row["id"].ToString();
                    bool hasChildren = false;
                    DataTable childnode = DataHelper.GetNewDataTable(DataList, "parentid='" + id + "'");
                    if (childnode.Rows.Count > 0)
                    {
                        hasChildren = true;
                    }
                    tree.Attribute = "Type";
                    tree.AttributeValue = row["sort"].ToString();
                    tree.id = id;
                    tree.text = row["fullname"].ToString();
                    tree.value = id;
                    tree.parentId = row["parentid"].ToString();
                    tree.title = row["code"].ToString();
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
                    else
                    {
                        string Genderimg = "user_female.png";
                        if (row["gender"].ToString() == "男")
                        {
                            Genderimg = "user_green.png";
                        }
                        tree.img = "/Content/Images/Icon16/" + Genderimg;
                    }
                    TreeList.Add(tree);
                }
            }
            return Content(TreeList.TreeToJson());
        }
        public ActionResult Gangwen(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"SELECT  T.* ,
                                    dsp.ObjectId
                            FROM    ( SELECT    CompanyId AS Id ,		--公司ID
                                                Code ,					--编码
                                                FullName ,				--名称
                                                ParentId ,				--节点ID
                                                SortCode ,				--排序编码
                                                'Company' AS Sort		--分类
                                      FROM      Base_Company			--公司表
                                      UNION
                                      SELECT    DepartmentId AS Id,		--部门ID
                                                Code ,					--编码
                                                FullName ,				--名称
                                                CompanyId AS ParentId ,	--节点ID
                                                SortCode ,				--排序编码
                                                'Department' AS Sort	--分类
                                      FROM      Base_Department			--部门表
                                      UNION
                                      SELECT    PostId AS Id,			--岗位ID
                                                Code ,					--编码
                                                FullName ,				--名称
                                                DepartmentId AS ParentId ,--节点ID
                                                SortCode ,				--排序编码
                                                'Post' AS Sort			--分类
                                      FROM      Base_Post				--岗位表
          
                                    ) T
                                    LEFT JOIN Base_DataScopePermission dsp ON T.Id = dsp.ResourceId
                                                                              
																	  where ParentId = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var JsonData = new
            {
                rows = list,
            };
            return Content(JsonData.ToJson());

        }
        /// <summary>
        /// 查询前面50条用户信息（返回JSON）
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <returns></returns>
        public ActionResult Autocomplete(string keywords)
        {
            DataTable ListData = base_userbll.OptionUserList(keywords);
            return Content(ListData.ToJson());
        }
        /// <summary>
        /// 【用户管理】返回用户列表JSON
        /// </summary>
        /// <param name="keywords">查询关键字</param>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="DepartmentId">部门ID</param>
        /// <param name="ParameterJson">高级查询条件JSON</param>
        /// <param name="jqgridparam">表格参数</param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string keywords, string state, string CompanyId, string DepartmentId, string ParameterJson, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_userbll.GetPageList(keywords, state, CompanyId, DepartmentId, ParameterJson, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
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
        public ActionResult YHName(string userid)
        {
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + userid + "'");
            return Content(user.ToJson());
        }

        /// <summary>
        /// 【用户管理】提交表单
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="base_user">用户信息</param>
        /// <param name="base_employee">员工信息</param>
        /// <param name="BuildFormJson">自定义表单</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SubmitUserForm(string KeyValue, string delay, Base_User base_user, Base_Employee base_employee, string BuildFormJson, string postName, string jrPostName, string State1)
        {
            string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
            IDatabase database = DataFactory.Database();
            int IsOK = 0;
            Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + KeyValue + "'");
            try
            {
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    if (base_user.Leader == KeyValue)
                    {
                        throw new Exception("不能把自己设为直属领导");
                    }
                    DataTable dt = base_userbll.GetAllSubordinate(KeyValue);
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["userid"].ToString() == base_user.Leader)
                        {
                            throw new Exception("不能把直接下属或间接下属设为直属领导");
                        }
                    }
                }
                if (base_user.State == "正式" && user.State != "正式")
                {
                    //员工薪资表    
                    Base_User_Pay payid = DataFactory.Database().FindEntityByWhere<Base_User_Pay>(" and mainid='" + KeyValue + "'");
                    HR_PayHD payTF = DataFactory.Database().FindEntityByWhere<HR_PayHD>(" and name='" + base_user.RealName + "'");
                    if (payTF != null)
                    {
                        payid.BasePay = payTF.Basepayz;
                        payid.MeritPay = payTF.Meritpayz;
                        payid.JobAllowance = payTF.Dutyallowancez;
                        payid.Subsidies = payTF.Varioussubsidiesz;
                        payid.ConcurrentSubsidies = "0";
                        DataFactory.Database().Update<Base_User_Pay>(payid);
                    }
                }
                DbTransaction isOpenTrans = database.BeginTrans();
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder strey = new StringBuilder();
                strey.AppendFormat(@"select * from Base_Post where FullName='{0}'", base_user.PostName);
                DataTable listery = DataFactory.Database().FindTableBySql(strey.ToString());

                if (!string.IsNullOrEmpty(KeyValue))
                {
                    List<string> mailsTo = new List<string>
                    {
                        "kyle.sun@herm-archer.com"
                    };
                    if (postName != "")
                    {
                        Hashtable ht = new Hashtable();
                        ht.Add("userid", KeyValue);
                        ht.Add("Category", "3");
                        ht.Add("SortCode", 99);
                        database.Delete("Base_ObjectUserRelation", ht);
                        database.Commit();
                        Base_ObjectUserRelation base_objectUserReation = new Base_ObjectUserRelation();
                        base_objectUserReation.ObjectId = postName;
                        base_objectUserReation.UserId = KeyValue;
                        base_objectUserReation.Category = "3";
                        base_objectUserReation.SortCode = 99;
                        base_objectUserReation.Create();
                        database.Insert(base_objectUserReation, isOpenTrans);
                        database.Commit();
                        if (jrPostName != "")
                        {
                            Base_ObjectUserRelation base_objectUserReation2 = new Base_ObjectUserRelation();
                            base_objectUserReation2.ObjectId = jrPostName;
                            base_objectUserReation2.UserId = KeyValue;
                            base_objectUserReation.Category = "3";
                            base_objectUserReation2.SortCode = 99;
                            base_objectUserReation2.Create();
                            database.Insert(base_objectUserReation2, isOpenTrans);
                            database.Commit();
                        }
                    }

                    base_user.PostName = postName;
                    base_user.jrPostName = jrPostName;
                    base_user.Modify(KeyValue);
                    base_employee.Modify(KeyValue);

                    IsOK = database.Update(base_user, isOpenTrans);
                    this.WriteLog(IsOK, base_user, user, KeyValue, ManageProvider.Provider.Current().UserName + "在" + DateTime.Now + "编辑并保存" + base_user.RealName + "的信息，合同无固定期限为" + base_user.IsFixedDate + Message);
                    database.Update(base_employee, isOpenTrans);
                    database.Commit();

                    #region 延迟入职相关
                    if (delay == "delay")
                    {
                        //用传过来的值与数据库中的进行比对
                        DataTable dt = database.FindTableBySql(string.Format(@"select a.ContractStartDate, LeaderEmail=(select email from base_user b where a.leader=b.userid) from base_user a 
                            where a.UserId = '{0}'", KeyValue));
                        if (DataHelper.IsExistRows(dt))
                        {
                            DateTime dbTime = (DateTime)dt.Rows[0][0];
                            //if (dbTime >= base_user.ContractStartDate)
                            //{
                            //    return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：选择的日期小于或等于先前的日期。" }.ToString());
                            //}
                            //邮件内容
                            string content = base_userbll.GetEmail(KeyValue, base_user, "下列即将入职的新进员工，入职日期有所延迟，请注意，谢谢！");
                            mailsTo.Add(dt.Rows[0]["leaderemail"].ToString());

                            string IsServer = ConfigHelper.AppSettings("IsServer");
                            if (IsServer == "1")
                            {
                                int index = mailsTo.FindIndex(a => a.ToLower() == dt.Rows[0]["leaderemail"].ToString().ToLower());
                                if (index == -1)
                                {
                                    mailsTo.Add(dt.Rows[0]["leaderemail"].ToString());
                                }
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, new string[] { "lingxian.shen@herm-archer.com" }, null, null, "员工延迟入职提醒", content);
                                base_user.Modify(KeyValue);
                                base_employee.Modify(KeyValue);
                                database.Update(base_user, isOpenTrans);
                                database.Update(base_employee, isOpenTrans);
                                database.Commit();
                            }
                            else
                            {
                                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null, null, null, "员工延迟入职提醒", content);
                                base_user.Modify(KeyValue);
                                base_employee.Modify(KeyValue);
                                database.Update(base_user, isOpenTrans);
                                database.Update(base_employee, isOpenTrans);
                                database.Commit();
                            }
                            return Content(new JsonMessage { Success = true, Code = "1", Message = "延迟入职成功,邮件即将发送。" }.ToString());
                        }
                    }
                    #endregion
                    string s = base_user.ToString();
                    string s1 = s.Replace("\"\"", "null");
                    string sqlNew = "";
                    string sqlValue = "";
                    PropertyInfo[] properties = base_user.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                    foreach (PropertyInfo item in properties)
                    {
                        try
                        {
                            string name = item.Name;
                            object value = item.GetValue(base_user, null);
                            sqlNew += name + ",";
                            sqlValue += value + ",";
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }

                    sqlNew = sqlNew.Substring(0, sqlNew.Length - 1);
                    sqlValue = sqlValue.Substring(0, sqlValue.Length - 1);
                    //状态0为未下发 1为已下发
                    XFJLController.recordSql("Base_User", base_user.UserId, base_user.Code, "u", sqlNew, sqlValue, "0", isOpenTrans);

                    if (base_user.State == "已离职")
                    {
                        #region 删除TimeCard用户信息以及权限信息
                        //StringBuilder oaStr = new StringBuilder();
                        //oaStr.Append("delete FROM T_TC_User WHERE Marks = 1 and UserCode = '" + base_user.Code + "'");
                        //DataFactory.Database("MYOA_SqlServer").ExecuteBySql(oaStr);
                        //StringBuilder eflowStr = new StringBuilder();
                        //eflowStr.Append("delete from CU_TC_Privilage where UserID = '" + base_user.Code + "'");
                        //DataFactory.Database("eFlow_SqlServer").ExecuteBySql(eflowStr);
                        #endregion

                        #region 已离职后发送邮件通知公司相关人员
                        //string IsServer = ConfigHelper.AppSettings("IsServer");
                        //if (State1!= "已离职")
                        //{
                        //    if (IsServer == "1")
                        //    {
                        //        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, new string[] { "lingxian.shen@herm-archer.com" }, null, null, "员工离职提醒", "<p style=\"color:blue\">Hi Team, </br>     公司员工：" + base_user.DepartmentName + " " + base_user.RealName + "(" + base_user.EName + ")因" + base_user.leavingReasons + ",已于今日离职，该员工的相关账号及权限已经全部删除，具体交接事项请咨询该员工的直接上级。</br>请各位知悉，谢谢。</p></br><p style=\"font-size:12px;color:blue\">该邮件为系统自动发送，请勿回复。</p>");
                        //        database.Commit();
                        //    }
                        //    else
                        //    {
                        //        HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "Kyle.Sun@herm-archer.com" }, null, null, null, "员工离职提醒", "<p style=\"color:blue\">Hi Team, </br>     公司员工：" + base_user.DepartmentName + " " + base_user.RealName + "(" + base_user.EName + ")因" + base_user.leavingReasons + ",已于今日离职，该员工的相关账号及权限已经全部删除，具体交接事项请咨询该员工的直接上级。</br>请各位知悉，谢谢。</p></br><p style=\"font-size:12px;color:blue\">该邮件为系统自动发送，请勿回复。</p>");
                        //    }
                        //}
                        #endregion
                    }
                    else if (base_user.State == "放弃入职")
                    {
                        #region 删除TimeCard用户信息以及权限信息

                        //StringBuilder oaStr = new StringBuilder();
                        //oaStr.Append("delete FROM T_TC_User WHERE Marks = 1 and UserCode = '" + base_user.Code + "'");
                        //DataFactory.Database("MYOA_SqlServer").ExecuteBySql(oaStr);
                        //StringBuilder eflowStr = new StringBuilder();
                        //eflowStr.Append("delete from CU_TC_Privilage where UserID = '" + base_user.Code + "'");
                        //DataFactory.Database("eFlow_SqlServer").ExecuteBySql(eflowStr);

                        #endregion

                        #region 放弃入职后发送邮件通知公司相关人员
                        //邮件内容
                        string leaderSql = string.Format(@"select LeaderEmail=(select email from base_user b where a.leader=b.userid) from base_user a 
                            where a.UserId = '{0}'", KeyValue);
                        DataTable leaderDt = DataFactory.Database().FindTableBySql(leaderSql);
                        if (DataHelper.IsExistRows(leaderDt))
                        {
                            int index = mailsTo.FindIndex(a => a.ToLower() == leaderDt.Rows[0]["leaderemail"].ToString().ToLower());
                            if (index == -1)
                            {
                                mailsTo.Add(leaderDt.Rows[0]["leaderemail"].ToString());
                            }
                        }
                        string content = base_userbll.GetEmail(KeyValue, base_user, "下列即将入职的新进员工，因个人原因放弃入职，请注意并进行相关调整，谢谢！");

                        string IsServer = ConfigHelper.AppSettings("IsServer");
                        if (IsServer == "1")
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailsTo, new string[] { "lingxian.shen@herm-archer.com" }, null, null, "员工放弃入职提醒", "<p style=\"color:blue\">Hi Team, </br>     待入职员工：" + base_user.DepartmentName + " " + base_user.RealName + "(" + base_user.EName + ")因个人原因放弃入职，HR已对提前创建的待入职员工信息进行删除。</br>请相关部门知悉，谢谢。</p>");
                        }
                        else
                        {
                            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null, null, null, "员工放弃入职提醒", content);
                        }
                        #endregion
                    }
                    #region 同步MYOA数据库的S_User表
                    //StringBuilder sBuilder = new StringBuilder();
                    //sBuilder.AppendFormat("UPDATE S_User set username='{0}',eusername='{1}',domainUser='{2}',IsHeader='{4}',Header='{5}',state='{6}',marks='{7}',signid='{8}',sex='{9}' where worknum='{3}'",
                    //     base_user.RealName, base_user.Account, base_user.Account, base_user.Code,base_user.IsHeader,leaderid,state,"1", base_user.SignId, sex);

                    //int count = db.ExecuteBySql(sBuilder);
                    #endregion
                }
                else
                {
                    base_user.Create();
                    base_user.SortCode = CommonHelper.GetInt(BaseFactory.BaseHelper().GetSortCode<Base_User>("SortCode"));
                    base_employee.Create();
                    base_employee.EmployeeId = base_user.UserId;
                    base_employee.UserId = base_user.UserId;

                    //岗位数据新增
                    if (postName != "")
                    {
                        StringBuilder lutreyw = new StringBuilder();
                        Base_ObjectUserRelation base_objectUserReation = new Base_ObjectUserRelation();
                        base_objectUserReation.Category = "3";
                        base_objectUserReation.ObjectId = postName;
                        base_objectUserReation.UserId = base_user.UserId;
                        base_objectUserReation.SortCode = 1;
                        base_objectUserReation.Create();
                    }

                    if (jrPostName != "")
                    {
                        StringBuilder lutreyw = new StringBuilder();
                        Base_ObjectUserRelation base_objectUserReation = new Base_ObjectUserRelation();
                        base_objectUserReation.Category = "3";
                        base_objectUserReation.ObjectId = jrPostName;
                        base_objectUserReation.UserId = base_user.UserId;
                        base_objectUserReation.SortCode = 1;
                        base_objectUserReation.Create();
                    }

                    string s = base_user.ToString();
                    string s1 = s.Replace("\"\"", "null");

                    //string sql = "UserId,CompanyId,DepartmentId,DepartmentName,InnerUser,Code,Account,Password,Secretkey,RealName,Spell,Gender,Birthday,Mobile,Telephone,OICQ,Email,ChangePasswordDate,OpenId,LogOnCount,FirstVisit,PreviousVisit,LastVisit,AuditStatus,AuditUserId,AuditUserName,AuditDateTime,Online,Remark,Enabled,SortCode,DeleteMark,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName,DeskTop,SID,Leader,zp,UserType,Position,Photo,Nation,MaritalStatus,IdentityCardNumber,NativePlace,Address,RegisteredResidence,Health,GraduateSchool,Professional,Education,Degree,EntryTime,IsHeader,State,PositiveTime,TurnoverTime,Marks,SignId,DomainUser,PositionClass,BankCard,GraduateDate,ContractStartDate,ContractEndDate,ControlCode,CostCenter,QADAccount,CarId,WorkPlace,totalYear,xrzxz,EName,ownEmail,HousingFund,xctype";
                    string sqlNew = "";
                    string sqlValue = "";
                    PropertyInfo[] properties = base_user.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
                    foreach (PropertyInfo item in properties)
                    {
                        try
                        {
                            string name = item.Name;
                            object value = item.GetValue(base_user, null);
                            sqlNew += name + ",";
                            sqlValue += value + ",";
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                    XFJLController.recordSql("Base_User", base_user.UserId, base_user.Code, "c", sqlNew, sqlValue, "0", isOpenTrans);

                    IsOK = database.Insert(base_user, isOpenTrans);
                    database.Insert(base_employee, isOpenTrans);
                    database.Commit();

                    #region 插入二次密码空数据
                    Base_User_Secondary entitySecondary = new Base_User_Secondary();
                    entitySecondary.UserId = base_user.UserId;
                    IsOK = DataFactory.Database().Insert(entitySecondary);
                    #endregion

                    Base_DataScopePermissionBll.Instance.AddScopeDefault(ModuleId, ManageProvider.Provider.Current().UserId, base_user.UserId, isOpenTrans);
                }
                Base_FormAttributeBll.Instance.SaveBuildForm(BuildFormJson, base_user.UserId, ModuleId, isOpenTrans);
                WriteLog(IsOK, KeyValue, Message);
                string sql = @"insert exam_live.dbo.t_4 
select realname as C_1,Gender AS C_2,code AS C_3,'学员' AS C_4,Education AS C_5,degree AS C_6,GraduateSchool AS C_7,
'汉捷机械部件（常州）有限公司' AS C_8,email AS C_9,1 AS C_10,1 AS C_11 from base_user where state in ('正式','试用期')
and code not in (select c_3 from exam_live.dbo.t_4)";
                DataFactory.Database().ExecuteBySql(new StringBuilder(sql));

                return Content(new JsonMessage { Success = true, Code = "1", Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult GetSubordinateInfo(string KeyValue)
        {
            try
            {
                List<Base_User> userList = DataFactory.Database().FindListBySql<Base_User>(string.Format("select * from base_user where Leader='{0}' and State!='已离职'", KeyValue));
                DataTable postDt = new DataTable();
                List<string> postList = new List<string>();
                List<string> objIdList = new List<string>();

                foreach (var item in userList)
                {
                    string strPost = "";
                    postDt = DataFactory.Database().FindTableBySql(string.Format("select * from Base_Post where PostId in( select ObjectId from Base_ObjectUserRelation where UserId = '{0}' and Category = 3)", item.UserId));
                    foreach (DataRow post in postDt.Rows)
                    {
                        strPost += post["FullName"].ToString();
                    }
                    postList.Add(strPost);

                    string strObjId = base_objectuserrelationbll.GetObjectId(item.UserId);
                    objIdList.Add(strObjId);
                }
                var JsonData = new
                {
                    postList = postList,
                    userList = userList,
                    objIdList = objIdList
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        /// <summary>
        /// 获取用户职员信息对象返回JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SetUserForm(string KeyValue)
        {
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(KeyValue);
            if (base_user == null)
            {
                return Content("");
            }
            Base_Employee base_employee = DataFactory.Database().FindEntity<Base_Employee>(KeyValue);
            Base_Company base_company = DataFactory.Database().FindEntity<Base_Company>(base_user.CompanyId);
            string strJson = base_user.ToJson();
            //公司
            strJson = strJson.Insert(1, "\"CompanyName\":\"" + base_company.FullName + "\",");
            //直属领导
            if (!string.IsNullOrEmpty(base_user.Leader))
            {
                Base_User base_leader = DataFactory.Database().FindEntity<Base_User>(base_user.Leader);
                strJson = strJson.Insert(1, "\"LeaderName\":\"" + base_leader.RealName + "\",");
            }
            //职位信息
            if (base_user.PositionClass != null && base_user.PositionClass != "")
            {
                OA_ZWDJ zwdj = DataFactory.Database().FindEntity<OA_ZWDJ>(base_user.PositionClass);

                if (zwdj.id != "" && zwdj.id != null)
                {
                    strJson = strJson.Insert(1, "\"PositionClassName\":\"" + zwdj.zj + zwdj.zw + "\",");
                }
            }
            #region 原有岗位input加载数据内容
            //岗位信息
            //List<Base_ObjectUserRelation> postLi = DataFactory.Database().FindList<Base_ObjectUserRelation>(" and userid='"+base_user.UserId+ "' and Category=3");
            //string strPost = "";
            //foreach (var item in postLi)
            //{
            //    Base_Post bp = DataFactory.Database().FindEntity<Base_Post>(item.ObjectId);
            //    strPost += bp.FullName+"|";
            //}
            //if (strPost != "")
            //{
            //    strJson = strJson.Insert(1, "\"PostName\":\"" + strPost.TrimEnd('|') + "\",");
            //}
            #endregion

            #region 现有2个岗位数据内容加载
            if (!string.IsNullOrEmpty(base_user.PostName) && base_user.PostName != "&nbsp;")
            {
                Base_Post bp = DataFactory.Database().FindEntity<Base_Post>(base_user.PostName);
                strJson = strJson.Insert(1, "\"PostName\":\"" + bp.FullName + "\",");
            }
            if (!string.IsNullOrEmpty(base_user.jrPostName) && base_user.jrPostName != "&nbsp;")
            {
                Base_Post bp = DataFactory.Database().FindEntity<Base_Post>(base_user.jrPostName);
                strJson = strJson.Insert(1, "\"jrPostName\":\"" + bp.FullName + "\",");
            }


            #endregion
            //员工信息
            strJson = strJson.Insert(1, base_employee.ToJson().Replace("{", "").Replace("}", "") + ",");
            //自定义
            strJson = strJson.Insert(1, Base_FormAttributeBll.Instance.GetBuildForm(KeyValue));
            return Content(strJson);
        }

        /// <summary>
        /// 选择直属领导
        /// </summary>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult SelectLeader()
        {
            return View();
        }


        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        [HttpPost]
        [ManagerPermission(PermissionMode.Enforce)]
        public override ActionResult Delete(string KeyValue, string ParentId, string DeleteMark)
        {
            Base_User base_user = DataFactory.Database().FindEntity<Base_User>(KeyValue);

            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (repositoryfactory.Repository().FindCount("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                foreach (string item in array)
                {
                    if (item == "admin")
                    {
                        throw new Exception("不能删除系统管理员帐号");
                    }

                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = repositoryfactory.Repository().Delete(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                        string s = base_user.ToString();
                        string s1 = s.Replace("\"\"", "null");

                        //string sql = "UserId,CompanyId,DepartmentId,DepartmentName,InnerUser,Code,Account,Password,Secretkey,RealName,Spell,Gender,Birthday,Mobile,Telephone,OICQ,Email,ChangePasswordDate,OpenId,LogOnCount,FirstVisit,PreviousVisit,LastVisit,AuditStatus,AuditUserId,AuditUserName,AuditDateTime,Online,Remark,Enabled,SortCode,DeleteMark,CreateDate,CreateUserId,CreateUserName,ModifyDate,ModifyUserId,ModifyUserName,DeskTop,SID,Leader,zp,UserType,Position,Photo,Nation,MaritalStatus,IdentityCardNumber,NativePlace,Address,RegisteredResidence,Health,GraduateSchool,Professional,Education,Degree,EntryTime,IsHeader,State,PositiveTime,TurnoverTime,Marks,SignId,DomainUser,PositionClass,BankCard,GraduateDate,ContractStartDate,ContractEndDate,ControlCode,CostCenter,QADAccount,CarId,WorkPlace,totalYear,xrzxz,EName,ownEmail,HousingFund,xctype";
                        //XFJLController.recordSql("Base_User", base_user.UserId, base_user.Code, "d", sql, s1, "0", null);
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<Base_User>().ToString();
                    Base_User entity = new Base_User();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = repositoryfactory.Repository().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                WriteLog(IsOk, array, Message);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                WriteLog(-1, array, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }



        #endregion

        #region 修改登录密码
        /// <summary>
        /// 重置密码
        /// </summary>
        /// <returns></returns>
        public ActionResult ResetPassword()
        {
            ViewBag.Account = Request["Account"];
            return View();
        }
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="KeyValue">主键</param>
        /// <param name="Password">新密码</param>
        /// <returns></returns>
        public ActionResult ResetPasswordSubmit(string KeyValue, string Password)
        {
            try
            {
                int IsOk = 0;
                Base_User base_user = new Base_User();
                base_user.UserId = KeyValue;
                base_user.ModifyDate = DateTime.Now;
                base_user.ModifyUserId = ManageProvider.Provider.Current().UserId;
                base_user.ModifyUserName = ManageProvider.Provider.Current().UserName;
                base_user.Secretkey = Md5Helper.MD5(CommonHelper.CreateNo(), 16).ToLower();
                base_user.Password = Md5Helper.MD5(DESEncrypt.Encrypt(Password, base_user.Secretkey).ToLower(), 32).ToLower();
                IsOk = repositoryfactory.Repository().Update(base_user);
                Base_SysLogBll.Instance.WriteLog(KeyValue, OperationType.Update, IsOk.ToString(), "修改密码");
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "密码修改成功。" }.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(KeyValue, OperationType.Update, "-1", "密码修改失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "密码修改失败：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 用户角色
        /// <summary>
        /// 用户角色
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Enforce)]
        public ActionResult UserRole()
        {
            return View();
        }
        /// <summary>
        /// 加载用户角色
        /// </summary>
        /// <param name="CompanyId">公司ID</param>
        /// <param name="UserId">用户Id</param>
        /// <returns></returns>
        public ActionResult UserRoleList(string CompanyId, string UserId)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = base_userbll.UserRoleList(CompanyId, UserId);
            foreach (DataRow dr in dt.Rows)
            {
                string strchecked = "";
                if (!string.IsNullOrEmpty(dr["objectid"].ToString()))//判断是否选中
                {
                    strchecked = "selected";
                }
                sb.Append("<li title=\"" + dr["fullname"] + "(" + dr["code"] + ")" + "\" class=\"" + strchecked + "\">");
                sb.Append("<a id=\"" + dr["RoleId"] + "\"><img src=\"../../Content/Images/Icon16/role.png \">" + dr["fullname"] + "</a><i></i>");
                sb.Append("</li>");
            }
            return Content(sb.ToString());
        }
        /// <summary>
        /// 用户角色 - 提交保存
        /// </summary>
        /// <param name="UserId">用户ID</param>
        /// <param name="ObjectId">角色id:1,2,3,4,5,6</param>
        /// <returns></returns>
        public ActionResult UserRoleSubmit(string UserId, string ObjectId)
        {
            try
            {
                string[] array = ObjectId.Split(',');
                int IsOk = base_objectuserrelationbll.BatchAddObject(UserId, array, "2");
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 个人中心
        /// <summary>
        /// 个人中心
        /// </summary>
        /// <returns></returns>
        public ActionResult PersonCenter()
        {

            if (ManageProvider.Provider.Current().Gender == "男")
            {
                ViewBag.imgGender = "man.png";
            }
            else
            {
                ViewBag.imgGender = "woman.png";
            }
            ViewBag.strUserInfo = ManageProvider.Provider.Current().UserName + "（" + ManageProvider.Provider.Current().Account + "）";
            if (ManageProvider.Provider.Current().IsSystem)
            {
                //throw new Exception("系统超级管理员拥有所有权限");
                return View("AdminCenter");
            }
            return View();
        }
        /// <summary>
        /// 验证旧密码
        /// </summary>
        /// <param name="OldPassword"></param>
        /// <returns></returns>
        public ActionResult ValidationOldPassword(string OldPassword)
        {
            if (ManageProvider.Provider.Current().Account == "admin" || ManageProvider.Provider.Current().Account == "guest")
            {
                return Content(new JsonMessage { Success = true, Code = "0", Message = "当前账户不能修改密码" }.ToString());
            }
            OldPassword = Md5Helper.MD5(DESEncrypt.Encrypt(Md5Helper.MD5(OldPassword, 32).ToLower(), ManageProvider.Provider.Current().Secretkey).ToLower(), 32).ToLower();
            if (OldPassword != ManageProvider.Provider.Current().Password)
            {
                return Content(new JsonMessage { Success = true, Code = "0", Message = "原密码错误，请重新输入" }.ToString());
            }
            else
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "通过信息验证" }.ToString());
            }
        }
        #endregion

        public ActionResult IndexAddrBook()
        {
            return View();
        }

        /// <summary>
        /// 物业人员信息
        /// </summary>
        /// <returns></returns>
        public ActionResult EMIndex()
        {
            return View();
        }

        /// <summary>
        /// 获取员工学历信息占比
        /// </summary>
        /// <returns></returns>
        public ActionResult GetYGXLData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_userbll.GetYGXLData();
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
        /// 获取员工年龄信息占比
        /// </summary>
        /// <returns></returns>
        public ActionResult GetAgeData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_userbll.GetAgeData();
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
        /// 获取每个部门人数
        /// </summary>
        /// <returns></returns>
        public ActionResult GetRSData()
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = base_userbll.GetRSData();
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

        public ActionResult SendPreviousVisit(string userid)
        {
            TimerTasks tt = new TimerTasks();
            tt.PreviousVisitPersonAuto("a587e60e-c552-43be-a448-ed9438059a44", userid);
            var JsonData = new
            {
                rows = "1"
            };
            return Content(JsonData.ToJson());
        }
        #region  跟新部门主管
        public ActionResult Setgxzg(string KeyValue)
        {
            string Name = "";
            StringBuilder sb = new StringBuilder();
            string sqle = string.Format(@"select * from Base_User where UserId ='{0}'", KeyValue);
            DataTable dte = DataFactory.Database().FindTableBySql(sqle);
            string sql = string.Format(@"select * from Base_Department where DepartmentId ='{0}'", dte.Rows[0]["departmentid"]);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                Name = dt.Rows[0]["manager"].ToString();
            }
            return Content(JsonConvert.ToString(Name));
        }
        public ActionResult Name(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            string sqle = string.Format(@"select * from Base_User where UserId ='{0}'", KeyValue);
            DataTable dte = DataFactory.Database().FindTableBySql(sqle);
            sb.Append(string.Format("update [dbo].[Base_Department] set Manager = '{0}' where DepartmentId = '{1}'", KeyValue, dte.Rows[0]["departmentid"]));
            int successl = repositoryfactory.Repository().ExecuteBySql(sb);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功" }.ToString());
        }
        #endregion
        #region 清除兼任信息
        public ActionResult Eliminate(string KeyValue)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select * from Base_User where UserId ='{0}'", KeyValue);
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                StringBuilder dt = new StringBuilder();
                dt.AppendFormat(@"update Base_User set jrCompanyId ='' , jrCompanyName='' , jrDepartmentId ='', jrDepartmentName = '' , jrLeader='' , jrLeaderName = '' , jrCostCenter ='' , jrPostName ='' where UserId = '{0}'", KeyValue);
                int order = DataFactory.Database().FindCountBySql(dt.ToString());
                StringBuilder dr = new StringBuilder();
                dr.AppendFormat(@"DELETE FROM Base_ObjectUserRelation where ObjectId='{0}' and UserId='{1}'", list.Rows[0]["jrpostname"], KeyValue);
                int affected = DataFactory.Database().FindCountBySql(dr.ToString());
                return Content(new JsonMessage { Success = true, Code = "1", Message = "清除成功" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }

        }


        #endregion

        //导出
        public void Excelout(string keywords, string state, string DepartmentId)
        {
            string sql = " where 1=1 ";
            if (!string.IsNullOrEmpty(keywords))
            {
                sql += " AND (u.RealName LIKE '" + "%" + keywords + "%'" + " OR u.Account LIKE'" + "%" + keywords + "%'" + " OR u.Code LIKE'" + "%" + keywords + "%'" + "OR u.Spell LIKE'" + "%" + keywords + "%')";
            }
            if (!string.IsNullOrEmpty(DepartmentId) && DepartmentId != "")
            {
                sql += " AND u.DepartmentId ='" + DepartmentId + "'";
            }
            if (!string.IsNullOrEmpty(state))
            {
                sql += " AND u.State ='" + state + "'";
            }
            else
            {
                sql += " AND (u.State = '正式' or u.State= '试用期'or u.State= '待入职')";
            }

            StringBuilder dt = new StringBuilder();
            dt.Append(@"SELECT  * FROM    ( SELECT   u.Code as 工号 ,u.RealName as 姓名,u.entrytime as 入职日期,                    
                                                u.Gender as 性别,					
                                                u.Mobile as 电话,					
                                                u.Telephone as 手机 ,				
                                                u.Email as 邮箱 ,	
                                                u.ownEmail as 个人邮箱,
                                                u.IdentityCardNumber as 身份证号,u.Education as 学历,				
                                                u.BankCard as 银行卡号,		    
                                                d.FullName AS 所在部门,d.Code as 成本中心,u.State,f.zw as 职等,f.zj as 职位等级,f.xctype as 薪酬类型,
												u.NativePlace as 籍贯,u.Address as 住址,u.RegisteredResidence as 籍贯住址,u.GraduateSchool as 毕业学校,u.Professional as 专业,
												u.Degree as 最高学位,u.MaritalStatus as 婚姻状况,u.TurnoverTime as 离职日期				
                                                FROM      Base_User u
                                                LEFT JOIN Base_Department d ON d.DepartmentId = u.DepartmentId 
                                                left join OA_ZWDJ f on u.PositionClass = f.id " + sql + ") T ");

            DataTable List = DataFactory.Database().FindTableBySql(dt.ToString());
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            for (int i = 0; i < List.Rows.Count; i++)
            {
                di.Add(new int[] { 1 + i, 0 }, (i + 1).ToString());
                di.Add(new int[] { 1 + i, 1 }, List.Rows[i]["工号"].ToString());
                di.Add(new int[] { 1 + i, 2 }, List.Rows[i]["姓名"].ToString());
                di.Add(new int[] { 1 + i, 3 }, List.Rows[i]["性别"].ToString());
                di.Add(new int[] { 1 + i, 4 }, List.Rows[i]["入职日期"].ToString());
                di.Add(new int[] { 1 + i, 5 }, List.Rows[i]["所在部门"].ToString());
                di.Add(new int[] { 1 + i, 6 }, List.Rows[i]["成本中心"].ToString());
                di.Add(new int[] { 1 + i, 7 }, List.Rows[i]["职等"].ToString());
                di.Add(new int[] { 1 + i, 8 }, List.Rows[i]["职位等级"].ToString());
                di.Add(new int[] { 1 + i, 9 }, List.Rows[i]["薪酬类型"].ToString());
                di.Add(new int[] { 1 + i, 10 }, List.Rows[i]["电话"].ToString());
                di.Add(new int[] { 1 + i, 11 }, List.Rows[i]["手机"].ToString());
                di.Add(new int[] { 1 + i, 12 }, List.Rows[i]["邮箱"].ToString());
                di.Add(new int[] { 1 + i, 13 }, List.Rows[i]["个人邮箱"].ToString());
                di.Add(new int[] { 1 + i, 14 }, List.Rows[i]["身份证号"].ToString());
                di.Add(new int[] { 1 + i, 15 }, List.Rows[i]["银行卡号"].ToString());
                di.Add(new int[] { 1 + i, 16 }, List.Rows[i]["学历"].ToString());
                di.Add(new int[] { 1 + i, 17 }, List.Rows[i]["籍贯"].ToString());
                di.Add(new int[] { 1 + i, 18 }, List.Rows[i]["住址"].ToString());
                di.Add(new int[] { 1 + i, 19 }, List.Rows[i]["籍贯住址"].ToString());
                di.Add(new int[] { 1 + i, 20 }, List.Rows[i]["毕业学校"].ToString());
                di.Add(new int[] { 1 + i, 21 }, List.Rows[i]["专业"].ToString());
                di.Add(new int[] { 1 + i, 22 }, List.Rows[i]["最高学位"].ToString());
                di.Add(new int[] { 1 + i, 23 }, List.Rows[i]["婚姻状况"].ToString());
                di.Add(new int[] { 1 + i, 24 }, List.Rows[i]["离职日期"].ToString());
            }
            string name = "员工信息" + DateTime.Now.ToString("mmss");
            string filename = "";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\员工信息.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            filename = Server.UrlDecode(name + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public ActionResult SyqState(string KeyValue)
        {

            try
            {
                Base_User user = DataFactory.Database().FindEntityByWhere<Base_User>(" and userid='" + KeyValue + "'");
                if (user.State == "试用期")
                {
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string newPath = basePath + "Resource\\Document\\HR\\";
                    if (System.IO.File.Exists(newPath + "试用期延长通知书.doc") == true)
                    {
                        System.IO.File.Delete(newPath + "试用期延长通知书.doc");
                    }
                    if (System.IO.File.Exists(newPath + "试用期延长通知书.pdf") == true)
                    {
                        System.IO.File.Delete(newPath + "试用期延长通知书.pdf");
                    }

                    HR_YCSYQ yc = new HR_YCSYQ();
                    DateTime Htime = Convert.ToDateTime(user.EntryTime);
                    Htime = Htime.AddYears(3);
                    DateTime Yctime = Convert.ToDateTime(user.PositiveTime);
                    Yctime = Yctime.AddMonths(3);
                    string dq = DateTime.Now.ToLongDateString().ToString();
                    yc.UserName = user.RealName;
                    yc.Context = Convert.ToDateTime(user.EntryTime).ToString("yyyy年MM月dd日") + "至" + Htime.ToString("yyyy年MM月dd日") + "期限为 3";
                    yc.Times = Convert.ToDateTime(user.PositiveTime).ToString("yyyy年MM月dd日");
                    yc.TYan = Yctime.ToString("yyyy年MM月dd日");
                    yc.DqTime = dq;
                    List<HR_YCSYQ> li = new List<HR_YCSYQ>();
                    li.Add(yc);
                    string result = LeaRun.Utilities.DeriveWord.HandleWord(basePath + "Resource\\Template\\试用期延长通知书.doc", newPath + "试用期延长通知书" + ".doc", li);
                    //word转pdf
                    Spire.Doc.Document document = new Spire.Doc.Document(newPath + "试用期延长通知书.doc");
                    document.SaveToFile(newPath + "试用期延长通知书" + ".pdf", Spire.Doc.FileFormat.PDF);
                    IList<string> attachments = new List<string>();
                    attachments.Add(newPath + "试用期延长通知书.pdf");

                    string ssb = string.Format(@"select Email from Base_User  where  userid =(select Leader from Base_User where RealName ='{0}')", user.RealName);
                    DataTable dt = DataFactory.Database().FindTableBySql(ssb);
                    List<string> NameEamil = new List<string>();
                    if (dt.Rows.Count > 0)
                    {
                        NameEamil.Add(dt.Rows[0]["Email"].ToString());
                    }

                    string Gen = "";
                    if (user.Gender == "男")
                    {
                        Gen = "先生";
                    }
                    else
                    {
                        Gen = "女士";
                    }
                    NameEamil.Add(user.ownEmail);
                    NameEamil.Add("Peter.Tang@herm-archer.com");
                    NameEamil.Add("lingxian.shen@herm-archer.com");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(NameEamil, new List<string> { "lingxian.shen@herm-archer.com" }, new List<string> { "Kyle.Sun@herm-archer.com" }, attachments, "【汉捷机械】试用期延长通知", user.RealName + "" + Gen + ", </br> 您好。</br>");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { user.Email, NameEamil, "Peter.Tang@herm-archer.com", "lingxian.shen@herm-archer.com" }, null, new List<string> { "Kyle.Sun@herm-archer.com" }, attachments, "【汉捷机械】试用期延长通知", user.RealName + "" + Gen + ", </br> 您好。</br>");
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "Kyle.Sun@herm-archer.com" }, null, null, attachments, "【汉捷机械】试用期延长通知", user.RealName + "" + Gen + ", </br> 您好。</br>");
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
                }
                return Content(new JsonMessage { Success = true, Code = "2", Message = "发送失败！此员工状态是:" + user.State }.ToString());
            }
            catch (Exception)
            {

                throw;
            }

        }

        #region 二次密码修改
        public ActionResult SecondaryPassword()
        {
            ViewBag.Account = Request["Account"];
            return View();
        }
        /// <summary>
        /// 二次修改密码
        /// </summary>
        /// <param name="KeyValue">主键</param>
        /// <param name="Password">新密码</param>
        /// <returns></returns>
        public ActionResult SecondaryPasswordSubmit(string KeyValue, string Password)
        {
            try
            {
                int IsOk = 0;
                Base_User_Secondary entity = new Base_User_Secondary();
                entity.id = KeyValue;
                entity.SecondarySecretKey = Md5Helper.MD5(CommonHelper.CreateNo(), 16).ToLower();
                entity.SecondaryPassword = Md5Helper.MD5(DESEncrypt.Encrypt(Password, entity.SecondarySecretKey).ToLower(), 32).ToLower();
                IsOk = DataFactory.Database().Update(entity);
                Base_SysLogBll.Instance.WriteLog(KeyValue, OperationType.Update, IsOk.ToString(), "修改二次密码");
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "二次密码修改成功。" }.ToString());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog(KeyValue, OperationType.Update, "-1", "二次密码修改失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "二次密码修改失败：" + ex.Message }.ToString());
            }
        }
        public ActionResult CheckSecondaryPassword()
        {
            return View();
        }
        /// <summary>
        /// 二次验证密码
        /// </summary>
        /// <param name="KeyValue">主键</param>
        /// <param name="Password">新密码</param>
        /// <returns></returns>
        public ActionResult CheckSecondaryPasswordSubmit(string KeyValue, string Password)
        {
            try
            {
                Base_User_Secondary oldEntity = DataFactory.Database().FindEntity<Base_User_Secondary>(KeyValue);
                string SecondaryPassword = Md5Helper.MD5(DESEncrypt.Encrypt(Password, oldEntity.SecondarySecretKey).ToLower(), 32).ToLower();
                if (oldEntity.SecondaryPassword == SecondaryPassword)
                {
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "二次密码验证成功。" }.ToString());
                }
                else
                {
                    return Content(new JsonMessage { Success = false, Code = "0", Message = "二次密码验证失败。" }.ToString());
                }
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "二次密码登录失败：" + ex.Message }.ToString());
            }
        }
        #endregion
    }
}