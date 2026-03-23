using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_废水在线监测结果
    /// </summary>
    public partial class QyzxjcFszxjcjg
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 监测点编号
        /// </summary>
        public string Jcdbh { get; set; }
        /// <summary>
        /// 工作负荷
        /// </summary>
        public string Gzfuhe { get; set; }
        /// <summary>
        /// 流量
        /// </summary>
        public string Liuliang { get; set; }
        /// <summary>
        /// 实测浓度
        /// </summary>
        public string Scnd { get; set; }
        /// <summary>
        /// 限值上限
        /// </summary>
        public string Xzsx { get; set; }
        /// <summary>
        /// 限值下限
        /// </summary>
        public string Xzxx { get; set; }
        /// <summary>
        /// 是否超标
        /// </summary>
        public string Sfcb { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public string Cbbs { get; set; }
        /// <summary>
        /// 折算浓度
        /// </summary>
        public string Zsnd { get; set; }
        /// <summary>
        /// 频次值几小时一次
        /// </summary>
        public string Pcz { get; set; }
        /// <summary>
        /// 超标原因
        /// </summary>
        public string Cbyy { get; set; }
        /// <summary>
        /// 监测时间
        /// </summary>
        public DateTime? Jcsj { get; set; }
        /// <summary>
        /// 监测日期
        /// </summary>
        public DateTime? Jcrq { get; set; }
        /// <summary>
        /// 监测点名称
        /// </summary>
        public string Jcdmc { get; set; }
        /// <summary>
        /// 监测项目名称
        /// </summary>
        public string Jcxmmc { get; set; }
        /// <summary>
        /// 未监测原因
        /// </summary>
        public string Wjcyy { get; set; }
        /// <summary>
        /// 是否停产（0：停产；1：停产）
        /// </summary>
        public string Sftc { get; set; }
        /// <summary>
        /// 监测项目单位
        /// </summary>
        public string Jcxmdw { get; set; }
        /// <summary>
        /// 实际折算浓度
        /// </summary>
        public string Sjzsnd { get; set; }
        /// <summary>
        /// 排放量计算折算浓度
        /// </summary>
        public string Pfljszsnd { get; set; }
    }
}
