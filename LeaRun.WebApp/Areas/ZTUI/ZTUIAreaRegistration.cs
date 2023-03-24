using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.ZTUI
{
    public class ZTUIAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ZTUI";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ZTUI_default",
                "ZTUI/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
