using LeaRun.DataAccess.Attributes;

using LeaRun.Utilities;

using System;

using System.ComponentModel;

using System.ComponentModel.DataAnnotations;

using System.Text;



namespace LeaRun.Entity

{

    /// <summary> 

    /// OA_TemplateData[OA_TemplateData] 

    /// <author> 

    ///     <name>kyle.sun</name> 

    ///     <date>2019.03.04 09:56</date> 

    /// </author> 

    /// </summary> 

    [Description("OA_TemplateDataC[OA_TemplateDataC]")]

    [PrimaryKey("id")]

    public class OA_TemplateDataC : BaseEntity

    {

        #region 获取/设置 字段值 

        /// <summary> 

        /// id 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("id")]

        public string id { get; set; }
        /// <summary> 

        /// mainName 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("图纸名称")]

        public string mainName { get; set; }

        /// <summary> 

        /// 类型 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("类型")]

        public string Name { get; set; }

        /// <summary> 

        /// 尺寸序列号 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("尺寸序列号")]

        public string number { get; set; }

        /// <summary> 

        /// 尺寸代号 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("尺寸代号")]

        public string CodeName { get; set; }

        /// <summary> 

        /// 前缀 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("前缀")]

        public string prefix { get; set; }

        /// <summary> 

        /// 尺寸 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("尺寸")]

        public string size { get; set; }

        /// <summary> 

        /// 符号 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("符号")]

        public string Symbol { get; set; }

        /// <summary> 

        /// 公差 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("公差")]

        public string tolerance { get; set; }

        /// <summary> 

        /// 单位 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("单位")]

        public string Company { get; set; }

        /// <summary> 

        /// 备注 

        /// </summary> 

        /// <returns></returns> 

        [DisplayName("备注")]

        public string Remarks { get; set; }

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
