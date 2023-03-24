using LeaRun.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LeaRun.WebApp.Areas.OAAPI.Models
{
    public class Extattr
    {
        /// <summary>
        /// 
        /// </summary>
        public List<string> attrs { get; set; }
    }

    public class UserlistItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string userid { get; set; }
        /// <summary>
        /// kyle.Sun（孙少凯）
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<int> department { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string position { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string gender { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string email { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string avatar { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int enable { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int isleader { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Extattr extattr { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int hide_mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string english_name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<int> order { get; set; }
    }

    public class Root
    {
        /// <summary>
        /// 
        /// </summary>
        public int errcode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string errmsg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        //public List<UserlistItem> userlist { get; set; }
        public List<WX_UserInfo> userlist { get; set; }
    }
}