//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// PMC_ProductionGreenLight[生产绿灯]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.06.20 11:13</date>
    /// </author>
    /// </summary>
    [Description("PMC_ProductionGreenLight[生产绿灯]")]
    [PrimaryKey("id")]
    public class PMC_ProductionGreenLight : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售单号")]
        public string salesord { get; set; }
        /// <summary>
        /// 件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("件码")]
        public string itemnum { get; set; }
        /// <summary>
        /// 工序
        /// </summary>
        /// <returns></returns>
        [DisplayName("工序")]
        public string process { get; set; }
        /// <summary>
        /// 30
        /// </summary>
        /// <returns></returns>
        [DisplayName("30")]
        public string processdesc { get; set; }
        /// <summary>
        /// 调试件
        /// </summary>
        /// <returns></returns>
        [DisplayName("调试件")]
        public string tsjs { get; set; }


        /// <summary>
        /// 正负值
        /// </summary>
        /// <returns></returns>
        [DisplayName("调试件")]
        public string zfnum { get; set; }

        /// <summary>
        /// 客户交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户交期")]
        public string khjq { get; set; }
        /// <summary>
        /// 交量
        /// </summary>
        /// <returns></returns>
        [DisplayName("交量")]
        public string jlsl { get; set; }

        /// <summary>
        /// PR
        /// </summary>
        /// <returns></returns>
        [DisplayName("PR")]
        public string PR { get; set; }
        /// <summary>
        /// TimeDS
        /// </summary>
        /// <returns></returns>
        [DisplayName("TimeDS")]
        public string TimeDS { get; set; }

        /// <summary>
        /// 预计结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("yjtime")]
        public string yjtime { get; set; }
        /// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户名称")]
        public string custemname { get; set; }
        /// <summary>
        /// 加工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("加工号")]
        public string salenum { get; set; }
        /// <summary>
        /// 人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员")]
        public int? staff { get; set; }
        /// <summary>
        /// qdkd
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkd")]
        public int? qdkd { get; set; }
        /// <summary>
        /// qadpmc
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmc")]
        public int? qadpmc { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public int? materials { get; set; }

        /// <summary>
        /// 录入信息
        /// </summary>
        /// <returns></returns>
        [DisplayName("录入信息")]
        public int? ddjqad { get; set; }
        /// <summary>
        /// 工艺发布
        /// </summary>
        /// <returns></returns>
        [DisplayName("工艺发布")]
        public int? gyfb { get; set; }

        /// <summary>
        /// mbom
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbom")]
        public int? mbom { get; set; }
        /// <summary>
        /// jmqad
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqad")]
        public int? jmqad { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public int? equipment { get; set; }
        /// <summary>
        /// PFMEA
        /// </summary>
        /// <returns></returns>
        [DisplayName("PFMEA")]
        public int? pfmea { get; set; }
        /// <summary>
        /// GNG检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("GNG检具")]
        public int? gng { get; set; }
        /// <summary>
        /// 在线检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("在线检具")]
        public int? gngg { get; set; }
        /// <summary>
        /// 下订单
        /// </summary>
        /// <returns></returns>
        [DisplayName("下订单")]
        public int? xdd { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        /// <returns></returns>
        [DisplayName("环境")]
        public int? environment { get; set; }
        /// <summary>
        /// 安全
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全")]
        public int? safety { get; set; }
        /// <summary>
        /// 图纸
        /// </summary>
        /// <returns></returns>
        [DisplayName("图纸")]
        public int? drawing { get; set; }
        /// <summary>
        /// 可进入排产
        /// </summary>
        /// <returns></returns>
        [DisplayName("可进入排产")]
        public int? kjrpc { get; set; }
        /// <summary>
        /// 程序
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序")]
        public int? procedures { get; set; }
        /// <summary>
        /// 人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员")]
        public string staffremark { get; set; }
        /// <summary>
        /// 材料
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料")]
        public string materialsremark { get; set; }
        /// <summary>
        /// 自检表
        /// </summary>
        /// <returns></returns>
        [DisplayName("自检表")]
        public string gngsremark { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备")]
        public string equipmentremark { get; set; }


        /// <summary>
        /// ECNJL
        /// </summary>
        /// <returns></returns>
        [DisplayName("ECNJL")]
        public string ECNJL { get; set; }

        /// <summary>
        /// 刀具
        /// </summary>
        /// <returns></returns>
        [DisplayName("刀具")]
        public string toolingremark { get; set; }
        /// <summary>
        /// 工装夹具
        /// </summary>
        /// <returns></returns>
        [DisplayName("工装夹具")]
        public string fixtureremark { get; set; }
        /// <summary>
        /// SOP
        /// </summary>
        /// <returns></returns>
        [DisplayName("SOP")]
        public string sopremark { get; set; }
        /// <summary>
        /// qadpmcremark
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmcremark")]
        public string qadpmcremark { get; set; }
        /// <summary>
        /// PFMEA
        /// </summary>
        /// <returns></returns>
        [DisplayName("PFMEA")]
        public string pfmearemark { get; set; }
        /// <summary>
        /// GNG检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("GNG检具")]
        public string gngremark { get; set; }
        /// <summary>
        /// 在线检具
        /// </summary>
        /// <returns></returns>
        [DisplayName("在线检具")]
        public string gnggremark { get; set; }
        /// <summary>
        /// 下订单
        /// </summary>
        /// <returns></returns>
        [DisplayName("下订单")]
        public string xddremark { get; set; }
        /// <summary>
        /// 控制计划
        /// </summary>
        /// <returns></returns>
        [DisplayName("控制计划")]
        public string kzjhremark { get; set; }
        /// <summary>
        /// 环境
        /// </summary>
        /// <returns></returns>
        [DisplayName("环境")]
        public string environmentremark { get; set; }



        /// <summary>
        /// 材料是否在库
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料是否在库")]
        public string Satess { get; set; }
        /// <summary>
        /// 材料PR
        /// </summary>
        /// <returns></returns>
        [DisplayName("材料PR")]
        public string clpr { get; set; }

        /// <summary>
        /// 安全
        /// </summary>
        /// <returns></returns>
        [DisplayName("安全")]
        public string safetyremark { get; set; }
        /// <summary>
        /// 图纸
        /// </summary>
        /// <returns></returns>
        [DisplayName("图纸")]
        public string drawingremark { get; set; }
        /// <summary>
        /// 程序
        /// </summary>
        /// <returns></returns>
        [DisplayName("程序")]
        public string proceduresremark { get; set; }

        /// <summary>
        /// 录入信息remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("录入信息remark")]
        public string ddjqadremark { get; set; }
        /// <summary>
        /// 工艺费用remark
        /// </summary>
        /// <returns></returns>
        [DisplayName("工艺费用remark")]
        public string gyfbremark { get; set; }
        /// <summary>
        /// mbomremark
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbomremark")]
        public string mbomremark { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbomremark")]
        public string Ordertype { get; set; }
        /// <summary>
        /// 优先级别
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbomremark")]
        public string Prioritylevel { get; set; }
        /// <summary>
        /// 件码QADremark
        /// </summary>
        /// <returns></returns>
        [DisplayName("件码QADremark")]
        public string jmqadremark { get; set; }
        /// <summary>
        /// 启动开灯
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkdremark")]
        public string qdkdremark { get; set; }
        /// <summary>
        /// 可进入排产
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpcremark")]
        public string kjrpcremark { get; set; }
        /// <summary>
        /// 排产
        /// </summary>
        /// <returns></returns>
        [DisplayName("排产")]
        public int? pc { get; set; }
        /// <summary>
        /// 05
        /// </summary>
        /// <returns></returns>
        [DisplayName("05")]
        public string pcremark { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 04
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否同意")]
        public string Isok { get; set; }
        /// <summary>
        /// 国内订单ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("国内订单ID")]
        public string stateReason { get; set; }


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

        #region 时间字段

        /// <summary>
        /// qdkdtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkdtime")]
        public string qdkdtime { get; set; }

        /// <summary>
        /// qdkdendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("qdkdendtime")]
        public string qdkdendtime { get; set; }
        /// <summary>
        /// qadpmctime
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmctime")]
        public string qadpmctime { get; set; }

        /// <summary>
        /// qadpmcendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("qadpmcendtime")]
        public string qadpmcendtime { get; set; }
        /// <summary>
        /// kjrpctime
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpctime")]
        public string kjrpctime { get; set; }

        /// <summary>
        /// kjrpcendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("kjrpcendtime")]
        public string kjrpcendtime { get; set; }
        /// <summary>
        /// stafftime
        /// </summary>
        /// <returns></returns>
        [DisplayName("stafftime")]
        public string stafftime { get; set; }

        /// <summary>
        /// staffendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("staffendtime")]
        public string staffendtime { get; set; }

        /// <summary>
        /// materialstime
        /// </summary>
        /// <returns></returns>
        [DisplayName("materialstime")]
        public string materialstime { get; set; }

        /// <summary>
        /// materialsendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("materialsendtime")]
        public string materialsendtime { get; set; }
        /// <summary>
        /// equipmenttime
        /// </summary>
        /// <returns></returns>
        [DisplayName("equipmenttime")]
        public string equipmenttime { get; set; }
        /// <summary>
        /// equipmentendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("equipmentendtime")]
        public string equipmentendtime { get; set; }
        /// <summary>
        /// toolingtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("toolingtime")]
        public string toolingtime { get; set; }
        /// <summary>
        /// toolingendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("toolingendtime")]
        public string toolingendtime { get; set; }
        /// <summary>
        /// fixturetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("fixturetime")]
        public string fixturetime { get; set; }
        /// <summary>
        /// fixtureendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("fixtureendtime")]
        public string fixtureendtime { get; set; }
        /// <summary>
        /// soptime
        /// </summary>
        /// <returns></returns>
        [DisplayName("soptime")]
        public string soptime { get; set; }
        /// <summary>
        /// sopendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("sopendtime")]
        public string sopendtime { get; set; }
        /// <summary>
        /// pfmeatime
        /// </summary>
        /// <returns></returns>
        [DisplayName("pfmeatime")]
        public string pfmeatime { get; set; }
        /// <summary>
        /// pfmeaendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("pfmeaendtime")]
        public string pfmeaendtime { get; set; }

        /// <summary>
        /// gngtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngtime")]
        public string gngtime { get; set; }
        /// <summary>
        /// gngendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngendtime")]
        public string gngendtime { get; set; }

        /// <summary>
        /// kzjhtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("kzjhtime")]
        public string kzjhtime { get; set; }
        /// <summary>
        /// kzjhendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("kzjhendtime")]
        public string kzjhendtime { get; set; }

        /// <summary>
        /// gngstime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngstime")]
        public string gngstime { get; set; }
        /// <summary>
        /// gngsendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gngsendtime")]
        public string gngsendtime { get; set; }


        /// <summary>
        /// environmenttime
        /// </summary>
        /// <returns></returns>
        [DisplayName("environmenttime")]
        public string environmenttime { get; set; }
        /// <summary>
        /// environmentendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("environmentendtime")]
        public string environmentendtime { get; set; }
        /// <summary>
        /// safetytime
        /// </summary>
        /// <returns></returns>
        [DisplayName("safetytime")]
        public string safetytime { get; set; }
        /// <summary>
        /// safetyendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("safetyendtime")]
        public string safetyendtime { get; set; }

        /// <summary>
        /// drawingtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("drawingtime")]
        public string drawingtime { get; set; }
        /// <summary>
        /// drawingendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("drawingendtime")]
        public string drawingendtime { get; set; }

        /// <summary>
        /// procedurestime
        /// </summary>
        /// <returns></returns>
        [DisplayName("procedurestime")]
        public string procedurestime { get; set; }
        /// <summary>
        /// proceduresendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("proceduresendtime")]
        public string proceduresendtime { get; set; }

        /// <summary>
        /// ddjqadtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("ddjqadtime")]
        public string ddjqadtime { get; set; }
        /// <summary>
        /// ddjqadendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("ddjqadendtime")]
        public string ddjqadendtime { get; set; }

        /// <summary>
        /// gyfbtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gyfbtime")]
        public string gyfbtime { get; set; }
        /// <summary>
        /// gyfbendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gyfbendtime")]
        public string gyfbendtime { get; set; }

        /// <summary>
        /// mbomtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbomtime")]
        public string mbomtime { get; set; }
        /// <summary>
        /// mbomendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("mbomendtime")]
        public string mbomendtime { get; set; }

        /// <summary>
        /// jmqadtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqadtime")]
        public string jmqadtime { get; set; }
        /// <summary>
        /// jmqadendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("jmqadendtime")]
        public string jmqadendtime { get; set; }

        /// <summary>
        /// 10
        /// </summary>
        /// <returns></returns>
        [DisplayName("10")]
        public string pctime { get; set; }
        /// <summary>
        /// 20
        /// </summary>
        /// <returns></returns>
        [DisplayName("20")]
        public string pcendtime { get; set; }


        /// <summary>
        /// 40
        /// </summary>
        /// <returns></returns>
        [DisplayName("40")]
        public string OneName { get; set; }


        /// <summary>
        /// 填写件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("填写件码")]
        public string OneText { get; set; }
        /// <summary>
        /// pctime
        /// </summary>
        /// <returns></returns>
        [DisplayName("xddtime")]
        public string xddtime { get; set; }
        /// <summary>
        /// xddendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("xddendtime")]
        public string xddendtime { get; set; }
        /// <summary>
        /// gnggtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gnggtime")]
        public string gnggtime { get; set; }
        /// <summary>
        /// gnggendtime
        /// </summary>
        /// <returns></returns>
        [DisplayName("gnggendtime")]
        public string gnggendtime { get; set; }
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