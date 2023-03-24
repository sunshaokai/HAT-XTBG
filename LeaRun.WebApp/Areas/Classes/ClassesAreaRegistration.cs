using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.Classes
{
    public class ClassesAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Classes";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Classes_default",
                "Classes/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
