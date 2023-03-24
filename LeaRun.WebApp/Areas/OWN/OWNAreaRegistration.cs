using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OWN
{
    public class OWNAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "OWN";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "OWN_default",
                "OWN/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
