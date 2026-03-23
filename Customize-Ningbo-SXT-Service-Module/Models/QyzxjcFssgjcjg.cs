using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_废水手工监测结果
    /// </summary>
    public partial class QyzxjcFssgjcjg
    {
        /// <summary>
        /// 监测结果编号
        /// </summary>
        public string Id { get; set; }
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
        /// 采样时间
        /// </summary>
        public DateTime? Cysj { get; set; }
        /// <summary>
        /// 限值上限
        /// </summary>
        public string Xzsx { get; set; }
        /// <summary>
        /// 限值下限
        /// </summary>
        public string Xzxx { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public string Cbbs { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 折算浓度
        /// </summary>
        public string Zsnd { get; set; }
        /// <summary>
        /// 超标原因
        /// </summary>
        public string Cbyy { get; set; }
        /// <summary>
        /// 是否超期
        /// </summary>
        public string Sfcq { get; set; }
        /// <summary>
        /// 频次值
        /// </summary>
        public string Pcz { get; set; }
        /// <summary>
        /// 频次单位（代码集：QYZXJC_RWPC）
        /// </summary>
        public string Pcdw { get; set; }
        /// <summary>
        /// 是否超标（1：是；0：否）
        /// </summary>
        public string Sfcb { get; set; }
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
        /// 是否停产（0：未停产；1：停产）
        /// </summary>
        public string Sftc { get; set; }
        /// <summary>
        /// 开始采样日期
        /// </summary>
        public DateTime? Ksrq { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string Cpmc { get; set; }
        /// <summary>
        /// 产品产量
        /// </summary>
        public string Cpcl { get; set; }
        /// <summary>
        /// 产品单位
        /// </summary>
        public string Cpdw { get; set; }
        /// <summary>
        /// 折算方式
        /// </summary>
        public string Zhsfs { get; set; }
        /// <summary>
        /// 折算系数
        /// </summary>
        public string Zsxs { get; set; }
        /// <summary>
        /// 单位产品基准量
        /// </summary>
        public string Dwcpjzl { get; set; }
        /// <summary>
        /// 计算公式
        /// </summary>
        public string Jsgs { get; set; }
        /// <summary>
        /// 是否采用单位产品基准量
        /// </summary>
        public string Sfsydwcpjzl { get; set; }
        /// <summary>
        /// 监测项目单位（代码集：QYZXJC_JCXMDW）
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
