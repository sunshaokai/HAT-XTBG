using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    public class PR_ApplyBll
    {
        public Dictionary<string, string> purDic = new Dictionary<string, string>();

        public static List<PRTaskModel> taskList = new List<PRTaskModel>()
        {
            new PRTaskModel { Node=0 },
        };

        public PR_ApplyBll()
        {
            purDic.Add("潘", "Jeff.Pan@herm-archer.com");
            purDic.Add("潘政安", "Jeff.Pan@herm-archer.com");
        }

        #region 增
        public void InsertIntoPRApply(PR_ApplyMaster applyMaster, List<PR_ApplyItem> itemList)
        {
            applyMaster.ID = CommonHelper.GetGuid;
            applyMaster.PersonApplyID = ManageProvider.Provider.Current().UserId;
            applyMaster.Date = DateTime.Now;

            string prNumMax = string.Format(@"select top(1) PRNumber from PR_ApplyMaster where PRNumber like '%{0}%' order by PRNumber desc", "PR" + DateTime.Now.ToString("yyMM"));
            DataTable dt = DataFactory.Database().FindTableBySql(prNumMax);
            string prNum = "PR0000000";
            if (dt != null && dt.Rows.Count > 0)
            {
                prNum = dt.Rows[0][0].ToString().Substring(2, 7);
                prNum = "PR" + (Convert.ToInt32(prNum) + 1).ToString();
            }
            else
            {
                prNum = "PR" + DateTime.Now.ToString("yyMM") + "000";
            }
            applyMaster.PRNumber = prNum;
            DataFactory.Database().Insert(applyMaster);
            if (itemList != null)
            {
                for (int i = 0; i < itemList.Count; i++)
                {
                    if (itemList[i].boolstate == "==请选择==")
                    {
                        itemList[i].boolstate = null;
                    }
                    itemList[i].ID = CommonHelper.GetGuid;
                    itemList[i].ParentID = applyMaster.ID;
                    int retTemp = DataFactory.Database().Insert(itemList[i]);
                }
            }
        }

        public void RFQInsertIntoPRApply(RFQ_ApplyMaster applyMaster, List<RFQ_ApplyItem> itemList)
        {
            applyMaster.ID = CommonHelper.GetGuid;
            applyMaster.PersonApplyID = ManageProvider.Provider.Current().UserId;
            applyMaster.Date = DateTime.Now;

            string prNumMax = string.Format(@"select top(1) RFQNumber from RFQ_ApplyMaster where RFQNumber like '%{0}%' order by RFQNumber desc", "RFQ" + DateTime.Now.ToString("yyMM"));
            DataTable dt = DataFactory.Database().FindTableBySql(prNumMax);
            string prNum = "RFQ0000000";
            if (dt != null && dt.Rows.Count > 0)
            {
                prNum = dt.Rows[0][0].ToString().Substring(3, 7);
                prNum = "RFQ" + (Convert.ToInt32(prNum) + 1).ToString();
            }
            else
            {
                prNum = "RFQ" + DateTime.Now.ToString("yyMM") + "000";
            }
            applyMaster.RFQNumber = prNum;
            DataFactory.Database().Insert(applyMaster);
            if (itemList != null)
            {
                for (int i = 0; i < itemList.Count; i++)
                {
                    if (itemList[i].boolstate == "==请选择=="||itemList[i].boolstate == "" ||itemList[i].boolstate == "$nbsp;")
                    {
                        itemList[i].boolstate = "P件";
                    }
                    itemList[i].ID = CommonHelper.GetGuid;
                    itemList[i].ParentID = applyMaster.ID;
                    itemList[i].Progress = 1;
                   
                    int retTemp = DataFactory.Database().Insert(itemList[i]);
                }
            }
        }
        #endregion

        #region 删
        public void DeletePRApply(string id)
        {
            DataFactory.Database().Delete("PR_ApplyMaster", "ID", id);
            List<PR_ApplyItem> items = DataFactory.Database().FindList<PR_ApplyItem>("parentid", id);

            for (int i = 0; i < items.Count; i++)
            {
                DataFactory.Database().Delete("PR_ApplyItemInquiry", "parentid", items[i].ID);
            }

            DataFactory.Database().Delete("PR_ApplyItem", "ParentID", id);

        }

        #endregion

        #region 改
        public void UpdatePRApply(PR_ApplyMaster applyMaster, List<PR_ApplyItem> itemList)
        {
            applyMaster.Date = DateTime.Now;
            //applyMaster.Progress = 0;
            DataFactory.Database().Update(applyMaster);

            //删除ApplyItem中数据重新添加
            //DataFactory.Database().Delete("PR_ApplyItem", "ParentID", applyMaster.ID);
            DataFactory.Database().Delete("PR_ApplyItem", "ParentID", applyMaster.ID);
            if (itemList == null)
                return;

            for (int i = 0; i < itemList.Count; i++)
            {
                //DataFactory.Database().Delete("PR_ApplyItemInquiry", "ParentId", itemList[i].ID);
                //itemList[i].ID = CommonHelper.GetGuid;
                if (itemList[i].boolstate == "==请选择==")
                {
                    itemList[i].boolstate = null;
                }
                itemList[i].ParentID = applyMaster.ID;
                itemList[i].IsSelected = -1;
                itemList[i].ID = CommonHelper.GetGuid;
                int retTemp = DataFactory.Database().Insert(itemList[i]);


            }

        }
        public void RFQUpdatePRApply(RFQ_ApplyMaster applyMaster, List<RFQ_ApplyItem> itemList)
        {
            applyMaster.Date = DateTime.Now;
            //applyMaster.Progress = 0;
            DataFactory.Database().Update(applyMaster);

            //删除ApplyItem中数据重新添加
            //DataFactory.Database().Delete("PR_ApplyItem", "ParentID", applyMaster.ID);
            DataFactory.Database().Delete("RFQ_ApplyItem", "ParentID", applyMaster.ID);
            if (itemList == null)
                return;

            for (int i = 0; i < itemList.Count; i++)
            {
                //DataFactory.Database().Delete("PR_ApplyItemInquiry", "ParentId", itemList[i].ID);
                //itemList[i].ID = CommonHelper.GetGuid;
                if (itemList[i].boolstate == "==请选择==")
                {
                    itemList[i].boolstate = null;
                }
                itemList[i].ParentID = applyMaster.ID;
                itemList[i].IsSelected = -1;
                itemList[i].ID = CommonHelper.GetGuid;
                int retTemp = DataFactory.Database().Insert(itemList[i]);


            }

        }
        public void UpdateProgress(List<PR_ApplyItem> items)
        {
            DataFactory.Database().Update<PR_ApplyItem>(items);
        }



        #endregion

        #region 查
        public List<PR_ApplyItem> GetItemsByID(string id)
        {
            return DataFactory.Database().FindList<PR_ApplyItem>("ParentID", id);
        }

        /// <summary>
        /// 根据ID和Progress查询数据
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="progress">例：'-1','0'</param>
        /// <returns></returns>
        public List<PR_ApplyItem> GetItemsByIDAndProgress(string id, string progress)
        {
            string sql = string.Format("select * from PR_ApplyItem where ParentID='{0}' and Progress in ({1})", id, progress);
            return DataFactory.Database().FindListBySql<PR_ApplyItem>(sql);
        }
        //无progress条件
        public List<PR_ApplyItem> RFQGetItemsByIDAndProgress(string id)
        {
            string sql = string.Format("select * from PR_ApplyItem where ParentID='{0}'", id);
            return DataFactory.Database().FindListBySql<PR_ApplyItem>(sql);
        }

        public List<RFQ_ApplyItem> RFQGetItemsByIDAndProgress(string id, string progress)
        {
            string sql = string.Format("select * from RFQ_ApplyItem where ParentID='{0}' ", id, progress);
            return DataFactory.Database().FindListBySql<RFQ_ApplyItem>(sql);
        }

        #endregion

    }

    public class PRTaskModel
    {
        public int Node { get; set; }
        public Action Action { get; set; }


    }
}
