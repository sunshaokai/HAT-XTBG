using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using LeaRun.Business;

namespace LeaRun.WebApp.Report
{
    public partial class MonthlyPlanExecuteReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                PlanExecuteReportBind();
            }




            //PlanExecuteReportBind();

        }
        private void PlanExecuteReportBind()
        {
            
            string projectid = Request.QueryString["projectid"];
            string planname = Request.QueryString["projectname"];
            string zrr = Request.QueryString["zrr"];
            string taskdate = Request.QueryString["taskdate"];
            if (String.IsNullOrEmpty(taskdate)) return;
            if (String.IsNullOrEmpty(projectid)) return;
            
            string ReportUserName = Request.QueryString["ReportUserName"];
            string StartTime = Request.QueryString["StartTime"];
            string EndTime = Request.QueryString["EndTime"];
            this.PlanExecuteReportView.Reset();
            this.PlanExecuteReportView.LocalReport.Dispose();
            this.PlanExecuteReportView.LocalReport.DataSources.Clear();

            ReportDataSource PlanExecuteReportDataSource = new ReportDataSource();
            PlanExecuteReportDataSource.Name = "DataSet1";
            //ReportBll reportbll = new ReportBll();
            //string filepath = Server.MapPath("~/Content/Report/Quotation/QuotationJson.txt");
            PM_MonthlyPlanExecuteReportBll taskbll = new PM_MonthlyPlanExecuteReportBll();
            PlanExecuteReportDataSource.Value = taskbll.GetMonthlyPlanExecuteReport(projectid, taskdate, zrr, StartTime, EndTime);
            this.PlanExecuteReportView.LocalReport.DisplayName = "进度执行报告";           
            this.PlanExecuteReportView.LocalReport.ReportPath = Server.MapPath("~/Content/Report/Plan/月计划进度执行报表.rdlc");          
            this.PlanExecuteReportView.LocalReport.DataSources.Add(PlanExecuteReportDataSource);
            //ReportParameter rp = new ReportParameter("start_date", "2015-03-17");
            if (!String.IsNullOrEmpty(taskdate))
            {
                taskdate = "（" + taskdate + "）";
            }
            ReportParameter[] rp = {
                                    new ReportParameter("ReportDate", taskdate),
                                    new ReportParameter("ReportUserName",ReportUserName),
                                    new ReportParameter("ProjectName",planname),
                                    };

            this.PlanExecuteReportView.LocalReport.SetParameters(rp);

            this.PlanExecuteReportView.LocalReport.Refresh();



        }

    }
}