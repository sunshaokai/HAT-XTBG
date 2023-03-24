using LeaRun.Business;
using LeaRun.Cache;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp._01_Extension;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Controllers
{
    /// <summary>
    /// 公共控制器
    /// </summary>
    public class UtilityController : Controller
    {

        #region 工具栏/右击栏 按钮
        /// <summary>
        /// 加载工具栏/右击栏 按钮
        /// </summary>
        /// <returns></returns>
        [StorageLogin]
        public ActionResult LoadButton()
        {
            Base_ButtonPermissionBll base_buttonpermissionbll = new Base_ButtonPermissionBll();
            string ObjectId = "";
            try
            {
                ObjectId = ManageProvider.Provider.Current().ObjectId;

            }
            catch (Exception)
            {
                ObjectId = "admin";
            }

            string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
            List<Base_Button> list = base_buttonpermissionbll.GetButtonList(ObjectId, ModuleId).FindAll(t => t.Enabled == 1);
            return Content(list.ToJson().Replace("&nbsp;", ""));
        }
        #endregion

        #region 表格视图列名
        /// <summary>
        /// 表格视图列名
        /// </summary>
        /// <returns></returns>
        public ActionResult LoadViewColumn()
        {
            try
            {
                Base_ViewPermissionBll base_viewpermissionbll = new Base_ViewPermissionBll();
                string ObjectId = ManageProvider.Provider.Current().ObjectId;
                string ModuleId = DESEncrypt.Decrypt(CookieHelper.GetCookie("ModuleId"));
                List<Base_View> list = base_viewpermissionbll.GetViewList(ObjectId, ModuleId).FindAll(t => t.Enabled == 1);
                return Content(list.ToJson());
            }
            catch (Exception)
            {
                List<Base_View> list = new List<Base_View>();
                return Content(list.ToJson());
            }


        }
        /// <summary>
        /// 自定义格式化
        /// </summary>
        /// <param name="CustomSwitch"></param>
        /// <returns></returns>
        public string ToFormatter(string CustomSwitch)
        {
            StringBuilder str = new StringBuilder();
            str.Append("function (cellvalue, options, rowObject) {");
            Hashtable ht = HashtableHelper.JsonToHashtable(CustomSwitch);
            if (ht != null && ht.Count > 0)
            {
                foreach (string key in ht.Keys)
                {
                    str.Append("if (cellvalue == '" + key + "')");
                    str.Append("    return \"" + ht[key] + "\";");
                }
            }
            else
            {
                str.Append("return \"<img src='../../Content/Images/\" + cellvalue + \"'/>\";");
            }
            str.Append("}");
            return str.ToString();
        }
        #endregion

        #region 公共查询
        public Base_QueryRecordBll base_queryrecordbll = new Base_QueryRecordBll();
        /// <summary>
        /// 【查询页面】
        /// </summary>
        /// <returns></returns>
        public ActionResult QueryPage()
        {
            return View();
        }
        /// <summary>
        /// 【查询页面】方案列表
        /// </summary>
        /// <param name="ModuleId">模块ID</param>
        /// <returns></returns>
        public ActionResult QueryListProject(string ModuleId)
        {
            string CreateUserId = ManageProvider.Provider.Current().UserId;
            List<Base_QueryRecord> list = base_queryrecordbll.GetList(ModuleId, CreateUserId);
            string JsonData = list.ToJson().Replace("ParamName", "FieldName").Replace("Operation", "CompareValue").Replace("ParamValue", "FilterValue");
            return Content(JsonData);
        }
        /// <summary>
        /// 【查询页面】删除方案
        /// </summary>
        /// <param name="QueryRecordId"></param>
        /// <returns></returns>
        public ActionResult QueryDeleteProject(string QueryRecordId)
        {
            try
            {
                var Message = "删除失败。";
                int IsOk = DataFactory.Database().Delete<Base_QueryRecord>(QueryRecordId);
                if (IsOk > 0)
                {
                    Message = "删除成功。";
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 【查询页面】保存方案
        /// </summary>
        /// <param name="QueryRecordId">主键</param>
        /// <param name="entity">对象实体</param>
        /// <returns></returns>
        public ActionResult QuerySaveProject(string QueryRecordId, Base_QueryRecord entity)
        {
            try
            {
                int IsOk = 0;
                string Message = QueryRecordId == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(QueryRecordId))
                {
                    entity.Modify(QueryRecordId);
                    IsOk = DataFactory.Database().Update(entity);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 【查询页面】设置初始化默认方案
        /// </summary>
        /// <param name="ModuleId">模块ID</param>
        /// <param name="QueryRecordId">主键</param>
        /// <returns></returns>
        public ActionResult QueryDefaultProject(string ModuleId, string QueryRecordId)
        {
            try
            {
                int IsOk = base_queryrecordbll.DefaultProject(ModuleId, QueryRecordId);
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = "操作成功。" }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，错误：" + ex.Message }.ToString());
            }
        }
        #endregion

        #region 省、市、区 列表
        Base_ProvinceCityBll base_provincecitybll = new Base_ProvinceCityBll();
        /// <summary>
        /// 获取省、市、区 列表
        /// </summary>
        /// <param name="ParentId"></param>
        /// <returns></returns>
        public ActionResult GetProvinceCityListJson(string ParentId)
        {
            List<Base_ProvinceCity> ListData = base_provincecitybll.GetList(ParentId);
            return Content(ListData.ToJson());
        }
        #endregion

        #region 验证对象值不能重复
        /// <summary>
        /// 验证对象值不能重复
        /// </summary>
        /// <param name="tablename">实体类</param>
        /// <param name="fieldname">属性字段</param>
        /// <param name="fieldvalue">属性字段值</param>
        /// <param name="keyfield">主键字段</param>
        /// <param name="keyvalue">主键字段值</param>
        /// <returns></returns>
        public ActionResult FieldExist(string tablename, string fieldname, string fieldvalue, string keyfield, string keyvalue)
        {
            bool IsOk = BaseFactory.BaseHelper().FieldExist(tablename, fieldname, fieldvalue, keyfield, keyvalue);
            return Content(IsOk.ToString().ToLower());
        }
        #endregion

        #region JqGrid导出Excel
        /// <summary>
        /// 获取要导出表头字段
        /// </summary>
        /// <returns></returns>
        public ActionResult GetDeriveExcelColumn()
        {
            string JsonColumn = GZipHelper.Uncompress(CacheHelper.Get("JsonColumn_DeriveExcel").ToString());
            return Content(JsonColumn);
        }
        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="ExportField">要导出字段</param>
        public void GetDeriveExcel(string ExportField)
        {
            string JsonColumn = GZipHelper.Uncompress(CacheHelper.Get("JsonColumn_DeriveExcel").ToString());
            string JsonData = GZipHelper.Uncompress(CacheHelper.Get("JsonData_DeriveExcel").ToString());
            string JsonFooter = GZipHelper.Uncompress(CacheHelper.Get("JsonFooter_DeriveExcel").ToString());
            string fileName = GZipHelper.Uncompress(CacheHelper.Get("FileName_DeriveExcel").ToString());

            DeriveExcel.JqGridToExcel(JsonColumn, JsonData, ExportField, fileName);

            CacheHelper.Remove("JsonColumn_DeriveExcel");
            CacheHelper.Remove("JsonData_DeriveExcel");
            CacheHelper.Remove("JsonFooter_DeriveExcel");
            CacheHelper.Remove("FileName_DeriveExcel");
        }

        /// <summary>
        /// 员工信息表导出
        /// 根据条件获取列表并导出EXCEL数据
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="state"></param>
        /// <param name="DepartmentId"></param>
        public void GetDeriveAllExcel(string keywords, string state, string DepartmentId)
        {
            string sql = @" from Base_User b left join Base_Company c on b.CompanyId = c.CompanyId 
                 left join OA_ZWDJ f on b.PositionClass = f.id  where 1=1 ";
            if (!string.IsNullOrEmpty(keywords))
            {
                sql += " AND (b.RealName LIKE '" + "%" + keywords + "%'" + " OR b.Account LIKE'" + "%" + keywords + "%'" + " OR b.Code LIKE'" + "%" + keywords + "%'" + "OR b.Spell LIKE'" + "%" + keywords + "%')";
            }
            if (!string.IsNullOrEmpty(DepartmentId) && DepartmentId != "")
            {
                sql += " AND b.DepartmentId ='" + DepartmentId + "'";
            }
            if (!string.IsNullOrEmpty(state))
            {
                sql += " AND b.State ='" + state + "'";
            }
            else
            {
                sql += " AND (b.State = '正式' or b.State= '试用期'or b.State= '待入职')";
            }
            //string ExportField = "select c.FullName as '所在公司', b.DepartmentName  as '所在部门',b.Account as '登录账号', b.RealName as '员工姓名',b.Spell as '拼音',b.Gender  as '性别' ,b.Birthday as '出生日期',b.Mobile '手机号码',b.Telephone as '紧急联系人电话',b.Email as '公司电子邮箱',b.ChangePasswordDate  as '修改电话号码日期',b.OpenId as'门禁',b.LogOnCount  as '登陆次数',b.FirstVisit as '第一次访问',b.PreviousVisit as '前一次访问',b.LastVisit as '最后一次访问',b.AuditStatus as '审计现状',b.AuditUserName as '审计人名称',b.AuditDateTime as '审计日期',b.CarPp as '车辆品牌',b.CarColor as '车辆颜色',b.Online as '在线',b.Remark as '说明'  ,b.Enabled as '是否有用',b.DeleteMark as '删除会话',b.CreateDate as '创建日期',b.CreateUserName as '创建人',b.ModifyDate as '修改日期',b.ModifyUserName as '修改人',b.DeskTop,b.UserType as '使用者类型',b.Position  as '使用者职位',b.Nation as  '民族',b.MaritalStatus as '婚姻状况' ,b.NativePlace  as '籍贯',b.Address as '实际居住地',b.RegisteredResidence as '户口所在地',b.Health as '健康状况',b.GraduateSchool as '毕业院校',b.Professional as '所学专业',b.Education  as '最高学历',b.Degree as '最高学位',b.EntryTime as '入职日期',b.IsHeader  as '是否是领导',b.State as '状态',b.PositiveTime as '转正日期',b.TurnoverTime  as '离职日期',b.Marks as '等级',b.SignId as '考勤编号',b.DomainUser as '域用户名',b.GraduateDate  as '毕业日期',b.ContractStartDate as '合同日期起',b.ContractEndDate  as '合同日期止',b.CostCenter as '成本中心',b.QADAccount as 'QAD账号',b.CarId as '车牌',b.WorkPlace as '工作地点',b.totalYear as '累计年限',b.EName  as '英文名',b.ownEmail as '个人电子邮箱',b.jjlxr as '紧急联系人',b.jjlxrfs  as '关系',b.TimeCard as '考勤卡',b.workingtime as '工作时间',b.workingshoes as '工作鞋码',b.ComputerType as '电脑类型',b.IsFixedDate  as '合同期限'";
            string ExportField = "select b.Code as 工号,b.RealName as 姓名,b.Gender  as 性别,b.EntryTime as 入职日期, b.DepartmentName  as 所在部门,b.CostCenter as 成本中心,f.zj as 职等,f.zw as 职位等级, b.xctype as 薪酬类型,b.Mobile 手机,b.Email as 邮箱,b.ownEmail as 个人邮箱,b.bankcard as 银行卡号,b.identitycardnumber as 身份证号,b.education as 学历";
            DataTable dtAll = DataFactory.Database().FindTableBySql(ExportField + sql);
            string fileName = "导出查询结果";
            //string ExportFieldChina = "所在公司,所在部门,登录账号,员工姓名,拼音,性别,出生日期,手机号码,紧急联系人电话,公司电子邮箱,修改电话号码日期,门禁,登陆次数,第一次访问,前一次访问,最后一次访问,审计现状,审计人名称,审计日期,车辆品牌,车辆颜色,在线,说明,是否有用,删除会话,创建日期,创建人,修改日期,修改人,使用者类型,使用者职位,民族,婚姻状况,籍贯,实际居住地,户口所在地,健康状况,毕业院校,所学专业,最高学历,最高学位,入职日期,是否是领导,状态,转正日期,离职日期,等级,考勤编号,域用户名,毕业日期,合同日期起,合同日期止,成本中心,QAD账号,车牌,工作地点,累计年限,英文名,个人电子邮箱,紧急联系人,关系,考勤卡,工作时间,工作鞋码,电脑类型,合同期限";
            string ExportFieldChina = "工号,姓名,性别,入职日期,所在部门,成本中心,职等,职位等级,薪酬类型,手机,邮箱,个人邮箱,银行卡号,身份证号,学历";
            string[] ColumnName = ExportFieldChina.Split(',');
            DeriveExcel.DataTableToExcel(dtAll, ColumnName, fileName);
        }

        /// <summary>
        /// 写入数据到Cookie
        /// </summary>
        /// <param name="JsonColumn">表头</param>
        /// <param name="JsonData">数据</param>
        /// <param name="JsonFooter">底部合计</param>
        [ValidateInput(false)]
        public void SetDeriveExcel(string JsonColumn, string JsonData, string JsonFooter, string FileName)
        {
            CacheHelper.Add("JsonColumn_DeriveExcel", GZipHelper.Compress(JsonColumn));
            CacheHelper.Add("JsonData_DeriveExcel", GZipHelper.Compress(JsonData));
            CacheHelper.Add("JsonFooter_DeriveExcel", GZipHelper.Compress(JsonFooter));
            CacheHelper.Add("FileName_DeriveExcel", GZipHelper.Compress(FileName));
        }
        #endregion

        #region 选择用户
        Base_UserBll base_userbll = new Base_UserBll();
        /// <summary>
        /// 选择用户
        /// </summary>
        /// <returns></returns>
        public ActionResult OptionUser()
        {
            return View();
        }
        /// <summary>
        ///用户列表JSON
        /// </summary>
        /// <param name="keyword">模糊查询</param>
        /// <returns></returns>
        public ActionResult OptionUserJson(string keyword)
        {
            DataTable ListData = base_userbll.OptionUserList(keyword);
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            if (DataHelper.IsExistRows(ListData))
            {
                foreach (DataRow item in ListData.Rows)
                {
                    sb.Append("{");
                    sb.Append("\"id\":\"" + item["userid"] + "\",");
                    sb.Append("\"text\":\"" + item["realname"] + "（" + item["account"] + "）\",");
                    sb.Append("\"account\":\"" + item["account"] + "\",");
                    sb.Append("\"code\":\"" + item["code"] + "\",");
                    sb.Append("\"realname\":\"" + item["realname"] + "\",");
                    string Genderimg = "user_female.png";
                    if (item["Gender"].ToString() == "男")
                    {
                        Genderimg = "user_green.png";
                    }
                    sb.Append("\"img\":\"/Content/Images/Icon16/" + Genderimg + "\",");
                    sb.Append("\"isexpand\":true,");
                    sb.Append("\"hasChildren\":false");
                    sb.Append("},");
                }
                sb = sb.Remove(sb.Length - 1, 1);
            }
            sb.Append("]");
            return Content(sb.ToString());
        }
        #endregion

        #region 生成打印
        /// <summary>
        /// 打印当前页
        /// </summary>
        /// <returns></returns>
        public ActionResult PrintPage()
        {
            return View();
        }
        #endregion

        //        #region 工作流处理
        //        WF_ExcuteBll wf_excutebll = new WF_ExcuteBll();
        //        /// <summary>
        //        /// 审核处理页面
        //        /// </summary>
        //        /// <returns></returns>
        //        public ActionResult AuditIndex(string frmTitle)
        //        {
        //            return View();
        //        }
        //        /// <summary>
        //        /// 审核处理记录
        //        /// </summary>
        //        /// <param name="TaskId">任务Id</param>
        //        /// <returns></returns>
        //        public ActionResult GetAuditRecordListJson(string TaskId)
        //        {
        //            var JsonData = new
        //            {
        //                rows = wf_excutebll.GetAuditRecordList(TaskId),
        //            };
        //            return Content(JsonData.ToJson());
        //        }
        //        /// <summary>
        //        /// 审核节点步骤
        //        /// </summary>
        //        /// <param name="TaskId">任务Id</param>
        //        /// <returns></returns>
        //        public ActionResult GetAuditNodeJson(string TaskId)
        //        {
        //            List<string[]> list = wf_excutebll.GetExcuteNode(TaskId);
        //            return Content(list.ToJson());
        //        }
        //        /// 执行工作流
        //        /// </summary>
        //        /// <param name="taskId">任务ID</param>
        //        /// <param name="buttonId">按钮ID</param>
        //        /// <param name="executyType">是否通过（3-不通过，1,2,4-通过、-1结束流程）</param>
        //        /// <param name="HandSuggest">处理意见</param>
        //        /// <returns></returns>
        //        public ActionResult ExcuteFlow(string taskId, string buttonId, int executyType, string HandSuggest, string flowTitle)
        //        {
        //            WF_ExcuteBll wf_excutebll = new WF_ExcuteBll();
        //            IDatabase database = DataFactory.Database();
        //            //根据buttonId获得节点ID和操作类型(已作废的流程要筛选掉)
        //            WF_NodeButtonRelation wf_nodebuttonrelation = database.FindEntityBySql<WF_NodeButtonRelation>(string.Format(@"SELECT  b.*
        //                                                                                                                            FROM    WF_NodeButtonRelation b
        //                                                                                                                                    INNER JOIN WF_FlowNode n ON b.FlowNodeId = n.FlowNodeId
        //                                                                                                                                    INNER JOIN WF_FlowMain f ON n.FlowMainId = f.FlowMainId
        //                                                                                                                                    WHERE f.Enabled=1 AND f.DeleteMark=0 AND b.ButtonId='{0}'", buttonId));            //得到当前用户的ID
        //            string userId = ManageProvider.Provider.Current().UserId;
        //            string[] result = wf_excutebll.Excute(taskId, wf_nodebuttonrelation.FlowNodeId, executyType, HandSuggest, userId, flowTitle);
        //            return Content(result.ToJson());
        //        }
        //        #endregion
    }
}
