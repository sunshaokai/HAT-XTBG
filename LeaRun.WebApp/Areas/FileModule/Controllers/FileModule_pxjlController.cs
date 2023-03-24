using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    /// <summary>
    /// FileModule_pxjl[FileModule_pxjl]控制器
    /// </summary>
    public class FileModule_pxjlController : PublicController<FileModule_pxjl>
    {
        FileModule_pxjlBll bll = new FileModule_pxjlBll();
        public ActionResult GridPageListJson(string keywords,string versionmark, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = bll.GetPageList(keywords, versionmark, ref jqgridparam);
                var JsonData = new
                {
                    total = jqgridparam.total,
                    page = jqgridparam.page,
                    records = jqgridparam.records,
                    costtime = CommonHelper.TimerEnd(watch),
                    rows = ListData,
                };
                return Content(JsonData.ToJson());

            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        }
        public class CostAccountDto
        {
            public string VersionMark { get; set; }
        }
        /// <summary>
        /// 获取培训项目名称
        /// </summary>
        /// <returns></returns>
        public ActionResult Getversionmark()
        {
            List<CostAccountDto> li = new List<CostAccountDto>();
            string sql = "  select b.abstracts  from  FileModule_pxjl  a  left join FileModule_file b on a.mainid = b.ID group by abstracts";
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (DataHelper.IsExistRows(dt))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CostAccountDto dto = new CostAccountDto();
                    dto.VersionMark = dt.Rows[i]["abstracts"].ToString();
                    li.Add(dto);
                }
            }
            return Content(li.ToJson());
        }

    }
}