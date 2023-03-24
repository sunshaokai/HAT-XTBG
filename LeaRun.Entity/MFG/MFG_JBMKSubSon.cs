//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2020
// Software Developers @ kyle.sun 2020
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
    /// MFG_JBMKSubSon[MFG_JBMKSubSon]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2020.10.13 15:55</date>
    /// </author>
    /// </summary>
    [Description("MFG_JBMKSubSon[MFG_JBMKSubSon]")]
    [PrimaryKey("id")]
    public class MFG_JBMKSubSon : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// rynr
        /// </summary>
        /// <returns></returns>
        [DisplayName("rynr")]
        public string rynr { get; set; }
        /// <summary>
        /// gongxu
        /// </summary>
        /// <returns></returns>
        [DisplayName("gongxu")]
        public string gongxu { get; set; }
        /// <summary>
        /// shebei
        /// </summary>
        /// <returns></returns>
        [DisplayName("shebei")]
        public string shebei { get; set; }
        /// <summary>
        /// partcode
        /// </summary>
        /// <returns></returns>
        [DisplayName("partcode")]
        public string partcode { get; set; }
        /// <summary>
        /// 加工单
        /// </summary>
        /// <returns></returns>
        [DisplayName("加工单")]
        public string jgd { get; set; }
        /// <summary>
        /// 目标量
        /// </summary>
        /// <returns></returns>
        [DisplayName("目标量")]
        public string mbl { get; set; }
        /// <summary>
        /// 是否完成是
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否完成是")]
        public string sfwcs { get; set; }
        /// <summary>
        /// 是否完成否
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否完成否")]
        public string sfwcf { get; set; }
        /// <summary>
        /// 完成量
        /// </summary>
        /// <returns></returns>
        [DisplayName("完成量")]
        public string wcl { get; set; }
        /// <summary>
        /// 未完成量
        /// </summary>
        /// <returns></returns>
        [DisplayName("未完成量")]
        public string wwcl { get; set; }
        /// <summary>
        /// 系统完成量
        /// </summary>
        /// <returns></returns>
        [DisplayName("系统完成量")]
        public string xtwcl { get; set; }

        
        /// <summary>
        /// idx
        /// </summary>
        /// <returns></returns>
        [DisplayName("idx")]
        public int idx { get; set; }

        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// dbx
        /// </summary>
        /// <returns></returns>
        [DisplayName("dbx")]
        public string dbx { get; set; }
     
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

        /// <summary>
        /// 工装序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工装序号")]
        public string gzxh { get; set; }
        /// <summary>
        /// 刀具序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具序号")]
        public string djxh { get; set; }
        /// <summary>
        /// 检具序号
        /// </summary>
        /// <returns></returns>
        [DisplayName("检具序号")]
        public string jjxh { get; set; }
        /// <summary>
        /// 样件数
        /// </summary>
        /// <returns></returns>
        [DisplayName("样件数")]
        public string yjs { get; set; }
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