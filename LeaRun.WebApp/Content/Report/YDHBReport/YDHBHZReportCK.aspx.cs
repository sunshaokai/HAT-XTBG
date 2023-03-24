using LeaRun.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LeaRun.WebApp.Content.Report.YDHBReport
{
    public partial class YDHBHZReportCK : System.Web.UI.Page
    {
        OA_YDHBBll oA_YDHBBll = new OA_YDHBBll();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CreateSafeHiddenMonthReportXML();
                this.IsQuery.Text = "1";
            }
        }

        public void CreateSafeHiddenMonthReportXML()
        {
            string year = Request.Params["year"].ToString();
            string month = Request.Params["month"].ToString();
            DataTable ListData = oA_YDHBBll.GetYDHBReportData(year, month);

            string xmlstring = "";

            int dtCount = ListData.Rows.Count;
            this.RowCount.Text = dtCount.ToString();

            xmlstring = "<?xml version=\'1.0\' encoding=\'gb2312\'?>" + '\n';
            xmlstring = xmlstring + "<CHINAEXCEL>" + '\n';
            xmlstring = xmlstring + "<F1>" + '\n';
            xmlstring = xmlstring + "<General>" + '\n';
            xmlstring = xmlstring + "<TotalRow>" + dtCount + "</TotalRow>" + '\n';
            xmlstring = xmlstring + "</General>" + '\n';
            xmlstring = xmlstring + "<CellList>" + '\n';

            int row = 1;
            foreach (DataRow dr in ListData.Rows)
            {
                xmlstring = xmlstring + "<Row" + row + ">" + '\n';
                xmlstring = xmlstring + "<Cou>" + ListData.Columns.Count + "</Cou>" + '\n';

                int j = 1;
                foreach (DataColumn dc in ListData.Columns)
                {
                    xmlstring = xmlstring + "<CL" + j + ">" + '\n';
                    xmlstring = xmlstring + "<Row>" + row + "</Row>" + '\n';
                    xmlstring = xmlstring + "<t>" + ListData.Rows[row - 1][j - 1].ToString() + "</t>" + '\n';
                    xmlstring = xmlstring + "</CL" + j + ">" + '\n';
                    j++;
                }
                xmlstring = xmlstring + "</Row" + row + ">" + '\n';
                row += 1;
            }

            xmlstring = xmlstring + "</CellList>" + '\n';
            xmlstring = xmlstring + "</F1>" + '\n';
            xmlstring = xmlstring + "</CHINAEXCEL>" + '\n';

            string xmlFilePath = Server.MapPath("./");
            using (StreamWriter sw = new StreamWriter(xmlFilePath + "YDHBHZReport.xml", false, System.Text.Encoding.Default))
            {
                sw.Write(xmlstring);
            }
        }
    }
}