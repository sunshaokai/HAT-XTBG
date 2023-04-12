using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaRun.WindowsIot.EntityModel
{
    public class TSDataNew
    {
        /// <summary>
        /// 通道 ID绑定到网关的设备号
        /// </summary>
        public int cid { get; set; }
        public int consum { get; set; }
        public int err { get; set; }
        /// <summary>
        /// 功能码
        /// </summary>
        public int func { get; set; }
        public int level { get; set; }
        /// <summary>
        /// 点表 ID用于记录点表文件
        /// </summary>
        public int ptid { get; set; }
        /// <summary>
        /// 设备 ID用于标识设备ID
        /// </summary>
        public string? did { get; set; }
        /// <summary>
        /// 网关 ID标识网关出厂 ID
        /// </summary>
        public string? gid { get; set; }
        /// <summary>
        /// 实时时间
        /// </summary>
        public string? time { get; set; }
        public Points? points { get; set; }
    }

    public class Points
    {
        #region 电表
        /// <summary>
        /// 正向有功电能总
        /// </summary>
        public float? zxygdnz { get; set; }
        /// <summary>
        /// 正向有功电能总报警信息，报警显示当前报警值恢复为1
        /// </summary>
        public int? zxygdnzbj { get; set; }
        /// <summary>
        /// 反向有功电能总
        /// </summary>
        public float? fxygdnz { get; set; }
        /// <summary>
        /// 正向有功总最大需量
        /// </summary>
        public string zxygzzdxl { get; set; }
        /// <summary>
        /// 反向有功总最大需量
        /// </summary>
        public string fxygzzdxl { get; set; }
        /// <summary>
        /// 正向有功电能峰
        /// </summary>
        public float? zxygdnf { get; set; }
        /// <summary>
        /// 正向有功电能平
        /// </summary>
        public float? zxygdnp { get; set; }
        /// <summary>
        /// 正向有功电能谷
        /// </summary>
        public float? zxygdng { get; set; }
        /// <summary>
        /// 反向有功电能峰
        /// </summary>
        public float? fxygdnf { get; set; }
        /// <summary>
        /// 反向有功电能平
        /// </summary>
        public float? fxygdnp { get; set; }
        /// <summary>
        /// 反向有功电能谷
        /// </summary>
        public float? fxygdng { get; set; }
        /// <summary>
        /// 组合无功1总电能
        /// </summary>
        public float? zhwg1zdn { get; set; }
        /// <summary>
        /// 组合无功2总电能
        /// </summary>
        public float? zhwg2zdn { get; set; }
        /// <summary>
        /// 瞬时有功总功率
        /// </summary>
        public float? ssygzgl { get; set; }
        #endregion
    }
}
