using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_危险废物转移联单_废物信息
    /// </summary>
    public partial class GfglWxfwzyldFwxx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 联单序号
        /// </summary>
        public string Ldxh { get; set; }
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
        /// 接收数量（吨）
        /// </summary>
        public string Jssl { get; set; }
        /// <summary>
        /// 废物处置方式
        /// </summary>
        public string Fwczfs { get; set; }
        /// <summary>
        /// 废物形态
        /// </summary>
        public string Fwxt { get; set; }
        /// <summary>
        /// 包装方式
        /// </summary>
        public string Bzfs { get; set; }
        /// <summary>
        /// 包装数量
        /// </summary>
        public string Bzsl { get; set; }
        /// <summary>
        /// 禁忌与应急措施
        /// </summary>
        public string Jjyyjcs { get; set; }
        /// <summary>
        /// 处置费用（万元）
        /// </summary>
        public string Czfy { get; set; }
        /// <summary>
        /// 主要有害成分
        /// </summary>
        public string Zyyhcf { get; set; }
        /// <summary>
        /// 外运目的
        /// </summary>
        public string Wymd { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 机构代码
        /// </summary>
        public string Orgid { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Cjr { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Xgr { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
    }
}
