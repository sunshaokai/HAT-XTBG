using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace LeaRun.WebApp
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            // 忽略对 WebForms 路径的路由
            routes.IgnoreRoute("{resource}.aspx/{*pathInfo}");
            routes.IgnoreRoute("{resource}.asmx/{*pathInfo}");

            routes.IgnoreRoute("Draw/{*pathInfo}");//webcad

            routes.MapRoute(
                "Default",                                                                      //路由名称
                "{controller}/{action}/{id}",                                                   //带有参数的 URL
                new { controller = "Login", action = "DLLoginIndex", id = UrlParameter.Optional }       //参数默认值
            );
            //routes.MapRoute(
            //      "Default",                                                                      //路由名称
            //      "{controller}/{action}/{id}",                                                   //带有参数的 URL
            //      new { controller = "CompanyWeb", action = "Index", id = UrlParameter.Optional }       //参数默认值
            //  );
        }
    }
}