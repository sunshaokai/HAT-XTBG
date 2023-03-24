using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.PMC
{
    public class PMCAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "PMC";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "PMC_default",
                "PMC/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
