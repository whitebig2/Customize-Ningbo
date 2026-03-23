using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_废气排放口
    /// </summary>
    public partial class WryzxjcFqpfk
    {
        /// <summary>
        /// 污染源编码
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 排放口编码
        /// </summary>
        public string Pfkbm { get; set; }
        /// <summary>
        /// 排放口编码B
        /// </summary>
        public string Pfkbmb { get; set; }
        /// <summary>
        /// 排放口名称
        /// </summary>
        public string Pfkmc { get; set; }
        /// <summary>
        /// 气功能区类别编码
        /// </summary>
        public string Qgnqlbbm { get; set; }
        /// <summary>
        /// 排放口编号
        /// </summary>
        public string Pfkbh { get; set; }
        /// <summary>
        /// 排放口位置
        /// </summary>
        public string Pfkwz { get; set; }
        /// <summary>
        /// 排放口高度
        /// </summary>
        public string Pfkgd { get; set; }
        /// <summary>
        /// 出口内径
        /// </summary>
        public string Cknj { get; set; }
        /// <summary>
        /// 关注程度(1:重点,2:非重点,3:非污染源)
        /// </summary>
        public string Gzcd { get; set; }
        /// <summary>
        /// 排放口许可证编号
        /// </summary>
        public string Pfkxkzbh { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 排放情况编码（1在用，2停用，3撤除）
        /// </summary>
        public string Pfqkbm { get; set; }
        /// <summary>
        /// 燃料分类编码
        /// </summary>
        public string Rlflbm { get; set; }
        /// <summary>
        /// 燃烧方式编码
        /// </summary>
        public string Csfsbm { get; set; }
        /// <summary>
        /// 标志牌安装形式
        /// </summary>
        public string Bzpazxs { get; set; }
        /// <summary>
        /// 是否两控区(0:都不是；1:酸雨控制区；2:二氧化硫控制区；3:都是)
        /// </summary>
        public string Sflkq { get; set; }
        /// <summary>
        /// 排放口类型(1:工艺废气；2:燃烧废气)
        /// </summary>
        public string Pfklx { get; set; }
        /// <summary>
        /// 数采仪序号
        /// </summary>
        public string Scyxh { get; set; }
        /// <summary>
        /// 设计排放量
        /// </summary>
        public string Sjpfl { get; set; }
        /// <summary>
        /// 验收时间
        /// </summary>
        public string Yssj { get; set; }
        /// <summary>
        /// 采样方式
        /// </summary>
        public string Cyfs { get; set; }
        /// <summary>
        /// 流速测量位置
        /// </summary>
        public string Lsclwz { get; set; }
        /// <summary>
        /// 流速测量位置排气筒截面积
        /// </summary>
        public string Lsclwzpqtjmj { get; set; }
        /// <summary>
        /// 烟气采样位置
        /// </summary>
        public string Yqcywz { get; set; }
        /// <summary>
        /// 输送距离（m）
        /// </summary>
        public string Ssjl { get; set; }
        /// <summary>
        /// 通讯方式
        /// </summary>
        public string Txfs { get; set; }
        /// <summary>
        /// 通讯协议
        /// </summary>
        public string Txxy { get; set; }
        /// <summary>
        /// IP地址
        /// </summary>
        public string Ip { get; set; }
        /// <summary>
        /// 软件系统环境
        /// </summary>
        public string Rjxthj { get; set; }
        /// <summary>
        /// 设备出厂编号
        /// </summary>
        public string Ccbh { get; set; }
        /// <summary>
        /// 速度场系数
        /// </summary>
        public string Sdcxs { get; set; }
        /// <summary>
        /// 空气过量系数
        /// </summary>
        public string Kqglxs { get; set; }
        /// <summary>
        /// 皮托管系数K值
        /// </summary>
        public string Ptgxskz { get; set; }
        /// <summary>
        /// 行政区划编码
        /// </summary>
        public string Xzqhdm { get; set; }
        /// <summary>
        /// 联网状态（1表示在线，2表示通信中断，3表示未联网）
        /// </summary>
        public string Lwzt { get; set; }
        /// <summary>
        /// 交换时间
        /// </summary>
        public DateTime? Jhsj { get; set; }
    }
}
