using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Entity.WX.Models;
using LeaRun.Entity.WX.Services.AddressBooks;
using LeaRun.Entiy;
using LeaRun.Repository;
using LeaRun.Utilities;
using NPOI.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    /// <summary>
    /// WX_UserInfo[微信用户表]控制器
    /// </summary>
    public class WX_UserInfoController : PublicController<WX_UserInfo>
    {
        WX_UserInfoBll WX_UserInfobll = new WX_UserInfoBll();
        /// <summary>
        /// 绑定表格
        /// </summary>
        /// <param name="ParameterJson">查询条件</param>
        /// <param name="Gridpage">分页条件</param>
        /// <returns></returns>
        [LoginAuthorize]
        public ActionResult GridPageListJson(string keywords, JqGridParam jqgridparam)
        {
            string strWxAccount = "20017788,20018416,20017757";
           
            messageHelp.SendNewsCP("本周菜品", "敬请查看", "1、AAAAAAAAA</br>2、AAAAAAAAA</br>3、AAAAAAAAA</br>4、AAAAAAAAA</br>5、AAAAAAAAA</br>6、AAAAAAAAA</br>7、AAAAAAAAA</br>8、AAAAAAAAA</br>", strWxAccount);
            string sql = "";
            string totalMsg = "";
            string msg = "";
            int? row = null;
            MemberInfo baseInfo = null;
            MemberInfo memberInfo = null;
            DataTable dt = null;
            MemberInfoService service = new MemberInfoService();
            try
            {
                #region 新增和编辑微信用户信息
                //                sql = @"select t.Account as b_account, t.RealName as b_name, t.Position as b_position, t.Mobile as b_mobile, t.Gender as b_gender, t.Email as b_email,w.userid, w.name, w.position, w.mobile, w.gender, w.email from base_user t
                //left join WX_UserInfo w on w.userid = t.Account
                //where t.[state] = '正式' or t.[state] = '试用期'";
                //                dt = DataFactory.Database().FindTableBySql(sql);
                //                if (dt != null)
                //                {
                //                    foreach (DataRow dr in dt.Rows)
                //                    {
                //                        //本地用户
                //                        baseInfo = new MemberInfo();
                //                        baseInfo.userid = dr["b_account"] != DBNull.Value ? dr["b_account"].ToString() : null;
                //                        baseInfo.name = dr["b_name"] != DBNull.Value ? dr["b_name"].ToString() : null;
                //                        baseInfo.position = dr["b_position"] != DBNull.Value ? dr["b_position"].ToString() : null;
                //                        baseInfo.mobile = dr["b_mobile"] != DBNull.Value ? dr["b_mobile"].ToString() : null;
                //                        string temp = dr["b_gender"] != DBNull.Value ? dr["b_gender"].ToString() : null;
                //                        if (!string.IsNullOrEmpty(temp))
                //                        {
                //                            baseInfo.gender = temp == "男" ? "1" : "2";
                //                        }
                //                        else
                //                        {
                //                            baseInfo.gender = null;
                //                        }
                //                        baseInfo.email = dr["b_email"] != DBNull.Value ? dr["b_email"].ToString() : null;

                //                        //微信用户
                //                        memberInfo = new MemberInfo();
                //                        memberInfo.userid = dr["userid"] != DBNull.Value ? dr["userid"].ToString() : null;
                //                        memberInfo.name = dr["name"] != DBNull.Value ? dr["name"].ToString() : null;
                //                        memberInfo.position = dr["position"] != DBNull.Value ? dr["position"].ToString() : null;
                //                        memberInfo.mobile = dr["mobile"] != DBNull.Value ? dr["mobile"].ToString() : null;
                //                        memberInfo.gender = dr["gender"] != DBNull.Value ? dr["gender"].ToString() : null;
                //                        memberInfo.email = dr["email"] != DBNull.Value ? dr["email"].ToString() : null;


                //                        if (string.IsNullOrEmpty(memberInfo.userid))
                //                        {
                //                            if (string.IsNullOrEmpty(memberInfo.email) && string.IsNullOrEmpty(memberInfo.mobile))
                //                            {
                //                                totalMsg += "mobile/email二者不能同时为空";
                //                                continue;
                //                            }
                //                            //新增微信用户
                //                            row = service.CreateMember(baseInfo, out msg);
                //                            if (row != null && row != 0)//企业微信API中 增删改正确执行后返回null或0；
                //                            {
                //                                totalMsg += msg + ";\r\n";
                //                            }
                //                        }
                //                        else if (!(baseInfo.name == memberInfo.name && baseInfo.position == memberInfo.position && baseInfo.mobile == memberInfo.mobile && baseInfo.gender == memberInfo.gender && baseInfo.email == memberInfo.email))
                //                        {
                //                            //修改微信用户
                //                            row = service.UpdateMember(baseInfo, out msg);
                //                            if (row != null && row != 0)
                //                            {
                //                                totalMsg += msg + ";\r\n";
                //                            }
                //                        }

                //                    }
                //                }



                //                sql = @"select t.Account as b_account, t.RealName as b_name, t.Position as b_position, t.Mobile as b_mobile, t.Gender as b_gender, t.Email as b_email,w.userid, w.name, w.position, w.mobile, w.gender, w.email from base_user t
                //right join WX_UserInfo w on w.userid = t.Account";
                //                dt = DataFactory.Database().FindTableBySql(sql);
                //                if (dt != null)
                //                {
                //                    foreach (DataRow dr in dt.Rows)
                //                    { 
                //                        if (dr["b_account"] == DBNull.Value)
                //                        {
                //                            string userid = dr["userid"].ToString();
                //                            memberInfo = new MemberInfo();
                //                            memberInfo.userid = userid;
                //                            //删除微信用户
                //                            row = service.DeleteMember(memberInfo, out msg);
                //                            if (row != null && row != 0)
                //                            {
                //                                totalMsg += msg + "\r\n";
                //                            }
                //                        }
                //                    }
                //                }
                #endregion

                WeiXinHelper.GetUserMessageList();//同步信息
                
                WeiXinHelper.GetUserCheckInDataList();
                Stopwatch watch = CommonHelper.TimerStart();
                DataTable ListData = WX_UserInfobll.GetPageList(keywords, ref jqgridparam);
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
    }
}