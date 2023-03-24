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
    /// OA_WJDC[问卷调查]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.25 08:53</date>
    /// </author>
    /// </summary>
    [Description("OA_WJDC[问卷调查]")]
    [PrimaryKey("id")]
    public class OA_WJDC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 问卷id
        /// </summary>
        /// <returns></returns>
        [DisplayName("问卷id")]
        public string id { get; set; }
        /// <summary>
        /// 问卷调查时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("问卷调查时间")]
        public DateTime? wjdcsj { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("标题")]
        public string title { get; set; }
        /// <summary>
        /// A
        /// </summary>
        /// <returns></returns>
        [DisplayName("A")]
        public string selectrlone { get; set; }
        /// <summary>
        /// B
        /// </summary>
        /// <returns></returns>
        [DisplayName("B")]
        public string selectrltwo { get; set; }
        /// <summary>
        /// C
        /// </summary>
        /// <returns></returns>
        [DisplayName("C")]
        public string selectrlthree { get; set; }
        /// <summary>
        /// D
        /// </summary>
        /// <returns></returns>
        [DisplayName("D")]
        public string selectrlfour { get; set; }
        /// <summary>
        /// 选择人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("选择人员")]
        public string userid { get; set; }
        /// <summary>
        /// 人员姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员姓名")]
        public string username { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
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