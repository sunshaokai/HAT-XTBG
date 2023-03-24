using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using LeaRun.Repository;
using Microsoft.AspNet.SignalR;

using System.Data.Common;
using System.Text;
using System.Configuration;


namespace LeaRun.WebApp.Controllers
{
    public class CompanyWebController : Controller
    {
        public Base_ModuleBll base_modulebll = new Base_ModuleBll();
        Base_ModulePermissionBll base_modulepermissionbll = new Base_ModulePermissionBll();
        /// <summary>
        /// 公司首页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            //if (EmailTest()) { 
            return View();
            //}
            //else
            //{
            //    return null;
            //}
        }
        //public bool EmailTest()
        //{
        //   return HAWebMvc.Util.EmailUtil.SendExchangeEmail(new List<string>
        //        {
        //            "Kyle.Sun@herm-archer.com"
        //        }, null, null, "测试数据", "<table><tr><td>我是第一个</td><td>我是第二个</td></tr><tr><td>我是第三个</td><td>我是第四个</td></tr></table>");
        //}
        /// <summary>
        /// 公司简介
        /// </summary>
        /// <returns></returns>
        public ActionResult Company()
        {
            return View();
        }
        /// <summary>
        /// 新闻动态
        /// </summary>
        /// <returns></returns>
        public ActionResult News()
        {
           
            return View();
        }
        public ActionResult Test()
        {

            return View();
        }
        private List<OA_InformationPublish> GetNewsDataList(string Category)
        {
            List<OA_InformationPublish> oa_informationpublishlist = DataFactory.Database().FindListBySql<OA_InformationPublish>("select * from OA_InformationPublish where Category='" + Category+"'");
           
            return oa_informationpublishlist;
        }
   
        /// <summary>
        /// 新闻详情
        /// </summary>
        /// <returns></returns>
        public ActionResult NewsDetail()
        {
            return View();
        }
        /// <summary>
        /// 产品简介
        /// </summary>
        /// <returns></returns>
        public ActionResult Product()
        {
            return View();
        }
        /// <summary>
        /// 产品详情
        /// </summary>
        /// <returns></returns>
        public ActionResult ProductDetail()
        {
            return View();
        }
        /// <summary>
        /// 招聘信息
        /// </summary>
        /// <returns></returns>
        public ActionResult Job()
        {
            return View();
        }
        /// <summary>
        /// 招聘详情
        /// </summary>
        /// <returns></returns>
        public ActionResult JobDetail()
        {
            return View();
        }
        /// <summary>
        /// 技术参数
        /// </summary>
        /// <returns></returns>
        public ActionResult Equipment()
        {
            return View();
        }
        /// <summary>
        /// 联系我们
        /// </summary>
        /// <returns></returns>
        public ActionResult Address()
        {
            return View();
        }
        /// <summary>
        /// 给我留言
        /// </summary>
        /// <returns></returns>
        public ActionResult FaceBack()
        {
            return View();
        }

        /// <summary>
        /// 证书简介
        /// </summary>
        /// <returns></returns>
        public ActionResult CertificateDetail()
        {
            return View();
        }
        /// <summary>
        /// 企业风貌
        /// </summary>
        /// <returns></returns>
        public ActionResult Face()
        {
            return View();
        }

        /// <summary>
        /// 组织架构
        /// </summary>
        /// <returns></returns>
        public ActionResult Organizational()
        {
            return View();
        }
        /// <summary>
        /// 经营范围
        /// </summary>
        /// <returns></returns>
        public ActionResult Business()
        {
            return View();
        }

        /// <summary>
        /// 发展历程
        /// </summary>
        /// <returns></returns>
        public ActionResult DevelopmentHistory()
        {
            return View();
        }

        /// <summary>
        /// 营销网络
        /// </summary>
        /// <returns></returns>
        public ActionResult MarketingNetwork()
        {
            return View();
        }

        //public ActionResult GetLeftMenuValue(string )
        //{

        //}
    }
}
