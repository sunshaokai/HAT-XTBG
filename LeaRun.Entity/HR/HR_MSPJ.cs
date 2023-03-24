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
    /// HR_MSPJ[HR_MSPJ]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.08.01 13:45</date>
    /// </author>
    /// </summary>
    [Description("HR_MSPJ[HR_MSPJ]")]
    [PrimaryKey("id")]
    public class HR_MSPJ : BaseEntity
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
        /// idx
        /// </summary>
        /// <returns></returns>
        [DisplayName("idx")]
        public int idx { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 面试岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("面试岗位")] 
        public string Position { get; set; }
        /// <summary>
        /// 面试日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("面试日期")]
        public DateTime? Starttime { get; set; }
        /// <summary>
        /// 外部
        /// </summary>
        /// <returns></returns>
        [DisplayName("来源")]
        public string Source { get; set; }
      
     
        /// <summary>
        /// 求职态度
        /// </summary>
        /// <returns></returns>
        [DisplayName("求职态度")]
        public string Jobattitude { get; set; }
        /// <summary>
        /// 教育背景
        /// </summary>
        /// <returns></returns>
        [DisplayName("教育背景")]
        public string RSeducation { get; set; }
        /// <summary>
        /// 薪资要求
        /// </summary>
        /// <returns></returns>
        [DisplayName("薪资要求")]
        public string Salary { get; set; }
        /// <summary>
        /// 评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("评分")]
        public string RSscore { get; set; }
        /// <summary>
        /// 人事部综合性评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事部综合性评价")]
        public string RSevaluate { get; set; }
        /// <summary>
        /// 人才录用意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("人才录用意见")]
        public string RSOpinion { get; set; }
        /// <summary>
        /// 签字id
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字id")]
        public string RSsignid { get; set; }
        /// <summary>
        /// 签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字")]
        public string RSsign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? RSdate { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string Costcenter { get; set; }
        /// <summary>
        /// 评分
        /// </summary>
        /// <returns></returns>
        [DisplayName("评分")]
        public string ZGscore { get; set; }
        /// <summary>
        /// 主管建议
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管建议")]
        public string ZGjy { get; set; }
        /// <summary>
        ///  
        /// </summary>
        /// <returns></returns>
        [DisplayName("用人部门综合评价")]
        public string ZGevaluate { get; set; }
        /// <summary>
        /// 人才录用意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("人才录用意见")]
        public string ZGOpinion { get; set; }
        /// <summary>
        /// 签字id
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字id")]
        public string ZGsignid { get; set; }
        /// <summary>
        /// 签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字")]
        public string ZGsign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? ZGdate { get; set; }
        /// <summary>
        /// 总分
        /// </summary>
        /// <returns></returns>
        [DisplayName("总分")]
        public string Totalscore { get; set; }
        /// <summary>
        /// 复试综合评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("复试综合评价")]
        public string FSevaluate { get; set; }
        /// <summary>
        /// 根据人事及用人部门意见：拟
        /// </summary>
        /// <returns></returns>
        [DisplayName("根据人事及用人部门意见：拟")]
        public string FSOpinion { get; set; }
        /// <summary>
        /// 适合部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("适合部门")]
        public string Fitdepartment { get; set; }
        /// <summary>
        /// 适合岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("适合岗位")]
        public string Fitpost { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string FScostcenter { get; set; }
        /// <summary>
        /// 签字id
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字id")]
        public string FSsignid { get; set; }
        /// <summary>
        /// 签字
        /// </summary>
        /// <returns></returns>
        [DisplayName("签字")]
        public string FSsign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? FSdate { get; set; }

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
            //this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            //this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}