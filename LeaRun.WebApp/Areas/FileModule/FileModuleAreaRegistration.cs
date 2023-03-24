using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.FileModule
{
    public class FileModuleAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "FileModule";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "FileModule_default",
                "FileModule/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
