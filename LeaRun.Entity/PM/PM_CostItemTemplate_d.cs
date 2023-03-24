//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 成本科目模板明细表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.18 10:54</date>
    /// </author>
    /// </summary>
    [Description("成本科目模板明细表")]
    [PrimaryKey("did")]
    public class PM_CostItemTemplate_d : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 成本科目明细ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本科目明细ID")]
        public string did { get; set; }
        /// <summary>
        /// 成本科目模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本科目模板ID")]
        public string citid { get; set; }
        /// <summary>
        /// 成本科目编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本科目编码")]
        public string citcode { get; set; }
        /// <summary>
        /// 成本科目名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本科目名称")]
        public string citname { get; set; }
        /// <summary>
        /// 同级排序序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("同级排序序号")]
        public int? orderid { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string comments { get; set; }
        /// <summary>
        /// 层级
        /// </summary>
        /// <returns></returns>
        [DisplayName("层级")]
        public int? level { get; set; }
        /// <summary>
        /// 叶节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("叶节点")]
        public bool? isLeaf { get; set; }
        /// <summary>
        /// 父节点
        /// </summary>
        /// <returns></returns>
        [DisplayName("父节点")]
        public string parentid { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
        public int? DeleteMark { get; set; }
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
            this.did = CommonHelper.GetGuid;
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
            this.did = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}