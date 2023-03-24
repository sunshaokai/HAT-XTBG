using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HSE
{
    [Description("HSE_Temperature[HSE_Temperature]")]
    [PrimaryKey("id")]
    public class HSE_Temperature : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("code")]
        public string code { get; set; }

        /// <summary>
        /// username
        /// </summary>
        /// <returns></returns>
        [DisplayName("username")]
        public string username { get; set; }

        /// <summary>
        /// classinfo
        /// </summary>
        /// <returns></returns>
        [DisplayName("classinfo")]
        public string classinfo { get; set; }

        /// <summary>
        /// uptemper
        /// </summary>
        /// <returns></returns>
        [DisplayName("uptemper")]
        public decimal? uptemper { get; set; }

        /// <summary>
        /// uptemperdatetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("uptemperdatetime")]
        public DateTime? uptemperdatetime { get; set; }

        /// <summary>
        /// downtemper
        /// </summary>
        /// <returns></returns>
        [DisplayName("downtemper")]
        public decimal? downtemper { get; set; }

        /// <summary>
        /// downtemperdatetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("downtemperdatetime")]
        public DateTime? downtemperdatetime { get; set; }

        /// <summary>
        /// workdate
        /// </summary>
        /// <returns></returns>
        [DisplayName("workdate")]
        public DateTime? workdate { get; set; }

    

        #region 扩展字段名
        [DisplayName("CreateDate")]
        public string CreateDate { get; set; }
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
        public string ModifyDate { get; set; }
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
            this.CreateDate = DateTime.Now.ToString("yyyy-MM-dd");
            //this.CreateUserId = ManageProvider.Provider.Current().UserId;
            //this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now.ToString("yyyy-MM-dd");
            //this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            //this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
