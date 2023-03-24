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
    /// floor[区域表]
    /// </summary>
    [Description("floor[区域表]")]
    [PrimaryKey("id")]
    public class floor : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public int id { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("区域名称")]
        public string name { get; set; }
        /// <summary>
        /// building_id
        /// </summary>
        /// <returns></returns>
        [DisplayName("building_id")]
        public int building_id { get; set; }
        /// <summary>
        /// used
        /// </summary>
        /// <returns></returns>
        [DisplayName("used")]
        public int used { get; set; }
        /// <summary>
        /// capacity
        /// </summary>
        /// <returns></returns>
        [DisplayName("capacity")]
        public int capacity { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string created_by { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? created_at { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改人")]
        public string modify_by { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? modify_at { get; set; }
      
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.created_at = DateTime.Now;
            this.created_by = ManageProvider.Provider.Current().UserId;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public void Modify(int KeyValue)
        {
            this.id = KeyValue;
            this.modify_at = DateTime.Now;
            this.modify_by = ManageProvider.Provider.Current().UserId;
        }
        #endregion
    }
}