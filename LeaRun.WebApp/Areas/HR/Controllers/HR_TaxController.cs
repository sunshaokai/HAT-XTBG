using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using LeaRun.DataAccess;
using System.Text;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.HR.Controllers
{
    /// <summary>
    /// HR_Tax[税前后增减项]控制器
    /// </summary>
    public class HR_TaxController : PublicController<HR_Tax>
    {
        HR_TaxBll tll = new HR_TaxBll();


        public ActionResult TaxIndex()
        {
            return View();
        }
        public ActionResult TaxForm()
        {
            return View();
        }
        public ActionResult TaxDetail()
        {
            return View();
        }
        /// <summary>
        /// 税前后增减项数据加载页面
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public ActionResult GridPageListJson(string year,string month, string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = tll.OfficeOrdData(year, month, keywords, ref jqgridparam);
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
        /// <summary>
        /// 提交表单
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SubmitTaxForm(HR_Tax entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    HR_Tax Oldentity = DataFactory.Database().FindEntity<HR_Tax>(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = DataFactory.Database().Update(entity);
                    //this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    IsOk = DataFactory.Database().Insert(entity);
                    //this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                //this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 表单赋值
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        public virtual ActionResult SetTaxForm(string KeyValue)
        {
            HR_Tax entity = DataFactory.Database().FindEntity<HR_Tax>(KeyValue);
            return Content(entity.ToJson());
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <param name="ParentId">判断是否有子节点</param>
        /// <returns></returns>
        public virtual ActionResult TaxDelete(string KeyValue, string ParentId, string DeleteMark)
        {
            string[] array = KeyValue.Split(',');
            try
            {
                var Message = "删除失败。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(ParentId))
                {
                    if (DataFactory.Database().FindCount<HR_Tax>("ParentId", ParentId) > 0)
                    {
                        throw new Exception("当前所选有子节点数据，不能删除。");
                    }
                }
                //直接删除
                if (string.IsNullOrEmpty(DeleteMark))
                {
                    IsOk = DataFactory.Database().Delete<HR_Tax>(array);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                else //物理删除
                {
                    string KeyField = DatabaseCommon.GetKeyField<HR_Tax>().ToString();
                    HR_Tax entity = new HR_Tax();
                    Type type = entity.GetType();
                    Hashtable ht_DeleteMark = new Hashtable();
                    ht_DeleteMark[KeyField] = KeyValue;
                    ht_DeleteMark["DeleteMark"] = 1;
                    IsOk = DataFactory.Database().Update(type.Name, ht_DeleteMark, KeyField);
                    if (IsOk > 0)
                    {
                        Message = "删除成功。";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        /// <summary>
        /// 导出EXCEL
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void ExportExcel()
        {
            string filename = "薪资增减项清册.xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@" 
   select row_number() OVER(ORDER BY RealName DESC) as xh,
   (select ShortName from Base_Department a 
   left join base_user b on a.DepartmentId = b.DepartmentId where b.Code=c.code)
    as bm,Code,RealName from HR_Tax c");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder sbb = new StringBuilder();
            sbb.AppendFormat(@" 	select row_number() OVER(ORDER BY RealName DESC) as xh,
   (select ShortName from Base_Department a 
   left join base_user b on a.DepartmentId = b.DepartmentId where b.Code=c.code)
    as bm,Code,RealName,Date,Explain,DataType from [HR_Tax]c");
            DataTable dt1 = DataFactory.Database().FindTableBySql(sbb.ToString());
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            double type = 0;
            double type1 = 0;
            double type2 = 0;
            double type3 = 0;
            di2.Add(new int[] { 4, 0 }, dt);
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                
                if (dt1.Rows[i]["DataType"].ToString()== "税前增项")
                {
                    di1.Add(new int[] { 4+i, 4 },dt1.Rows[i]["Explain"].ToString());
                    di1.Add(new int[] { 4+i, 5 }, dt1.Rows[i]["Date"].ToString());

                    type += Convert.ToDouble(dt1.Rows[i]["Date"].ToString()==""?"0": dt1.Rows[i]["Date"].ToString());
                    di1.Add(new int[] { 3, 5 }, type.ToString());
                }
                if (dt1.Rows[i]["DataType"].ToString() == "税前减项")
                {
                    di1.Add(new int[] { 4+i, 6 }, dt1.Rows[i]["Explain"].ToString());
                    di1.Add(new int[] { 4+i, 7 }, dt1.Rows[i]["Date"].ToString());
                    type1 += Convert.ToDouble(dt1.Rows[i]["Date"].ToString() == "" ? "0" : dt1.Rows[i]["Date"].ToString());
                    di1.Add(new int[] { 3,7 }, type1.ToString());
                }
                if (dt1.Rows[i]["DataType"].ToString() == "税后增项")
                {
                    di1.Add(new int[] { 4+i, 8 }, dt1.Rows[i]["Explain"].ToString());
                    di1.Add(new int[] { 4+i, 9 }, dt1.Rows[i]["Date"].ToString());
                    type2 += Convert.ToDouble(dt1.Rows[i]["Date"].ToString() == "" ? "0" : dt1.Rows[i]["Date"].ToString());
                    di1.Add(new int[] { 3, 9 }, type2.ToString());
                }
                if (dt1.Rows[i]["DataType"].ToString() == "税后减项")
                {
                    di1.Add(new int[] { 4+i, 10 }, dt1.Rows[i]["Explain"].ToString());
                    di1.Add(new int[] { 4+i, 11 }, dt1.Rows[i]["Date"].ToString());
                    type3 += Convert.ToDouble(dt1.Rows[i]["Date"].ToString() == "" ? "0" : dt1.Rows[i]["Date"].ToString());
                    di1.Add(new int[] { 3, 11 }, type3.ToString());
                }
            }
            
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\薪资增减项清册.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "1905", di1, di2);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
       
        }
    }
}