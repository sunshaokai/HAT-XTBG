using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp._01_Extension
{
    /// <summary>
    /// 过滤器
    /// </summary>
    public class StorageLoginAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            //判断是否登陆或者登陆还是否有效
            if (!ManageProvider.Provider.IsOverdue())
            {
                //获取用户当前请求地址
                string url = filterContext.HttpContext.Request.Url.PathAndQuery;
                //请求地址作为参数跳转到登陆界面
                url = "/Login/ReLoginIndex?returnUrl="+HttpUtility.UrlEncode(url);
                filterContext.HttpContext.Response.Redirect(url);
            }
        }
    }
}