using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using LeaRun.Utilities;
using LeaRun.Repository;
using LeaRun.Entity;
using System.Text;

namespace LeaRun.WebApp.Hubs
{
    [HubName("messagesHub")]
    //[LoginAuthorize]
    public class MessagesHub : Hub
    {

        static MessagesHub()
        {

            MessagePusher.Init();

        }
        
        public  override Task OnConnected()
        {
            if (ManageProvider.Provider.Current() != null)
            {
                Groups.Add(Context.ConnectionId, ManageProvider.Provider.Current().Account);
            }
            
            return base.OnConnected();
        }

        /// 

        /// 重新连接
        /// 

        /// 
        public override Task OnReconnected()
        {
            if (ManageProvider.Provider.Current()!=null)
            {
                Groups.Add(Context.ConnectionId, ManageProvider.Provider.Current().Account);
            }
            
            return base.OnReconnected();
        }

        /// 

        /// 断开连接
        /// 

        /// 
        /// 
        public override Task OnDisconnected()
        {
            if (ManageProvider.Provider.Current() != null)
            {
                Groups.Remove(Context.ConnectionId, ManageProvider.Provider.Current().Account);
            }
            
            return base.OnDisconnected();
        }

        [HubMethodName("isReceived")]
        public void IsReceived(string MyPKs)
        {
            MessagePusher.SetAlert( MyPKs);
        }

    }



    public static class MessagePusher
    {

        
        private static System.Timers.Timer _timer = new System.Timers.Timer(30000);

        private static IHubConnectionContext _clients = GlobalHost.ConnectionManager.GetHubContext<MessagesHub>().Clients;
        private static IHubContext _HubContext = GlobalHost.ConnectionManager.GetHubContext<MessagesHub>();

        
        private static List<Sys_SMS> _message_lists;


        public static void Init()
        {
            
                

            _timer.Elapsed += (sender, e) =>Broadcast();

            _timer.Start();
        }



        public static void Broadcast()
        {
            _message_lists = DataFactory.Database().FindListBySql<Sys_SMS>("select * from Sys_SMS where isread=0 and isalert=0");
            IEnumerable<IGrouping<string, Sys_SMS>> query = _message_lists.GroupBy(x => x.SendTo);
            foreach (IGrouping<string, Sys_SMS> info in query)
            {
                List<Sys_SMS> sl = info.ToList<Sys_SMS>();

                _clients.Group(info.Key).showMessage(sl);
            }
        }
        public static void SetAlert(string MyPKs)
        {
            if (string.IsNullOrEmpty(MyPKs))
            {
                return;
            }
            //string[] aa = MyPKs.Split(',');
            //string fff = "q";
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Sys_SMS set IsAlert = 1 where IsAlert = 0 and MyPK in (");
            strSql.Append(MyPKs);
            strSql.Append(")");
            DataFactory.Database().ExecuteBySql(strSql);
        }

    }
}