using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_危险废物转移联单
    /// </summary>

    public partial class GfglWxfwzyld
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 对应危险废物转移计划的唯一序号
        /// </summary>
        public string Zyjhxh { get; set; }
        /// <summary>
        /// 联单的唯一编码
        /// </summary>
        public string Ldbh { get; set; }
        /// <summary>
        /// 1：省内转移；2：跨省转移
        /// </summary>
        public string Zylx { get; set; }
        /// <summary>
        /// 产生单位序号，对应企业信息的唯一序号
        /// </summary>
        public string Csdwxh { get; set; }
        /// <summary>
        /// 产生单位名称
        /// </summary>
        public string Csdwmc { get; set; }
        /// <summary>
        /// 产生单位地址
        /// </summary>
        public string Csdwdz { get; set; }
        /// <summary>
        /// 运输单位序号，对应企业信息的唯一序号
        /// </summary>
        public string Ysdwxh { get; set; }
        /// <summary>
        /// 运输单位名称
        /// </summary>
        public string Ysdwmc { get; set; }
        /// <summary>
        /// 运输人员姓名
        /// </summary>
        public string Ysryxm { get; set; }
        /// <summary>
        /// 运输人员电话
        /// </summary>
        public string Ysrydh { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string Cph { get; set; }
        /// <summary>
        /// 处置单位序号，对应企业信息的唯一序号
        /// </summary>
        public string Czdwxh { get; set; }
        /// <summary>
        /// 处置单位名称
        /// </summary>
        public string Czdwmc { get; set; }
        /// <summary>
        /// 处置单位地址
        /// </summary>
        public string Czdwdz { get; set; }
        /// <summary>
        /// 经营许可证号
        /// </summary>
        public string Jyxkzh { get; set; }
        /// <summary>
        /// 发运人
        /// </summary>
        public string Fyr { get; set; }
        /// <summary>
        /// 运达地
        /// </summary>
        public string Ydd { get; set; }
        /// <summary>
        /// 转移日期
        /// </summary>
        public DateTime? Zyrq { get; set; }
        /// <summary>
        /// 运输确认日期
        /// </summary>
        public DateTime? Ysqrrq { get; set; }
        /// <summary>
        /// 接收人
        /// </summary>
        public string Jsr { get; set; }
        /// <summary>
        /// 接收日期
        /// </summary>
        public DateTime? Jsrq { get; set; }
        /// <summary>
        /// 接收数量（吨）
        /// </summary>
        public string Jssl { get; set; }
        /// <summary>
        /// 联单状态
        /// </summary>
        public string Ldzt { get; set; }
        /// <summary>
        /// 废物代码
        /// </summary>
        public string Fwdm { get; set; }
        /// <summary>
        /// 废物名称
        /// </summary>
        public string Fwmc { get; set; }
        /// <summary>
        /// 废物类别
        /// </summary>
        public string Fwlb { get; set; }
        /// <summary>
        /// 转移数量（吨）
        /// </summary>
        public string Zysl { get; set; }
        /// <summary>
        /// 废物单位
        /// </summary>
        public string Fwdw { get; set; }
        /// <summary>
        /// 处置费用（万元）
        /// </summary>
        public string Czfy { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为GFGL_WXTX的码值
        /// </summary>
        public string Zywxtx { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为GFGL_FWXT的码值
        /// </summary>
        public string Fwxt { get; set; }
        /// <summary>
        /// 包装方式
        /// </summary>
        public string Bzfs { get; set; }
        /// <summary>
        /// 主要有害成分
        /// </summary>
        public string Zyyhcf { get; set; }
        /// <summary>
        /// 外运目的
        /// </summary>
        public string Wymd { get; set; }
        /// <summary>
        /// 禁忌与应急措施
        /// </summary>
        public string Jjyyjcs { get; set; }
        /// <summary>
        /// 对应公共代码集表代码集为GFGL_FWLYCZFS的码值
        /// </summary>
        public string Fwczfs { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
    }
}
