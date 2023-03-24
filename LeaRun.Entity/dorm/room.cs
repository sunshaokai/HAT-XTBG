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
    /// room[区域表]
    /// </summary>
    [Description("room[区域表]")]
    [PrimaryKey("id")]
    public class room : BaseEntity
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
        /// 房间类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("房间类型")]
        public string catalog { get; set; }
        /// <summary>
        /// floor_id
        /// </summary>
        /// <returns></returns>
        [DisplayName("floor_id")]
        public int floor_id { get; set; }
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
        /// <summary>
        /// 区域名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("区域名称")]
        public string residuel { get; set; }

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