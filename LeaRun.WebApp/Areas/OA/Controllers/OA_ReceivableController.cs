using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using LeaRun.DataAccess;
using System.Data.Common;
using System.Text;

using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using System.Configuration;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// OA_ProjectReport[OA_ProjectReport]控制器
    /// </summary>
    public class OA_ReceivableController : Controller
    {
        OA_ReceivableBll OA_ReceivableBll = new OA_ReceivableBll();
        public ActionResult skmxIndex()
        {
            return View();
        }
        public ActionResult SKJLIndex()
        {
            return View();
        }
        public ActionResult SKIndex()
        {
            return View();
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Form()
        {
            return View();
        }
        public ActionResult KPForm()
        {
            return View();
        }
        #region 页面加载
        public ActionResult GridPagexz(string KeyValue)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"   SELECT distinct CustomerShortName FROM [10.2.50.27].MYOA.dbo.C_CRM_Customer where CustomerShortName<>''and CustomerShortName<>'&nbsp;' and frozen=0 ");
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    sb.AppendFormat(@"and CustomerShortName = '{0}'", KeyValue);
                }
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                var JsonData = new
                {
                    rows = list,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        } //一级表格
        public ActionResult GridPage(string KeyValue)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"SELECT distinct CustomerShortName,OrdType,'' as dqhkze,'' as dqyskje,'' as whxskje,'' as dqzqkje FROM [10.2.50.27].MYOA.dbo.C_CRM_Customer where CustomerShortName<>''and CustomerShortName<>'&nbsp;'  ");
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    sb.AppendFormat(@"and CustomerShortName = '{0}'", KeyValue);
                }
                sb.Append(" order by ordtype desc, customershortname asc");
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                for (int i = 0; i < list.Rows.Count; i++)
                {
                    double sk = 0;
                    double dqhkze = 0;
                    double qk = 0;
                    StringBuilder sbe = new StringBuilder();
                    sbe.AppendFormat(@"select *,sysk=(cast(Receivables as decimal(18,2))-(select isnull(sum(cast(Writeoff as decimal(18,2))),0) from OA_ReconciliationIn where a.id=skid)) from OA_ReceivablesThree a where KeName ='{0}'  ", list.Rows[i]["customershortname"]);
                    DataTable sklist = DataFactory.Database().FindTableBySql(sbe.ToString());
                    StringBuilder sbf = new StringBuilder();
                    sbf.AppendFormat(@"select * from OA_Arrearstime WHERE KName='{0}' and fstate<>2", list.Rows[i]["customershortname"]);
                    DataTable fplist = DataFactory.Database().FindTableBySql(sbf.ToString());
                    if (DataHelper.IsExistRows(sklist) || DataHelper.IsExistRows(fplist))
                    {
                        if (DataHelper.IsExistRows(sklist))
                        {
                            for (int j = 0; j < sklist.Rows.Count; j++)
                            {
                                sk += Convert.ToDouble(sklist.Rows[j]["sysk"].ToString());
                            }
                            string sqlYskjeSum = @"select sum(cast(replace(Arrearsq,'&nbsp;','0') as decimal(18,2))) as dqyskje from OA_Arrearstime where 1 = 1 AND(KName like '%" + list.Rows[i]["customershortname"] + "%')and fstate <> '2'";
                            DataTable dtYskje = DataFactory.Database().FindTableBySql(sqlYskjeSum);
                            list.Rows[i]["whxskje"] = sk;
                            list.Rows[i]["dqyskje"] = dtYskje.Rows[0][0].ToString();
                        }
                        if (DataHelper.IsExistRows(fplist))
                        {
                            for (int j = 0; j < fplist.Rows.Count; j++)
                            {
                                qk += Convert.ToDouble(fplist.Rows[j]["amount"].ToString())- Convert.ToDouble(fplist.Rows[j]["Arrearsq"].ToString().Replace("&nbsp;","0"));
                                dqhkze += Convert.ToDouble(fplist.Rows[j]["amount"].ToString());
                            }
                            list.Rows[i]["dqzqkje"] = qk;
                            list.Rows[i]["dqhkze"] = dqhkze;
                        }
                        ////待验证符号
                        //if (qk > sk)
                        //{
                        //    list.Rows[i]["ye"] = "+" + (qk - sk);
                        //}
                        //else
                        //{
                        //    list.Rows[i]["ye"] = qk - sk ;
                        //}
                    }
                    else {
                        list.Rows.RemoveAt(i);
                        i -= 1;
                    }
                }
                var JsonData = new
                {
                    rows = list,
                };
                return Content(JsonData.ToJson());
            }
            catch (Exception ex)
            {
                Base_SysLogBll.Instance.WriteLog("", OperationType.Query, "-1", "异常错误：" + ex.Message);
                return null;
            }
        } //一级表格
        [LoginAuthorize]
        public ActionResult GridPageJsonNew(string KeyValue, string Salesid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                if (jqgridparam.rows == 0)
                {
                    jqgridparam.rows = 100;
                }
                double zqk = 0;
                DataTable ListData = OA_ReceivableBll.GetPageList(KeyValue, Salesid, ref jqgridparam);
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    zqk += Convert.ToDouble(ListData.Rows[i]["amount"].ToString()) - Convert.ToDouble(ListData.Rows[i]["Arrearsq"].ToString());
                    //zqk += Convert.ToDouble(ListData.Rows[0]["arrears"]);
                }
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"update OA_ReceivablesThree set Arrears ='{0}' where KeName = '{1}' ", zqk, ListData.Rows[0]["kname"]);
                int sutter = DataFactory.Database().ExecuteBySql(sb);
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
        } //发票表格
        public ActionResult GridPageJsonNewone(string KeyValue, string Salesid, JqGridParam jqgridparam)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                if (jqgridparam.rows == 0)
                {
                    jqgridparam.rows = 100;
                }
                double zqk = 0;
                DataTable ListData = OA_ReceivableBll.GetPageListone(KeyValue, Salesid, ref jqgridparam);
                for (int i = 0; i < ListData.Rows.Count; i++)
                {
                    if (ListData.Rows[0]["arrears"].ToString() != "")
                    {
                        zqk += Convert.ToDouble(ListData.Rows[0]["arrears"]);
                    }
                }
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"update OA_ReceivablesThree set Arrears ='{0}' where KeName = '{1}' ", zqk, ListData.Rows[0]["kname"]);
                int sutter = DataFactory.Database().ExecuteBySql(sb);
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
        } //已核销发票
        [LoginAuthorize]
        public ActionResult GridPageListJsonSon(string Salesid)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ReceivableBll.GetPageListSon(Salesid);
                var JsonData = new
                {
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
        } //发票明细表
        /// <summary>
        /// 收款界面获取客户的收款数据
        /// </summary>
        /// <param name="Salesid">客户简称</param>
        /// <param name="ored"></param>
        /// <returns></returns>
        public ActionResult GridPageListThree(string Salesid, string ored)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ReceivableBll.GetPageListSonThree(Salesid, ored);
                var JsonData = new
                {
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
        public ActionResult GridPageListThreeBJ(string Salesid)
        {
            try
            {
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = OA_ReceivableBll.GetPageListSonThreeBJ(Salesid);
                var JsonData = new
                {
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
        #endregion
        #region 新增收款
        public ActionResult SubmitxmslForm(OA_ReceivablesThree entity, string KeyValue)
        {
            try
            {
                string Codenum = "";
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder sbe = new StringBuilder();
                sbe.Append(string.Format(@"select * from OA_ReceivablesThree where id = '{0}'", KeyValue));
                DataTable List = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(List))
                {
                    string Balance = entity.Receivables.ToString();
                    
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format(@"update OA_ReceivablesThree set Currency = '{0}',ReceiptDate = '{1}',Arrears = '{2}',Receivables = '{3}',KeName = '{4}',Balance='{6}' where id = '{5}'", entity.Currency, entity.ReceiptDate, entity.Arrears, entity.Receivables.ToString(), entity.KeName, KeyValue, Balance));
                    int succesdate = DataFactory.Database().ExecuteBySql(sb);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                }
                else
                {
                    entity.id = Guid.NewGuid().ToString();
                    entity.CreateDate = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                    StringBuilder dater = new StringBuilder();
                    string numertime = DateTime.Now.ToString("yyMMdd");
                    StringBuilder jcxh = new StringBuilder();
                    jcxh.AppendFormat(@"select * from OA_ReceivablesThree where CreateDate = '{0}'",DateTime.Now.ToString("yyyy-MM-dd"));
                    DataTable jcxhList = DataFactory.Database().FindTableBySql(jcxh.ToString());
                    int k = 1;
                    switch (jcxhList.Rows.Count) {
                        case 1:
                            k = 2;
                            break;
                        case 0:
                            break;
                        default:
                            k = jcxhList.Rows.Count;
                            break;
                    }
                    string u = "";
                    if (k < 10)
                    {
                        u = "0" + k;
                    }
                    string oddnumbers = numertime + u;
                    dater.Append(string.Format(@"INSERT INTO OA_ReceivablesThree (id,KeName,Saloneid,Currency,ReceiptDate,Arrears,Receivables,Balance,state,oddnumbers,CreateDate) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')", entity.id, entity.KeName, KeyValue, entity.Currency, entity.ReceiptDate, entity.Arrears, entity.Receivables.ToString(), entity.Receivables.ToString(), "0", oddnumbers, entity.CreateDate));
                    int succesdate = DataFactory.Database().ExecuteBySql(dater);
                    if (succesdate > 0)
                    {
                        Codenum = "1";
                    }
                    //以下内容是发送邮件通知销售
                    StringBuilder sbEmail = new StringBuilder();
                    sbEmail.Append(@"<table border='2px'><tr><td>客户名称</td><td>收款金额</td><td>币种</td><td>收款日期</td></tr><tr><td>" + entity.KeName + "</td><td>" + entity.Receivables + "</td><td>" + entity.Currency + "</td><td>" + entity.ReceiptDate + "</td></tr></table>");
                    HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string>() { "kyle.sun@herm-archer.com" }, null, null, null, "财务收款通知", sbEmail.ToString());
                }


                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion
        #region 编辑发票
        public ActionResult SubmitxmslFormKP(OA_Arrearstime entity, string KeyValue)
        {
            StringBuilder sbthe = new StringBuilder();
            StringBuilder strSql = new StringBuilder();
            try
            {
                string Codenum = "";
                int s = 0;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                StringBuilder sbe = new StringBuilder();
                sbe.Append(string.Format(@"select * from OA_Arrearstime where id ='{0}'", KeyValue));
                DataTable listdate = DataFactory.Database().FindTableBySql(sbe.ToString());
                if (DataHelper.IsExistRows(listdate))
                {

                    if (entity.Invoicenumber != null && entity.Invoicenumber != "" && entity.Invoicenumber != "&nbsp;")
                    {
                        s = 1;
                    }
                    sbthe.Append(string.Format(@"update OA_Arrearstime set Invoicenumber = '{0}',ticketDate ='{1}', Arrears ='{2}',Arrearsq='{3}',KName='{4}',currency='{5}',amount='{6}',Invoicenumberone='{7}',FHdate='{8}',ZKdate='{9}',bgdh='{10}',ydh='{11}',Cjfs='{12}',Hxdate='{13}',fstate='{15}' where id = '{14}'", entity.Invoicenumber, entity.ticketDate, entity.Arrears.ToString(), entity.Arrearsq.ToString(), entity.KName, entity.currency, entity.amount, entity.Invoicenumberone, entity.FHdate, entity.ZKdate, entity.bgdh, entity.ydh, entity.Cjfs, entity.Hxdate, KeyValue, s));
                    int succesdatet = DataFactory.Database().ExecuteBySql(sbthe);
                    if (succesdatet > 0)
                    {
                        Codenum = "1";
                    }
                }
                else
                {
                    double A = 0;
                    double b = 0;
                    if (entity.Arrears != "" && entity.Arrears != "&nbsp;")
                    {
                        A = Convert.ToDouble(entity.Arrears);
                    }
                    if (entity.Arrearsq != "" && entity.Arrearsq != "&nbsp;")
                    {
                        b = Convert.ToDouble(entity.Arrearsq);
                    }
                    string treid = CommonHelper.GetGuid;
                    sbthe.AppendFormat(@"INSERT INTO OA_Arrearstime (id,mainid,Invoicenumber,ticketDate,Arrears,Arrearsq,KName,currency,amount,Invoicenumberone,fstate,FHdate,ZKdate,bgdh,ydh,Cjfs,Hxdate)values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')", treid, null, entity.Invoicenumber, entity.ticketDate,  A.ToString(), b.ToString(), entity.KName, entity.currency, entity.amount, entity.Invoicenumberone, 1, entity.FHdate, entity.ZKdate, entity.bgdh, entity.ydh, entity.Cjfs, entity.Hxdate);
                    int succesdatet = DataFactory.Database().ExecuteBySql(sbthe);
                    if (succesdatet > 0)
                    {
                        Codenum = "1";
                    }
                }
                return Content(new JsonMessage { Success = true, Code = Codenum, Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }
        #endregion
        #region 核销账款

        public void Collection(string KeyValue, string oneid)
        {
            string[] strone = oneid.Split(',');
            string[] str = KeyValue.Split(',');
            Queue<DataRow> quSk = new Queue<DataRow>();
            Queue<DataRow> quFp = new Queue<DataRow>();
            //收款数据
            DataTable ListData = new DataTable();
            ListData.Columns.Add("收款单号", Type.GetType("System.String"));
            ListData.Columns.Add("余额", Type.GetType("System.Double"));
            ListData.Columns.Add("id", Type.GetType("System.String"));
            ListData.Columns.Add("客户名称", Type.GetType("System.String"));
            //待核销发票数据
            DataTable listInvoice = new DataTable();
            listInvoice.Columns.Add("id", Type.GetType("System.String"));
            listInvoice.Columns.Add("欠款", Type.GetType("System.Double"));
            listInvoice.Columns.Add("客户名称", Type.GetType("System.String"));
            listInvoice.Columns.Add("发货单号", Type.GetType("System.String"));
            for (int i = 0; i < str.Length; i++)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"select *,skye=(cast(Receivables as decimal(18,2))-(select isnull(sum(cast(Writeoff as decimal(18,2))),0) from OA_ReconciliationIn where a.id=skid)) from OA_ReceivablesThree a where id ='{0}' ", str[i].ToString());
                DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                if (DataHelper.IsExistRows(list))
                {
                    ListData.Rows.Add(list.Rows[0]["oddnumbers"].ToString(), Convert.ToDouble(list.Rows[0]["skye"].ToString()), list.Rows[0]["id"].ToString(), list.Rows[0]["kename"].ToString());
                }
            }
            for (int i = 0; i < strone.Length; i++)
            {
                StringBuilder st = new StringBuilder();
                st.AppendFormat(@"select * from OA_Arrearstime where id = '{0}'", strone[i].ToString());
                DataTable lister = DataFactory.Database().FindTableBySql(st.ToString());
                if (DataHelper.IsExistRows(lister))
                {
                    listInvoice.Rows.Add(lister.Rows[0]["id"].ToString(), Convert.ToDouble(lister.Rows[0]["amount"].ToString()) - Convert.ToDouble(lister.Rows[0]["arrearsq"].ToString()), lister.Rows[0]["kname"].ToString(), lister.Rows[0]["invoicenumberone"].ToString());
                }
            }
            #region  收款冲销发票
            double[] skDouble = new double[ListData.Rows.Count];
            double[] fpDouble = new double[listInvoice.Rows.Count];
            int fpCount = 0;
            for (int i = 0; i < ListData.Rows.Count; i++)
            {
                //quSk.Enqueue(ListData.Rows[i]);
                //DataRow dr = quSk.Peek();
                DataRow drSk = ListData.Rows[i];
                
                double skje = Convert.ToDouble(drSk["余额"].ToString());
                while (skje != 0)
                {
                    if (listInvoice.Rows.Count == fpCount)
                    {
                        break;//没有发票了就结束
                    }
                    DataRow drFp = listInvoice.Rows[fpCount];
                    double fpje = Convert.ToDouble(drFp["欠款"].ToString());
                    if (fpDouble[fpCount] > 0)
                    {
                        fpje = fpDouble[fpCount];
                    }
                    if (skje >= fpje)//收款金额大于发票金额
                    {
                        StringBuilder dt = new StringBuilder();
                        string id = CommonHelper.GetGuid;
                        dt.AppendFormat(@"insert into OA_ReconciliationIn (id,skid,Fpid,FPh,Writeoff)
                                      values('{0}','{1}','{2}','{3}','{4}')",
                                          id, drSk["id"], drFp["id"], drSk["收款单号"], fpje);
                        DataFactory.Database().ExecuteBySql(dt);
                        skje = skje - fpje;
                        fpCount++;
                        string state = "2";
                        if (skje > 0)
                        {
                            state = "3";
                        }

                        //已经核销完成的发票更改状态为2
                        DateTime time = DateTime.Now;
                        StringBuilder stre = new StringBuilder();
                        stre.AppendFormat(@"update OA_ReceivablesThree set state = '{2}', Balance = '{1}' where id = '{0}'", drSk["id"], 0,state);//修改收款状态
                        int sucese = DataFactory.Database().ExecuteBySql(stre);
                        StringBuilder strE = new StringBuilder();
                        strE.AppendFormat(@"update OA_Arrearstime set fstate = '2', Arrearsq= '{1}',Hxdate = '{2}' where id = '{0}'", drFp["id"], fpje, time);//修改发票状态
                        int suces = DataFactory.Database().ExecuteBySql(strE);
                    }
                    else if (skje < fpje)
                    {
                        StringBuilder dt = new StringBuilder();
                        string id = CommonHelper.GetGuid;
                        dt.AppendFormat(@"insert into OA_ReconciliationIn (id,skid,Fpid,FPh,Writeoff)
                                      values('{0}','{1}','{2}','{3}','{4}')",
                                          id, drSk["id"], drFp["id"], drSk["收款单号"], skje);
                        DataFactory.Database().ExecuteBySql(dt);

                        fpje = fpje - skje;
                        fpDouble[fpCount] = fpje;
                        
                        string state = "2";
                        if (fpje > 0)
                        {
                            state = "3";
                        }
                        StringBuilder stre = new StringBuilder();
                        stre.AppendFormat(@"update OA_ReceivablesThree set state = '2', Balance = '{1}' where id = '{0}'", drSk["id"], 0);//修改收款状态
                        int sucese = DataFactory.Database().ExecuteBySql(stre);
                        StringBuilder strE = new StringBuilder();
                        strE.AppendFormat(@"update OA_Arrearstime set fstate = '{3}', Arrearsq= cast(Arrearsq as decimal(18,2))+{1},Hxdate = '{2}' where id = '{0}'", drFp["id"], skje, DateTime.Now, state);//修改发票状态
                        int suces = DataFactory.Database().ExecuteBySql(strE);

                        skje = 0;
                    }
                }
            }
            #endregion
        }
        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="KeyValue">收款数据ID</param>
        /// <param name="oneid">待核销发票ID</param>
        /// <returns></returns>
        public ActionResult WriteOff(string KeyValue, string oneid)
        {
            try
            {
                Collection(KeyValue, oneid);
                return Content(new JsonMessage { Success = true, Code = "1", Message = "核销成功" }.ToString());
            }
            catch (Exception )
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败" }.ToString());
            }
        }
        #endregion

        public ActionResult delete(string KeyValue, string Bm)
        {
            int ster = 0;
            string Message = "删除失败";
            string Code = "-1";
            string[] str = KeyValue.Split(',');
            for (int i = 0; i < str.Length; i++)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat(@"DELETE FROM {1} WHERE id ='{0}'", str[i].ToString(), Bm);
                ster = DataFactory.Database().ExecuteBySql(sb);
                if (Bm == "OA_Arrearstime")
                {
                    StringBuilder se = new StringBuilder();
                    se.AppendFormat(@"Delete from OA_RebleThree where mainid ='{0}'", str[i].ToString());
                    int isok = DataFactory.Database().ExecuteBySql(se);
                }
            }
            if (ster > 0)
            {
                Message = "删除成功";
                Code = "1";
            }
            return Content(new JsonMessage { Success = true, Code = Code, Message = Message }.ToString());
        }

        public ActionResult correctFp(string KeyValue)
        {
            try
            {
                string[] srt = KeyValue.Split(',');
                for (int i = 0; i < srt.Length; i++)
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder dt = new StringBuilder();
                    //获取发票数据
                    sb.AppendFormat(@"select * from OA_Arrearstime where id = '{0}'", srt[i]);
                    DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                    //获取核销记录
                    dt.AppendFormat(@"select * from OA_ReconciliationIn where Fpid = '{0}'", srt[i]);
                    DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());

                    if (DataHelper.IsExistRows(dtTable))
                    {
                        double sum = 0, sk = 0;
                        string state = "0";
                        for (int j = 0; j < dtTable.Rows.Count; j++)
                        {
                            StringBuilder dr = new StringBuilder();
                            //获取收款记录
                            dr.AppendFormat(@"select *,skye=(cast(Receivables as decimal(18,2))-(select isnull(sum(cast(Writeoff as decimal(18,2))),0) from OA_ReconciliationIn where a.id=skid)) from OA_ReceivablesThree a where  id='{0}'", dtTable.Rows[j]["skid"]);
                            DataTable drtable = DataFactory.Database().FindTableBySql(dr.ToString());
                            if (DataHelper.IsExistRows(drtable))
                            {
                                double a = 0, b = 0;
                                string c = "0";
                                //balance为收款记录的余额writeoff为核销记录中的核销金额
                                a = (Convert.ToDouble(dtTable.Rows[j]["writeoff"].ToString())+ Convert.ToDouble(drtable.Rows[0]["skye"].ToString()));
                                b = Convert.ToDouble(drtable.Rows[0]["receivables"].ToString());
                                sum += Convert.ToDouble(dtTable.Rows[j]["writeoff"].ToString());
                                StringBuilder du = new StringBuilder();
                                du.AppendFormat(@"delete from OA_ReconciliationIn where Writeoff= '{0}' and id = '{1}'", dtTable.Rows[j]["writeoff"].ToString(), dtTable.Rows[j]["id"].ToString());
                                int IsOk = DataFactory.Database().ExecuteBySql(du);
                                if (a < b)
                                {
                                    c = "3";
                                }
                                StringBuilder up = new StringBuilder();
                                up.AppendFormat(@"update OA_ReceivablesThree set balance ='{0}',state='{1}' where id ='{2}'",a, c, dtTable.Rows[j]["skid"]);
                                int suncce = DataFactory.Database().ExecuteBySql(up);
                            }
                        }
                        sk = Convert.ToDouble(list.Rows[i]["amount"].ToString()) - sum;
                        if (sk > 0)
                        {
                            state = "3";
                        }
                        StringBuilder upfp = new StringBuilder();
                        //upfp.AppendFormat(@"update OA_Arrearstime set fstate ='{0}',Arrearsq = '{1}',Arrears = '{2}' where id = '{3}'", state, 0, sum, srt[i]);
                        upfp.AppendFormat(@"update OA_Arrearstime set fstate ='{0}',Arrearsq = '{1}' where id = '{2}'", state, 0, srt[i]);
                        int sonuce = DataFactory.Database().ExecuteBySql(upfp);
                      
                    }
                }
                return Content(new JsonMessage { Success = true, Code = "1", Message = "退回成功" }.ToString());
            }
            catch (Exception)
            {
                throw;
            }
        }


        #region  应收账款提醒
        /// <summary>
        /// 每周提醒
        /// 发送到老板，抄送到财务
        /// </summary>
        public void weeklyReceivable()
        {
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
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            StringBuilder distance = new StringBuilder();
            distance.Append(@"SELECT distinct OrdType FROM OA_Arrearstime as a left join [10.2.50.27].MYOA.dbo.C_CRM_Customer as b on a.KName =b.CustomerShortName");
            DataTable disTable = DataFactory.Database().FindTableBySql(distance.ToString());
            for (int u = 0; u < disTable.Rows.Count; u++)
            {
                StringBuilder se = new StringBuilder();
                string time = DateTime.Now.Date.ToShortDateString();
                se.Append("<table style=\"" + gridtableStyle + "\">");
                se.Append("<tr><td colspan='15' style='font-size:11px' ><h3>Hi Team,</br>下面是应收账款情况表！</br>此邮件为系统自动发送邮件，请勿回复！</br></h3></td></tr>");
                se.Append("<th style='" + thStyle + "'>客户简称</th>");
                se.Append("<th style='" + thStyle + "'>客户名称</th>");
                se.Append("<th style='" + thStyle + "'>币种</th>");
                se.Append("<th style='" + thStyle + "'>总欠款金额</th>");
                se.Append("<th style='" + thStyle + "'>未逾期金额</th>");
                se.Append("<th style='" + thStyle + "'>逾期金额</th>");
                se.Append("<th style='" + thStyle + "'>逾期比例</th>");
                se.Append("</tr>");
                StringBuilder branch = new StringBuilder();
                branch.Append(@"select distinct currency from OA_Arrearstime");
                DataTable bhTable = DataFactory.Database().FindTableBySql(branch.ToString());
                for (int k = 0; k < bhTable.Rows.Count; k++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat(@"select * from (select KName,(sum(cast(Arrears as decimal(18,2))) + SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(Arrears as decimal(18,2))) + SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(Arrears as decimal(18,2))) + SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}'and d.OrdType ='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), bhTable.Rows[k]["currency"].ToString(), disTable.Rows[u]["ordtype"].ToString());
                    DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
                    if (DataHelper.IsExistRows(list))
                    {
                        double zjQk = 0,
                               zjYq = 0,
                               zjWyq = 0;
                        for (int i = 0; i < list.Rows.Count; i++)
                        {

                            string s = "0";
                            if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                            {
                                s = Math.Round(Convert.ToDouble(list.Rows[i]["yq"].ToString()) / Convert.ToDouble(list.Rows[i]["zqk"].ToString()), 2) * 100 + "%";
                            }
                            se.Append("<tr>");
                            se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["kname"].ToString() + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["customername"].ToString() + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["currency"].ToString() + "</td>");
                            if (!string.IsNullOrEmpty(list.Rows[i]["zqk"].ToString()))
                            {
                                zjQk += Convert.ToDouble(list.Rows[i]["zqk"].ToString());
                                se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["zqk"].ToString() + "</td>");
                            }
                            else
                            {
                                se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                            }
                            if (!string.IsNullOrEmpty(list.Rows[i]["wyq"].ToString()))
                            {
                                zjWyq += Convert.ToDouble(list.Rows[i]["wyq"].ToString());
                                se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["wyq"].ToString() + "</td>");
                            }
                            else
                            {
                                se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                            }
                            if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                            {
                                zjYq += Convert.ToDouble(list.Rows[i]["yq"].ToString());
                                se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["yq"].ToString() + "</td>");
                            }
                            else
                            {
                                se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                            }
                            se.Append("<td style='" + tdStyle + "'>" + s + "</td>");
                            se.Append("</tr>");
                        }
                        se.Append("<tr>");
                        se.Append("<td style='" + tdStyle + "'>" + "总计" + "</td>");
                        se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                        se.Append("<td style='" + tdStyle + "'>" + bhTable.Rows[k]["currency"].ToString() + "</td>");
                        if (zjQk == 0)
                        {
                            se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                        }
                        else
                        {
                            se.Append("<td style='" + tdStyle + "'>" + zjQk + "</td>");
                        }
                        if (zjWyq == 0)
                        {
                            se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                        }
                        else
                        {
                            se.Append("<td style='" + tdStyle + "'>" + zjWyq + "</td>");
                        }
                        if (zjYq == 0)
                        {
                            se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                        }
                        else
                        {
                            se.Append("<td style='" + tdStyle + "'>" + zjYq + "</td>");
                            se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                        }
                        se.Append("</tr>");
                    }
                }
                StringBuilder dt = new StringBuilder();
                dt.AppendFormat(@"select a.id, KName,Arrears,Arrearsq,invoicenumberone,fhdate,currency,zkdate,invoicenumber,amount,CustomerName,OrdType
                        from OA_Arrearstime as a 
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where a.fstate <> '2' and OrdType ='{0}' order by currency,KName", disTable.Rows[u]["ordtype"].ToString());
                DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());

                if (DataHelper.IsExistRows(dtTable))
                {
                    //string tableName = "";
                    //if (disTable.Rows[u]["ordtype"].ToString() == "内销")
                    //{
                    //    tableName = "【财务部】应收账款提醒-国内（20）";
                    //}
                    //else if (disTable.Rows[u]["ordtype"].ToString() == "出口")
                    //{
                    //    tableName = "【财务部】应收账款提醒-国外（21）";
                    //}
                    //HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new string[] { ManageProvider.Provider.Current().Email }, null, null, Excelfile(dtTable, time, disTable), tableName, se.ToString());
                }
            }
        }

        public List<string> Excelfile(DataTable dtTable, string time, string disTable)
        {
            Dictionary<int[], DataTable> di = new Dictionary<int[], DataTable>();
            string downFileNewPath = "";//最终下载的路径
            string fileNewPath = ""; //文件拷贝的目标路径
            string name = DateTime.Now.ToString("yyyyMMddhhmmss") + HAWebMvc.Util.GuidUtil.NewGuid(5);
            DataTable dtNew = new DataTable();
            dtNew.Columns.Add("客户简称", typeof(string));
            dtNew.Columns.Add("发货单号", typeof(string));
            dtNew.Columns.Add("发货日期", typeof(string));
            dtNew.Columns.Add("销售单号", typeof(string));
            dtNew.Columns.Add("客户PO", typeof(string));
            dtNew.Columns.Add("客户件码", typeof(string));
            dtNew.Columns.Add("HAT件码", typeof(string));
            dtNew.Columns.Add("数量", typeof(string));
            dtNew.Columns.Add("单价", typeof(string));
            dtNew.Columns.Add("金额", typeof(string));
            dtNew.Columns.Add("合计金额", typeof(string));
            dtNew.Columns.Add("已收款", typeof(string));
            dtNew.Columns.Add("总欠款金额", typeof(string));
            dtNew.Columns.Add("未逾期金额", typeof(string));
            dtNew.Columns.Add("逾期金额", typeof(string));
            dtNew.Columns.Add("币别", typeof(string));
            dtNew.Columns.Add("账款到期日", typeof(string));
            dtNew.Columns.Add("逾期天数", typeof(string));
            dtNew.Columns.Add("发票号", typeof(string));

            if (DataHelper.IsExistRows(dtTable))
            {
                DataView dv = new DataView(dtTable);
                DataTable distinctTable = dv.ToTable(true, "kname");//根据客户名称去重
                double SumJe = 0,//总欠款美元
                    SumJeCNY = 0,//总欠款人民币
                    Zsk = 0,//总收款美元
                    ZskCNY = 0,//总收款人名币
                    HkzeCNY = 0,
                    HkZe = 0;

                int rows = 0,
                    t = 0;
                for (int w = 0; w < distinctTable.Rows.Count; w++)
                {
                    double khwyqCNY = 0,
                        KHkzeCNY = 0,
                        KHkzeUSD = 0,
                    KhYqCNY = 0,
                    KhWyqUSD = 0,
                    KhyqUSD = 0,
                    khZqkUSD = 0,
                    khzsk = 0,
                    khzskCNY = 0,
                    khZqkCNY = 0;
                    DataRow[] drs1 = dtTable.Select("kname = '" + distinctTable.Rows[w]["kname"].ToString() + "' ");//根据客户名称筛选数据
                    DataTable newdtTable = new DataTable();
                    newdtTable = dtTable.Clone();
                    for (int i = 0; i < drs1.Length; i++)
                    {
                        newdtTable.ImportRow((DataRow)drs1[i]);//进行赋值
                    }
                    #region  计算金额并赋值
                    for (int i = 0; i < newdtTable.Rows.Count; i++)
                    {
                        #region 单个客户计算总欠款金额，未逾期金额，逾期金额
                        StringBuilder sbt = new StringBuilder();
                        sbt.AppendFormat(@"select KName,zqk,currency,yq,wyq,CustomerName,OrdType from (select KName,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(Arrears as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}' and KName='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), newdtTable.Rows[i]["currency"].ToString(), distinctTable.Rows[w]["kname"]);
                        DataTable liste = DataFactory.Database().FindTableBySql(sbt.ToString());
                        #endregion
                        #region 查询发票明细
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat(@"select customercode,hat,customerpo,saleno,price,shipment,totalamount from OA_RebleThree WHERE mainid ='{0}'", newdtTable.Rows[i]["id"].ToString());
                        DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());

                        int day = 0;//逾期天数

                        DataRow dr = dtNew.NewRow();
                        dr["客户简称"] = newdtTable.Rows[i]["kname"].ToString();
                        dr["发货单号"] = newdtTable.Rows[i]["invoicenumberone"].ToString();
                        dr["发货日期"] = (Convert.ToDateTime(newdtTable.Rows[i]["fhdate"].ToString())).ToString("yyMMdd");
                        dr["合计金额"] = newdtTable.Rows[i]["amount"].ToString();
                        dr["已收款"] = (Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"])).ToString("f2").Replace("-", "");
                        dr["总欠款金额"] = (Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["Arrearsq"].ToString())).ToString("f2");
                        //根据币种判断，进行单个客户的总额计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            khwyqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhYqCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkCNY = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "CNY";
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            KhWyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["wyq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["wyq"].ToString()) : 0);
                            KhyqUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["yq"].ToString()) ? Convert.ToDouble(liste.Rows[0]["yq"].ToString()) : 0);
                            khZqkUSD = Convert.ToDouble(!string.IsNullOrEmpty(liste.Rows[0]["zqk"].ToString()) ? Convert.ToDouble(liste.Rows[0]["zqk"].ToString()) : 0);
                            dr["币别"] = "USD";
                        }
                        dr["账款到期日"] = (Convert.ToDateTime(newdtTable.Rows[i]["zkdate"].ToString())).ToString("yyMMdd");
                        //计算逾期天数
                        if (!string.IsNullOrEmpty(newdtTable.Rows[i]["zkdate"].ToString()))
                        {
                            string SKtime = newdtTable.Rows[i]["zkdate"].ToString();
                            if (Convert.ToDateTime(time) > Convert.ToDateTime(SKtime))
                            {
                                TimeSpan ts = Convert.ToDateTime(time) - Convert.ToDateTime(SKtime);
                                day = ts.Days;
                            }
                        }
                        dr["逾期天数"] = day.ToString();
                        dr["发票号"] = newdtTable.Rows[i]["invoicenumber"].ToString();
                        dtNew.Rows.Add(dr);
                        if (DataHelper.IsExistRows(list))
                        {
                            for (int k = 0; k < list.Rows.Count; k++)
                            {
                                DataRow drSon = dtNew.NewRow();
                                drSon["销售单号"] = list.Rows[k]["customercode"].ToString();
                                drSon["客户PO"] = list.Rows[k]["hat"].ToString();
                                drSon["客户件码"] = list.Rows[k]["customerpo"].ToString();
                                drSon["HAT件码"] = list.Rows[k]["saleno"].ToString();
                                drSon["数量"] = list.Rows[k]["price"].ToString();
                                drSon["单价"] = !string.IsNullOrEmpty(list.Rows[k]["shipment"].ToString()) ? list.Rows[k]["shipment"].ToString() : "-";
                                double hjje = 0;
                                if (!string.IsNullOrEmpty(list.Rows[k]["totalamount"].ToString()))
                                {
                                    hjje = Convert.ToDouble(list.Rows[k]["totalamount"].ToString());
                                }
                                else
                                {
                                    hjje = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                                }
                                drSon["金额"] = hjje.ToString();
                                dtNew.Rows.Add(drSon);
                                t = t + 2;
                            }
                        }
                        #endregion
                        double qkUSD = 0,
                               skUSD = 0,
                               qkCNY = 0,
                               skCNY = 0;
                        //根据币种判断，进行计算。
                        if (newdtTable.Rows[i]["currency"].ToString() == "美元（USD）")
                        {
                            qkUSD = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skUSD = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkZe += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeUSD += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        else if (newdtTable.Rows[i]["currency"].ToString() == "人民币（CNY）")
                        {
                            qkCNY = Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) - Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString());
                            skCNY = !string.IsNullOrEmpty(newdtTable.Rows[i]["arrearsq"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["arrearsq"].ToString()) : 0;
                            HkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                            KHkzeCNY += !string.IsNullOrEmpty(newdtTable.Rows[i]["amount"].ToString()) ? Convert.ToDouble(newdtTable.Rows[i]["amount"].ToString()) : 0;
                        }
                        #region 计算总额
                        khzsk += skUSD;
                        khzskCNY += skCNY;
                        Zsk += skUSD;
                        ZskCNY += skCNY;
                        SumJe += qkUSD;
                        SumJeCNY += qkCNY;
                        rows = t;
                        #endregion
                    }
                    #region 单个客户总计赋值

                    DataRow drHj1 = dtNew.NewRow();
                    if (disTable == "内销")
                    {
                        drHj1["单价"] = "总计";
                        drHj1["合计金额"] = KHkzeCNY.ToString("f2");
                        drHj1["已收款"] = khzskCNY.ToString("f2").Replace("-", "");
                        drHj1["总欠款金额"] = khZqkCNY.ToString() == "0" ? "-" : khZqkCNY.ToString("f2");
                        drHj1["未逾期金额"] = khwyqCNY.ToString() == "0" ? "-" : khwyqCNY.ToString("f2");
                        drHj1["逾期金额"] = KhYqCNY.ToString() == "0" ? "-" : KhYqCNY.ToString("f2");
                        drHj1["币别"] = "CNY";
                    }
                    else if (disTable == "出口")
                    {
                        drHj1["单价"] = "总计";
                        drHj1["合计金额"] = KHkzeUSD.ToString("f2");
                        drHj1["已收款"] = khzsk.ToString("f2").Replace("-", "");
                        drHj1["总欠款金额"] = khZqkUSD.ToString() == "0" ? "-" : khZqkUSD.ToString("f2");
                        drHj1["未逾期金额"] = KhWyqUSD.ToString() == "0" ? "-" : KhWyqUSD.ToString("f2");
                        drHj1["逾期金额"] = KhyqUSD.ToString() == "0" ? "-" : KhyqUSD.ToString("f2");
                        drHj1["币别"] = "USD";
                    }
                    dtNew.Rows.Add(drHj1);
                    #endregion
                }
                #region 所有客户加起来的总计金额赋值

                DataRow drHj = dtNew.NewRow();
                if (disTable == "内销")
                {
                    drHj["单价"] = "总计";
                    drHj["合计金额"] = HkzeCNY.ToString("f2");
                    drHj["已收款"] = ZskCNY.ToString("f2").Replace("-", "");
                    drHj["总欠款金额"] = SumJeCNY.ToString() == "0" ? "-" : SumJeCNY.ToString("f2");
                    drHj["币别"] = "CNY";
                }
                else if (disTable == "出口")
                {
                    drHj["单价"] = "总计";
                    drHj["合计金额"] = HkZe.ToString("f2");
                    drHj["已收款"] = Zsk.ToString("f2").Replace("-", "");
                    drHj["总欠款金额"] = SumJe.ToString() == "0" ? "-" : SumJe.ToString("f2");
                    drHj["币别"] = "USD";
                }
                dtNew.Rows.Add(drHj);
                #endregion
            }
            #endregion
            FileInfo fi = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\应收账款.xls");
            downFileNewPath = @"~\Resource\Document\hr\" + name + ".xls";
            fileNewPath = AppDomain.CurrentDomain.BaseDirectory + @"Resource\Document\hr\" + name + ".xls";
            fi.CopyTo(fileNewPath, true);
            di.Add(new int[] { 1, 0 }, dtNew);
            DeriveExcel.DataToExcel(fileNewPath, null, di);
            List<string> attachment = new List<string>();
            attachment.Add(AppDomain.CurrentDomain.BaseDirectory + downFileNewPath.Replace("~", ""));
            return attachment;
        }

        #endregion


        public ActionResult advanceFive(string str)
        {
            weeklyReceivableGN("");
            weeklyReceivableGW("");
            return Content(new JsonMessage { Success = true, Code = "1", Message = "发送成功！" }.ToString());
        }

        /// <summary>
        /// 每周提醒国内
        /// </summary>
        public void weeklyReceivableGN(string str)
        {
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
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";

            StringBuilder se = new StringBuilder();
            string time = DateTime.Now.Date.ToShortDateString();
            se.Append("<table style=\"" + gridtableStyle + "\">");
            se.Append("<tr><td colspan='15' style='font-size:11px' ><h3>Hi Team,</br>下面是应收账款情况表！</br>此邮件为系统自动发送邮件，请勿回复！</br></h3></td></tr>");
            se.Append("<th style='" + thStyle + "'>客户简称<br/>Customer Abbreviation</th>");
            se.Append("<th style='" + thStyle + "'>客户名称<br/>Customer Name</th>");
            se.Append("<th style='" + thStyle + "'>币种<br/>currency</th>");
            se.Append("<th style='" + thStyle + "'>总欠款金额<br/>Total arrears</th>");
            se.Append("<th style='" + thStyle + "'>未逾期金额<br/>Amount overdue</th>");
            se.Append("<th style='" + thStyle + "'>逾期金额<br/>Overdue amount</th>");
            se.Append("<th style='" + thStyle + "'>逾期比例<br/>Overdue ratio</th>");
            se.Append("</tr>");
            StringBuilder branch = new StringBuilder();
            branch.Append(@"select distinct currency from OA_Arrearstime");
            //DataTable bhTable = DataFactory.Database().FindTableBySql(branch.ToString());

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from (select KName,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}'and d.OrdType ='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), "人民币（CNY）", "内销");
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                double zjQk = 0,
                       zjYq = 0,
                       zjWyq = 0;
                for (int i = 0; i < list.Rows.Count; i++)
                {
                    string s = "0";
                    if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                    {
                        s = Math.Round(Convert.ToDouble(list.Rows[i]["yq"].ToString()) / Convert.ToDouble(list.Rows[i]["zqk"].ToString()), 2) * 100 + "%";
                    }
                    se.Append("<tr>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["kname"].ToString() + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["customername"].ToString() + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["currency"].ToString() + "</td>");
                    if (!string.IsNullOrEmpty(list.Rows[i]["zqk"].ToString()))
                    {

                        zjQk += Convert.ToDouble(list.Rows[i]["zqk"].ToString());
                        double zqk = Convert.ToDouble(list.Rows[i]["zqk"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + zqk.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    if (!string.IsNullOrEmpty(list.Rows[i]["wyq"].ToString()))
                    {
                        zjWyq += Convert.ToDouble(list.Rows[i]["wyq"].ToString());
                        double wyq = Convert.ToDouble(list.Rows[i]["wyq"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + wyq.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                    {
                        double yq = Convert.ToDouble(list.Rows[i]["yq"].ToString());
                        zjYq += Convert.ToDouble(list.Rows[i]["yq"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + yq.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    se.Append("<td style='" + tdStyle + "'>" + s + "</td>");
                    se.Append("</tr>");
                }
                se.Append("<tr>");
                se.Append("<td style='" + tdStyle + "'>" + "总计" + "</td>");
                se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                se.Append("<td style='" + tdStyle + "'>" + "人民币（CNY）" + "</td>");
                if (zjQk == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjQk.ToString("#,#.##") + "</td>");
                }
                if (zjWyq == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjWyq.ToString("#,#.##") + "</td>");
                }
                if (zjYq == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjYq.ToString("#,#.##") + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                }
                se.Append("</tr>");
                se.Append("</table>");
            }
            StringBuilder dt = new StringBuilder();
            dt.AppendFormat(@"select a.id, KName,Arrears,Arrearsq,invoicenumberone,fhdate,currency,zkdate,invoicenumber,amount,CustomerName,OrdType
                        from OA_Arrearstime as a 
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where a.fstate <> '2' and OrdType ='{0}' order by currency,KName", "内销");
            DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());

            if (DataHelper.IsExistRows(dtTable))
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com","kelly.ye@herm-archer.com"}, null,null, Excelfile(dtTable, time, "内销"), "【财务部】应收账款到期提醒-国内", se.ToString());
            }
        }

        /// <summary>
        /// 每周提醒国外
        /// </summary>
        public void weeklyReceivableGW(string str)
        {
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
            string tdStyle = @"border-width: 1px;
                        padding: 8px;
                        border-style: solid;
                        border-color: #666666;
                        background-color: #ffffff;";


            StringBuilder se = new StringBuilder();
            string time = DateTime.Now.Date.ToShortDateString();
            se.Append("<table style=\"" + gridtableStyle + "\">");
            se.Append("<tr><td colspan='15' style='font-size:11px' ><h3>Hi Team,</br>下面是应收账款情况表！</br>此邮件为系统自动发送邮件，请勿回复！</br></h3></td></tr>");
            se.Append("<th style='" + thStyle + "'>客户简称<br/>Customer Abbreviation</th>");
            se.Append("<th style='" + thStyle + "'>客户名称<br/>Customer Name</th>");
            se.Append("<th style='" + thStyle + "'>币种<br/>currency</th>");
            se.Append("<th style='" + thStyle + "'>总欠款金额<br/>Total arrears</th>");
            se.Append("<th style='" + thStyle + "'>未逾期金额<br/>Amount overdue</th>");
            se.Append("<th style='" + thStyle + "'>逾期金额<br/>Overdue amount</th>");
            se.Append("<th style='" + thStyle + "'>逾期比例<br/>Overdue ratio</th>");
            se.Append("</tr>");
            StringBuilder branch = new StringBuilder();
            branch.Append(@"select distinct currency from OA_Arrearstime");
            DataTable bhTable = DataFactory.Database().FindTableBySql(branch.ToString());

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select * from (select KName,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as zqk,currency
                        from OA_Arrearstime where fstate <> '2'and currency ='{1}' group by KName,currency) as a
                        left join
                        (select KName as n,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as yq
                        from OA_Arrearstime where fstate <> '2' and ZKdate < '{0}'and currency ='{1}'
                        group by KName) as b
                        on a.KName = b.n
                        left join 
                        (select KName as t,(sum(cast(amount as decimal(18,2))) - SUM(cast(Arrearsq as decimal(18,2))) )as wyq
                        from OA_Arrearstime where fstate <> '2' and ZKdate > '{0}'and currency ='{1}'
                        group by KName) as c
                        on a.KName =c.t
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where currency ='{1}'and d.OrdType ='{2}'", Convert.ToDateTime(time).ToString("yyyy-MM-dd"), "美元（USD）", "出口");
            DataTable list = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(list))
            {
                double zjQk = 0,
                       zjYq = 0,
                       zjWyq = 0;
                for (int i = 0; i < list.Rows.Count; i++)
                {

                    string s = "0";
                    if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                    {
                        s = Math.Round(Convert.ToDouble(list.Rows[i]["yq"].ToString()) / Convert.ToDouble(list.Rows[i]["zqk"].ToString()), 2) * 100 + "%";
                    }
                    se.Append("<tr>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["kname"].ToString() + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["customername"].ToString() + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + list.Rows[i]["currency"].ToString() + "</td>");
                    if (!string.IsNullOrEmpty(list.Rows[i]["zqk"].ToString()))
                    {

                        zjQk += Convert.ToDouble(list.Rows[i]["zqk"].ToString());
                        double zqk = Convert.ToDouble(list.Rows[i]["zqk"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + zqk.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    if (!string.IsNullOrEmpty(list.Rows[i]["wyq"].ToString()))
                    {
                        zjWyq += Convert.ToDouble(list.Rows[i]["wyq"].ToString());
                        double wyq = Convert.ToDouble(list.Rows[i]["wyq"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + wyq.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    if (!string.IsNullOrEmpty(list.Rows[i]["yq"].ToString()))
                    {
                        double yq = Convert.ToDouble(list.Rows[i]["yq"].ToString());
                        zjYq += Convert.ToDouble(list.Rows[i]["yq"].ToString());
                        se.Append("<td style='" + tdStyle + "'>" + yq.ToString("#,#.##") + "</td>");
                    }
                    else
                    {
                        se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    }
                    se.Append("<td style='" + tdStyle + "'>" + s + "</td>");
                    se.Append("</tr>");
                }
                se.Append("<tr>");
                se.Append("<td style='" + tdStyle + "'>" + "总计" + "</td>");
                se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                se.Append("<td style='" + tdStyle + "'>" + "美元（USD）" + "</td>");
                if (zjQk == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjQk.ToString("#,#.##") + "</td>");
                }
                if (zjWyq == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjWyq.ToString("#,#.##") + "</td>");
                }
                if (zjYq == 0)
                {
                    se.Append("<td style='" + tdStyle + "'>" + "-" + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                }
                else
                {
                    se.Append("<td style='" + tdStyle + "'>" + zjYq.ToString("#,#.##") + "</td>");
                    se.Append("<td style='" + tdStyle + "'>" + "" + "</td>");
                }
                se.Append("</tr>");
                se.Append("</table>");
            }
            StringBuilder dt = new StringBuilder();
            dt.AppendFormat(@"select a.id, KName,Arrears,Arrearsq,invoicenumberone,fhdate,currency,zkdate,invoicenumber,amount,CustomerName,OrdType
                        from OA_Arrearstime as a 
                        left join 
						(select CustomerShortName,CustomerName,OrdType from [10.2.50.27].MYOA.dbo.C_CRM_Customer) as d
						on d.CustomerShortName = a.KName where a.fstate <> '2' and OrdType ='{0}' order by currency,KName", "出口");
            DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());

            if (DataHelper.IsExistRows(dtTable))
            {
                HAWebMvc.Util.EmailUtil.SendSmtpEmailThread(new List<string> { "lingxian.shen@herm-archer.com", "kelly.ye@herm-archer.com" }, null, null, Excelfile(dtTable, time, "出口"), "【财务部】应收账款到期提醒-国外", se.ToString());
            }
        }
    }
}