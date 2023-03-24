
using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers

{
    public class OA_TemplateDataController : PublicController<OA_TemplateData>

    {
        public ActionResult RecordIndex()
        {
            return View();
        }
        public ActionResult assignment()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select distinct mainName from  OA_TemplateDataC where 1=1");
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            var josn = new
            {
                rows = list
            };
            return Content(josn.ToJson());
        }
        /// <summary>
        /// 删除模板数据
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        /// 
        public ActionResult deleteTemplate(string KeyValue)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"DELETE FROM OA_TemplateData where Name = '{0}'", KeyValue);
                int IsOk = DataFactory.Database().FindCountBySql(sb.ToString());
                StringBuilder dt = new StringBuilder();
                dt.AppendFormat(@"DELETE FROM OA_TemplateDataB where Name = '{0}'", KeyValue);
                int rows = DataFactory.Database().FindCountBySql(dt.ToString());
                return Content(new JsonMessage { Success = true, Code = "1", Message = "删除成功" }.ToString());
            }
            catch (Exception)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "删除失败" }.ToString());
                throw;
            }
        }
        public ActionResult GridPageJsonTypeRecord(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(KeyValue))
            {
                return Content("");
            }
            else {
                sb.Append(@"select * from OA_TemplateDataC where mainName = '" + KeyValue + "'order by Cast(number as int)");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                var josn = new
                {
                    rows = list
                };
                return Content(josn.ToJson());
            }
        }
        public void TemplateData(OA_TemplateData Data)//保存
        {
            if (string.IsNullOrEmpty(Data.id))
            {
                return;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"update OA_TemplateDataB set number = '{0}',CodeName='{1}',prefix ='{2}',size ='{3}',
                                Symbol ='{4}',tolerance ='{5}',Company = '{6}',Remarks='{7}' where id = '{8}' ", Data.number, Data.CodeName, Data.prefix, Data.size, Data.Symbol, Data.tolerance, Data.Company, Data.Remarks, Data.id);
            int IsOk = DataFactory.Database().FindCountBySql(sb.ToString());
        }

        public ActionResult GridPageJsonType(string KeyValue)
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(KeyValue))
            {
                return Content("");
            }
            else {
                sb.Append(@"select * from OA_TemplateData where Name = '" + KeyValue + "'order by Cast(number as int)");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                if (DataHelper.IsExistRows(list))
                {
                    StringBuilder dt = new StringBuilder();
                    dt.Append(@"select * from OA_TemplateDataB where Name = '" + KeyValue + "'");
                    DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());
                    if (DataHelper.IsExistRows(dtTable))
                    {
                        for (int i = 0; i < list.Rows.Count; i++)
                        {
                            OA_TemplateDataB EntityDataB = new OA_TemplateDataB();
                            EntityDataB.id = list.Rows[i]["id"].ToString();
                            EntityDataB.Name = list.Rows[i]["name"].ToString();
                            EntityDataB.number = list.Rows[i]["number"].ToString();
                            EntityDataB.CodeName = list.Rows[i]["codename"].ToString();
                            EntityDataB.prefix = list.Rows[i]["prefix"].ToString();
                            EntityDataB.size = list.Rows[i]["size"].ToString();
                            EntityDataB.Symbol = list.Rows[i]["symbol"].ToString();
                            EntityDataB.tolerance = list.Rows[i]["tolerance"].ToString();
                            EntityDataB.Company = list.Rows[i]["company"].ToString();
                            EntityDataB.Remarks = list.Rows[i]["remarks"].ToString();
                            DataFactory.Database().Update<OA_TemplateDataB>(EntityDataB);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < list.Rows.Count; i++)
                        {
                            OA_TemplateDataB EntityDataB = new OA_TemplateDataB();
                            EntityDataB.id = list.Rows[i]["id"].ToString();
                            EntityDataB.Name = list.Rows[i]["name"].ToString();
                            EntityDataB.number = list.Rows[i]["number"].ToString();
                            EntityDataB.CodeName = list.Rows[i]["codename"].ToString();
                            EntityDataB.prefix = list.Rows[i]["prefix"].ToString();
                            EntityDataB.size = list.Rows[i]["size"].ToString();
                            EntityDataB.Symbol = list.Rows[i]["symbol"].ToString();
                            EntityDataB.tolerance = list.Rows[i]["tolerance"].ToString();
                            EntityDataB.Company = list.Rows[i]["company"].ToString();
                            EntityDataB.Remarks = list.Rows[i]["remarks"].ToString();
                            DataFactory.Database().Insert<OA_TemplateDataB>(EntityDataB);
                        }
                    }

                }
                var josn = new
                {
                    rows = list
                };
                return Content(josn.ToJson());
            }

        }
        public void export(string KeyValue, string DrawingName, DataTable list)
        {
            Dictionary<int[], string> di = new Dictionary<int[], string>();
            string name = "";
            if (DataHelper.IsExistRows(list))
            {
                di.Add(new int[] { 0, 2 }, DrawingName);
                for (int i = 0; i < list.Rows.Count; i++)
                {
                    di.Add(new int[] { 2 + i, 0 }, list.Rows[i]["number"].ToString());
                    di.Add(new int[] { 2 + i, 1 }, list.Rows[i]["codename"].ToString());
                    di.Add(new int[] { 2 + i, 2 }, list.Rows[i]["prefix"].ToString());
                    di.Add(new int[] { 2 + i, 3 }, list.Rows[i]["size"].ToString());
                    di.Add(new int[] { 2 + i, 4 }, list.Rows[i]["symbol"].ToString());
                    di.Add(new int[] { 2 + i, 5 }, list.Rows[i]["tolerance"].ToString());
                    di.Add(new int[] { 2 + i, 6 }, list.Rows[i]["company"].ToString());
                    di.Add(new int[] { 2 + i, 7 }, list.Rows[i]["remarks"].ToString());
                }
            }
            name = DrawingName + DateTime.Now.ToString("yyyyMMddhhmmss");
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\DE模板.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + DrawingName + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + DrawingName + ".xls";
            fi.CopyTo(fileNewPath, true);
            DeriveExcel.DataToExcel(fileNewPath, di, null);
            Base_CommonAccessory entity = DataFactory.Database().FindEntity<Base_CommonAccessory>("CommonId", KeyValue);
            string fielpath = AppDomain.CurrentDomain.BaseDirectory + (entity.FilePath.Replace("~/", "")).Replace("/", "\\");
            IList<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            attachment.Add(fielpath);
            string UserId = ManageProvider.Provider.Current().UserId;
            Base_User UserEntity = DataFactory.Database().FindEntity<Base_User>("UserId", UserId);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { UserEntity.Email }, null, null, attachment, "图纸生成" + DateTime.Now.ToShortDateString(), null);
        }

        public ActionResult exportB(string KeyValue, string DrawingName)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(@"select * from OA_TemplateDataB where Name = '" + KeyValue + "'order by Cast(number as int)");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                if (DataHelper.IsExistRows(list))
                {
                    for (int i = 0; i < list.Rows.Count; i++)
                    {
                        OA_TemplateDataC TempEntity = new OA_TemplateDataC();
                        TempEntity.id = Guid.NewGuid().ToString();
                        TempEntity.mainName = DrawingName;
                        TempEntity.Name = list.Rows[i]["name"].ToString();
                        TempEntity.number = list.Rows[i]["number"].ToString();
                        TempEntity.CodeName = list.Rows[i]["codename"].ToString();
                        TempEntity.prefix = list.Rows[i]["prefix"].ToString();
                        TempEntity.size = list.Rows[i]["size"].ToString();
                        TempEntity.Symbol = list.Rows[i]["symbol"].ToString();
                        TempEntity.tolerance = list.Rows[i]["tolerance"].ToString();
                        TempEntity.Company = list.Rows[i]["company"].ToString();
                        TempEntity.Remarks = list.Rows[i]["remarks"].ToString();
                        DataFactory.Database().Insert<OA_TemplateDataC>(TempEntity);
                        DataFactory.Database().Commit();
                    }
                }
                export(KeyValue, DrawingName, list);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "生成成功，邮件中查看" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "生成失败" }.ToString());
            }

        }
        public ActionResult exportC(string KeyValue, string DrawingName)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(@"select * from OA_TemplateDataC where mainName = '" + KeyValue + "'order by Cast(number as int)");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                export(KeyValue, DrawingName, list);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "生成成功，邮件中查看" }.ToString());
            }
            catch
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "生成失败" }.ToString());
            }

        }

    }
}
