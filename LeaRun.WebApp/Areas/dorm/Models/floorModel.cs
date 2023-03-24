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
    /// floor_area[楼层表]
    /// </summary>
    [Description("floorModel[楼层表]")]
    [PrimaryKey("id")]
    public class floorModel : floor
    {
        public List<room> roomList { get; set; }
        /// <summary>
        /// 总床位数
        /// </summary>
        public int AllCapacity { get; set; }
        /// <summary>
        /// 已使用床位数
        /// </summary>
        public int AllUsed { get; set; }
    }
}