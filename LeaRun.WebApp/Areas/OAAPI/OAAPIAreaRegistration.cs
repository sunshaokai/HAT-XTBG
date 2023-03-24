using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OAAPI
{
    public class OAAPIAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "OAAPI";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "OAAPI_default",
                "OAAPI/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
