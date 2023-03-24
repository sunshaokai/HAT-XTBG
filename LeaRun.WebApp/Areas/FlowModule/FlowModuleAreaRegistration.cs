using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FlowModule
{
    public class FlowModuleAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "FlowModule";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "FlowModule_default",
                "FlowModule/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
