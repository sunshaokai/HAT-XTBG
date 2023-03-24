//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// WX_CheckInData[微信打卡表]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.10.23 09:25</date>
    /// </author>
    /// </summary>
    [Description("WX_CheckInData[微信打卡表]")]
    [PrimaryKey("id")]
    public class WX_CheckInData : BaseEntity
    {
        #region 获取/设置 字段值
        
        /// <summary>
        /// userid
        /// </summary>
        /// <returns></returns>
        [DisplayName("userid")]
        public string userid { get; set; }
        /// <summary>
        /// name
        /// </summary>
        /// <returns></returns>
        [DisplayName("name")]
        public string name { get; set; }

        /// <summary>
        /// groupname
        /// </summary>
        /// <returns></returns>
        [DisplayName("groupname")]
        public string groupname { get; set; }
        /// <summary>
        /// checkin_type
        /// </summary>
        /// <returns></returns>
        [DisplayName("checkin_type")]
        public string checkin_type { get; set; }
        /// <summary>
        /// exception_type
        /// </summary>
        /// <returns></returns>
        [DisplayName("exception_type")]
        public string exception_type { get; set; }
        /// <summary>
        /// checkin_time
        /// </summary>
        /// <returns></returns>
        [DisplayName("checkin_time")]
        public string checkin_time { get; set; }

        /// <summary>
        /// location_title
        /// </summary>
        /// <returns></returns>
        [DisplayName("location_title")]
        public string location_title { get; set; }

        /// <summary>
        /// location_detail
        /// </summary>
        /// <returns></returns>
        [DisplayName("location_detail")]
        public string location_detail { get; set; }

        /// <summary>
        /// wifiname
        /// </summary>
        /// <returns></returns>
        [DisplayName("wifiname")]
        public string wifiname { get; set; }

        /// <summary>
        /// notes
        /// </summary>
        /// <returns></returns>
        [DisplayName("notes")]
        public string notes { get; set; }

        /// <summary>
        /// wifimac
        /// </summary>
        /// <returns></returns>
        [DisplayName("wifimac")]
        public string wifimac { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}