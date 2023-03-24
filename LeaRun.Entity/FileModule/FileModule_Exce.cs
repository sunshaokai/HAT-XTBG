using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.FileModule
{
    [Description("FileModule_Exce")]
    [PrimaryKey("id")]
    public class FileModule_Exce : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string Id { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string Name { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string DepartName { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工号")]
        public string Code { get; set; }
        /// <summary>
        /// 发证时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("发证时间")]
        public string FZTime { get; set; }
        /// <summary>
        /// 操作设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作设备")]
        public string CZSB { get; set; }
        /// <summary>
        /// 评价等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价等级")]
        public string PDDJ { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效期")]
        public string YXQ { get; set; }
        /// <summary>
        /// 证书编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("证书编号")]
        public string ZSBH { get; set; }

        /// <summary>
        /// MEPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("MEPZ")]
        public string MEPZ { get; set; }

        /// <summary>
        /// QAPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("QAPZ")]
        public string QAPZ { get; set; }

        /// <summary>
        /// CEOPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEOPZ")]
        public string CEOPZ { get; set; }


          /// <summary>
        /// MEPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("MEPZ")]
        public string MEBZ { get; set; }

        /// <summary>
        /// QAPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("QAPZ")]
        public string QABZ { get; set; }

        /// <summary>
        /// CEOPZ
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEOPZ")]
        public string CEOBZ { get; set; }
        #endregion
    }
}
