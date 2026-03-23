using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_排口与因子关联表
    /// </summary>
    public partial class WryzxjcPkyzglb
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）
        /// </summary>
        public string Pkbh { get; set; }
        /// <summary>
        /// 因子编号（对应表T_SJZX_WRYZXJC_JCYZ的YZBH）
        /// </summary>
        public string Yzbh { get; set; }
        /// <summary>
        /// 排放标准
        /// </summary>
        public string Pfbz { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public decimal? Bzz { get; set; }
        /// <summary>
        /// 下限值
        /// </summary>
        public decimal? Xxz { get; set; }
        /// <summary>
        /// 下限运算符
        /// </summary>
        public string Xxysf { get; set; }
        /// <summary>
        /// 上限值
        /// </summary>
        public decimal? Sxz { get; set; }
        /// <summary>
        /// 上限运算符
        /// </summary>
        public string Sxysf { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
    }
}
