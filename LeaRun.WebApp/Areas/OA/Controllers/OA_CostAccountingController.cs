using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using LeaRun.Entity;

using LeaRun.Utilities;
using System.Diagnostics;
using System.Data;
using System.Text;
using LeaRun.Business;
using LeaRun.DataAccess;
using System.Collections;
using System.IO;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class CostAccountDto
    {
        public string Code { get; set; }
        public string FullName { get; set; }
    }
    public class OA_CostAccountingController : PublicController<OA_CostAccount>
    {
        /// <summary>
        /// 获取费用类别数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCostAccountCategory()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = "select category from OA_CostAccount where Category <> '' group by category";
            DataTable dt = repositoryfactory.Repository().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["category"].ToString();
                    dto.FullName = dt.Rows[i]["category"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }

        /// <summary>
        /// 获取用户的部门成本中心数据
        /// </summary>
        /// <returns></returns>
        public ActionResult GetUserDepartCostCode()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            //string sql = "select distinct Code from Base_Department where Manager = '"+ManageProvider.Provider.Current().UserId+"'";
            string sql = "select distinct Code from Base_Department ";
            DataTable dt = repositoryfactory.Repository().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.Code = dt.Rows[i]["Code"].ToString();
                    dto.FullName = dt.Rows[i]["Code"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }
        public void DcExcel(string keywords, string Year, string playear, string WorkPlace)
        {
            string filename = "费用" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            Dictionary<int[], string> di1 = new Dictionary<int[], string>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            StringBuilder sb = new StringBuilder();
            string sql = "";
            if (keywords != "")
            {
                sql = " and YearMake='"+keywords+"'";
            }
            if (Year != "")
            {
                sql += " and MouthMake='" + Year + "'";
            }
            if (WorkPlace != "")
            {
                sql += " and AorB='" + WorkPlace + "'";
            }

            sb.AppendFormat(@" select Category,AorB,CodeLevelA,CodeLevelB,CostCenter,DescLevelA,DescLevelB,YearMake,MouthMake,Amount from OA_CostAccount where 1=1 {0}",sql);

            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());

            di2.Add(new int[] { 1, 0 }, dt);
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\导出费用信息.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "Sheet1", di1, di2);
            //filename = Server.UrlDecode("Proforma Invoice-" + fhEntity.FhDh + ".xls");//返回客户端文件名称
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }

        public virtual ActionResult SubmitFormNew(OA_CostAccount entity, string KeyValue)
        {
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    OA_CostAccount Oldentity = DataFactory.Database().FindEntity<OA_CostAccount>(KeyValue);//获取没更新之前实体对象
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
        public virtual ActionResult SetFormNew(string KeyValue)
        {
            OA_CostAccount entity = DataFactory.Database().FindEntity<OA_CostAccount>(KeyValue);
            return Content(entity.ToJson());
        }


        public ActionResult Email(string yearinput, string monthinput)
        {
            try
            {
                IList<string> mailTo = new List<string>();
                StringBuilder SqlBuilder = new StringBuilder();
                SqlBuilder.Append(@"select b.Manager,c.Email from OA_CostAccount a 
left join Base_Department b on a.CostCenter = b.Code 
left join base_user c on b.Manager = c.UserId  
where 1=1");
                if (!string.IsNullOrEmpty(yearinput))
                {
                    SqlBuilder.AppendFormat(" and YearMake='{0}'", yearinput.Trim());
                }
                if (!string.IsNullOrEmpty(monthinput))
                {
                    //这里数据库中的名字写错，应该为MonthMake
                    SqlBuilder.AppendFormat(" and MouthMake='{0}'", monthinput.Trim());
                }
                SqlBuilder.Append(" and b.Manager is not null group by b.Manager,c.Email");
                DataTable dt = Repository.DataFactory.Database().FindTableBySql(SqlBuilder.ToString());
                foreach (DataRow item in dt.Rows)
                {
                    if (item["email"].ToString()!=""&& item["email"].ToString()!=null)
                    {
                        mailTo.Add(item["email"].ToString());
                    }
                    
                }
                if (mailTo.Count > 0)
                {
                    IList<string> attemt = new List<string>();
                    string path = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\Email\成本费用看板教程.doc";
                    attemt.Add(path);
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(mailTo, null, null, attemt, "费用核算更新", "费用核算已更新，请注意查看，查看方式见附件。");
                    
                }
                return Content(new JsonMessage { Success = false, Code = "1", Message = "发送成功" }.ToString());
            }
            catch(Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.StackTrace }.ToString());
            }
            
        }

        public ActionResult GridSearchJson(string yearinput, string monthinput,string Category, string aorb, string CostCode, JqGridParamDataAccess jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                string DepartmentCode = ManageProvider.Provider.Current().DepartmentCode;
                if (DepartmentCode == null)
                {
                    DepartmentCode = "2800";
                }
                StringBuilder builder = new StringBuilder();
                builder.Append("select * from OA_CostAccount where 1=1");
                if (!string.IsNullOrEmpty(yearinput))
                {
                    builder.AppendFormat(" and YearMake='{0}'",yearinput.Trim());
                }
                if (!string.IsNullOrEmpty(monthinput))
                {
                    //这里数据库中的名字写错，应该为MonthMake
                    builder.AppendFormat(" and MouthMake='{0}'", monthinput.Trim());
                }
                if (!string.IsNullOrEmpty(Category))
                {
                    builder.AppendFormat(" and Category='{0}'", Category.Trim());
                }
                if (!string.IsNullOrEmpty(aorb))
                {
                    builder.AppendFormat(" and aorb='{0}'", aorb.Trim());
                }
                if (!string.IsNullOrEmpty(CostCode))
                {
                    builder.AppendFormat(" and CostCenter='{0}'", CostCode);
                }else if (DepartmentCode != null)
                {
                    if (DepartmentCode=="2700"||DepartmentCode=="2800")
                    {
                        
                    }
                    else
                    {
                        builder.AppendFormat(" and CostCenter='{0}'", DepartmentCode);
                    }
                   
                }
                DataTable ListData = Repository.DataFactory.Database().FindTablePageBySql(builder.ToString(), null, ref jqgridparam);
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

        public ActionResult VolumeDelete(string yearinput, string monthinput)
        {
            try
            {
                string DepartmentCode = ManageProvider.Provider.Current().DepartmentCode;
                StringBuilder SqlBuilder = new StringBuilder();
                if(DepartmentCode == null)
                {
                    DepartmentCode = "2800";
                }
                Hashtable ht = new Hashtable();
                if (!string.IsNullOrEmpty(yearinput))
                {
                    ht.Add("YearMake", yearinput.Trim());
                }
                if (!string.IsNullOrEmpty(monthinput))
                {
                    ht.Add("MouthMake", monthinput.Trim());
                }
                if (DepartmentCode!=null&&DepartmentCode!="2700")
                {
                    ht.Add("CostCenter", DepartmentCode);
                }
                Repository.DataFactory.Database().Delete("OA_COSTACCOUNT", ht);
                //从数据库中删除数据
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败，请检查输入的年月是否有误。" }.ToString());
            }

        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="Year"></param>
        /// <param name="playear"></param>
        public void ExportExcel(string year, string month, string costcenter)
        {
            string filename = year+"年"+month+"月凭证明细" + DateTime.Now.ToShortDateString() + ".xls";//返回客户端文件名称
            string filepath = "";//文件虚拟路径
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string name = DateTime.Now.ToString("yyyyMMddhhmmss");
            string[] strMonth = month.Split('-');
            string sqlWhere = " and (";
            for (int i = Convert.ToInt32(strMonth[0]); i < Convert.ToInt32(strMonth[1]) + 1; i++)
            {
                sqlWhere += " MONTH(EffTime) = " + i + " or";
            }

            sqlWhere = sqlWhere.Substring(0,sqlWhere.Length-2);
            sqlWhere += ")";
            string sqls = string.Format(@"select '=B3&C3&D3' AS ID,cast(acct as varchar(50)) as QAD1,SubAcct AS QAD2, COSTCTR AS QAD3 ,'=VLOOKUP(B3,科目余额表!B:E,4,0)' AS 描述1,'=VLOOKUP(C3,账户名称列表!H:J,2,0)' AS 描述2,'=VLOOKUP(D3,账户名称列表!O:P,2,0)' AS 描述3, CONVERT(varchar(100),EffTime, 23)as 日期,GLRef as 凭证号,descr as 摘要,address as 代码,
isnull((select top 1 suppliername from OA_FinancePayment where suppliercode=a.Address),(select top 1 CustomerName from [10.2.50.27].myoa.dbo.C_CRM_Customer where QADCusID=a.Address)) as 单位,batch as 批处理, doc as 单据,curr as 币种,
case when Amt >=0 then ABS(CurrAmt) else 0 end as 原币借,
case when Amt >=0 then ABS(Amt) else 0 end as 人民币借,
case when Amt <0 then ABS(CurrAmt) else 0 end as 原币贷,
case when Amt <0 then ABS(Amt) else 0 end as 人民币贷,'=T3' as 余额,'=U3' as 月份,entity as 地点
from [10.2.50.27].QADProd.[dbo].[GLTransHist] a 
where year(EffTime) = {0} {1}
order by EffTime
 ", year, sqlWhere);
            DataTable dt = DataFactory.Database().FindTableBySql(sqls.ToString());
            di2.Add(new int[] { 2, 0 }, dt);
            FileInfo fi1 = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\凭证明细模板.xls");
            downFileNewPath = @"~\Resource\Document\kqhz\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\kqhz\" + name + ".xls";
            fi1.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcelAutoSheet(fileNewPath, "凭证明细", null, di2);
            filepath = downFileNewPath;//文件虚拟路径
            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
    }
}
