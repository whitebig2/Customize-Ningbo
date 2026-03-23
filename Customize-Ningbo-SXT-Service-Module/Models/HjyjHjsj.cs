using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急环境事件
    /// </summary>
    public partial class HjyjHjsj
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string Sjmc { get; set; }
        /// <summary>
        /// 发生年份
        /// </summary>
        public int? Fsnf { get; set; }
        /// <summary>
        /// 发生季度
        /// </summary>
        public int? Fsjd { get; set; }
        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime? Fssj { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string Sssf { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 区县
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 事件级别（代码集：HJYJ_SJJB）
        /// </summary>
        public string Sjjb { get; set; }
        /// <summary>
        /// 事件描述
        /// </summary>
        public string Sjms { get; set; }
    }
}
