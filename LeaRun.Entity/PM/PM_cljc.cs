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
    /// 材料检查表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.07 14:58</date>
    /// </author>
    /// </summary>
    [Description("材料检查表")]
    [PrimaryKey("jcid")]
    public class PM_cljc : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 检查ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查ID")]
        public string jcid { get; set; }
        /// <summary>
        /// 检查编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("检查编号")]
        public string mccode { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 采购单位ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("采购单位ID")]
        public string cid { get; set; }
        /// <summary>
        /// 供货单位名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("供货单位名称")]
        public string ghdw { get; set; }
        /// <summary>
        /// 质量证明文件
        /// </summary>
        /// <returns></returns>
        [DisplayName("质量证明文件")]
        public string zlzmwj { get; set; }
        /// <summary>
        /// 采购方自检结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("采购方自检结果")]
        public string cgfzjjg { get; set; }
        /// <summary>
        /// 取样抽检情况
        /// </summary>
        /// <returns></returns>
        [DisplayName("取样抽检情况")]
        public string qycjqk { get; set; }
        /// <summary>
        /// 监理检验结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("监理检验结果")]
        public string jljyjg { get; set; }
        /// <summary>
        /// 检验结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验结果")]
        public string jyjg { get; set; }
        /// <summary>
        /// 检验结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验结论")]
        public string jyjl { get; set; }
        /// <summary>
        /// 检验人员ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验人员ID")]
        public string operateid { get; set; }
        /// <summary>
        /// 检验日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("检验日期")]
        public DateTime? addtime { get; set; }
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
            this.jcid = CommonHelper.GetGuid;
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
            this.jcid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}