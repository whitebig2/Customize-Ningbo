using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_企业基本信息
    /// </summary>
    public partial class QyzxjcQyjbxx
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 单位编码
        /// </summary>
        public string Qybm { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 曾用名
        /// </summary>
        public string Cym { get; set; }
        /// <summary>
        /// 社会服务码
        /// </summary>
        public string Shfwm { get; set; }
        /// <summary>
        /// 组织机构代码
        /// </summary>
        public string Zzjgdm { get; set; }
        /// <summary>
        /// 企业类别（代码集：QYZXJC_QYLB）
        /// </summary>
        public string Qylb { get; set; }
        /// <summary>
        /// 注册类型代码（代码集：ZCLX）
        /// </summary>
        public string Zclxdm { get; set; }
        /// <summary>
        /// 企业规模代码（代码集：QYZXJC_QYGM）
        /// </summary>
        public string Qygmdm { get; set; }
        /// <summary>
        /// 行政区划代码（省）
        /// </summary>
        public string Xzqhdmsheng { get; set; }
        /// <summary>
        /// 行政区划代码（市）
        /// </summary>
        public string Xzqhdmshi { get; set; }
        /// <summary>
        /// 行政区划代码（县）
        /// </summary>
        public string Xzqhdmxian { get; set; }
        /// <summary>
        /// 企业详细地址（乡镇）
        /// </summary>
        public string Qyxxdzxz { get; set; }
        /// <summary>
        /// 企业详细地址
        /// </summary>
        public string Qyxxdz { get; set; }
        /// <summary>
        /// 企业邮政编码
        /// </summary>
        public string Qyyzbm { get; set; }
        /// <summary>
        /// 企业中心经度（度）
        /// </summary>
        public string Qyzxjddu { get; set; }
        /// <summary>
        /// 企业中心经度（分）
        /// </summary>
        public string Qyzxjdfen { get; set; }
        /// <summary>
        /// 企业中心经度（秒）
        /// </summary>
        public string Qyzxjdmiao { get; set; }
        /// <summary>
        /// 企业中心纬度（度）
        /// </summary>
        public string Qyzxwddu { get; set; }
        /// <summary>
        /// 企业中心纬度（分）
        /// </summary>
        public string Qyzxwdfen { get; set; }
        /// <summary>
        ///  企业中心纬度（秒）
        /// </summary>
        public string Qyzxwdmiao { get; set; }
        /// <summary>
        /// 环保联系人姓名
        /// </summary>
        public string Hblxrxm { get; set; }
        /// <summary>
        /// 环保联系人电话
        /// </summary>
        public string Hblxrdh { get; set; }
        /// <summary>
        /// 环保联系人手机号
        /// </summary>
        public string Hblxrsjh { get; set; }
        /// <summary>
        /// 环保联系人电子邮箱
        /// </summary>
        public string Hblxrdzyx { get; set; }
        /// <summary>
        /// 环保联系人传真
        /// </summary>
        public string Hblxrcz { get; set; }
        /// <summary>
        /// 单位平面示意图存放位置
        /// </summary>
        public string Dwpmsytcfwz { get; set; }
        /// <summary>
        /// 企业网址
        /// </summary>
        public string Qywz { get; set; }
        /// <summary>
        /// 法人代表姓名
        /// </summary>
        public string Frdbxm { get; set; }
        /// <summary>
        /// 企业类型（代码集：QYZXJC_QYLX）
        /// </summary>
        public string Qylx { get; set; }
        /// <summary>
        /// 流域（代码集：QYZXJC_LY）
        /// </summary>
        public string Ly { get; set; }
        /// <summary>
        /// 海域（代码集：QYZXJC_HY）
        /// </summary>
        public string Hy { get; set; }
        /// <summary>
        /// 南水北调（代码集：QYZXJC_NSBD）
        /// </summary>
        public string Nsbd { get; set; }
        /// <summary>
        /// 三峡库区（代码集：QYZXJC_SXKQ）
        /// </summary>
        public string Sxkq { get; set; }
        /// <summary>
        /// 三区十群
        /// </summary>
        public string Lkq { get; set; }
        /// <summary>
        /// 所属集团
        /// </summary>
        public string Ssjt { get; set; }
        /// <summary>
        /// 自定义属性（代码集：QYZXJC_ZDYSX）
        /// </summary>
        public string Zdysx { get; set; }
        /// <summary>
        /// 污染源类别
        /// </summary>
        public string Wrylb { get; set; }
        /// <summary>
        /// 建成投产年月
        /// </summary>
        public string Jctcny { get; set; }
        /// <summary>
        /// 排污许可证编号
        /// </summary>
        public string Pwxkzbh { get; set; }
        /// <summary>
        /// 排污许可证发证日期
        /// </summary>
        public string Pwxkzfzrq { get; set; }
        /// <summary>
        /// 控制级别（废气）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选
        /// </summary>
        public string Kzjbfq { get; set; }
        /// <summary>
        /// 控制级别（废水）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选
        /// </summary>
        public string Kzjbfs { get; set; }
        /// <summary>
        /// 控制级别（重金属）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选
        /// </summary>
        public string Kzjbzjs { get; set; }
        /// <summary>
        /// 控制级别（危废）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选
        /// </summary>
        public string Kzjbwf { get; set; }
        /// <summary>
        /// 控制级别（规模化畜禽养殖场）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选
        /// </summary>
        public string Kzjbxq { get; set; }
        /// <summary>
        /// 是否关停
        /// </summary>
        public string Sfgt { get; set; }
        /// <summary>
        /// 关停原因
        /// </summary>
        public string Gtyy { get; set; }
        /// <summary>
        /// 关停起始时间
        /// </summary>
        public DateTime? Gtqssj { get; set; }
        /// <summary>
        /// 关停结束时间
        /// </summary>
        public DateTime? Gtjssj { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hylb { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hylb2 { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hylb3 { get; set; }
        /// <summary>
        /// 参照国民经济行业分类(GB/T 4754-2017)
        /// </summary>
        public string Hylb4 { get; set; }
        /// <summary>
        /// 登记的年度
        /// </summary>
        public string Nd { get; set; }
        /// <summary>
        /// 重点行业信息存放表
        /// </summary>
        public string Zdhyb { get; set; }
        /// <summary>
        /// 污水处理厂类别（代码集：QYZXJC_WSCLCLB）
        /// </summary>
        public string Wsclclb { get; set; }
        /// <summary>
        /// 1注销，2撤销
        /// </summary>
        public string Istype { get; set; }
        /// <summary>
        /// A.水环境；B.大气环境；C.土壤环境；D.声环境；E.其他
        /// </summary>
        public string Mllb { get; set; }
        /// <summary>
        /// 监督性管理单位 省
        /// </summary>
        public string Xzqhdmsheng5 { get; set; }
        /// <summary>
        /// 监督性管理单位 市
        /// </summary>
        public string Xzqhdmshi5 { get; set; }
        /// <summary>
        /// 监督性管理单位 县
        /// </summary>
        public string Xzqhdmxian5 { get; set; }
        /// <summary>
        /// 法人固定电话
        /// </summary>
        public string Devphone { get; set; }
        /// <summary>
        /// 法人移动电话
        /// </summary>
        public string Devtelephone { get; set; }
        /// <summary>
        /// 技术负责人
        /// </summary>
        public string Engineeers { get; set; }
        /// <summary>
        /// 是否为VOC企业
        /// </summary>
        public string Isvoc { get; set; }
        /// <summary>
        /// 是否重点企业
        /// </summary>
        public string Sfzdqy { get; set; }
    }
}
