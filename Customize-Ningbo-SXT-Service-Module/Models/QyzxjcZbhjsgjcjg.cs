using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_周边环境手工监测结果
    /// </summary>
    public partial class QyzxjcZbhjsgjcjg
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
        /// 实测浓度
        /// </summary>
        public string Scnd { get; set; }
        /// <summary>
        /// 超标原因
        /// </summary>
        public string Cbyy { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 采样时间
        /// </summary>
        public DateTime? Cysj { get; set; }
        /// <summary>
        /// 是否超标
        /// </summary>
        public string Sfcb { get; set; }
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
        /// 折算浓度
        /// </summary>
        public string Zsnd { get; set; }
        /// <summary>
        /// 频次值
        /// </summary>
        public string Pcz { get; set; }
        /// <summary>
        /// 频次单位
        /// </summary>
        public string Pcdw { get; set; }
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
        /// 是否超期
        /// </summary>
        public string Sfcq { get; set; }
        /// <summary>
        /// 湿度
        /// </summary>
        public string HjkqSd { get; set; }
        /// <summary>
        /// 气温
        /// </summary>
        public string HjkqQw { get; set; }
        /// <summary>
        /// 气压
        /// </summary>
        public string HjkqQy { get; set; }
        /// <summary>
        /// 风速
        /// </summary>
        public string HjkqFs { get; set; }
        /// <summary>
        /// 风向
        /// </summary>
        public string HjkqFx { get; set; }
        /// <summary>
        /// 流量
        /// </summary>
        public string DbsLl { get; set; }
        /// <summary>
        /// 感官描述
        /// </summary>
        public string DbsGgms { get; set; }
        /// <summary>
        /// 有无漂浮物
        /// </summary>
        public string DbsYwpfw { get; set; }
        /// <summary>
        /// 有无油
        /// </summary>
        public string DbsYwy { get; set; }
        /// <summary>
        /// 井深
        /// </summary>
        public string DxsJs { get; set; }
        /// <summary>
        /// 水位
        /// </summary>
        public string DxsSw { get; set; }
        /// <summary>
        /// 采样深度
        /// </summary>
        public string TrCysd { get; set; }
        /// <summary>
        /// 动植物
        /// </summary>
        public string TrDzw { get; set; }
        /// <summary>
        /// 土壤颜色
        /// </summary>
        public string TrTrys { get; set; }
        /// <summary>
        /// 水分
        /// </summary>
        public string TrSf { get; set; }
        /// <summary>
        /// 土壤利用情况
        /// </summary>
        public string TrTrlyqk { get; set; }
        /// <summary>
        /// 声源
        /// </summary>
        public string ZsSy { get; set; }
        /// <summary>
        /// 环境噪声风速
        /// </summary>
        public string ZsFs { get; set; }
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
