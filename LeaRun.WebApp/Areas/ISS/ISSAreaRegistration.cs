using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.ISS
{
    public class ISSAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "ISS";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "ISS_default",
                "ISS/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
