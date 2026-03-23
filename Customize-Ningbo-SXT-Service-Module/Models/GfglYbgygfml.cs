using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_一般工业固废名录
    /// </summary>
    public partial class GfglYbgygfml
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 废物代码
        /// </summary>
        public string Fwdm { get; set; }
        /// <summary>
        /// 废物名称
        /// </summary>
        public string Fwmc { get; set; }
        /// <summary>
        /// 废物描述
        /// </summary>
        public string Fwms { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
    }
}
