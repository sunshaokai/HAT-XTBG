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
    /// HR_Trial_examination[HR_Trial_examination]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.09.12 16:44</date>
    /// </author>
    /// </summary>
    [Description("HR_Trial_examination[HR_Trial_examination]")]
    [PrimaryKey("id")]
    public class HR_Trial_examination : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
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
        public string EIDNo { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string Department { get; set; }
        /// <summary>
        /// 试用期间
        /// </summary>
        /// <returns></returns>
        [DisplayName("试用期间")]
        public string Probation { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位")]
        public string Position { get; set; }
        /// <summary>
        /// 评价日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价日期")]
        public DateTime? Evaluatordate { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingOne { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingTwo { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingThree { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingFour { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingFive { get; set; }
        /// <summary>
        /// 标准
        /// </summary>
        /// <returns></returns>
        [DisplayName("标准")]
        public string RatingSix { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentOne { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentTwo { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentThree { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentFour { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentFive { get; set; }
        /// <summary>
        /// 评论意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评论意见")]
        public string CommentSix { get; set; }
        /// <summary>
        /// 部门经理评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门经理评价")]
        public string Managercmt { get; set; }
        /// <summary>
        /// 人事经理评价
        /// </summary>
        /// <returns></returns>
        [DisplayName("人事经理评价")]
        public string Managercmtes { get; set; }
        
        /// <summary>
        /// 签名
        /// </summary>
        /// <returns></returns>
        [DisplayName("签名")]
        public string ManagerName { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? Nametime { get; set; }
        /// <summary>
        /// 员工改善空间
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工改善空间")]
        public string Areasmpt { get; set; }
        /// <summary>
        /// 最终结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("最终结论")]
        public string FinalConclusion { get; set; }
        /// <summary>
        /// 部门经理签名
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门经理签名")]
        public string DepartmentSign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? Signtime { get; set; }
        /// <summary>
        /// 人力资源经理签名
        /// </summary>
        /// <returns></returns>
        [DisplayName("人力资源经理签名")]
        public string HRsign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? HRsigntime { get; set; }
        /// <summary>
        /// 总经理签名
        /// </summary>
        /// <returns></returns>
        [DisplayName("总经理签名")]
        public string GMSign { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("日期")]
        public DateTime? GMSigntime { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("生效日期")]
        public DateTime? sxtime { get; set; }
        /// <summary>
        /// 月
        /// </summary>
        /// <returns></returns>
        [DisplayName("月")]
        public string  xzyc { get; set; }
        /// <summary>
        /// 试用延长
        /// </summary>
        /// <returns></returns>
        [DisplayName("试用延长")]
        public string CEOsyyc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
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
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
                                            }
        #endregion
    }
}