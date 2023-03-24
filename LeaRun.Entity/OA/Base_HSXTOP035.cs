using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("Base_HSXTOP035[Base_HSXTOP035]")]
    [PrimaryKey("id")]
    public  class Base_HSXTOP035 : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
       
        /// <summary>
        /// jm
        /// </summary>
        /// <returns></returns>
        [DisplayName("jm")]
        public string jm { get; set; }
        
        /// <summary>
        /// jgd
        /// </summary>
        /// <returns></returns>
        [DisplayName("jgd")]
        public string jgd { get; set; }
        /// <summary>
        /// qz
        /// </summary>
        /// <returns></returns>
        [DisplayName("qz")]
        public string qz { get; set; }
        /// <summary>
        /// hz
        /// </summary>
        /// <returns></returns>
        [DisplayName("hz")]
        public string hz { get; set; }
        /// <summary>
        /// hzgs
        /// </summary>
        /// <returns></returns>
        [DisplayName("hzgs")]
        public string hzgs { get; set; }
        /// <summary>
        /// xuha
        /// </summary>
        /// <returns></returns>
        [DisplayName("xuha")]
        public string xuha { get; set; }
        /// <summary>
        /// lph
        /// </summary>
        /// <returns></returns>
        [DisplayName("lph")]
        public string lph { get; set; }
        /// <summary>
        /// addtime 
        /// </summary>
        /// <returns></returns>
        [DisplayName("addtime")]
        public string addtime { get; set; }
      
    }
}
