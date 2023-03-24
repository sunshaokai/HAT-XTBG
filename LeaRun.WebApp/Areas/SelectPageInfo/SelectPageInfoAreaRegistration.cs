using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.SelectPageInfo
{
    public class SelectPageInfoAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "SelectPageInfo";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "SelectPageInfo_default",
                "SelectPageInfo/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
