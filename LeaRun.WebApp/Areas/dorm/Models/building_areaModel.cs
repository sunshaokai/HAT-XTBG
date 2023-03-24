//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using LeaRun.Entity;
using System.Collections.Generic;

namespace LeaRun.WebApp
{
    /// <summary>
    /// building_area[区域表]
    /// </summary>
    [Description("building_areaModel[区域表]")]
    [PrimaryKey("id")]
    public class building_areaModel : building_area
    {
        public List<buildingModel> buildingList { get; set; }
        /// <summary>
        /// 总房间数
        /// </summary>
        public int zfjs { get; set; }
        /// <summary>
        /// 已使用房间数
        /// </summary>
        public int ysyfjs { get; set; }
        /// <summary>
        /// 剩余房间数
        /// </summary>
        public int syfjs { get; set; }
        /// <summary>
        /// 总床位数
        /// </summary>
        public int zcws { get; set; }
        /// <summary>
        /// 已使用床位数
        /// </summary>
        public int ysycws { get; set; }
        /// <summary>
        /// 剩余床位数
        /// </summary>
        public int sycws { get; set; }
        /// <summary>
        /// 入住率
        /// </summary>
        public decimal rzl { get; set; }
        /// <summary>
        /// 房间使用率
        /// </summary>
        public decimal fjsyl { get; set; }
        /// <summary>
        /// 床位使用率
        /// </summary>
        public decimal cwsyl { get; set; }
    }
}