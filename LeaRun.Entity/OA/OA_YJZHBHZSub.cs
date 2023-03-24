//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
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
    /// OA_YJZHBHZSub[OA_YJZHBHZSub]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.22 10:06</date>
    /// </author>
    /// </summary>
    [Description("OA_YJZHBHZSub[OA_YJZHBHZSub]")]
    [PrimaryKey("id")]
    public class OA_YJZHBHZSub : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("序号")]
        public int? idx { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? rq { get; set; }
        /// <summary>
        /// 星期几
        /// </summary>
        /// <returns></returns>
        [DisplayName("星期几")]
        public string xq { get; set; }
        /// <summary>
        /// 地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("地点")]
        public string dd { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("内容")]
        public string nr { get; set; }
        /// <summary>
        /// 参加领导id
        /// </summary>
        /// <returns></returns>
        [DisplayName("参加领导id")]
        public string cjldid { get; set; }
        /// <summary>
        /// 参加领导
        /// </summary>
        /// <returns></returns>
        [DisplayName("参加领导")]
        public string cjldname { get; set; }
        /// <summary>
        /// 配合科室id
        /// </summary>
        /// <returns></returns>
        [DisplayName("配合科室id")]
        public string phksid { get; set; }
        /// <summary>
        /// 配合科室
        /// </summary>
        /// <returns></returns>
        [DisplayName("配合科室")]
        public string phksname { get; set; }
        /// <summary>
        /// 配合人员id
        /// </summary>
        /// <returns></returns>
        [DisplayName("配合人员id")]
        public string ksphrid { get; set; }
        /// <summary>
        /// 配合人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("配合人员")]
        public string ksphrname { get; set; }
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