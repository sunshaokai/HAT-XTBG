using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.dorm
{
    public class dormAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "dorm";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "dorm_default",
                "dorm/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
