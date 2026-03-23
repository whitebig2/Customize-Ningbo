using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_监测因子
    /// </summary>
    public partial class WryzxjcJcyz
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 因子编号
        /// </summary>
        public string Yzbh { get; set; }
        /// <summary>
        /// 因子名称
        /// </summary>
        public string Yzmc { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Dw { get; set; }
        /// <summary>
        /// 是否折算因子
        /// </summary>
        public string Sfzsyz { get; set; }
        /// <summary>
        /// 国标编码
        /// </summary>
        public string Gbbm { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 排序号
        /// </summary>
        public string Pxh { get; set; }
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
