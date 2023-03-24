//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// 消息
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.11.20 09:49</date>
    /// </author>
    /// </summary>
    public class Sys_SMSBll : RepositoryFactory<Sys_SMS>
    {
        RepositoryFactory<Sys_SMS> sys_SMSBll = new RepositoryFactory<Sys_SMS>();
        public int InsertSysMessage(string userid, string addresseeId, string emailTitle, string emailDoc, string MsgType)
        {
            Sys_SMS ss = new Sys_SMS();
            ss.Sender = userid;
            ss.SendTo = addresseeId;
            ss.RDT = DateTime.Now.ToString();
            ss.Mobile = "";
            ss.MobileSta = 0;//状态 0 未发送， 1 发送成功，2发送失败.
            ss.MobileInfo = "";
            ss.Email = "";
            ss.EmailSta = 0;//状态 0 未发送， 1 发送成功，2发送失败.
            ss.EmailTitle = emailTitle;
            ss.EmailDoc = emailDoc;
            ss.SendDT = "";
            ss.IsRead = 0;
            ss.IsAlert = 0;
            ss.MsgFlag = Guid.NewGuid().ToString();
            ss.MsgType = MsgType;
            ss.EmailSta = 1;
            ss.Create();
            return sys_SMSBll.Repository().Insert(ss);
        }
    }
}