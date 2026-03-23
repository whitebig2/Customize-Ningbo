using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 监督性监测_无组织_手工数据
    /// </summary>
    public partial class JdxjcWzzSgsj
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 任务ID
        /// </summary>
        public string Rwid { get; set; }
        /// <summary>
        /// 企业ID
        /// </summary>
        public string Qyid { get; set; }
        /// <summary>
        /// 监测类型
        /// </summary>
        public string Jclx { get; set; }
        /// <summary>
        /// 排放设备ID
        /// </summary>
        public string Pfsbid { get; set; }
        /// <summary>
        /// 监测点ID
        /// </summary>
        public string Jcdid { get; set; }
        /// <summary>
        /// 监测项目ID
        /// </summary>
        public string Jcxmid { get; set; }
        /// <summary>
        /// 监测方法ID
        /// </summary>
        public string Jcffid { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string Sbmc { get; set; }
        /// <summary>
        /// 设备序号
        /// </summary>
        public string Sbxh { get; set; }
        /// <summary>
        /// 生产厂商
        /// </summary>
        public string Sccs { get; set; }
        /// <summary>
        /// 是否监测排放 0 比对，1排放
        /// </summary>
        public string Sfjcpf { get; set; }
        /// <summary>
        /// 是否比对 1比对，0排放
        /// </summary>
        public string Sfbd { get; set; }
        /// <summary>
        /// 废气流量
        /// </summary>
        public string Fqll { get; set; }
        /// <summary>
        /// 废气温度 （废气与废水的温度）
        /// </summary>
        public string Fqwd { get; set; }
        /// <summary>
        /// 废气湿度
        /// </summary>
        public string Fqsd { get; set; }
        /// <summary>
        /// 废气含氧量
        /// </summary>
        public string Fqhyl { get; set; }
        /// <summary>
        /// 废气流速
        /// </summary>
        public string Fqls { get; set; }
        /// <summary>
        /// 废气生成符合
        /// </summary>
        public string Fqscfh { get; set; }
        /// <summary>
        /// 废气实测结果
        /// </summary>
        public string Fqsc { get; set; }
        /// <summary>
        /// 废气折算结果/废气比对自动平均值
        /// </summary>
        public string Fqzs { get; set; }
        /// <summary>
        /// 废水流量
        /// </summary>
        public string Fsll { get; set; }
        /// <summary>
        /// 废水工作负荷
        /// </summary>
        public string Fsgzfh { get; set; }
        /// <summary>
        /// 废水进口浓度
        /// </summary>
        public string Fsjcjg { get; set; }
        /// <summary>
        /// 无组织风向
        /// </summary>
        public string Wzzfx { get; set; }
        /// <summary>
        /// 无组织风速
        /// </summary>
        public string Wzzfs { get; set; }
        /// <summary>
        /// 无组织温度
        /// </summary>
        public string Wzzwd { get; set; }
        /// <summary>
        /// 无组织压力
        /// </summary>
        public string Wzzyl { get; set; }
        /// <summary>
        /// 无组织监测结果
        /// </summary>
        public string Wzzjcjg { get; set; }
        /// <summary>
        /// 环境空气湿度
        /// </summary>
        public string Hjkqsd { get; set; }
        /// <summary>
        /// 环境空气气温
        /// </summary>
        public string Hjkqqw { get; set; }
        /// <summary>
        /// 环境空气气压
        /// </summary>
        public string Hjkqqy { get; set; }
        /// <summary>
        /// 环境空气风速
        /// </summary>
        public string Hjkqfs { get; set; }
        /// <summary>
        /// 环境空气风向
        /// </summary>
        public string Hjkqfx { get; set; }
        /// <summary>
        /// 地表水流量
        /// </summary>
        public string Dbsll { get; set; }
        /// <summary>
        /// 地表水感官描述
        /// </summary>
        public string Dbsggms { get; set; }
        /// <summary>
        /// 地表水有无漂浮物
        /// </summary>
        public string Dbsywpfw { get; set; }
        /// <summary>
        /// 地表水有无油
        /// </summary>
        public string Dbsywy { get; set; }
        /// <summary>
        /// 地下水井深
        /// </summary>
        public string Dxsjs { get; set; }
        /// <summary>
        /// 地下水水位
        /// </summary>
        public string Dxssw { get; set; }
        /// <summary>
        /// 土壤采样深度
        /// </summary>
        public string Trcysd { get; set; }
        /// <summary>
        /// 土壤pH值
        /// </summary>
        public string Trdzw { get; set; }
        /// <summary>
        /// 土壤颜色
        /// </summary>
        public string Trtrys { get; set; }
        /// <summary>
        /// 土壤水分
        /// </summary>
        public string Trsf { get; set; }
        /// <summary>
        /// 土壤利用类型
        /// </summary>
        public string Trtrlyqk { get; set; }
        /// <summary>
        /// 噪声声源
        /// </summary>
        public string Zssy { get; set; }
        /// <summary>
        /// 噪声风速
        /// </summary>
        public string Zsfs { get; set; }
        /// <summary>
        /// 对应任务企业表的ID
        /// </summary>
        public string Rwqyid { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Fszs { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public string Idx { get; set; }
        /// <summary>
        /// 是否超标
        /// </summary>
        public string Sfcb { get; set; }
        /// <summary>
        /// 周边环境监测结果
        /// </summary>
        public string Zbhjjcjg { get; set; }
        /// <summary>
        /// 噪声监测结果
        /// </summary>
        public string Zsjcjg { get; set; }
        /// <summary>
        /// 指标项目id
        /// </summary>
        public string Zbxmid { get; set; }
        /// <summary>
        /// 监测日期
        /// </summary>
        public string Jcrq { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 排放设备名称
        /// </summary>
        public string Pfsbmc { get; set; }
        /// <summary>
        /// 监测点名称
        /// </summary>
        public string Jcdmc { get; set; }
        /// <summary>
        /// 监测项目名称
        /// </summary>
        public string Jcxmmc { get; set; }
        /// <summary>
        /// 检测方法名称
        /// </summary>
        public string Jcffmc { get; set; }
        /// <summary>
        /// 指标项目名称
        /// </summary>
        public string Zbxmmc { get; set; }
        /// <summary>
        /// 排放数据结果集合
        /// </summary>
        public string Pfjg { get; set; }
        /// <summary>
        /// 比对排放同时选中1
        /// </summary>
        public string Bdbf { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Synciud { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string Synctime { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Syncprocode { get; set; }
        /// <summary>
        /// 周边环境噪声夜间是否超标
        /// </summary>
        public string Zsjcjgy { get; set; }
        /// <summary>
        /// 废气排放速率
        /// </summary>
        public string Fqsl { get; set; }
        /// <summary>
        /// 速率限值
        /// </summary>
        public string Slxz { get; set; }
        /// <summary>
        /// 速率超标倍数
        /// </summary>
        public string Slcbbs { get; set; }
        /// <summary>
        /// 废气比对平均值上限指标
        /// </summary>
        public string Sxzb { get; set; }
        /// <summary>
        /// 废气比对平均值下限指标
        /// </summary>
        public string Xxzb { get; set; }
        /// <summary>
        /// 不检测原因
        /// </summary>
        public string Bjcyy { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Sfpj { get; set; }
        /// <summary>
        /// 超标倍数
        /// </summary>
        public string Cbbs { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Pfkbh { get; set; }
        /// <summary>
        /// 暂无
        /// </summary>
        public string Pqtbh { get; set; }
    }
}
