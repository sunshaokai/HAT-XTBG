//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    public class devGlys
    {
        /// <summary>
        /// 有功电量
        /// </summary>
        public decimal ygdl { get; set; }
        /// <summary>
        /// 无功电量
        /// </summary>
        public decimal wgdl { get; set; }
        /// <summary>
        /// 功率因数
        /// </summary>
        public decimal glys { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime rq { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string sbbh { get; set; }
      
    }
}