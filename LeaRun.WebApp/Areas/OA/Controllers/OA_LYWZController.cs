using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;


namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ZCFL[资产分类]控制器
    /// </summary>
    public class OA_LYWZController : PublicController<OA_LYWZ>
    {
        OA_LYWZBll OA_LYWZbll = new OA_LYWZBll();
        public ActionResult DepartIndex()
        {
            return View();
        }

        public ActionResult DepartForm()
        {
            return View();
        }

        public ActionResult KCIndex()
        {
            return View();
        }

        public ActionResult KSForm()
        {
            return View();
        }

        public ActionResult DepartDetail()
        {
            return View();
        }

        public ActionResult KSIndex()
        {
            return View();
        }

        public ActionResult GridPageListJson(string keywords, string starttime, string endtime,string ckname, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_LYWZbll.GetPageList(keywords, starttime, endtime,ckname, ref jqgridparam);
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

        public ActionResult SubmitxmslForm(OA_LYWZ entity, List<OA_LYWZSon> sub, string KeyValue)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            StringBuilder strSql = new StringBuilder();
           
            try
            {
                int IsOk = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                OA_LYWZ Oldentity = null;
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    entity.Modify(KeyValue);
                    IsOk = database.Update(entity, isOpenTrans);
                    database.Delete("OA_LYWZSon", "mainid", KeyValue, isOpenTrans);
                }
                else
                {
                    string mmCardWords = Request["CardWords"].ToString();
                    int mmLength = mmCardWords.Length / 8;
                    for (int i = 0; i < mmLength; i++)
                    {
                        string mmCardWord = mmCardWords.Substring(i * 8, 8);
                        string mmSQL = "select RealName from Base_User where ControlCode = '" + mmCardWord + "'";
                        DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
                        if (DataHelper.IsExistRows(mmDT))
                        {
                            string mmUserName = mmDT.Rows[0]["RealName"].ToString();
                            entity.经手人 += mmUserName;
                            if (i < mmLength - 1)
                            {
                                entity.经手人 += ",";
                            }
                        }
                    }
                    entity.Create();
                    KeyValue = entity.id;
                    IsOk = database.Insert(entity, isOpenTrans);

                }
                if (strSql.Length != 0)
                {
                    database.ExecuteBySql(strSql, isOpenTrans);
                }

                if (sub != null)
                {
                    foreach (OA_LYWZSon sg in sub)
                    {
                        sg.Create();
                        sg.mainid = KeyValue;
                    }
                    database.Insert<OA_LYWZSon>(sub, isOpenTrans);
                }


                database.Update(entity, isOpenTrans);

                database.Commit();
                this.WriteLog(IsOk, entity, Oldentity, KeyValue, Message);

                return Content(new JsonMessage { Success = true, Code = entity.id.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                database.Rollback();
                this.WriteLog(-1, entity, null, KeyValue, "操作失败：" + ex.Message);
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }

        public ActionResult SubmitTo(OA_LYWZSon model, string KeyValue)
        {
            string sql = string.Format(@" update OA_LYWZSon set ghzt='{0}',sfgh='{1}',ghsl='{2}',ghsj='{3}',ghbz='{4}' where id='{5}'",model.ghzt,model.sfgh,model.ghsl,model.ghsj,model.ghbz, KeyValue);
            DataTable mmDT = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功" }.ToString());
        }
        public ActionResult SetSubForm(string KeyValue)
        {
            string strJson = "";
            List<OA_LYWZSon> lsg = DataFactory.Database().FindList<OA_LYWZSon>(" and mainid='" + KeyValue + "'");
            if (lsg.Count > 0)
            {
                strJson = lsg.ToJson();
            }
            return Content(strJson);

        }
        public ActionResult SubmitToo( string KeyValue,string bfsl,string bfrq,string bfyy,string itemname)
        {

            string qls = string.Format("select * from Base_LYWZ where bid='{0}'", KeyValue);
            DataTable fdt = DataFactory.Database().FindTableBySql(qls);
            if (fdt.Rows.Count>0)
            {
                if (fdt.Rows[0]["state"].ToString()=="1"|| fdt.Rows[0]["state"].ToString() == "2")
                {
                    return Content(new JsonMessage { Success = true, Code = "-1", Message = "已审批！无法操作" }.ToString());
                }
            }
            DataFactory.Database().FindTableBySql("delete from Base_LYWZ where bid='{0}'");
            string id = Guid.NewGuid().ToString();
            string gridtableStyle = @"font-family: verdana,arial,sans-serif;
                          font-size:15px;
                          color:#333333;
                          border-width: 1px;
                          border-color: #666666;
                          border-collapse: collapse;";
            string thStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #97CBFF;";
            string thStyleTo = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;";
            StringBuilder sb = new StringBuilder();
            sb.Append("<table style=\"" + gridtableStyle + "\">");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyle + "'>物品名称</th>");
            sb.Append("<th style='" + thStyle + "'>报废数量</th>");
            sb.Append("<th style='" + thStyle + "'>报废日期</th>");
            sb.Append("<th style='" + thStyle + "'>报废原因</th>");
            sb.Append("<th style='" + thStyle + "'>操作</th>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<th style='" + thStyleTo + "'>"+ itemname + "</th>");
            sb.Append("<th style='" + thStyleTo + "'>"+ bfsl + "</th>");
            sb.Append("<th style='" + thStyleTo + "'>"+ bfrq + "</th>");
            sb.Append("<th style='" + thStyleTo + "'>"+ bfyy + "</th>");
            sb.Append("<th style='" + thStyleTo + "'><a href='http://localhost:5200/OA/OA_LYWZ/Subime?KeyValue=" + KeyValue+"&state=1"+ " '>同意</a>&nbsp;&nbsp;&nbsp;&nbsp;<a href='http://localhost:5200/OA/OA_LYWZ/Subime?KeyValue=" + KeyValue +"&state=2"+ " '>不同意</a></th>");
            sb.Append("</tr>");
          
            string sql = string.Format(@"  insert into Base_LYWZ values('{0}','{1}','{2}','{3}','{4}','{5}','{6}') ", id,KeyValue,bfsl,bfyy,bfrq,itemname,"0");
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { "kyle.sun@herm-archer.com" }, null, null, null, "物资报废申请（" + DateTime.Now.ToString("yyyyMMdd") + "）","请审批"+ sb.ToString());

            return Content(new JsonMessage { Success = true, Code = "1", Message = "操作成功" }.ToString());
        }
        public ActionResult Subime(string KeyValue,string state)
        {
            string sl = string.Format(@"select state from Base_LYWZ where bid='{0}'",KeyValue);
            DataTable dts = DataFactory.Database().FindTableBySql(sl);
            if (dts.Rows[0]["state"].ToString()=="1"|| dts.Rows[0]["state"].ToString() == "2")
            {
                return Content(new JsonMessage { Success = true, Code = "1", Message = "已审批请勿重复操作！" }.ToString());
            }
            string sql = string.Format(@" update Base_LYWZ set state='{0}' where bid='{1}'",state,KeyValue);
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            return Content(new JsonMessage { Message = "审批成功！" }.ToString());
        }

        public ActionResult SetTo(string keywords)
        {
            string sql = string.Format(@"select * from Base_LYWZ where bid='{0}'",keywords);
     
            DataTable dt = DataFactory.Database().FindTableBySql(sql);
            if (dt.Rows.Count>0)
            {
                return Content(new JsonMessage { Code = dt.Rows[0]["bfsl"].ToString(), Message = dt.Rows[0]["bfyy"].ToString()}.ToString());
            }
            return Content("");
        }

        public ActionResult GridPageListJsonNew(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_LYWZbll.GetPageListNew(keywords, ref jqgridparam);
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

        public ActionResult SetLeadFunLead(string Lead, string leaduserid, string KeyValue)
        {
            OA_LYWZ oa_lywz = repositoryfactory.Repository().FindEntity(KeyValue);
            oa_lywz.Lead = Lead;
            oa_lywz.leaduserid = leaduserid;
            int count = repositoryfactory.Repository().Update(oa_lywz);


            string msg = "";
            if (count == 1)
            {
                if (Lead == "3")
                {
                    msg = "审核通过！";
                }
                else if (Lead == "4")
                {
                    msg = "审核未通过！";
                }
            }

            var JsonData = new
            {
                rows = msg
            };
            return Content(JsonData.ToJson());
        }

        public ActionResult GridPageListJsonKS(string keywords, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_LYWZbll.GetPageListKS(keywords, ref jqgridparam);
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

        public ActionResult GridPageListJsonKC(string keywords, string ckname, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_LYWZbll.GetPageListKC(keywords, ckname, ref jqgridparam);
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

        public ActionResult SetLeadFunNew(string Lead, string leadksuserid, string kscause, string KeyValue)
        {



            OA_LYWZ oa_zcfl = repositoryfactory.Repository().FindEntity(KeyValue);


            oa_zcfl.leadks = Lead;

            int t = 0;
            if (Lead == "4")
            {
                oa_zcfl.Lead = "0";
            }
            else
            {
                List<OA_LYWZSon> lsg = DataFactory.Database().FindList<OA_LYWZSon>(" and mainid='" + KeyValue + "'");

                foreach(OA_LYWZSon ls in lsg)
                {
                //查询该商品的剩余数量
                String message=OA_LYWZbll.GetSon(ls);
                if (message != "success")
                {
                    t++;
                }
              }

                //数量不够执行
                if (t > 0)
                {

                    OA_LYWZbll.SetLeadState(KeyValue);

                    string mssg = "申请的物品数量余额不足,请重新填写";

                    var JsonData1 = new
                    {
                        rows = mssg,
                        type = -1
                    };

                    return Content(JsonData1.ToJson());
                }

                //数量够执行
                foreach (OA_LYWZSon ls in lsg)
                {

                    OA_LYWZbll.InsertSon(ls);

                }


            }

            string msg = "";
            int type = 1;
            oa_zcfl.leadksuserid = leadksuserid;
            int count = repositoryfactory.Repository().Update(oa_zcfl);
            if (count == 1)
            {
                if (Lead == "3")
                {
                    msg = "审核通过！";
                    type = 1;
                }
                else if (Lead == "4")
                {
                    msg = "审核未通过！";
                    type = -1;
                }
            }

            var JsonData = new
            {
                rows=msg,
                type
            };

            return Content(JsonData.ToJson());
        }


        public ActionResult GuiForm()
        {
            return View();
        }
        public ActionResult BFForm()
        {
            return View();
        }

    }



}