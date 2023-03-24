using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using LeaRun.Utilities;
using LeaRun.DataAccess;

namespace LeaRun.WebApp.Hubs
{
    [HubName("notifyHub")]
    public class NotifyHub : Hub
    {
        private static readonly string curruser = ManageProvider.Provider.Current().Account;

        /// 连接
        /// 

        /// 
        public override Task OnConnected()
        {
            Groups.Add(Context.ConnectionId, ManageProvider.Provider.Current().Account);            
            return base.OnConnected();
        }

        /// 

        /// 重新连接
        /// 

        /// 
        public override Task OnReconnected()
        {
            Groups.Add(Context.ConnectionId, ManageProvider.Provider.Current().Account);            
            return base.OnReconnected();
        }

        /// 

        /// 断开连接
        /// 

        /// 
        /// 
        public override Task OnDisconnected()
        {
            Groups.Remove(Context.ConnectionId, ManageProvider.Provider.Current().Account);
            return base.OnDisconnected();
        }
        //public void Send(string name, string message)
        //{
        //    Clients.Group(ManageProvider.Provider.Current().Account).addNewMessageToPage(ManageProvider.Provider.Current().Account, message);
        //    // Call the addNewMessageToPage method to update clients.
        //    //Clients.All.addNewMessageToPage(name, message);

        //}
        //public string Activate()
        //{
        //    return "Monitor Activated";
        //}

        string EmailDoc, EmailTitle;
        [HubMethodName("sendNotifications")]
        public string SendNotifications()
        {
            using (var connection = new SqlConnection(DbHelper.ConnectionString))
            {
                
                string query = @"SELECT  MyPK
                                          ,Sender
                                          ,SendTo
                                          ,RDT
                                          ,Mobile
                                          ,MobileSta
                                          ,MobileInfo
                                          ,Email
                                          ,EmaiSta
                                          ,EmailTitle
                                          ,EmailDoc
                                          ,SendDT
                                          ,IsRead
                                          ,IsAlert
                                          ,MsgFlag
                                          ,MsgType
                                          ,EmailSta
                                      FROM dbo.Sys_SMS WHERE 
                                      SendTo='" + curruser + "'";
                                     
                                     //SendTo='" + ManageProvider.Provider.Current().Account+"'";
                connection.Open(); //IsRead = 0 and  IsAlert = 0 and
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        command.Notification = null;
                        DataTable dt = new DataTable();
                        SqlDependency dependency = new SqlDependency(command);
                        dependency.OnChange += new OnChangeEventHandler(dependency_OnChange);
                        if (connection.State == ConnectionState.Closed)
                            connection.Open();
                        var reader = command.ExecuteReader();
                        dt.Load(reader);
                        if (dt.Rows.Count > 0)
                        {
                            EmailTitle = dt.Rows[0]["EmailTitle"].ToString();
                            EmailDoc = dt.Rows[0]["EmailDoc"].ToString();
                            
                        }
                        connection.Close();
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
           //return Clients.Group(ManageProvider.Provider.Current().Account).addNewMessageToPage(ManageProvider.Provider.Current().Account, EmailDoc);
            IHubContext context = GlobalHost.ConnectionManager.GetHubContext<NotifyHub>();
            return context.Clients.Group(curruser).addNewMessageToPage(curruser, EmailDoc);
        }


        private void dependency_OnChange(object sender, SqlNotificationEventArgs e)
        {
            if (e.Type == SqlNotificationType.Change)
            {
                //NotifyHub nHub = new NotifyHub();
                //nHub.
                    SendNotifications();
            }
        }



    }
}