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
    public partial class YDHBHZReport : System.Web.UI.Page
    {
        OA_YDHBBll oA_YDHBBll = new OA_YDHBBll();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDataYearList();
                BindDataMonthList();
            }
        }

        public void BindDataYearList()
        {
            List<int> year = new List<int>();
            for (int i = 2016; i <= DateTime.Now.Year; i++)
            {
                year.Add(i);
            }
            this.yearlist.DataSource = year;
            this.yearlist.DataBind();
            this.yearlist.Items.Insert(0, new ListItem("请选择", ""));
            this.yearlist.SelectedValue = DateTime.Now.Year.ToString();

        }
        public void BindDataMonthList()
        {
            List<string> month = new List<string>();
            for (int i = 1; i <= 12; i++)
            {
                if (i < 10)
                {
                    month.Add("0"+i);
                }
                else
                {
                    month.Add(i.ToString());
                }
               
            }
            this.monthlist.DataSource = month;
            this.monthlist.DataBind();
            this.monthlist.Items.Insert(0, new ListItem("请选择", ""));
            if (DateTime.Now.Month < 10)
            {
                this.monthlist.SelectedValue = "0"+DateTime.Now.Month.ToString();
            }
            else
            {
                this.monthlist.SelectedValue = DateTime.Now.Month.ToString();
            }
           
        }

        public void CreateSafeHiddenMonthReportXML()
        {

            DataTable ListData = oA_YDHBBll.GetYDHBReportData(this.yearlist.SelectedValue, this.monthlist.SelectedValue);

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

        protected void ButtonQuery_Click(object sender, EventArgs e)
        {
            CreateSafeHiddenMonthReportXML();
            this.IsQuery.Text = "1";
        }

        protected void yearlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreateSafeHiddenMonthReportXML();
            this.IsQuery.Text = "1";
        }
        protected void monthlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            CreateSafeHiddenMonthReportXML();
            this.IsQuery.Text = "1";
        }
    }
}