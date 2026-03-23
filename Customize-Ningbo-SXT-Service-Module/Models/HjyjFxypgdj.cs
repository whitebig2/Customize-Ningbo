using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急风险源评估等级
    /// </summary>
    public partial class HjyjFxypgdj
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 系统序号（对应风险源表的XH）
        /// </summary>
        public string Xtxh { get; set; }
        /// <summary>
        /// 风险源名称
        /// </summary>
        public string Fxymc { get; set; }
        /// <summary>
        /// 临界量比值（Q）等级
        /// </summary>
        public string Ljlbzdj { get; set; }
        /// <summary>
        /// 环境风险物质存量与临界量比值（Q）
        /// </summary>
        public decimal? Clyljlbz { get; set; }
        /// <summary>
        /// 风险控制水平（M）等级
        /// </summary>
        public string Fxkzspdj { get; set; }
        /// <summary>
        /// 风险控制水平（M）值
        /// </summary>
        public decimal? Fxkzsp { get; set; }
        /// <summary>
        /// 环境风险受体（E）评估
        /// </summary>
        public string Hjfxst { get; set; }
        /// <summary>
        /// 评估时间
        /// </summary>
        public DateTime? Pgsj { get; set; }
        /// <summary>
        /// 风险评估等级（代码集：HJYJ_FXPGDJ）具体内容对应公共代码集接口中DMJBH=HJYJ_FXPGDJ的值
        /// </summary>
        public string Fxdj { get; set; }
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
