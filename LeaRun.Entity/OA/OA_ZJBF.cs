//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_ZJBF[OA_ZJBF]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.01.10 13:59</date>
    /// </author>
    /// </summary>
    [Description("OA_ZJBF[OA_ZJBF]")]
    [PrimaryKey("id")]
    public class OA_ZJBF : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// lclb
        /// </summary>
        /// <returns></returns>
        [DisplayName("lclb")]
        public string lclb { get; set; }
        /// <summary>
        /// rq
        /// </summary>
        /// <returns></returns>
        [DisplayName("rq")]
        public DateTime? rq { get; set; }
        /// <summary>
        /// bh
        /// </summary>
        /// <returns></returns>
        [DisplayName("bh")]
        public string bh { get; set; }
        /// <summary>
        /// bfzt
        /// </summary>
        /// <returns></returns>
        [DisplayName("bfzt")]
        public string bfzt { get; set; }
        /// <summary>
        /// skzt
        /// </summary>
        /// <returns></returns>
        [DisplayName("skzt")]
        public string skzt { get; set; }
        /// <summary>
        /// htbh
        /// </summary>
        /// <returns></returns>
        [DisplayName("htbh")]
        public string htbh { get; set; }
        /// <summary>
        /// htnr
        /// </summary>
        /// <returns></returns>
        [DisplayName("htnr")]
        public string htnr { get; set; }
        /// <summary>
        /// htje
        /// </summary>
        /// <returns></returns>
        [DisplayName("htje")]
        public decimal? htje { get; set; }
        /// <summary>
        /// htjedx
        /// </summary>
        /// <returns></returns>
        [DisplayName("htjedx")]
        public string htjedx { get; set; }
        /// <summary>
        /// htlxjd
        /// </summary>
        /// <returns></returns>
        [DisplayName("htlxjd")]
        public string htlxjd { get; set; }
        /// <summary>
        /// sjqk
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjqk")]
        public string sjqk { get; set; }
        /// <summary>
        /// sjqrhtje
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjqrhtje")]
        public decimal? sjqrhtje { get; set; }
        /// <summary>
        /// sjqrhtjedx
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjqrhtjedx")]
        public string sjqrhtjedx { get; set; }
        /// <summary>
        /// ljyzfje
        /// </summary>
        /// <returns></returns>
        [DisplayName("ljyzfje")]
        public decimal? ljyzfje { get; set; }
        /// <summary>
        /// ljyzfjedx
        /// </summary>
        /// <returns></returns>
        [DisplayName("ljyzfjedx")]
        public string ljyzfjedx { get; set; }
        /// <summary>
        /// bcsqzfje
        /// </summary>
        /// <returns></returns>
        [DisplayName("bcsqzfje")]
        public decimal? bcsqzfje { get; set; }
        /// <summary>
        /// bcsqzfjedx
        /// </summary>
        /// <returns></returns>
        [DisplayName("bcsqzfjedx")]
        public string bcsqzfjedx { get; set; }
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
            this.id = CommonHelper.GetGuid;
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
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}