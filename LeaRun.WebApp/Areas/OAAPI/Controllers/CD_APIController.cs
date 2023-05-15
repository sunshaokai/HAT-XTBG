using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Areas.FlowModule.Models;
using LitJson;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OAAPI.Controllers
{
    public class CD_APIController : ApiController
    {
        // GET api/<controller>
        public JsonResult Get()
        {
            List<DL_CD> modelList = DataFactory.Database().FindList<DL_CD>(@"SELECT * from DL_CD");
            JsonResult result = new JsonResult();
            result.Data = modelList.ToArray();
            return result;
        }

        // GET api/<controller>/5
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public JsonResult Get(int KeyValue)
        {
            string st = "行政食堂";
            switch (KeyValue)
            {
                case 1:
                    st = "行政食堂";
                    break;
                case 2:
                    st = "综合食堂";
                    break;
                case 3:
                    st = "河西食堂";
                    break;
                case 4:
                    st = "响水食堂";
                    break;
                default:
                    break;
            }
            DateTime start = DateTime.Now;
            DateTime end = DateTime.Now;
            DateTimeHelper.WeekRange(Convert.ToInt32(DateTime.Now.Year), Convert.ToInt32(DateTimeHelper.GetWeekOfYear(DateTime.Now))-1, ref start, ref end);
            List<DL_CD> modelList = DataFactory.Database().FindList<DL_CD>(@" and st='"+ st + "' and rq >='"+start+"' and rq <='"+end+"' order by rq");
            JsonResult result = new JsonResult();
            result.Data = modelList.ToArray();
            return result;
        }
        // GET api/<controller>/5
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public JsonResult Get(string rq)
        {
            System.Data.DataTable dt = DataFactory.Database().FindTableBySql(@"select RealName from (select userid,CompanyId,realname,IdentityCardNumber,SUBSTRING(IdentityCardNumber,7,4)+ '-'+SUBSTRING(IdentityCardNumber,11,2)+'-'+SUBSTRING(IdentityCardNumber,13,2) as sr from Base_User where state <> '离职') t where sr is not null and sr<>'--' and month(t.sr)=month(getdate()) and day(t.sr)=day(getdate()) and CompanyId ='Company17'");
            JsonResult result = new JsonResult();
            string birthName = "";
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    birthName += dt.Rows[i][0].ToString() + ",";
                }
            }
            birthName = birthName.TrimEnd(',');
            result.Data = birthName;
            return result;
        }
        // GET api/<controller>/5
        /// <summary>
        /// 
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>

        // POST api/<controller>
        public JsonResult Post(string KeyValue, string ztdpcontent)
        {
            ZTUI_AttrMain oldEntity = DataFactory.Database().FindEntity<ZTUI_AttrMain>(KeyValue);
            oldEntity.ztdpcontent = ztdpcontent;
            int updateCount = DataFactory.Database().Update(oldEntity);
            JsonResult result = new JsonResult();
            result.Data = updateCount;
            return result;
        }

        // PUT api/<controller>/5
        public void Put(dynamic KeyValue, dynamic ztdpcontent)
        {
            ZTUI_AttrMain oldEntity = DataFactory.Database().FindEntity<ZTUI_AttrMain>(KeyValue);
            oldEntity.ztdpcontent = ztdpcontent;
            int updateCount = DataFactory.Database().Update(oldEntity);
        }

        // DELETE api/<controller>/5
        public void Delete(int id)
        {
        }
    }
    public class devicedata
    {
        public string id { get; set; }
        public string devIndex { get; set; }
        public string devname { get; set; }
        public string nowValue { get; set; }
        public props props { get; set; }
        public common_binddatas common_binddatas { get; set; }
    }
    public class props
    {
        public text text { get; set; }
    }
    public class text
    {
        public string val { get; set; }
    }
    public class common_binddatas
    {
        public string[] blbh { get; set; }
    }
}