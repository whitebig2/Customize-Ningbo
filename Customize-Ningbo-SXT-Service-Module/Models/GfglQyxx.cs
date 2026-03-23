using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_企业信息
    /// </summary>
    public partial class GfglQyxx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 注册地址
        /// </summary>
        public string Zcdz { get; set; }
        /// <summary>
        /// 生产经营场所地址
        /// </summary>
        public string Scjycsdz { get; set; }
        /// <summary>
        /// 6位行政区划代码，参照GB/T 2260-2017
        /// </summary>
        public string Sssf { get; set; }
        /// <summary>
        /// 6位行政区划代码，参照GB/T 2260-2017
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 6位行政区划代码，参照GB/T 2260-2017
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 所属街道
        /// </summary>
        public string Ssjd { get; set; }
        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        public string Tyshxydm { get; set; }
        /// <summary>
        /// 组织机构代码
        /// </summary>
        public string Zzjgdm { get; set; }
        /// <summary>
        /// 营业执照注册号
        /// </summary>
        public string Yyzzzch { get; set; }
        /// <summary>
        /// 法定代表人
        /// </summary>
        public string Fddbr { get; set; }
        /// <summary>
        /// 法人电话
        /// </summary>
        public string Frdh { get; set; }
        /// <summary>
        /// 环保负责人
        /// </summary>
        public string Hbfzr { get; set; }
        /// <summary>
        /// 环保负责人电话
        /// </summary>
        public string Hbfzrdh { get; set; }
        /// <summary>
        /// 固废管理人
        /// </summary>
        public string Gfglr { get; set; }
        /// <summary>
        /// 固废管理人电话
        /// </summary>
        public string Gfglrdh { get; set; }
        /// <summary>
        /// 是否危废产生单位
        /// </summary>
        public string Sfwfcsdw { get; set; }
        /// <summary>
        /// 是否危废处置单位
        /// </summary>
        public string Sfwfczdw { get; set; }
        /// <summary>
        /// 是否运输单位
        /// </summary>
        public string Sfysdw { get; set; }
        /// <summary>
        /// 是否一般工业固废产生单位
        /// </summary>
        public string Sfybgygfcsdw { get; set; }
        /// <summary>
        /// 是否一般工业固废处置单位
        /// </summary>
        public string Sfybgygfczdw { get; set; }
        /// <summary>
        /// 是否医疗废物产生单位
        /// </summary>
        public string Sfylfwcsdw { get; set; }
        /// <summary>
        /// 是否医疗废物处置单位
        /// </summary>
        public string Sfylfwczdw { get; set; }
        /// <summary>
        /// 固废处置能力
        /// </summary>
        public string Gfcznl { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hydm { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hymc { get; set; }
        /// <summary>
        /// 邮政编码
        /// </summary>
        public string Yzbm { get; set; }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string Dzyx { get; set; }
        /// <summary>
        /// 投产日期
        /// </summary>
        public DateTime? Tcrq { get; set; }
        /// <summary>
        /// 经度，十进制的小数，小数点后保留6位，例如120.224709
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度，十进制的小数，小数点后保留6位，例如30.273295
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 总投资
        /// </summary>
        public decimal? Ztz { get; set; }
        /// <summary>
        /// 环保投资
        /// </summary>
        public decimal? Hbtz { get; set; }
        /// <summary>
        /// 是否重点源
        /// </summary>
        public string Sfzdy { get; set; }
        /// <summary>
        /// 隶属关系
        /// </summary>
        public string Lsgx { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为WRY_QYGM的码值
        /// </summary>
        public string Qygm { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为JGJB的码值
        /// </summary>
        public string Jgjb { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为WRY_ZCLX的码值
        /// </summary>
        public string Zclx { get; set; }
        /// <summary>
        /// 管辖归属
        /// </summary>
        public string Gxgs { get; set; }
        /// <summary>
        /// 所在工业园区
        /// </summary>
        public string Szgyyq { get; set; }
        /// <summary>
        /// 网址
        /// </summary>
        public string Wz { get; set; }
        /// <summary>
        /// 污染源介绍
        /// </summary>
        public string Wryjs { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为WRY_SCZT的码值
        /// </summary>
        public string Sczt { get; set; }
        /// <summary>
        /// 是否注销
        /// </summary>
        public string Sfzx { get; set; }
        /// <summary>
        /// 注销时间
        /// </summary>
        public DateTime? Zxsj { get; set; }
        /// <summary>
        /// 注销原因
        /// </summary>
        public string Zxyy { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
    }
}
