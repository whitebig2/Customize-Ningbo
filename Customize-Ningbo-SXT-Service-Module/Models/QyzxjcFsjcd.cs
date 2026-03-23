using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_废水监测点
    /// </summary>
    public partial class QyzxjcFsjcd
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string JcdId { get; set; }
        /// <summary>
        /// 排口/进口类型（代码集：QYZXJC_PKJKLX）
        /// </summary>
        public string Psklx { get; set; }
        /// <summary>
        /// 排水口编号
        /// </summary>
        public string Pskbh { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string Sheng { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string Shi { get; set; }
        /// <summary>
        /// 县
        /// </summary>
        public string Xian { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 排序序号
        /// </summary>
        public string JcdPx { get; set; }
        /// <summary>
        /// 监测点编号
        /// </summary>
        public string Jcdbh { get; set; }
        /// <summary>
        /// 监测点名称
        /// </summary>
        public string Jcdmc { get; set; }
        /// <summary>
        /// 是否现有排口或进口
        /// </summary>
        public string Sfxypkhjk { get; set; }
    }
}
