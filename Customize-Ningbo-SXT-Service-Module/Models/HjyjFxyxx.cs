using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急_风险源信息
    /// </summary>
    public partial class HjyjFxyxx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 污染源编码
        /// </summary>
        public string Wrybm { get; set; }
        /// <summary>
        /// 排污许可证编号
        /// </summary>
        public string Pwxkzbh { get; set; }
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
        /// 税务登记号
        /// </summary>
        public string Swdjh { get; set; }
        /// <summary>
        /// 风险源名称
        /// </summary>
        public string Fxymc { get; set; }
        /// <summary>
        /// 单位地址
        /// </summary>
        public string Dwdz { get; set; }
        /// <summary>
        /// 所属省份
        /// </summary>
        public string Sssf { get; set; }
        /// <summary>
        /// 所属地市
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 所属区县
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 所属街道
        /// </summary>
        public string Ssjd { get; set; }
        /// <summary>
        /// 风险源等级（代码集：HJYJ_FXYDJ）具体内容对应公共代码集接口中DMJBH=“HJYJ_FXYDJ”的值
        /// </summary>
        public string Fxdj { get; set; }
        /// <summary>
        /// 法人代表
        /// </summary>
        public string Frdb { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string Lxr { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string Lxdh { get; set; }
        /// <summary>
        /// 环保负责人
        /// </summary>
        public string Hbfzr { get; set; }
        /// <summary>
        /// 环保负责人电话
        /// </summary>
        public string Hbfzrdh { get; set; }
        /// <summary>
        /// 行业代码
        /// </summary>
        public string Hydm { get; set; }
        /// <summary>
        /// 行业名称
        /// </summary>
        public string Hymc { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 企业简介
        /// </summary>
        public string Qyjj { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 排序号
        /// </summary>
        public string Pxh { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
        /// <summary>
        /// 工业总产值（万元）
        /// </summary>
        public string Gyzcz { get; set; }
        /// <summary>
        /// 年生产时间（小时）
        /// </summary>
        public string Nscsj { get; set; }
        /// <summary>
        /// 厂区面积（m2）
        /// </summary>
        public string Cqmj { get; set; }
        /// <summary>
        /// 所在工业L园区名称
        /// </summary>
        public string Gyyqmc { get; set; }
        /// <summary>
        /// 生产情况
        /// </summary>
        public string Scqk { get; set; }
        /// <summary>
        /// 生产工艺
        /// </summary>
        public string Scgy { get; set; }
        /// <summary>
        /// 是否省环境安全重点监管企业
        /// </summary>
        public string Zdjgqy { get; set; }
        /// <summary>
        /// 卫生或安全防护距离是否符合要求
        /// </summary>
        public string Wsaqfhsffhyq { get; set; }
        /// <summary>
        /// 是否省级以上危险废物重点产生单位
        /// </summary>
        public string Wxfwzdcsdw { get; set; }
        /// <summary>
        /// 是否发生过突发环境事件
        /// </summary>
        public string Sftfhjsg { get; set; }
        /// <summary>
        /// 是否重大危险源
        /// </summary>
        public string Sfzdwxy { get; set; }
        /// <summary>
        /// 应急救援力量
        /// </summary>
        public string Yjjyll { get; set; }
        /// <summary>
        /// 第三方评估风险等级，对应公共代码集表代码集为HJYJ_FXPGDJ的码值
        /// </summary>
        public string Dsfpgfxdj { get; set; }
        /// <summary>
        /// 值班电话
        /// </summary>
        public string Zbdh { get; set; }
    }
}
