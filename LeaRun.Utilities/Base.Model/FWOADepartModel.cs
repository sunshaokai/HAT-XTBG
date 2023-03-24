using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;

namespace LeaRun.Utilities.Base.Model
{
    public class FWOAModel
    {
        public string code { get; set; }
		public dataNew data { get; set; }
      
    }
    public class dataNew
    {
        public int totalSize { get; set; }
        public List<dataList> dataList { get; set; }
		public int pageSize { get; set; }
		public int page { get; set; }
    }
 
    public class dataList
    {
        public string canceled { get; set; }
        public string supdepid { get; set; }
        public string departmentmark { get; set; }
        public string departmentname { get; set; }
        public string created { get; set; }
        public string departmentcode { get; set; }
        public string modified { get; set; }
        public string id { get; set; }
        public string subcompanyid1 { get; set; }
        public string showorder { get; set; }
        public string subcompanydesc { get; set; }
		public string subcompanycode { get; set; }
		public string supsubcomid { get; set; }
		public string subcompanyname { get; set; }
        public string jobdoc { get; set; }
        public string jobtitleremark { get; set; }
        public string jobresponsibility { get; set; }
        public string jobtitlename { get; set; }
        public string jobcompetency { get; set; }
        public string jobtitlemark { get; set; }
        public string jobdepartmentid { get; set; }
        public string tempresidentnumber { get; set; }
        public string createdate { get; set; }
        public string language { get; set; }
        public string joblevel { get; set; }
        public string startdate { get; set; }
        public string password { get; set; }
        public string jobactivitydesc { get; set; }
        public string bememberdate { get; set; }
        public string mobilecall { get; set; }
        public string nativeplace { get; set; }
        public string certificatenum { get; set; }
        public string height { get; set; }
        public string loginid { get; set; }
        public string degree { get; set; }
        public string bepartydate { get; set; }
        public string weight { get; set; }
        public string telephone { get; set; }
        public string residentplace { get; set; }
        public string lastname { get; set; }
        public string healthinfo { get; set; }
        public string enddate { get; set; }
        public string maritalstatus { get; set; }
        public string folk { get; set; }
        public string status { get; set; }
        public string birthday { get; set; }
        public string accounttype { get; set; }
        public string jobcall { get; set; }
        public string managerid { get; set; }
        public string assistantid { get; set; }
        public string belongto { get; set; }
        public string email { get; set; }
        public string seclevel { get; set; }
        public string policy { get; set; }
        public string jobtitle { get; set; }
        public string workcode { get; set; }
        public string subcompany { get; set; }
        public string department { get; set; }
        public string departmentid { get; set; }
        public string sex { get; set; }
        public string homeaddress { get; set; }
        public string mobile { get; set; }
        public string educationlevel { get; set; }
        public base_custom_data base_custom { get; set; }
        public string locationid { get; set; }
        public string regresidentplace { get; set; }
        public string dsporder { get; set; }
    }

    public class base_custom_data {
        public string field1 { get; set; }
        public string field2 { get; set; }
        public string field3 { get; set; }

    }
}
