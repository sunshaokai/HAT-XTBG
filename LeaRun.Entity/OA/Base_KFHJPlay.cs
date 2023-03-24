using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("Base_KFHJPlay[Base_KFHJPlay]")]
    [PrimaryKey("id")]
    public  class Base_KFHJPlay : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        /// <summary>
        /// rkpch
        /// </summary>
        /// <returns></returns>
        [DisplayName("rkpch")]
        public string rkpch { get; set; }

        /// <summary>
        /// lph
        /// </summary>
        /// <returns></returns>
        [DisplayName("lph")]
        public string lph { get; set; }
        /// <summary>
        /// yclzt
        /// </summary>
        /// <returns></returns>
        [DisplayName("yclzt")]
        public string yclzt { get; set; }
        /// <summary>
        /// zl
        /// </summary>
        /// <returns></returns>
        [DisplayName("zl")]
        public string zl { get; set; }
        /// <summary>
        /// jgd
        /// </summary>
        /// <returns></returns>
        [DisplayName("jgd")]
        public string jgd { get; set; }

        /// <summary>
        /// yclgys
        /// </summary>
        /// <returns></returns>
        [DisplayName("yclgys")]
        public string yclgys { get; set; }

        /// <summary>
        /// yclgg
        /// </summary>
        /// <returns></returns>
        [DisplayName("yclgg")]
        public string yclgg { get; set; }


    }
}
