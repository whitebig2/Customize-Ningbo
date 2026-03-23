using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_危险废物名录
    /// </summary>
    public partial class GfglWxfwml
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 名录版本
        /// </summary>
        public string Mlbb { get; set; }
        /// <summary>
        /// 废物类别
        /// </summary>
        public string Fwlb { get; set; }
        /// <summary>
        /// 行业来源
        /// </summary>
        public string Hyly { get; set; }
        /// <summary>
        /// 废物代码
        /// </summary>
        public string Fwdm { get; set; }
        /// <summary>
        /// 危险废物
        /// </summary>
        public string Wxfw { get; set; }
        /// <summary>
        /// 危险特性
        /// </summary>
        public string Wxtx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
    }
}
