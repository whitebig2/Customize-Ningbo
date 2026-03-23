using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_企业信息
    /// </summary>
    public partial class WryzxjcQyxx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 企业编号
        /// </summary>
        public string Qybh { get; set; }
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
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 企业简称
        /// </summary>
        public string Qyjc { get; set; }
        /// <summary>
        /// 企业地址
        /// </summary>
        public string Qydz { get; set; }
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
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 直属环保机构
        /// </summary>
        public string Zshbjg { get; set; }
        /// <summary>
        /// 所属流域
        /// </summary>
        public string Ssly { get; set; }
        /// <summary>
        /// 行业代码
        /// </summary>
        public string Hydm { get; set; }
        /// <summary>
        /// 行业名称
        /// </summary>
        public string Hymc { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string Lxr { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string Lxdh { get; set; }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string Dzyx { get; set; }
        /// <summary>
        /// 邮政编码
        /// </summary>
        public string Yzbm { get; set; }
        /// <summary>
        /// 法定代表人
        /// </summary>
        public string Fddbr { get; set; }
        /// <summary>
        /// 法人身份证
        /// </summary>
        public string Frsfz { get; set; }
        /// <summary>
        /// 隶属关系（代码集：LSGX）具体内容对应公共代码集接口中DMJBH='LSGX'的值
        /// </summary>
        public string Lsgx { get; set; }
        /// <summary>
        /// 企业面积
        /// </summary>
        public decimal? Qymj { get; set; }
        /// <summary>
        /// 污染源类别（代码集：WRY_WRYLB）具体内容对应公共代码集接口中DMJBH='WRY_WRYLB'的值
        /// </summary>
        public string Wrylx { get; set; }
        /// <summary>
        /// 注册类型（代码集：ZCLX）具体内容对应公共代码集接口中DMJBH='ZCLX'的值
        /// </summary>
        public string Zclx { get; set; }
        /// <summary>
        /// 监管级别（代码集：JGJB）具体内容对应公共代码集接口中DMJBH='JGJB'的值
        /// </summary>
        public string Jgjb { get; set; }
        /// <summary>
        /// 投产日期
        /// </summary>
        public DateTime? Tcrq { get; set; }
        /// <summary>
        /// 30万千瓦电力企业
        /// </summary>
        public string Sfdlqy { get; set; }
        /// <summary>
        /// 每年生产月数
        /// </summary>
        public int? Mnscys { get; set; }
        /// <summary>
        /// 企业网址
        /// </summary>
        public string Qywz { get; set; }
        /// <summary>
        /// 企业环保部门
        /// </summary>
        public string Qyhbbb { get; set; }
        /// <summary>
        /// 开户银行
        /// </summary>
        public string Khyh { get; set; }
        /// <summary>
        /// 银行账号
        /// </summary>
        public string Yhzh { get; set; }
        /// <summary>
        /// 环保负责人
        /// </summary>
        public string Hbfzr { get; set; }
        /// <summary>
        /// 环保负责人电话
        /// </summary>
        public string Hbfzrdh { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
        /// <summary>
        /// 排序号
        /// </summary>
        public string Pxh { get; set; }
    }
}
