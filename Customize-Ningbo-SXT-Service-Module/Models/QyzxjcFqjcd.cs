using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_废气监测点
    /// </summary>
    public partial class QyzxjcFqjcd
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string JcdId { get; set; }
        /// <summary>
        /// 监测点名称
        /// </summary>
        public string Jcdmc { get; set; }
        /// <summary>
        /// 监测点编号
        /// </summary>
        public string Jcdbh { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 烟道形状
        /// </summary>
        public string Ydxz { get; set; }
        /// <summary>
        /// 监测断面面积
        /// </summary>
        public string Jcdptmj { get; set; }
        /// <summary>
        /// 长度
        /// </summary>
        public string Cd { get; set; }
        /// <summary>
        /// 宽度
        /// </summary>
        public string Kd { get; set; }
        /// <summary>
        /// 直径
        /// </summary>
        public string Zj { get; set; }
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
        /// 监测点位置
        /// </summary>
        public string Jcdwz { get; set; }
    }
}
