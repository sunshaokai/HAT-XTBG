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
    /// PMC_ProductionGreenLight[生产绿灯]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.20 11:13</date>
    /// </author>
    /// </summary>
    [Description("PMC_ProductionGreenLight[生产绿灯]")]
    [PrimaryKey("id")]
    public class PMC_NewProductionGreenLight : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售单号")]
        public string salesord { get; set; }
        /// <summary>
        /// 件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("件码")]
        public string itemnum { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序")]
        public string process { get; set; }
        /// <summary>
        /// 工序描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序描述")]
        public string processdesc { get; set; }
        /// <summary>
        /// 人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员")]
        public int? staff { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public int? materials { get; set; }
       
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public int? equipment { get; set; }
        /// <summary>
        /// 刀具
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具")]
        public int? tooling { get; set; }
        /// <summary>
        /// 工装夹具
        /// </summary>
        /// <returns></returns>
        [DisplayName("工装夹具")]
        public int? fixture { get; set; }
        /// <summary>
        /// SOP
        /// </summary>
        /// <returns></returns>
        [DisplayName("SOP")]
        public int? sop { get; set; }
        /// <summary>
        /// PFMEA
        /// </summary>
        /// <returns></returns>
        [DisplayName("PFMEA")]
        public int? pfmea { get; set; }
        /// <summary>
        /// GNG检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("GNG检具")]
        public int? gng { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        /// <returns></returns>
        [DisplayName("环境")]
        public int? environment { get; set; }
        /// <summary>
        /// 安全
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全")]
        public int? safety { get; set; }
        /// <summary>
        /// 图纸
        /// </summary>
        /// <returns></returns>
        [DisplayName("图纸")]
        public int? drawing { get; set; }
        /// <summary>
        /// 程序
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序")]
        public int? procedures { get; set; }
        /// <summary>
        /// 人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员")]
        public string staffremark { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public string materialsremark { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public string equipmentremark { get; set; }
        /// <summary>
        /// 刀具
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具")]
        public string toolingremark { get; set; }
        /// <summary>
        /// 工装夹具
        /// </summary>
        /// <returns></returns>
        [DisplayName("工装夹具")]
        public string fixtureremark { get; set; }
        /// <summary>
        /// SOP
        /// </summary>
        /// <returns></returns>
        [DisplayName("SOP")]
        public string sopremark { get; set; }
        /// <summary>
        /// ECNJL
        /// </summary>
        /// <returns></returns>
        [DisplayName("ECNJL")]
        public string ECNJL { get; set; }
        /// <summary>
        /// PFMEA
        /// </summary>
        /// <returns></returns>
        [DisplayName("PFMEA")]
        public string pfmearemark { get; set; }
        /// <summary>
        /// GNG检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("GNG检具")]
        public string gngremark { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        /// <returns></returns>
        [DisplayName("环境")]
        public string environmentremark { get; set; }
        /// <summary>
        /// 安全
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全")]
        public string safetyremark { get; set; }
        /// <summary>
        /// 图纸
        /// </summary>
        /// <returns></returns>
        [DisplayName("图纸")]
        public string drawingremark { get; set; }
        /// <summary>
        /// 程序
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序")]
        public string proceduresremark { get; set; }

        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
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