//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// Base_User_Secondary[二次密码]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.11 11:16</date>
    /// </author>
    /// </summary>
    [Description("Base_User_Secondary[二次密码]")]
    [PrimaryKey("id")]
    public class Base_User_Secondary : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string id { get; set; }
        /// <summary>
        /// 外键
        /// </summary>
        /// <returns></returns>
        [DisplayName("外键")]
        public string UserId { get; set; }
        /// <summary>
        /// 二次密码
        /// </summary>
        /// <returns></returns>
        [DisplayName("二次密码")]
        public string SecondaryPassword { get; set; }
        /// <summary>
        /// 二次密码秘钥
        /// </summary>
        /// <returns></returns>
        [DisplayName("二次密码秘钥")]
        public string SecondarySecretKey { get; set; }
   
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
        }
        #endregion
    }
}