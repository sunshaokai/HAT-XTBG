using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.DP
{
    public class DPAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "DP";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "DP_default",
                "DP/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
