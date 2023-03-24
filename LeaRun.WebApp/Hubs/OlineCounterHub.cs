using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System.Threading.Tasks;
using LeaRun.Utilities;

namespace LeaRun.WebApp.Hubs
{
    [HubName("onlineCounterHub")]
    public class OnlineCounterHub : Hub
    {



        //private static int _userCount = 0;
        private static List<UserData> UserData = new List<UserData>(0);
        public override Task OnConnected()
        {

           
            var query = from u in UserData
                        where u.id == Context.ConnectionId
                        select u;

            if (query.Count() == 0)
            {   
                UserData.Add(new UserData { id = Context.ConnectionId, code = ManageProvider.Provider.Current().Code });
            }

            //var context = GlobalHost.ConnectionManager.GetHubContext<OnlineCounterHub>();

            Clients.All.online(UserData.Count());

            return base.OnConnected();

        }

        public override Task OnReconnected()
        {

            var query = from u in UserData
                        where u.id == Context.ConnectionId
                        select u;

            if (query.Count() == 0)
            {
                UserData.Add(new UserData { id = Context.ConnectionId, code = ManageProvider.Provider.Current().Code });
            }

            //var context = GlobalHost.ConnectionManager.GetHubContext<OnlineCounterHub>();

            Clients.All.online(UserData.Count());

            return base.OnReconnected();

        }

        public override Task OnDisconnected()
        {

            var item = UserData.FirstOrDefault(x => x.id == Context.ConnectionId);
            if (item != null)
            {
                UserData.Remove(item);//刪除                
                Clients.All.online(UserData.Count()); 
            }

            //var context = GlobalHost.ConnectionManager.GetHubContext<OnlineCounterHub>();

            

            return base.OnDisconnected();

        }
    }
    public class UserData
    {
        public string id { get; set; }
        public string code { get; set; }
        public string photo { get; set; }
        public string name { get; set; }
        public string ip { get; set; }

        public string url { get; set; }

        public string browser { get; set; }
    }
}