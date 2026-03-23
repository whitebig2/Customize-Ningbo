using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_废水排放口
    /// </summary>
    public partial class WryzxjcFspfk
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
        /// 排放口名称
        /// </summary>
        public string Pfkmc { get; set; }
        /// <summary>
        /// 流域编码
        /// </summary>
        public string Lybh { get; set; }
        /// <summary>
        /// 排放去向编码（1直排，2纳管，3回用、4、规上、5、规下、6、入海）
        /// </summary>
        public string Pfqxbm { get; set; }
        /// <summary>
        /// 水域功能区类别编码
        /// </summary>
        public string Sygnlbbm { get; set; }
        /// <summary>
        /// 排放口编号
        /// </summary>
        public string Pfkbh { get; set; }
        /// <summary>
        /// 排放口位置
        /// </summary>
        public string Pfkwz { get; set; }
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
        /// 标志牌安装形式
        /// </summary>
        public string Bzpazxs { get; set; }
        /// <summary>
        /// 排放情况编码（1在用，2停用，3撤除）
        /// </summary>
        public string Pfqkbm { get; set; }
        /// <summary>
        /// 数采仪序号
        /// </summary>
        public string Scyxh { get; set; }
    }
}
