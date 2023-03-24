using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System.Threading.Tasks;
using LeaRun.Business;
using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Utilities;
using Newtonsoft.Json;

namespace LeaRun.WebApp.Hubs
{
    /// <summary>
    ///  这个Send方法是提供给Client调用的。其中SentMsgToPages这是个动态方法，它表示前端的回调方法。
    ///  也就是说Client调用Send方法把name跟message传回server，然后server会回调所有的连接的client的SentMsgToPages方法，
    ///  把name跟message提供到client。
    ///  
    /// 注意：
    ///     1.SentMsgToPages方法名 是自定义的 可以随意取名 但是要和前台调用的方法名一致
    ///     2.在前台调用该类中Send SendConnectionId等方法时 要特别注意  一定要首字母小写 例如： send ，sendConnectionId
    /// </summary>
    [HubName("chatHub")]
    public class ChatHub : Hub
    {
        public static List<UserData> ConnectedUsers = new List<UserData>();
        public string CurrentConnectId
        {
            get
            {
                return Context.ConnectionId;
            }
        }
        //static ChatHub()
        //{
        //    ChatPusher.Init();
        //}

        public override Task OnConnected()
        {
            try
            {
                if (ConnectedUsers.Count(x => x.code == ManageProvider.Provider.Current().Code) == 0)
                {
                    //ConnectedUsers.Add(new UserData { id = Context.ConnectionId, code = ManageProvider.Provider.Current().code, name = ManageProvider.Provider.Current().UserName, photo = ManageProvider.Provider.Current().zp });
                    ConnectedUsers.Add(new UserData { id = Context.ConnectionId, code = ManageProvider.Provider.Current().Code, name = ManageProvider.Provider.Current().UserName, photo = ManageProvider.Provider.Current().zp });
                }
                Clients.All.onlinePerson(ConnectedUsers);
                return base.OnConnected();
            }
            catch
            {
                return base.OnConnected();
            }
            

        }
        public override Task OnReconnected()
        {
            try
            {
                if (ConnectedUsers.Count(x => x.code == ManageProvider.Provider.Current().Code) == 0)
                {
                    ConnectedUsers.Add(new UserData { id = Context.ConnectionId, code = ManageProvider.Provider.Current().Code, name = ManageProvider.Provider.Current().UserName, photo = ManageProvider.Provider.Current().zp });
                }
                Clients.All.onlinePerson(ConnectedUsers);
                return base.OnReconnected();
            }
            catch
            {
                return base.OnConnected();
            }
            
        }
        public override Task OnDisconnected()
        {
            try
            {
                var item = ConnectedUsers.FirstOrDefault(x => x.id == Context.ConnectionId);
                if (item != null)
                {
                    ConnectedUsers.Remove(item);//刪除                
                    Clients.All.onlinePerson(ConnectedUsers);
                }
                return base.OnDisconnected();
            }
            catch
            {
                return base.OnDisconnected();
            }

        }

        public void Send(string sendcode, string receivecode, string message)
        {
            try
            {
                //通过receivecode得到id
                IEnumerable<UserData> user = from u in ConnectedUsers
                                             where u.code == receivecode
                                             select u;
                string code = ManageProvider.Provider.Current().Code;
                Base_ChatMessage chatMessage = new Base_ChatMessage();

                switch (sendcode)
                {
                    case "img":
                        chatMessage.imagepath = message;
                        chatMessage.type = 2;
                        break;
                    case "file":
                        string[] strArr = message.Split('|');
                        if (strArr.Length > 0)
                        {
                            chatMessage.filepath = strArr[1];
                            chatMessage.message = strArr[0];
                        }

                        chatMessage.type = 3;
                        break;
                    default:
                        chatMessage.message = message;
                        chatMessage.type = 1;
                        break;
                }

                chatMessage.Create();
                chatMessage.fromid = code;
                chatMessage.toid = receivecode;

                chatMessage.groupid = 0;

                var msg = new
                {
                    fromCode = code,            //发送人
                    receiveCode = receivecode,  //接收人
                    message = message,          //消息
                    msgType = sendcode,
                    picSrc = message,
                    fileSrc = chatMessage.filepath, //文件地址
                    fileName = chatMessage.message, //文件名
                    fromName = ManageProvider.Provider.Current().UserName,  //发送人姓名
                    fromZp = ManageProvider.Provider.Current().zp,      //发送人照片
                    datetime = chatMessage.CreateDate,
                };

                //发送消息到【所有】客户端  执行下面这句 会触发前台的 chat.client.SentMsgToPages =function(){} 的执行
                //将信息返回给发送请求的客户端
                Clients.Caller.SentMsgToPages(receivecode, 0, msg.ToJson());
                if (user.Count<UserData>() != 0)
                {
                    //将信息返回给指定的接收方客户端(Clients.Client(receiveId))
                    Clients.Client(user.First().id).SentMsgToPages(code, 1, msg.ToJson());
                    //chatMessage.isread = 1;
                }
                Repository.DataFactory.Database().Insert<Base_ChatMessage>(chatMessage);
            }
            catch
            {
                return;
            }
            
        }
 

        public  void SendConnectInfos(string code) 
        {
            try
            {
                var currentId = Context.ConnectionId;

                if (ConnectedUsers.Count(x => x.code == code) == 0)
                {
                    ConnectedUsers.Add(new UserData
                    {
                        id = currentId,
                        code = code,
                    });
                }
                else
                {
                    UserData existUser = ConnectedUsers.Find(x => x.code == code);
                    existUser.id = currentId;
                }

                var users = Utilities.JsonHelper.ListToJson<UserData>(ConnectedUsers, "users");

                //将当前客户端的连接ID只发送给当前客户端
                Clients.Caller.sendCurrentId(currentId);

                //将所有在线用户列表以json格式发送给所有客户端
                Clients.All.sendUsers(users);
            }
            catch
            {
                return;
            }

        }


        public void GetAllClients() 
        {
            Clients.Caller.GetAllClients();
        }

    }

    public static class ChatPusher
    {
        private static System.Timers.Timer _timer = new System.Timers.Timer(5000);
        private static IHubConnectionContext _clients = GlobalHost.ConnectionManager.GetHubContext<ChatHub>().Clients;
        private static IHubContext _HubContext = GlobalHost.ConnectionManager.GetHubContext<ChatHub>();

        public static List<UserData> tempUser;


        public static void Init()
        {
            _timer.Elapsed += (sender, e) => Broadcast();
            _timer.Start();
        }

        public static void Broadcast()
        {
            tempUser = ChatHub.ConnectedUsers;
            _clients.Group(tempUser.Count.ToString()).online(tempUser);
        }
    }
}