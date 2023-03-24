using LeaRun.Business;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp
{
    /// <summary>
    /// 图档管理权限验证
    /// </summary>
    public class FileAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!this.ActionAuthorize(filterContext))
            {
                ContentResult Content = new ContentResult();
                Content.Content = "<script type='text/javascript'>top.Loading(false);alert('很抱歉！您的权限不足，访问被拒绝！');</script>";
                filterContext.Result = Content;
            }
        }
        /// <summary>
        /// 执行权限认证
        /// </summary>
        /// <returns></returns>
        private bool ActionAuthorize(AuthorizationContext filterContext)
        {
            if (ManageProvider.Provider.Current().IsSystem)
                return true;
            //var action = filterContext.RouteData.Values["Action"];//获取当前Action
            //区别Action选择不同判断方法
            PM_tdgl_filePermissionBll PM_tdgl_filePermissionBll = new PM_tdgl_filePermissionBll();
            bool Result = PM_tdgl_filePermissionBll.ActionAuthorize(filterContext.HttpContext.Request.QueryString["KeyValue"], ManageProvider.Provider.Current().UserId);
            return Result;
        }
        
    }
}