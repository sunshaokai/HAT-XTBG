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
    public partial class PlanExecuteReport : System.Web.UI.Page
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
            string planid = Request.QueryString["planid"];
            string planname = Request.QueryString["planname"];
            string zrr = Request.QueryString["zrr"];
            string taskdate = Request.QueryString["taskdate"];
            if (String.IsNullOrEmpty(planid)) planid = "-1000";
            string ReportUserName = Request.QueryString["ReportUserName"];
            this.PlanExecuteReportView.Reset();
            this.PlanExecuteReportView.LocalReport.Dispose();
            this.PlanExecuteReportView.LocalReport.DataSources.Clear();

            ReportDataSource PlanExecuteReportDataSource = new ReportDataSource();
            PlanExecuteReportDataSource.Name = "DataSet1";
            ReportBll reportbll = new ReportBll();
            //string filepath = Server.MapPath("~/Content/Report/Quotation/QuotationJson.txt");
            PM_PlanExecuteReportBll taskbll = new PM_PlanExecuteReportBll();
            PlanExecuteReportDataSource.Value = taskbll.GetPlanExecuteReport(planid, taskdate, zrr);
            this.PlanExecuteReportView.LocalReport.DisplayName = "总进度执行报告";          
            this.PlanExecuteReportView.LocalReport.ReportPath = Server.MapPath("~/Content/Report/Plan/总计划进度执行报表.rdlc");
            this.PlanExecuteReportView.LocalReport.DataSources.Add(PlanExecuteReportDataSource);

            //ReportParameter rp = new ReportParameter("start_date", "2015-03-17");
            if (!String.IsNullOrEmpty(taskdate))
            {
                taskdate = "（" + taskdate.Replace("-", "年") + "月）";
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