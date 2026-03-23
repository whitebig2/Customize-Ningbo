using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 废气告警确认信息
    /// </summary>
    public partial class WryzxjcFqgjqrxx
    {
        /// <summary>
        /// 排放口编码
        /// </summary>
        public string Pfkbm { get; set; }
        /// <summary>
        /// 污染物编码
        /// </summary>
        public string Wrwbm { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime? Rq { get; set; }
        /// <summary>
        /// 告警值
        /// </summary>
        public decimal? Gjz { get; set; }
        /// <summary>
        /// 最大浓度值
        /// </summary>
        public string Zdndz { get; set; }
        /// <summary>
        /// 持续次数
        /// </summary>
        public string Cxcs { get; set; }
        /// <summary>
        /// 核实情况超标原因
        /// </summary>
        public string Hsqkcbyy { get; set; }
        /// <summary>
        /// 超标小时记录
        /// </summary>
        public string Cbxsjl { get; set; }
        /// <summary>
        /// 超标核实超标原因内容
        /// </summary>
        public string Cbhscbyynr { get; set; }
        /// <summary>
        /// 生成记录时间
        /// </summary>
        public DateTime? Scjlsj { get; set; }
        /// <summary>
        /// 核实人
        /// </summary>
        public string Hsr { get; set; }
        /// <summary>
        /// 核实时间
        /// </summary>
        public DateTime? Hssj { get; set; }
        /// <summary>
        /// 是否恢复正常
        /// </summary>
        public string Sfhfzc { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public string Cbbs { get; set; }
        /// <summary>
        /// UIID
        /// </summary>
        public string Dcuiid { get; set; }
        /// <summary>
        /// 交换时间
        /// </summary>
        public DateTime? Jhsj { get; set; }
        /// <summary>
        /// 入库时间
        /// </summary>
        public DateTime? Rksj { get; set; }
        /// <summary>
        /// JHZT
        /// </summary>
        public string Jhzt { get; set; }
        /// <summary>
        /// 重点超标
        /// </summary>
        public string Zdcb { get; set; }
    }
}
