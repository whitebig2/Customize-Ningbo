using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_废气督办
    /// </summary>
    public partial class WryzxjcFsdb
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
        /// 督办原因
        /// </summary>
        public string Dbyy { get; set; }
        /// <summary>
        /// 督办次数
        /// </summary>
        public decimal? Cbcs { get; set; }
        /// <summary>
        /// 交换时间
        /// </summary>
        public DateTime? Jhsj { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public decimal? Cbbs { get; set; }
        /// <summary>
        /// 督办ID
        /// </summary>
        public string Dbid { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? Kssj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? Jssj { get; set; }
    }
}
