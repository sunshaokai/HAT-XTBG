//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
    /// OA_PMCSCPG[OA_PMCSCPG]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.15 14:08</date>
    /// </author>
    /// </summary>
    [Description("OA_PMCSCPG[OA_PMCSCPG]")]
    [PrimaryKey("id")]
    public class OA_PMCSCPG : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 派工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("派工日期")]
        public DateTime? Datework { get; set; }
        /// <summary>
        /// 零件号
        /// </summary>
        /// <returns></returns>
        [DisplayName("零件号")]
        public string Partnumber { get; set; }
        /// <summary>
        /// 生产自动Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("生产自动Id")]
        public string SzdId { get; set; }
        /// <summary>
        /// 产品类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("产品类型")]
        public string producttype { get; set; }
        /// <summary>
        /// 加工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("加工单号")]
        public string Processingnumber { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售单号")]
        public string Saleno { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序名称")]
        public string Processname { get; set; }
        /// <summary>
        /// 姓名id
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名id")]
        public string Nameid { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        
        public string Worknumber { get; set; }
        /// <summary>
        /// 目前工单生产数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("目前工单生产数量")]
        public string Totalquantity { get; set; }
        /// <summary>
        /// 机台
        /// </summary>
        /// <returns></returns>
        [DisplayName("机台")]
        public string Machineplatform { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备名称")]
        public string Devicename { get; set; }
        /// <summary>
        /// 工作中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作中心")]
        public string Workcenter { get; set; }
        /// <summary>
        /// 班次
        /// </summary> 
        /// <returns></returns>
        [DisplayName("班次")]
        public string Shift { get; set; }
        /// <summary>
        /// 班产
        /// </summary>
        /// <returns></returns>
        [DisplayName("班产")]
        public string Classproduction { get; set; }

        /// <summary>
        /// 实际班产
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际班产")]
        public string ClassproductionTo { get; set; }
        /// <summary>
        /// 排产
        /// </summary>
        /// <returns></returns>
        [DisplayName("排产")]
        public int ClassPaiCha { get; set; }
        /// <summary>
        /// 加工单数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("加工单数量")]
        public string Quantitysheet { get; set; }
        /// <summary>
        /// 报废数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("报废数量")]
        public string Scrapnumber { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        
        public string State { get; set; }
        /// <summary>
        /// 反馈
        /// </summary>
        /// <returns></returns>
        [DisplayName("feedback")]
        public string feedback { get; set; }
        /// <summary>
        /// 当前本班产量
        /// </summary>
        /// <returns></returns>
        [DisplayName("Currentyield")]
        public string Currentyield { get; set; }

        // <summary>
        /// 实际耗时
        /// </summary>
        /// <returns></returns>
        [DisplayName("SJHS")]
        public string SJHS { get; set; }


        // <summary>
        /// MFG反馈
        /// </summary>
        /// <returns></returns>
        [DisplayName("MFGFK")]
        public string MFGFK { get; set; }


        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string department { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ControlCode")]
        public string ControlCode { get; set; }
        /// <summary>
        /// 红卡
        /// </summary>
        /// <returns></returns>
        [DisplayName("HCodek")]
        public string HCodek { get; set; }
        /// <summary>
        /// 红卡
        /// </summary>
        /// <returns></returns>
        [DisplayName("zz")]
        public string zz { get; set; }
        /// <summary>
        /// 红卡
        /// </summary>
        /// <returns></returns>
        [DisplayName("Device")]
        public string Device { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public string StartTime { get; set; }
        /// <summary>
        /// 结束时间 
        /// </summary>
        /// <returns></returns> 
        [DisplayName("结束时间")]
        public string EndTime { get; set; }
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