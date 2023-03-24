using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaRun.WindowsIot.EntityModel
{
    public class TSData
    {
        public int cmdId { get; set; }
        public int type { get; set; }
        public string ver { get; set; }
        public string seq { get; set; }
        public string time { get; set; }
        public string Topic { get; set; }
        public string gwSn { get; set; }//网关序列号
        public string csq { get; set; }//有 4G 模块的时候有
        public string cell_location { get; set; }//有 4G 模块的时候有
        public string gps_location { get; set; }//有 GPS 的时候有
        public string gps_time { get; set; } //有 GPS 的时候有
        public List<devList> devList { get; set; }

        public string IMEI { get; set; } //有 4G 模块的时候有,标识码
        public string GSN { get; set; } //有 4G 模块的时候有,标识码
        public string COPS { get; set; } //有 4G 模块的时候有，运营商
        public string netType { get; set; } //拨号网络类型
        public string wanMac { get; set; } //WAN 口 MAC 地址
        public string wlanMac { get; set; } //wifi MAC 地址
        public string softType { get; set; }  //产品软件型号

    }

    public class devList
    {
        public string devSn { get; set; }
        public string devSort { get; set; }
        public long ts { get; set; }
        public varList varList { get; set; }

    }
    public class varList
    {
        public float V100 { get; set; }
        public int? Q0 { get; set; }
        public int? M1 { get; set; }
        public string V200 { get; set; }

        #region 水表
        /// <summary>
        /// 瞬时流量
        /// </summary>
        public float ssll { get; set; }
        /// <summary>
        /// 瞬时流速
        /// </summary>
        public float ssls { get; set; }
        /// <summary>
        /// 正向累积数值整数
        /// </summary>
        public float zxljszzs { get; set; }
        /// <summary>
        /// 正想累计数值小数
        /// </summary>
        public float zxljszxs { get; set; }
        /// <summary>
        /// 反向累计数值整数
        /// </summary>
        public float fxljszzs { get; set; }
        /// <summary>
        /// 反向累计数值小数
        /// </summary>
        public float fxljszxs { get; set; }
        /// <summary>
        /// 流量百分比
        /// </summary>
        public float ljbfb { get; set; }
        #endregion

        #region DTZ178电表
        public float? DC00000000 { get; set; }
        public float? DC02010100 { get; set; }
        public float? DC02010200 { get; set; }
        public float? DC02010300 { get; set; }
        public float? DC02020100 { get; set; }
        public float? DC02020200 { get; set; }
        public float? DC02020300 { get; set; }
        public float? DC02030000 { get; set; }
        public float? DC02030100 { get; set; }
        public float? DC02030200 { get; set; }
        public float? DC02030300 { get; set; }
        public float? DC02040000 { get; set; }
        public float? DC02040100 { get; set; }
        public float? DC02040200 { get; set; }
        public float? DC02040300 { get; set; }
        public float? DC02050000 { get; set; }
        public float? DC02050100 { get; set; }
        public float? DC02050200 { get; set; }
        public float? DC02050300 { get; set; }
        public float? DC02060000 { get; set; }
        public float? DC02060100 { get; set; }
        public float? DC02060200 { get; set; }
        public float? DC02060300 { get; set; }
        public float? DC02800002 { get; set; }
        public float? DC02800004 { get; set; }
        public float? DC00010000 { get; set; }
        public float? DC00020000 { get; set; }

        #endregion
    }
}
