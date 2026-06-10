using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace TritronJudge
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
                "CreateProblemByContest",
                "Problem/CreateProblemByContest/{contestId}",
                new {Controller = "Problem",Action = "CreateProblemByContest" }
                );
            routes.MapRoute(
                "Details",
                "Judge/Details/{UserName}",
                new {Controller = "Judge",Action = "Details"}
                );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
