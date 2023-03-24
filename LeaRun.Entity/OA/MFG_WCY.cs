
using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    [Description("MFG_WCY[MFG-五轴]")]
    [PrimaryKey("id")]
    public class MFG_WCY:BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 外鍵
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainId")]
        public string mainId { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SBMC")]
        public string S_SBMC { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SBXH")]
        public string S_SBXH { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SBBH")]
        public string S_SBBH { get; set; }
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备周期")]
        public int? S_GHZQ { get; set; }
        /// <summary>
        /// 保养时长
        /// </summary>
        /// <returns></returns>
        [DisplayName("保养时长")]
        public int? S_BYSC { get; set; }
        /// <summary>
        /// S_GHL
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_GHL")]
        public string S_GHL { get; set; }
        /// <summary>
        /// S_SCGHSJ
        /// </summary>
        /// <returns></returns>
        [DisplayName("S_SCGHSJ")]
        public DateTime? S_SCGHSJ { get; set; }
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
    }
   
}
