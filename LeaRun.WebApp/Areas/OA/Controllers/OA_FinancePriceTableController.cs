using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_FinancePriceTable[价目表]控制器
    /// </summary>
    public class OA_FinancePriceTableController : PublicController<OA_FinancePriceTable>
    {
        /// <summary>
        /// 表单视图
        /// </summary>
        /// <returns></returns>
        [ManagerPermission(PermissionMode.Ignore)]
        public virtual ActionResult FormIndex()
        {
            return View("Form");
        }
        OA_FinancePriceTableBll oa_FinancePriceTableBll = new OA_FinancePriceTableBll();
        public ActionResult GetFinBjData(string khjm)
        {
            DataTable dt = oa_FinancePriceTableBll.GetFinBjData(khjm);
            string strBjfw = "", strBz = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                
                strBz = dt.Rows[0]["ITEM82"].ToString();
                if (strBz == "USD")
                {
                    strBjfw = dt.Rows[0]["item112"].ToString()+"~" + dt.Rows[0]["item115"].ToString();
                }
                else
                {
                    strBjfw = dt.Rows[0]["item107"].ToString() + "~" + dt.Rows[0]["item110"].ToString();
                }
            }
            var JsonData = new {
                bjfw = strBjfw,
                bz = strBz
            };
            return Content(JsonData.ToJson());
        }
    }
}