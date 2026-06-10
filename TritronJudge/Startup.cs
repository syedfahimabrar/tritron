using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TritronJudge.Startup))]
namespace TritronJudge
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            app.MapSignalR();
            Microsoft.AspNet.SignalR.StockTicker.Startup.ConfigureSignalR(app);
        }
    }
}
