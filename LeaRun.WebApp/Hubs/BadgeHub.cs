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
    [HubName("badgeHub")]
    public class BadgeHub : Hub
    {
        static BadgeHub()
        {
            MessagePusherBadge.Init();
        }

        public override Task OnConnected()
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
            if (ManageProvider.Provider.Current() != null)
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
            MessagePusherBadge.SetAlert(MyPKs);
        }

    }

    public class WF_EmpWorks
    {
        public string WorkID { get; set; }
        public string IsRead { get; set; }
        public string Starter { get; set; }
        public string StarterName { get; set; }
        public string WFState { get; set; }
        public string DeptName { get; set; }
        public string FK_Node { get; set; }
        public string FK_Emp { get; set; }
        public string Title { get; set; }
        public string TodoEmps { get; set; }
    }

    public static class MessagePusherBadge
    {


        private static System.Timers.Timer _timer = new System.Timers.Timer(5000);

        private static IHubConnectionContext _clients = GlobalHost.ConnectionManager.GetHubContext<BadgeHub>().Clients;
        private static IHubContext _HubContext = GlobalHost.ConnectionManager.GetHubContext<BadgeHub>();


        private static List<WF_EmpWorks> _message_lists;


        public static void Init()
        {



            _timer.Elapsed += (sender, e) => Broadcast();

            _timer.Start();
        }



        public static void Broadcast()
        {
            _message_lists = DataFactory.Database().FindListBySql<WF_EmpWorks>("SELECT * FROM WF_EmpWorks WHERE (  WFState=8 OR WFState=2  OR WFState=11 OR WFState=6 OR WFState=5 OR WFState=9) AND TaskSta!=1  ORDER BY ADT DESC ");
         
            IEnumerable<IGrouping<string, WF_EmpWorks>> query = _message_lists.GroupBy(x => x.FK_Emp);
            foreach (IGrouping<string, WF_EmpWorks> info in query)
            {
                List<WF_EmpWorks> sl = info.ToList<WF_EmpWorks>();

                _clients.Group(info.Key).showMessage(sl.Count);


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