using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("Base_FlowDB[Base_FlowDB]")]
    [PrimaryKey("id")]
    public  class Base_FlowDB : BaseEntity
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
        /// 处理人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_clrid")]
        public string e_clrid { get; set; }
        /// <summary>
        /// 处理人
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string e_name { get; set; }
        /// <summary>
        /// 事项内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_sxlr")]
        public string e_sxlr { get; set; }
        /// <summary>
        /// 耗时
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_hs")]
        public string e_hs { get; set; }
        /// <summary>
        /// 处理链接
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_cllj")]
        public string e_cllj { get; set; }
        /// <summary>
        /// 处理状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_clzt")]
        public string e_clzt { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        /// <returns></returns>
        [DisplayName("e_czr")]
        public string e_czr { get; set; }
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
