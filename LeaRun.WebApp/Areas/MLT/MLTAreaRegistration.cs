using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.MLT
{
    public class MLTAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "MLT";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "MLT_default",
                "MLT/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
