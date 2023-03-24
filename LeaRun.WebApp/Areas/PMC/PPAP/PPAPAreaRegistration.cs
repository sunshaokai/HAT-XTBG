using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.PPAP
{
    public class PPAPAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "PPAP";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "PPAP_default",
                "PPAP/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
