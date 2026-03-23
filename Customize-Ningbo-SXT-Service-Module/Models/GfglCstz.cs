using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 固废管理_产生台账
    /// </summary>
    public partial class GfglCstz
    {
        /// <summary>
        /// 数据唯一标识
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 产生单位序号
        /// </summary>
        public string Qyxh { get; set; }
        /// <summary>
        /// 1：危险废物；2：一般工业固废
        /// </summary>
        public string Fwlx { get; set; }
        /// <summary>
        /// 对应危险废物名录的废物代码
        /// </summary>
        public string Fwdm { get; set; }
        /// <summary>
        /// 废物名称
        /// </summary>
        public string Fwmc { get; set; }
        /// <summary>
        /// 当年线下产生量
        /// </summary>
        public string Dnxxcsl { get; set; }
        /// <summary>
        /// 当年线下处置量
        /// </summary>
        public string Dnxxczl { get; set; }
        /// <summary>
        /// 线下库存量
        /// </summary>
        public string Xxkcl { get; set; }
        /// <summary>
        /// 上一年产生量
        /// </summary>
        public string Syncsl { get; set; }
        /// <summary>
        /// 上一年处置量
        /// </summary>
        public string Synczl { get; set; }
        /// <summary>
        /// 上一年库存量
        /// </summary>
        public string Synkcl { get; set; }
        /// <summary>
        /// 产生量总计
        /// </summary>
        public string Cslzj { get; set; }
        /// <summary>
        /// 自行利用处置量总计
        /// </summary>
        public string Zxlyczl { get; set; }
        /// <summary>
        /// 委托利用处置量总计
        /// </summary>
        public string Wtlyczl { get; set; }
        /// <summary>
        /// 当前库存量
        /// </summary>
        public string Dqkcl { get; set; }
        /// <summary>
        /// 库存量变更
        /// </summary>
        public string Kclbg { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
    }
}
