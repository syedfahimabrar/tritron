using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNet.SignalR;
using Model;

namespace TritronJudge.HUB
{
    public class DataTableHub : Hub
    {
        private AppContext context;

        public DataTableHub(AppContext context)
        {
            this.context = context;
        }
        public void Hello()
        {
            Clients.All.hello();
        }

        public static void BroadcastData(Standing standing)
        {
            IHubContext context = GlobalHost.ConnectionManager.GetHubContext<DataTableHub>();
            context.Clients.All.updatedata(standing);
        }

        public void Send(string Name, string Message)
        {
            Clients.All.addNewMessageToPage(Name, Message);
        }
        
    }
}