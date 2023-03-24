using LeaRun.Business;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FileModule.Controllers
{
    public class BMController : Controller
    {
        //
        // GET: /FileModule/BM/

        public ActionResult BM_Index()
        {
            return View();
        }








        /// <summary>
        /// 设备上岗资格查询
        /// </summary>
        /// <param name="num"></param>
        /// <param name="coun"></param>
        /// <param name="Name"></param>
        /// <param name="JB"></param>
        /// <returns></returns>
        public ActionResult SGZGCX(string num, string sbmc)
        {
            StringBuilder html = new StringBuilder();
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(sbmc))
            {
                sqlWhere += " and fullname ='" + sbmc + "'";
            }
            //行人员信息
            Base_UserBll bubll = new Base_UserBll();
            DataTable lists = bubll.GetAllSubordinateByLeaderId("34AB9ECC-BC8E-49DB-A812-AFB93E3D6B70");//吴天笑的UserId
            string sql_正在报名 = "select * from 机加工报名表";
            DataTable  dt_报名 = DataFactory.Database().FindTableBySql(sql_正在报名.ToString());

            for (int j = 0; j < lists.Rows.Count; j++)
            {
                DataRow dr = lists.Rows[j];
                string code = dr["code"].ToString();
                string name = dr["realname"].ToString();
                if (lists.Rows[j]["ys"].ToString() == "1")
                {
                    html.Append(@"<tr><td height='20'  class='qkb' style='height:20.0pt;width:120px;background-color:#ffe676;' align='center'>" + lists.Rows[j]["realname"].ToString() + @"</td>");
                }
                else
                {
                    html.Append(@"<tr><td height='20'  class='qkb' style='height:20.0pt;width:120px;background-color:pink;' align='center'>" + lists.Rows[j]["realname"].ToString() + @"</td>");
                }



                string sqlText = @"select * from FileModule_Exce where code='" + lists.Rows[j]["code"].ToString() + @"'";
                DataTable li = DataFactory.Database().FindTableBySql(sqlText.ToString());
                //列设备信息
                string sql = string.Format(@" select FullName,CreateUserName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}'  and fullname <>'ALL' {1} order by sortcode asc", num, sqlWhere);
                DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
                if (DataHelper.IsExistRows(list))
                {
                    for (int i = 0; i < list.Rows.Count; i++)
                    {
                        int m = 0;
                        string sbbh = list.Rows[i]["CreateUserName"].ToString();
                        string sbname = list.Rows[i]["fullname"].ToString();

                        ////正在报名的加颜色

                        DataRow[] dr1 = dt_报名.Select(string.Format("工号='{0}' and  createusername='{1}'  ", code, sbbh));
                        if (dr1.Length>0)
                        {
                          
                            html.Append(@"<td height='20' class='qkb' style='height:20.0pt;background-color:lightblue;color:white;' align='center'><label class='labelclick' id='" + code + "_" + sbname + "_" + name + "_" + sbbh + "'>√<label></td>");
                            continue;
                        }
                        if (DataHelper.IsExistRows(li))

                        {
                            string CZSB = li.Rows[0]["CZSB"].ToString();
                            string[] czsbLi = CZSB.Split(',');

                            for (int k = 0; k < czsbLi.Length; k++)
                            {
                                if (sbbh == czsbLi[k] || sbname == czsbLi[k])
                                {
                                    m++;
                                    html.Append(@"<td height='20' class='qkb' style='height:20.0pt;background-color:green;color:white;' align='center'>√</td>");
                                    break;
                                }
                                else
                                {
                                    //html.Append(@"<td height='20' cla ss='qkb' style='height:20.0pt;background-color:green;color:white;' align='center' onclick='clickIt('"+ sbbh + "','"+ sbname + "');'></td>");
                                    //break;
                                }
                            }
                        }
                        if (m == 0)
                        {
                            html.Append(@"<td height='20' class='qkb' style='height:20.0pt' align='center'><input type='checkbox' value='" + code + "_"+ sbname  +"_" + name + "_" + sbbh + "' /></td>");
                        }
                    }

                }
                html.Append(@"</tr>");
            }

            return Json(new { Success = true, Code = "1", Message = html.ToString(), dts = lists.Rows.Count });
        }


        public ActionResult ChangeState(string code, string fullname,string name,string sbbh)
        {
            //修改的内容

            try
            {

                bool math = false;
                StringBuilder sb = new StringBuilder();
                string treid = CommonHelper.GetGuid;
                int suntre = 0;
                string sql_正在报名 =string.Format("select * from 机加工报名表  where 工号='{0}' and CreateUserName='{1}' ", code, sbbh) ;
                DataTable dt_报名 = DataFactory.Database().FindTableBySql(sql_正在报名.ToString());
                if (dt_报名.Rows.Count>0)
                {
                     sb = new StringBuilder();

                    sb.AppendFormat(@"delete  from 机加工报名表  where  工号='{0}' and CreateUserName='{1}'  ",
                                     code, sbbh);

                    suntre = DataFactory.Database().ExecuteBySql(sb);
                    math = false;
                }
                else
                {

                    sb.AppendFormat(@"insert into 机加工报名表 (编号,姓名,工号,FullName,CreateUserName,备注,提交时间) 
                              values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')",
                                      System.Guid.NewGuid(), name, code, fullname, sbbh, null, DateTime.Now.ToString());


                    suntre = DataFactory.Database().ExecuteBySql(sb);
                    math = true;
                }



                int rows = suntre;
                if (rows >0)
                {

                }
                else
                {
                    throw new Exception("失败");
                }

                return Json(new { Success = true, Code = rows, Message = "新增成功" ,Math=math});


            }
            catch (Exception ex)
            {

                return Json(new { Success = true, Code = "-1", Message = ex.Message });
            }
        }
















        public ActionResult BinDingItemsJsonTo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7'");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }
        public ActionResult BinDingItemsJsonToo(string Name)
        {
            string sql = string.Format(" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785'");
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            return Content(list.ToJson());
        }






        public ActionResult SBMC(string num, string sbmc)
        {
            string htmls = "";
            string sqlWhere = "";
            if (!string.IsNullOrEmpty(sbmc))
            {
                sqlWhere += " and fullname ='" + sbmc + "'";
            }
            string sql = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' {1} order by SortCode asc", num, sqlWhere);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());

            string colsIndex = null;
            for (int i = 0; i < list.Rows.Count; i++)
            {
                if (list.Rows[i]["FullName"].ToString() == "ALL")
                {
                    htmls += " <td   height='20' class='xl66' style = 'display: none'>" + list.Rows[i]["FullName"].ToString() + "</td>";
                    colsIndex = "None";
                }
                else
                {
                    htmls += " <td   height='20' class='xl66' style='height:30.0pt'>" + list.Rows[i]["FullName"].ToString() + "</td>";
                }
            }
            int Nums = list.Rows.Count;
            if (DataHelper.IsExistRows(list))
            {
                if (string.IsNullOrEmpty(colsIndex))
                {
                    htmls += " <td   height='20' class='xl66' style = 'display: none'></td>";
                    Nums++;
                }
            }
            return Content(new JsonMessage { Success = true, Code = Nums.ToString(), Message = htmls }.ToString());
        }
        public ActionResult SBCZKC(string num, int coun, string Name, string JB)
        {
            //列
            string sql = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785' and Remark ='{0}'  order by SortCode", num);
            DataTable list = DataFactory.Database().FindTableBySql(sql.ToString());
            //行
            string sqls = string.Format(@" select FullName from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='{0}' order by SortCode", num);
            DataTable lists = DataFactory.Database().FindTableBySql(sqls.ToString());

            Dictionary<string, string> deBar = new Dictionary<string, string>();
            string SHMl = "";

            for (int i = 0; i < list.Rows.Count; i++)
            {

                SHMl += "<tr><td height='20'  class='qkb' style='height:30.0pt' align='center'>" + list.Rows[i]["FullName"].ToString() + "</td>";

                string tempValue = "";
                for (int j = 0; j < lists.Rows.Count; j++)
                {
                    string sqlstr = "";
                    if (JB != "")
                    {

                        sqlstr = "and opit='" + JB + "'";
                    }
                    string str = string.Format(@" 	SELECT p_pskc=(select p_pskc from FileModule_pxjhTo where id=a.mainid) FROM FileModule_pxjhToo a WHERE mainid in 
	(	select id FROM FileModule_pxjhTo WHERE p_pskc in (
	select abstracts from FileModule_file where groups='{4}' and task1='{2}' and task2='{1}' {3}))
	 AND B_SXRY='{0}' and cast(c_fs as decimal)=100", Name, list.Rows[i]["FullName"].ToString(), lists.Rows[j]["FullName"].ToString(), sqlstr, num);
                    DataTable li = DataFactory.Database().FindTableBySql(str.ToString());

                    if (lists.Rows[j]["FullName"].ToString() == "ALL")
                    {
                        tempValue = li.Rows.Count > 0 && li.Rows[0]["p_pskc"] != DBNull.Value ? li.Rows[0]["p_pskc"].ToString() : "";//保存ALL资料编号

                    }
                    else
                    {
                        string mmsQL = @"select task1,task2 from FileModule_file where task1='ALL' AND TASK2='" + list.Rows[i]["FullName"].ToString() + "'";
                        DataTable mmDt = DataFactory.Database().FindTableBySql(mmsQL);
                        if (DataHelper.IsExistRows(mmDt))
                        {

                            //}
                            //if (list.Rows[i]["FullName"].ToString() == "人员PPE及6S要求" || list.Rows[i]["FullName"].ToString() == "产能和效率的核定" || list.Rows[i]["FullName"].ToString() == "过程件定义及其处理" || list.Rows[i]["FullName"].ToString() == "计件方法及工单确认")
                            //{
                            tempValue = "{0}";
                            SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + tempValue + "</span></td>";
                        }
                        else if (list.Rows[i]["FullName"].ToString() == "刀具及工装夹具的使用")
                        {
                            if (lists.Rows[j]["FullName"].ToString() == "清洗" || lists.Rows[j]["FullName"].ToString() == "包装")
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>不适用</span></td>";
                                }
                            }
                            else
                            {
                                if (li.Rows.Count > 0)
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["p_pskc"].ToString() + "</span></td>";
                                }
                                else
                                {
                                    SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                                }
                            }
                        }
                        else
                        {
                            if (li.Rows.Count > 0)
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'>" + li.Rows[0]["p_pskc"].ToString() + "</span></td>";
                            }
                            else
                            {
                                SHMl += "<td height='20' class='qkb' style='height:30.0pt' align='center'><span class='mz" + j + "" + i + "'></span></td>";
                            }
                        }
                    }

                    SHMl = SHMl.Replace("{0}", tempValue);//平铺
                }

                SHMl += "</tr>";


                if (i == list.Rows.Count - 1)
                {
                    string Tml = "";
                    string hhml = "";
                    string tsql = string.Format(@"  select FullName,isnull((select state from FileModule_sxpx where task1=FullName and name='{0}' ),'否') state from Base_DataDictionaryDetail where  DataDictionaryId='716adbe7-f765-4a30-bd65-655ff49e7fd7' and Remark ='" + num + "' order by SortCode", Name);
                    DataTable dt = DataFactory.Database().FindTableBySql(tsql.ToString());
                    SHMl += "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:yellow' align='center'><span style='color:blue'>学习结论</span></td>";
                    Tml = "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:#77FFCC' align='center'><span style='color:blue'>邮件操作</span></td>";
                    hhml = "<tr><td height='20' class='qkb'  style=' height:30.0pt;background-color:#FFB3FF' align='center'><span style='color:blue'>设备上岗资格</span></td>";

                    if (dt.Rows.Count > 0)
                    {
                        int footCols = dt.Select("FullName = 'ALL'").Length != 0 ? dt.Rows.Count - 1 : dt.Rows.Count;
                        for (int f = 0; f < footCols; f++)
                        {
                            SHMl += " <td height='20' class='qkb'style='background-color:yellow' align='center' ><span style='color:blue'>" + dt.Rows[f]["state"].ToString() + "</span></td>";
                            Tml += "<td height='20' class='qkb'style='background-color:#77FFCC' align='center' ><button onclick='Showt(\" " + dt.Rows[f]["FullName"].ToString() + "\")' ><span style='color:blue'>发送</span></button> </td>";

                            //是否满足设备上岗资格
                            string mm设备上岗资格 = "满足";
                            if (dt.Rows[f]["state"].ToString() == "否")
                            {
                                mm设备上岗资格 = "不满足";
                            }
                            else
                            {
                                string mmSQL_资料学习情况 = @"select * from ( " +
     "select FullName from Base_DataDictionaryDetail where Remark = '" + num + "' AND DataDictionaryId='1aeac6ab-3995-447e-93f2-aed14a247785') t " +
     "left join (select distinct task2,abstracts from FileModule_file t " +
     "inner join FileModule_pxjhTo c on p_pskc = t.abstracts " +
     "inner join FileModule_pxjhToo cc on cc.mainid = c.id " +
     "where B_SXRY = '" + Name + "' and groups = '" + num + "' and task1 in( '" + dt.Rows[f]["FullName"].ToString() + "','ALL') and cast(C_FS as decimal)=100) tt on tt.task2 = t.FullName";
                                DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL_资料学习情况);

                                foreach (DataRow mmDR in mmDT.Rows)
                                {
                                    if (mmDR["task2"] == DBNull.Value)
                                    {
                                        if (mmDR["FullName"].ToString() == "刀具及工装夹具的使用")
                                        {
                                            if (dt.Rows[f]["FullName"].ToString() == "清洗" || dt.Rows[f]["FullName"].ToString() == "包装")
                                            {
                                                continue;
                                            }
                                        }
                                        mm设备上岗资格 = "不满足";
                                        break;
                                    }
                                }
                            }
                            hhml += "<td height='20' class='qkb'style='background-color:#FFB3FF' align='center' ><span style='color:blue' id='cs" + f + "'>" + mm设备上岗资格 + "</span></td>";
                        }
                        Tml += "</tr>";
                        hhml += "</tr>";
                    }
                    SHMl += "</tr>" + hhml + Tml;

                }
            }
            return Json(new { Success = true, Code = list.Rows.Count.ToString(), Message = SHMl, dts = lists.Rows.Count });
            //return Content(new JsonMessage { Success = true, Code = list.Rows.Count.ToString(), Message = SHMl }.ToString());
        }










    }
}
