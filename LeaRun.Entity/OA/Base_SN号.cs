//====//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    [Description("Base_SN∫≈")]
    [PrimaryKey("id")]
    public class Base_SN∫≈ : BaseEntity
    {
        #region ªÒ»°/…Ë÷√ ◊÷∂Œ÷µ
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        /// <summary>
        /// ¡œ≈Ã∫≈
        /// </summary>
        /// <returns></returns>
        [DisplayName("¡œ≈Ã∫≈")]
        public string ¡œ≈Ã∫≈ { get; set; }
        /// <summary>
        /// SN∫≈
        /// </summary>
        /// <returns></returns>
        [DisplayName("SN∫≈")]
        public string SN∫≈ { get; set; }
        /// <summary>
        /// time
        /// </summary>
        /// <returns></returns>
        [DisplayName("time")]
        public string time { get; set; }
      

        #endregion

    }
}