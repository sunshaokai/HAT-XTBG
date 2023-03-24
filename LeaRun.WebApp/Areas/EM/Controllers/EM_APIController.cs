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

namespace LeaRun.WebApp.Areas.EM.Controllers
{
    public class EM_APIController : ApiController
    {
        // GET api/<controller>
        public JsonResult Get()
        {
            List<EM_EquipmentModel> modelList = AutoMapperHelper.MapToList<EM_Equipment, EM_EquipmentModel>(DataFactory.Database().FindList<EM_Equipment>(@"select id,equipmentbrand,equipmentname from EM_Equipment"));
            for (int i = 0; i < modelList.Count; i++)
            {
                List<EM_EquipmentSon> sonList = DataFactory.Database().FindList<EM_EquipmentSon>(@"select id,mainid,blmc,blbm,bllx,jcdz from EM_EquipmentSon where mainid='" + modelList[i].id + "'");
                modelList[i].entityList = sonList;
            }
            JsonResult result = new JsonResult();
            result.Data = modelList.ToArray();
            return result;
        }

        // GET api/<controller>/5
        /// <summary>
        /// 获取组态保存的数据ces
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <returns></returns>
        public JsonResult Get(string KeyValue)
        {
            JsonResult result = new JsonResult();
            ZTUI_AttrMain entity = DataFactory.Database().FindEntity<ZTUI_AttrMain>(KeyValue);
            //entity.ztdpcontent
            result.Data = entity;
            return result;
        }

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