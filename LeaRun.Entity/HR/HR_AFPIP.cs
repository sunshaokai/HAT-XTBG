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
    /// HR_AFPIP[HR_AFPIP]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 09:27</date>
    /// </author>
    /// </summary>
    [Description("HR_AFPIP[HR_AFPIP]")]
    [PrimaryKey("id")]
    public class HR_AFPIP : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请职位")]
        public string Position { get; set; }
        /// <summary>
        /// 填表日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表日期")]
        public DateTime? TDate { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        /// <returns></returns>
        [DisplayName("性别")]
        public string sex { get; set; }
        /// <summary>
        /// 出身年月
        /// </summary>
        /// <returns></returns>
        [DisplayName("出身年月")]
        public DateTime? Darebirth { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系电话")]
        public string Contactnumber { get; set; }
        /// <summary>
        /// 民族
        /// </summary>
        /// <returns></returns>
        [DisplayName("民族")]
        public string Nation { get; set; }
        /// <summary>
        /// 籍贯
        /// </summary>
        /// <returns></returns>
        [DisplayName("籍贯")]
        public string NativePlace { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("婚姻状况")]
        public string Maritalstatus { get; set; }
        /// <summary>
        /// 子女状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("子女状况")]
        public string ChildrenStatus { get; set; }
        /// <summary>
        /// 1年内婚育计划
        /// </summary>
        /// <returns></returns>
        [DisplayName("1年内婚育计划")]
        public string MarriagePlan { get; set; }
        /// <summary>
        /// 健康状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("健康状况")]
        public string Health { get; set; }
        /// <summary>
        /// 工作鞋尺码
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作鞋尺码")]
        public int? ShoeSize { get; set; }
        /// <summary>
        /// E-mail
        /// </summary>
        /// <returns></returns>
        [DisplayName("E-mail")]
        public string Email { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("身份证号码")]
        public string cardID { get; set; }
        /// <summary>
        /// 现居住地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("现居住地址")]
        public string PresentAddress { get; set; }
        /// <summary>
        /// 户籍地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("户籍地址")]
        public string PermanentAddress { get; set; }
        /// <summary>
        /// 目前薪酬
        /// </summary>
        /// <returns></returns>
        [DisplayName("目前薪酬")]
        public string Currentsalary { get; set; }
        /// <summary>
        /// 期望薪酬
        /// </summary>
        /// <returns></returns>
        [DisplayName("期望薪酬")]
        public string Expectedsalary { get; set; }
        /// <summary>
        /// 最快到岗日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("最快到岗日期")]
        public DateTime? arrivaldate { get; set; }
        /// <summary>
        /// 配偶或亲朋是否受雇于本公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("配偶或亲朋是否受雇于本公司")]
        public string family { get; set; }
        /// <summary>
        /// QSxm
        /// </summary>
        /// <returns></returns>
        [DisplayName("QSxm")]
        public string QSxm { get; set; }
        /// <summary>
        /// Referee
        /// </summary>
        /// <returns></returns>
        [DisplayName("Referee")]
        public string Referee { get; set; }
        /// <summary>
        /// 能否出差
        /// </summary>
        /// <returns></returns>
        [DisplayName("能否出差")]
        
        public string business { get; set; }
        /// <summary>
        /// 能否加班
        /// </summary>
        /// <returns></returns>
        [DisplayName("能否加班")]
        public string workovertime { get; set; }
        /// <summary>
        /// 能否接受工作调动
        /// </summary>
        /// <returns></returns>
        [DisplayName("能否接受工作调动")]
        public string jobtransfer { get; set; }
   
       
        /// <summary>
        /// 英文等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("英文等级")]
        public string Englishclass { get; set; }
        /// <summary>
        /// 计算机水平
        /// </summary>
        /// <returns></returns>
        [DisplayName("计算机水平")]
        public string Computerlevel { get; set; }
        /// <summary>
        /// 是否同意背调
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否同意背调")]
        public string Backmessage { get; set; }
        /// <summary>
        /// 您获取应聘信息的途径
        /// </summary>
        /// <returns></returns>
        [DisplayName("您获取应聘信息的途径")]
        public string theapplication { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        /// <returns></returns>
        [DisplayName("推荐人")]
        public string TjrName { get; set; } 
        /// <summary>
        /// 填表人签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人签字")]
        public string signature { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? SDate { get; set; }
     
        /// <summary>
        /// 主管ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管ID")]
        public string ZGxmId { get; set; }
        /// <summary>
        /// 主管
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管")]
        public string ZGxm { get; set; }
        /// <summary>
        /// 人事面试
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事面试")]
        public string RSms { get; set; }
        /// <summary>
        /// 主管面试
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管面试")]
        public string ZGms { get; set; }
        /// <summary>
        /// 复试
        /// </summary>
        /// <returns></returns>
        [DisplayName("复试")]
        public string FSms { get; set; }
        /// <summary>
        /// 复试官ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("复试官ID")]
        public string FSgId { get; set; }
        /// <summary>
        /// 复试官
        /// </summary>
        /// <returns></returns>
        [DisplayName("复试官")]
        public string FSg { get; set; }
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