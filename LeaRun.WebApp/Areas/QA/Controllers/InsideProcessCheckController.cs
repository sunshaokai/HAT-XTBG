using LeaRun.Business;
using LeaRun.Business.QA;
using LeaRun.Entity.QA;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.QA.Controllers
{
    public class InsideProcessCheckController : PublicController<质检_内部过程检验>
    { 
        质检_内部过程检验Bll bll = new 质检_内部过程检验Bll();
        public ActionResult GridPageJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, ref jqgridparam);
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
                return Content(new JsonMessage { Success = false, Code = "-1", Message = ex.ToString() }.ToString());
            }
        }

        public ActionResult ExportExcel()
        {
            string mmSQL = @"select ROW_NUMBER() OVER(ORDER BY 质检_内部过程检验ID) as 序号, YEAR(检验日期) as 年, MONTH(检验日期) as 月,DAY(检验日期) as 日,工单号,订单数量,零件号,零件名称,工序名称,责任人,首检送检时间,首检结束时间,成品数,报废数,入库数,检验结论,缺陷类型,case 不合格问题描述 when '&nbsp;' then '' else 不合格问题描述 end as 不合格问题描述,检验员,处置结果,case 是否有评审单 when '0' then '否' when '1' then '是' else '' end as 是否有评审单 ,case 备注 when '&nbsp;' then '' else 备注 end as 备注 from 质检_内部过程检验";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);



            if (!DataHelper.IsExistRows(mmDT))
            {
                return null;
            }

            string name = "内部过程检验汇总表" + DateTime.Now.ToString("yyyyMMddhhmmss");
            //第一步：获取服务器模板
            FileInfo file = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\内部过程检验汇总表.xls");
            //第二步：复制模板 文件地址等于用户下载地址
            string fileDownLoadPath = @"\Resource\QA\DownLoad\" + name + ".xls";
            string fileName = AppDomain.CurrentDomain.BaseDirectory + @"Resource\QA\DownLoad";
            if (!Directory.Exists(fileName))
            {
                Directory.CreateDirectory(fileName);
            }
            string copyFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\QA\DownLoad\" + name + ".xls";
            file.CopyTo(copyFilePath);
            //第三步：向Excel中写入数据
            Dictionary<int[], DataTable> dic = new Dictionary<int[], DataTable>();
            dic.Add(new int[] { 2, 0 }, mmDT);
            DeriveExcel.DataToExcel(copyFilePath, null, dic);
            //第四步：以文件流的形式响应客户端请求
            FileStream fs = new FileStream(copyFilePath, FileMode.Open);
            return File(fs, "application /vnd.ms-excel", name + ".xls");
        }

        public ActionResult ImportExcelDialog()
        {
            return View();
        }

        public ActionResult ImportExcel()
        {
            int IsOk = 1;//导入状态
            DataTable Result = new DataTable();//导入错误记录表
            try
            {
                StringBuilder sb_table = new StringBuilder();
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase file = files["filePath"];//获取上传的文件
                string fullname = file.FileName;
                string IsXls = System.IO.Path.GetExtension(fullname).ToString().ToLower();//System.IO.Path.GetExtension获得文件的扩展名
                if (!IsXls.EndsWith(".xls") && !IsXls.EndsWith(".xlsx"))
                {
                    IsOk = 0;
                }
                else
                {
                    DataTable dt;
                    string filename = Guid.NewGuid().ToString() + ".xls";
                    if (fullname.EndsWith(".xlsx"))
                    {
                        filename = Guid.NewGuid().ToString() + ".xlsx";
                    }
                    if (file != null && file.FileName != "")
                    {
                        //第一步 上传文件到服务器
                        string msg = UploadHelper.FileUpload(file, Server.MapPath("~/Resource/UploadFile/ImportExcel/"), filename);
                    }
                    //第二步 读取服务器端文件
                    dt = LeaRun.Utilities.ImportExcel.ExcelToDataTable(Server.MapPath("~/Resource/UploadFile/ImportExcel/") + filename);
                    List<质检_内部过程检验> list = null;
                    if (DataHelper.IsExistRows(dt))
                    {
                        list  = new List<质检_内部过程检验>();
                        质检_内部过程检验 entity = null;
                        try
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                //过滤空行
                                if (!DataHelper.IsExistRows(dt.Rows[i]))
                                {
                                    continue;
                                }
                                entity = new 质检_内部过程检验();
                                entity.Create();
                                string mm年 = "";
                                string mm月 = "";
                                string mm日 = "";
                                if (dt.Rows[i]["年"] != DBNull.Value)
                                {
                                    mm年 = dt.Rows[i]["年"].ToString();
                                }
                                if (dt.Rows[i]["月"] != DBNull.Value)
                                {
                                    mm月 = dt.Rows[i]["月"].ToString();
                                }
                                if (dt.Rows[i]["日"] != DBNull.Value)
                                {
                                    mm日 = dt.Rows[i]["日"].ToString();
                                }
                                if (!string.IsNullOrEmpty(mm年) && !string.IsNullOrEmpty(mm月) && !string.IsNullOrEmpty(mm日))
                                {
                                    entity.检验日期 = string.Format("{0}-{1}-{2}", mm年, mm月, mm日);//拼接检验日期
                                }

                                Type type = entity.GetType();
                                foreach (PropertyInfo prop in type.GetProperties())
                                {
                                    for (int j = 0; j < dt.Columns.Count; j++)
                                    {
                                        if (dt.Rows[i][j] != DBNull.Value && prop.Name == "是否有评审单" && dt.Columns[j].ColumnName == prop.Name)
                                        {
                                            prop.SetValue(entity, dt.Rows[i][j].ToString() == "是" ? 1 : 0);
                                            break;
                                        }
                                        if (dt.Rows[i][j] != DBNull.Value && dt.Columns[j].ColumnName == prop.Name)
                                        {
                                            if (prop.PropertyType == typeof(string))
                                            {
                                                prop.SetValue(entity, dt.Rows[i][j].ToString());//反射赋值
                                            }
                                            if (prop.PropertyType == typeof(int?))
                                            {
                                                prop.SetValue(entity, Convert.ToInt32(dt.Rows[i][j]));//反射赋值
                                            }
                                            break;
                                        }

                                    }
                                }
                                list.Add(entity);
                            }
                        }
                        catch (Exception ex)
                        {
                            Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                            IsOk = 0;
                        }

                        DataFactory.Database().Insert<质检_内部过程检验>(list);
                    }
                }
                    

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Add, "-1", "异常错误：" + ex.Message);
                IsOk = 0;
            }
            if (Result.Rows.Count > 0)
            {
                IsOk = 0;
            }
            var JsonData = new
            {
                Status = IsOk > 0 ? "true" : "false",
                ResultData = Result,
                IsOK = IsOk
            };
            return Content(JsonData.ToJson());
        }
    }
}
