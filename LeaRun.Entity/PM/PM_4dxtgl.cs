//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 4D协同管理表
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.09.10 10:17</date>
    /// </author>
    /// </summary>
    [Description("4D协同管理表")]
    [PrimaryKey("OID")]
    public class PM_4dxtgl : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 背景资料
        /// </summary>
        /// <returns></returns>
        [DisplayName("背景资料")]
        public string BeiJingZiLiao { get; set; }
        /// <summary>
        /// CDT
        /// </summary>
        /// <returns></returns>
        [DisplayName("CDT")]
        public string CDT { get; set; }
        /// <summary>
        /// FID
        /// </summary>
        /// <returns></returns>
        [DisplayName("FID")]
        public int? FID { get; set; }
        /// <summary>
        /// FK_Dept
        /// </summary>
        /// <returns></returns>
        [DisplayName("FK_Dept")]
        public string FK_Dept { get; set; }
        /// <summary>
        /// FK_NY
        /// </summary>
        /// <returns></returns>
        [DisplayName("FK_NY")]
        public string FK_NY { get; set; }
        /// <summary>
        /// MyNum
        /// </summary>
        /// <returns></returns>
        [DisplayName("MyNum")]
        public int? MyNum { get; set; }
        /// <summary>
        /// OID
        /// </summary>
        /// <returns></returns>
        [DisplayName("OID")]
        public int? OID { get; set; }
        /// <summary>
        /// RDT
        /// </summary>
        /// <returns></returns>
        [DisplayName("RDT")]
        public string RDT { get; set; }
        /// <summary>
        /// Rec
        /// </summary>
        /// <returns></returns>
        [DisplayName("Rec")]
        public string Rec { get; set; }
        /// <summary>
        /// 发起时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起时间")]
        public string ShiJian { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string Title { get; set; }
        /// <summary>
        /// Emps
        /// </summary>
        /// <returns></returns>
        [DisplayName("Emps")]
        public string Emps { get; set; }
        /// <summary>
        /// 主题描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("主题描述")]
        public string ZhuTiMiaoShu { get; set; }
        /// <summary>
        /// 补充描述填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("补充描述填表人")]
        public string bcms_Checker { get; set; }
        /// <summary>
        /// 补充描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("补充描述")]
        public string bcms_Note { get; set; }
        /// <summary>
        /// 补充描述填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("补充描述填表时间")]
        public string bcms_RDT { get; set; }
        /// <summary>
        /// 技术意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("技术意见填表人")]
        public string js_Checker { get; set; }
        /// <summary>
        /// 技术意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("技术意见")]
        public string js_Note { get; set; }
        /// <summary>
        /// 技术意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("技术意见填表时间")]
        public string js_RDT { get; set; }
        /// <summary>
        /// 再次评审技术意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审技术意见填表人")]
        public string js2_Checker { get; set; }
        /// <summary>
        /// 再次评审技术意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审技术意见")]
        public string js2_Note { get; set; }
        /// <summary>
        /// 再次评审技术意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审技术意见填表时间")]
        public string js2_RDT { get; set; }
        /// <summary>
        /// 发起部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起部门名称")]
        public string FaQiBuMen { get; set; }
        /// <summary>
        /// 发起人名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("发起人名称")]
        public string FaQiRen { get; set; }
        /// <summary>
        /// 分公司初步意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("分公司初步意见填表人")]
        public string fgs_Checker { get; set; }
        /// <summary>
        /// 分公司初步意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("分公司初步意见")]
        public string fgs_Note { get; set; }
        /// <summary>
        /// 分公司初步意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("分公司初步意见填表时间")]
        public string fgs_RDT { get; set; }
        /// <summary>
        /// 项目部初步意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目部初步意见填表人")]
        public string xmb_Checker { get; set; }
        /// <summary>
        /// 项目部初步意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目部初步意见")]
        public string xmb_Note { get; set; }
        /// <summary>
        /// 项目部初步意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目部初步意见填表时间")]
        public string xmb_RDT { get; set; }
        /// <summary>
        /// 运营意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("运营意见填表人")]
        public string yy_Checker { get; set; }
        /// <summary>
        /// 运营意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("运营意见填表人")]
        public string yy_Note { get; set; }
        /// <summary>
        /// 运营意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("运营意见填表时间")]
        public string yy_RDT { get; set; }
        /// <summary>
        /// 再次评审运营意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审运营意见填表人")]
        public string yy2_Checker { get; set; }
        /// <summary>
        /// 再次评审运营意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审运营意见")]
        public string yy2_Note { get; set; }
        /// <summary>
        /// 再次评审运营意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审运营意见填表时间")]
        public string yy2_RDT { get; set; }
        /// <summary>
        /// 工程意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程意见填表人")]
        public string gc_Checker { get; set; }
        /// <summary>
        /// 工程意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程意见")]
        public string gc_Note { get; set; }
        /// <summary>
        /// 工程意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程意见填表时间")]
        public string gc_RDT { get; set; }
        /// <summary>
        /// 再次评审工程意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审工程意见填表人")]
        public string gc2_Checker { get; set; }
        /// <summary>
        /// 再次评审工程意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审工程意见")]
        public string gc2_Note { get; set; }
        /// <summary>
        /// 再次评审工程意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审工程意见填表时间")]
        public string gc2_RDT { get; set; }
        /// <summary>
        /// 处理结果填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理结果填表人")]
        public string cljg_Checker { get; set; }
        /// <summary>
        /// 处理结果
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理结果")]
        public string cljg_Note { get; set; }
        /// <summary>
        /// 处理结果填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理结果填表时间")]
        public string cljg_RDT { get; set; }
        /// <summary>
        /// 成本意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本意见填表人")]
        public string cb_Checker { get; set; }
        /// <summary>
        /// 成本意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本意见")]
        public string cb_Note { get; set; }
        /// <summary>
        /// 成本意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本意见填表时间")]
        public string cb_RDT { get; set; }
        /// <summary>
        /// 再次评审成本意见填表人
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审成本意见填表人")]
        public string cb2_Checker { get; set; }
        /// <summary>
        /// 再次评审成本意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审成本意见")]
        public string cb2_Note { get; set; }
        /// <summary>
        /// 再次评审成本意见填表时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("再次评审成本意见填表时间")]
        public string cb2_RDT { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            //this.OID = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            //this.OID = KeyValue;
                                            }
        #endregion
    }
}