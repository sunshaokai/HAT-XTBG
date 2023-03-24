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
    public partial class CostReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CostReportBind();
            }
        }
        private void CostReportBind()
        {
            string ptid = Request.QueryString["ptid"];
            string ReportUserName = Request.QueryString["ReportUserName"];
            string projectname = Request.QueryString["projectname"];
            this.CostReportView.Reset();
            this.CostReportView.LocalReport.Dispose();
            this.CostReportView.LocalReport.DataSources.Clear();

            ReportDataSource CostReportDataSource = new ReportDataSource();
            CostReportDataSource.Name = "DataSet1";
            ReportBll reportbll = new ReportBll();
            PM_CostAnalysisReportBll costbll = new PM_CostAnalysisReportBll();
            CostReportDataSource.Value = costbll.GetCostReport(ptid);
            this.CostReportView.LocalReport.DisplayName = "成本分析报表";
            this.CostReportView.LocalReport.ReportPath = Server.MapPath("~/Content/Report/Cost/成本分析报表.rdlc");
            this.CostReportView.LocalReport.DataSources.Add(CostReportDataSource);
            ReportParameter[] rp = {
                                    new ReportParameter("ReportUserName",ReportUserName),
                                    new ReportParameter("ProjectName",projectname),
                                    };
            this.CostReportView.LocalReport.SetParameters(rp);
            this.CostReportView.LocalReport.Refresh();
        }
    }
}