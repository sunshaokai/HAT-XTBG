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
    /// OA_MeetingArrange[OA_MeetingArrange]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.14 14:36</date>
    /// </author>
    /// </summary>
    [Description("OA_MeetingArrange[OA_MeetingArrange]")]
    [PrimaryKey("hyId")]
    public class OA_MeetingArrange : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 会议安排
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议安排")]
        public string hyId { get; set; }
        /// <summary>
        /// 会议名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议名称")]
        public string MeetingName { get; set; }
        /// <summary>
        /// 会议室Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议室Id")]
        public string ConferenceRoom { get; set; }
        /// <summary>
        /// 会客室Id
        /// </summary>
        /// <returns></returns>
        [DisplayName("会客室Id")]
        public string Parlor { get; set; }
        /// <summary>
        /// 会议开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议开始时间")]
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 会议结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议结束时间")]
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 主持人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("主持人id")]
        public string HostId { get; set; }
        /// <summary>
        /// 主持人
        /// </summary>
        /// <returns></returns>
        [DisplayName("主持人")]
        public string HostName { get; set; }
        
        ///// <summary>
        ///// 主持人名称
        ///// </summary>
        ///// <returns></returns>
        //[DisplayName("主持人名称")]
        //public string Hostname { get; set; }
        /// <summary>
        /// 会议类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("会议类型")]
        public string ConferenceType { get; set; }
        /// <summary>
        /// 主办部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("主办部门")]
        public string HostDepartmentId { get; set; }

        /// <summary>
        /// 参加人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("参加人数")]
        public int? ParticipateNumber { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remarks { get; set; }
        /// <summary>
        /// 通知人Id(用于页面显示)
        /// </summary>
        /// <returns></returns>
        [DisplayName("通知人Id(用于页面显示)")]
        public string InformPeopleId { get; set; }

        /// <summary>
        /// 通知人(用于页面显示)
        /// </summary>
        /// <returns></returns>
        [DisplayName("通知人")]
        public string InformPeopleName { get; set; }

        /// <summary>
        /// 发布人
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布人")]
        public string ReleasePersonId { get; set; }
        /// <summary>
        /// 发布日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("发布日期")]
        public DateTime ReleaseDate { get; set; }
        /*************************增加的会议字段***************************/
        /// <summary>
        /// 接待日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("接待日期")]
        public DateTime? ReceptionTime { get; set; }
        /// <summary>
        /// 拜访单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("拜访单位")]
        public string VisitUnit { get; set; }
        /// <summary>
        /// 领队
        /// </summary>
        /// <returns></returns>
        [DisplayName("领队")]
        public string Leader { get; set; }
        /// <summary>
        /// 职务
        /// </summary>
        /// <returns></returns>
        [DisplayName("职务")]
        public string LeaderDuty { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系方式")]
        public string LeaderPhone { get; set; }
        /// <summary>
        /// 事由
        /// </summary>
        /// <returns></returns>
        [DisplayName("事由")]
        public string Reason { get; set; }
        /// <summary>
        /// 接待联系人
        /// </summary>
        /// <returns></returns>
        [DisplayName("接待联系人")]
        public string ContactReception { get; set; }
        /// <summary>
        /// 电子屏内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("电子屏内容")]
        public string DzpContent { get; set; }
        /// <summary>
        /// 会标内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("会标内容")]
        public string HbContent { get; set; }
        /// <summary>
        /// 席卡人员名单
        /// </summary>
        /// <returns></returns>
        [DisplayName("席卡人员名单")]
        public string CardPersons { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public string Equipment { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public string EquipmentName { get; set; }
        /// <summary>
        /// 资料内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("资料内容")]
        public string DataContent { get; set; }
        /// <summary>
        /// 资料内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("资料内容")]
        public string DataContentName { get; set; }
        /// <summary>
        /// 茶饮内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("茶饮内容")]
        public string TeaContent { get; set; }
        /// <summary>
        /// 茶饮内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("茶饮内容")]
        public string TeaContentName { get; set; }
        /// <summary>
        /// 水果内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("水果内容")]
        public string FruitsContent { get; set; }
        /// <summary>
        /// 水果内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("水果内容")]
        public string FruitsContentName { get; set; }
        /// <summary>
        /// 其他内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("其他内容")]
        public string OtherContent { get; set; }
        /// <summary>
        /// 餐饮场所
        /// </summary>
        /// <returns></returns>
        [DisplayName("餐饮场所")]
        public string DiningPlace { get; set; }
        /// <summary>
        /// 餐饮场所
        /// </summary>
        /// <returns></returns>
        [DisplayName("餐饮场所")]
        public string DiningPlaceName { get; set; }
        /// <summary>
        /// 住宿内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("住宿内容")]
        public string ZsContent { get; set; }
        /// <summary>
        /// 车辆
        /// </summary>
        /// <returns></returns>
        [DisplayName("车辆")]
        public string ClContent { get; set; }
        /// <summary>
        /// 烟酒礼品
        /// </summary>
        /// <returns></returns>
        [DisplayName("烟酒礼品")]
        public string YjlpContent { get; set; }
        #endregion


       

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.hyId = CommonHelper.GetGuid;
            this.ReleaseDate = Convert.ToDateTime(DateTime.Now);
            this.ReleasePersonId = ManageProvider.Provider.Current().UserId;
           // this.State = 0;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.hyId = KeyValue;
            this.ReleaseDate = Convert.ToDateTime(DateTime.Now);
            this.ReleasePersonId = ManageProvider.Provider.Current().UserId;
        }
        #endregion


    }
}