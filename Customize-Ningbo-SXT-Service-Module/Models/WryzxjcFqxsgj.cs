using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 废气小时告警
    /// </summary>
    public partial class WryzxjcFqxsgj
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
        /// 浓度报警下限
        /// </summary>
        public decimal? Ndbjxx { get; set; }
        /// <summary>
        /// 浓度报警上限
        /// </summary>
        public decimal? Ndbjsx { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? Kssj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? Jssj { get; set; }
        /// <summary>
        /// 持续次数
        /// </summary>
        public decimal? Cxcs { get; set; }
        /// <summary>
        /// 交换时间
        /// </summary>
        public DateTime? Jhsj { get; set; }
        /// <summary>
        /// 告警值ID
        /// </summary>
        public string Gjid { get; set; }
        /// <summary>
        /// 告警值
        /// </summary>
        public decimal? Gjz { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public decimal? Cbbs { get; set; }
    }
}
