using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Entity.EntityModel;
using LeaRun.Utilities;
using LeaRun.Repository;
using LeaRun.DataAccess;
using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Common;

namespace LeaRun.WebApp.Areas.PPAP.Controllers
{
    /// <summary>
    /// PPAP_Content[PPAP_Content]控制器
    /// </summary>
    public class PPAP_ContentController : PublicController<PPAP_Content>
    {
//        PPAP_ContentBll PPAP_ContentBll = new PPAP_ContentBll();
//        PPAP_MainBll PPAP_MainBll = new PPAP_MainBll();
//        public RepositoryFactory<PPAP_Content> folderfactory = new RepositoryFactory<PPAP_Content>();
//        public RepositoryFactory<PPAP_Main> folderfactoryauto = new RepositoryFactory<PPAP_Main>();
//        IDatabase database = DataFactory.Database();

//        public  ActionResult SetFormTo(string KeyValue)
//        {
//            PPAP_Main entity = DataFactory.Database().FindEntityByWhere<PPAP_Main>(" and id='" + KeyValue + "'");
//            return Content(entity.ToJson());
//        }
//        public ActionResult SetSubForm(string KeyValue)
//        {
//            string strJson = "";
//            string sql = string.Format(@" 
//select * from PPAP_Content where mainid='{0}' ", KeyValue);
//            DataTable lsg = DataFactory.Database().FindTableBySql(sql.ToString());
//            if (lsg.Rows.Count > 0)
//            {
//                strJson = lsg.ToJson();
//            }
//            return Content(strJson);

//        }
//        private void WriteLog(int isOk, PPAP_Main entity, PPAP_Main oldentity, string keyValue, string message)
//        {
//            throw new NotImplementedException();
//        }
//        public ActionResult SubmitFormNew(PPAP_Main entity, List<PPAP_Content> sub, string KeyValue)
//        {
//            DbTransaction isOpenTrans = database.BeginTrans();
//            PPAP_Main entity1 = DataFactory.Database().FindEntityByWhere<PPAP_Main>(" and id='" + KeyValue + "'");
//            try
//            {
//                int IsOk = 0;
//                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
//                PPAP_Main Oldentity = null;
//                if (!string.IsNullOrEmpty(KeyValue))
//                {
//                    entity.id = KeyValue;
//                    IsOk = database.Update(entity);
//                    database.Delete("PPAP_Content", "mainid", KeyValue, isOpenTrans);
//                }
//                else
//                {
//                    entity.Create();
//                    IsOk = database.Insert(entity);
//                }
//                string subIdArray = "";
//                if (sub != null)
//                {
//                    foreach (PPAP_Content sg in sub)
//                    {
//                        sg.Create();
//                        sg.Fileid = Guid.NewGuid().ToString();
//                        sg.mainid = entity.id;
//                        subIdArray += sg.Fileid + ",";
//                    }
//                    database.Insert<PPAP_Content>(sub, isOpenTrans);
//                }
//                if (subIdArray != "")
//                {
//                    subIdArray = subIdArray.TrimEnd(',');
//                }
//                database.Commit();
//                return Content(new JsonMessage { Success = true, Code = "1", Message = subIdArray }.ToString());
//            }
//            catch (Exception ex)
//            {
//                database.Rollback();
//                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
//                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
//            }
//        }
//        #region 文件夹管理
//        /// <summary>
//        /// 加载文件夹目录
//        /// </summary>
//        /// <param name="FolderId">文件夹Id</param>
//        /// <returns></returns>
//        [LoginAuthorize]
//        public ActionResult TreeJson(string Fileid)
//        {
//            List<PPAP_Main> listauto = new List<PPAP_Main>();
//            listauto = folderfactoryauto.Repository().FindList();
//            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
//            foreach (PPAP_Main item in listauto)
//            {
//                TreeJsonEntity tree = new TreeJsonEntity();
//                bool hasChildren = false;
//                tree.id = item.id;
//                tree.text = item.EntrName;
//                tree.value = item.id;
//                if (item.id == "0")
//                {
//                    tree.isexpand = true;
//                }
//                else
//                {
//                    tree.isexpand = false;
//                }
//                tree.complete = true;
//                tree.hasChildren = hasChildren;
//                tree.parentId = "0";
//                TreeList.Add(tree);
//            }
//            return Content(TreeList.ToJson());
//        }
//        #region 文件管理
//        public ActionResult GridListJson(string keywords,string mainid, JqGridParam jqgridparam)
//        {
//            try
//            {
//                string UserId = ManageProvider.Provider.Current().UserId;
//                Stopwatch watch = CommonHelper.TimerStart();
//                DataTable ListData = PPAP_MainBll.GetList(keywords, mainid, ref jqgridparam);
//                var JsonData = new
//                {
//                    total = jqgridparam.total,
//                    page = jqgridparam.page,
//                    records = jqgridparam.records,
//                    costtime = CommonHelper.TimerEnd(watch),
//                    rows = ListData,
//                };
//                return Content(JsonData.ToJson());
//            }
//            catch (Exception ex)
//            {
//                return null;
//            }
//        }
    }


}
