using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.EM
{
    public class EMAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "EM";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
           
            context.MapRoute(
                this.AreaName + "_default",
                this.AreaName + "/{controller}/{action}/{id}",
               new { action = "Index", id = UrlParameter.Optional }
           );
        }
    }
}
