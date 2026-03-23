using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 行政处罚_基本信息
    /// </summary>
    public partial class XzcfJbxx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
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
        /// 所属地市
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 所属区县
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 年度
        /// </summary>
        public string Nd { get; set; }
        /// <summary>
        /// 填报时间
        /// </summary>
        public DateTime? Tbsj { get; set; }
        /// <summary>
        /// 处罚主体所属级别（代码集：XZCF_CFZTSSJB）
        /// </summary>
        public string Cfztssjb { get; set; }
        /// <summary>
        /// 调查机构
        /// </summary>
        public string Dcjg { get; set; }
        /// <summary>
        /// 立案号
        /// </summary>
        public string Lah { get; set; }
        /// <summary>
        /// 立案日期
        /// </summary>
        public DateTime? Larq { get; set; }
        /// <summary>
        /// 决定书文号
        /// </summary>
        public string Jdswh { get; set; }
        /// <summary>
        /// 填报单位联系人
        /// </summary>
        public string Tbdwlxr { get; set; }
        /// <summary>
        /// 填报单位联系电话
        /// </summary>
        public string Tbdwlxdh { get; set; }
        /// <summary>
        /// 当事人信息
        /// </summary>
        public string Dsrxx { get; set; }
        /// <summary>
        /// 当事人姓名
        /// </summary>
        public string Dsrxm { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string Sfzh { get; set; }
        /// <summary>
        /// 当事人性质
        /// </summary>
        public string Dsrxz { get; set; }
        /// <summary>
        /// 当事人名称
        /// </summary>
        public string Dsrmc { get; set; }
        /// <summary>
        /// 法定代表人
        /// </summary>
        public string Fddbr { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string Dz { get; set; }
        /// <summary>
        /// 办公电话
        /// </summary>
        public string Bgdh { get; set; }
        /// <summary>
        /// 手机
        /// </summary>
        public string Sj { get; set; }
        /// <summary>
        /// 主要违法行为（代码集：XZCF_ZYWFXW）
        /// </summary>
        public string Zywfxw { get; set; }
        /// <summary>
        /// 处罚依据
        /// </summary>
        public string Cfyj { get; set; }
        /// <summary>
        /// 处罚种类（代码集：XZCF_CFZL）
        /// </summary>
        public string Cfzl { get; set; }
        /// <summary>
        /// 罚款数额（万元）
        /// </summary>
        public decimal? Fkse { get; set; }
        /// <summary>
        /// 行政命令种类
        /// </summary>
        public string Xzmlzl { get; set; }
        /// <summary>
        /// 决定下达日期
        /// </summary>
        public DateTime? Jdxdrq { get; set; }
        /// <summary>
        /// 违法案件类型
        /// </summary>
        public string Wfajlx { get; set; }
        /// <summary>
        /// 结案情况
        /// </summary>
        public string Jaqk { get; set; }
        /// <summary>
        /// 附件
        /// </summary>
        public string Fj { get; set; }
        /// <summary>
        /// 作出决定的相关材料
        /// </summary>
        public string Zcjddxgc { get; set; }
    }
}
