
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using Spire.Pdf;
using Spire.Pdf.Annotations;
using Spire.Pdf.Annotations.Appearance;
using Spire.Pdf.Graphics;
using System.Drawing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// DE_Drawing[DE_Drawing]控制器
    /// </summary>
    public class DE_DrawingController : PublicController<DE_Drawing>
    {
        DE_DrawingBll bll = new DE_DrawingBll();
        Base_CommonAccessoryBll base_CommonAccessoryBll = new Base_CommonAccessoryBll();
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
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
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        DE_Drawing entityto = new DE_Drawing();
       public ActionResult SubmitxmslForm(string KeyValue, DE_Drawing entity)
        {
            try
            {
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                int IsOk = 0;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    DE_Drawing PayHD = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(entity);
                    this.WriteLog(IsOk, entity, PayHD, KeyValue, Message);
                }
                else
                {
                    entity.Create();
                    entity.state = "未签章";
                    IsOk = repositoryfactory.Repository().Insert(entity);
                    this.WriteLog(IsOk, entity, null, KeyValue, Message);
                }
                entityto.name = entity.name;
                entityto.CreateUserName = entity.CreateUserName;
                return Content(new JsonMessage { Success = true, Code = "1", Message = entity.id.ToString() }.ToString());
            }
            catch (Exception ex)
            {
                //database.Rollback();
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
       
        /// <summary>
        /// 设计人员审批
        /// </summary>
        /// <param name="KeyValue"></param>
        public void SendToDE(string KeyValue)
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string sql = string.Format(@" select * from DE_Drawing where id = '"+ KeyValue + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString()); 
                    StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>图纸名称</th>");
            sb.Append("<th style='" + thStyle + "'>部门</th>");
            sb.Append("<th style='" + thStyle + "'>开始时间</th>");
            sb.Append("<th style='" + thStyle + "'>结束时间</th>");
            sb.Append("<th style='" + thStyle + "'>结果</th>");
            sb.Append("</tr>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["name"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["departname"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["starttime"]).ToString("yyyy-MM-dd") + "</td>");
                    sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["endtime"]).ToString("yyyy-MM-dd") + "</td>");
                   sb.Append("<td style='" + tdStyle + "'>"+ "<a href='http://localhost:8083/OA/DE_Drawing/Pass?KeyValue=" + KeyValue + "'>通过</a>&nbsp;<a href='http://localhost:8083/OA/DE_Drawing/Reason?KeyValue=" + KeyValue + "'>未通过</a></td>");
                   sb.Append("</tr>");
                    sb.Append("</table>");
            IList<string> att = new List<string>();
            Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "'");
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            att.Add(basePath + bc.FilePath.Replace("~", ""));
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { }, null, new List<string> { "kyle.sun@herm-archer.com"}, att, dt.Rows[0]["CreateUserName"].ToString() + "申请图纸签量产章审批" ,sb.ToString());
        }

        /// <summary>
        /// 设计人员拒绝
        /// </summary>
        /// <param name="KeyValue"></param>
        public ActionResult Reason(string KeyValue)
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string sql = string.Format(@"select a.*,b.Email from DE_Drawing a left join Base_User b on a.CreateUserId=b.userid");
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>图纸名称</th>");
            sb.Append("<th style='" + thStyle + "'>部门</th>");
            sb.Append("<th style='" + thStyle + "'>开始时间</th>");
            sb.Append("<th style='" + thStyle + "'>结束时间</th>");
            sb.Append("<th style='" + thStyle + "'>结果</th>");
            sb.Append("</tr>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["name"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["departname"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["starttime"]).ToString("yyyy-MM-dd") + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["endtime"]).ToString("yyyy-MM-dd") + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + "未通过");
            sb.Append("</tr>");
            sb.Append("</table>");
            IList<string> att = new List<string>();
            Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "'");
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            att.Add(basePath + bc.FilePath.Replace("~", ""));
            string email = dt.Rows[0]["email"].ToString();
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { email }, null, new List<string>() { "kyle.sun@herm-archer.com" }, att, dt.Rows[0]["CreateUserName"].ToString() + "您的图纸审批申请未通过", sb.ToString());
            return Content(new JsonMessage { Message = "审批成功！" }.ToString());
        }
        /// <summary>
        /// 设计人员通过
        /// </summary>
        /// <param name="KeyValue"></param>
        public ActionResult Pass(string KeyValue)
        {
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";
            string sql = string.Format(@"select a.*,b.Email from DE_Drawing a left join Base_User b on a.CreateUserId=b.userid where id='"+ KeyValue + "'");
            DataTable dt = DataFactory.Database().FindTableBySql(sql.ToString());
            StringBuilder sb = new StringBuilder();
            sb.Append("<table  style=\"" + gridtableStyle + "\">");
            sb.Append("<tr><td  style='font-size:11px' ></td></tr>");
            sb.Append("<th style='" + thStyle + "'>图纸名称</th>");
            sb.Append("<th style='" + thStyle + "'>部门</th>");
            sb.Append("<th style='" + thStyle + "'>开始时间</th>");
            sb.Append("<th style='" + thStyle + "'>结束时间</th>");
            sb.Append("<th style='" + thStyle + "'>结果</th>");
            sb.Append("</tr>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["name"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + dt.Rows[0]["departname"].ToString() + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["starttime"]).ToString("yyyy-MM-dd") + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + Convert.ToDateTime(dt.Rows[0]["endtime"]).ToString("yyyy-MM-dd") + "</td>");
            sb.Append("<td style='" + tdStyle + "'>" + "通过");
            sb.Append("</tr>");
            sb.Append("</table>");
            IList<string> att = new List<string>();
            Base_CommonAccessory bc = DataFactory.Database().FindEntityByWhere<Base_CommonAccessory>(" and commonid='" + KeyValue + "'");
            string email = dt.Rows[0]["email"].ToString();
            string destPath = SetLCQZ(dt,bc);
            att.Add(destPath);
            Base_CommonAccessory bcNew = new Base_CommonAccessory();
            bcNew.Create();
            bcNew.CommonId = bc.CommonId + "-1";
            bcNew.FileSize = bc.FileSize;
            bcNew.FileType = bc.FileType;
            bcNew.FileName = bc.FileName;
            bcNew.FilePath = (bc.FilePath.Split('.')[0] + "签章" +"."+ bc.FilePath.Split('.')[1]).Replace("~/", "").Replace("/", "\\");
            DataFactory.Database().Insert(bcNew);
            string updateSql = "update DE_Drawing set state='已签章' where id='"+KeyValue+"' ";
            DataFactory.Database().ExecuteBySql(new StringBuilder(updateSql));
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, new List<string>() { "kyle.sun@herm-archer.com" }, att, dt.Rows[0]["CreateUserName"].ToString() + "您的图纸审批申请通过!请于" + Convert.ToDateTime(dt.Rows[0]["endtime"].ToString()).ToShortDateString()+"当日使用完后归还给设计部门！如未归还，公司将进行处罚！", sb.ToString());
            return Content(new JsonMessage { Message = "审批成功！" }.ToString());
        }

        /// <summary>
        /// 签章
        /// </summary>
        /// <param name="commonaccessory"></param>
        public string SetLCQZ(DataTable dt, Base_CommonAccessory commonaccessory)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            //创建PdfDocument对象
            PdfDocument doc = new PdfDocument();
            //加载现有PDF文档
            doc.LoadFromFile(basePath + commonaccessory.FilePath.Replace("~/", "").Replace("/", "\\"));
            //获取要添加动态印章的页面
            PdfPageBase page = doc.Pages[0];
            //创建模板对象
            PdfTemplate template = new PdfTemplate(120, 70);
            //创建字体
            PdfCjkStandardFont font1 = new PdfCjkStandardFont(PdfCjkFontFamily.SinoTypeSongLight, 16f, PdfFontStyle.Bold | PdfFontStyle.Italic);
            PdfTrueTypeFont font2 = new PdfTrueTypeFont(new Font("宋体", 10f), true);
            //创建单色画刷和渐变画刷
            PdfSolidBrush brush = new PdfSolidBrush(Color.Red);
            RectangleF rect = new RectangleF(new PointF(0, 0), template.Size);
            PdfLinearGradientBrush gradientBrush = new PdfLinearGradientBrush(rect, Color.White, Color.White, PdfLinearGradientMode.Horizontal);
            //创建圆角矩形路径
            int CornerRadius = 10;
            PdfPath path = new PdfPath();
            path.AddArc(template.GetBounds().X, template.GetBounds().Y, CornerRadius, CornerRadius, 180, 90);
            path.AddArc(template.GetBounds().X + template.Width - CornerRadius, template.GetBounds().Y, CornerRadius, CornerRadius, 270, 90);
            path.AddArc(template.GetBounds().X + template.Width - CornerRadius, template.GetBounds().Y + template.Height - CornerRadius, CornerRadius, CornerRadius, 0, 90);
            path.AddArc(template.GetBounds().X, template.GetBounds().Y + template.Height - CornerRadius, CornerRadius, CornerRadius, 90, 90);
            path.AddLine(template.GetBounds().X, template.GetBounds().Y + template.Height - CornerRadius, template.GetBounds().X, template.GetBounds().Y + CornerRadius / 2);
            //在模板上画圆角矩形路径，并用渐变色填充
            template.Graphics.DrawPath(gradientBrush, path);
            //在模板上画圆角矩形路径，并用红色填充路径
            template.Graphics.DrawPath(PdfPens.Red, path);
            //在模板上绘制印章文字、系统用户名、日期
            String s1 = "量产受控章\n";
            String s2 = "使用部门："+dt.Rows[0]["departname"].ToString()+"\n开始日期："+ Convert.ToDateTime(dt.Rows[0]["starttime"].ToString()).ToShortDateString()+"\n"+ "结束日期：" + Convert.ToDateTime(dt.Rows[0]["endtime"].ToString()).ToShortDateString();
            template.Graphics.DrawString(s1, font1, brush, new PointF(5, 5));
            template.Graphics.DrawString(s2, font2, brush, new PointF(2, 28));
            //创建PdfRubberStampAnnotation对象，并指定其位置和大小
            PdfRubberStampAnnotation stamp = new PdfRubberStampAnnotation(new RectangleF(new PointF(200,200), template.Size));
            //创建PdfApperance对象，并将模板应用为一般状态
            PdfAppearance apprearance = new PdfAppearance(stamp);
            apprearance.Normal = template;
            //在印章上应用PdfApperance对象（即样式）
            stamp.Appearance = apprearance;
            //将印章添加到PdfAnnotation集合
            page.AnnotationsWidget.Add(stamp);
            //保存文档
            string destPath = basePath + (commonaccessory.FilePath.Split('.')[0] + "签章" + "." + commonaccessory.FilePath.Split('.')[1]).Replace("~/", "").Replace("/", "\\");
            doc.SaveToFile(destPath, FileFormat.PDF);
            return destPath;
        }

        public void SaveAccessoryCommon(string KeyValue, string AccessoryJson)
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            List<Base_CommonAccessory> AccessoryList = AccessoryJson.JonsToList<Base_CommonAccessory>();
            base_CommonAccessoryBll.SaveAccessoryCommon(KeyValue, AccessoryList);
            SendToDE(KeyValue);
        }

        public ActionResult Back(string KeyValue)
        {
            string sqls = string.Format(@" select * from DE_Drawing where id='{0}'",KeyValue);
            DataTable sdt = DataFactory.Database().FindTableBySql(sqls);
            if (sdt.Rows.Count>0)
            {
                if (sdt.Rows[0]["returnto"].ToString()=="1")
                {
                    return Content(new JsonMessage { Success = true, Code = "1", Message = "已归还,请勿重复提交！" }.ToString());
                }
            }
            string sql = @"UPDATE DE_Drawing SET  returnto = '1' where id='" + KeyValue + "'";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "归还成功！" }.ToString());
        }
    
        //文件下载
        public void Download(string KeyValue)
        {
            string filepath = "";
            string filename = "";
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from Base_CommonAccessory where CommonId = '{0}'", KeyValue);
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                filepath = list.Rows[0]["filepath"].ToString();
                filename = list.Rows[0]["filename"].ToString();
            }

            if (FileDownHelper.FileExists(filepath))
            {
                FileDownHelper.DownLoadold(filepath, filename);
            }
        }
        
    }
}