using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_废气手工监测结果
    /// </summary>
    public partial class QyzxjcFqsgjcjg
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 监测点编号
        /// </summary>
        public string Jcdbh { get; set; }
        /// <summary>
        /// 温度
        /// </summary>
        public string Wendu { get; set; }
        /// <summary>
        /// 流速
        /// </summary>
        public string Liusu { get; set; }
        /// <summary>
        /// 生产负荷
        /// </summary>
        public string Scfuhe { get; set; }
        /// <summary>
        /// 含氧量
        /// </summary>
        public string Hanyangliang { get; set; }
        /// <summary>
        /// 湿度
        /// </summary>
        public string Shidu { get; set; }
        /// <summary>
        /// 流量
        /// </summary>
        public string Liuliang { get; set; }
        /// <summary>
        /// 实测浓度
        /// </summary>
        public string Scnd { get; set; }
        /// <summary>
        /// 折算浓度
        /// </summary>
        public string Zsnd { get; set; }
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
        /// 是否超标（0：达标；1：超标；）
        /// </summary>
        public string Sfcb { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public string Cbbs { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 是否超期（0：未超期；1：超期；）
        /// </summary>
        public string Sfcq { get; set; }
        /// <summary>
        /// 频次值
        /// </summary>
        public string Pcz { get; set; }
        /// <summary>
        /// 频次单位（代码集：XYPJ_PJDJ）
        /// </summary>
        public string Pcdw { get; set; }
        /// <summary>
        /// 超标原因
        /// </summary>
        public string Cbyy { get; set; }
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
        /// 是否停产（0：未停产；1：停产；）
        /// </summary>
        public string Sftc { get; set; }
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
    }
}
