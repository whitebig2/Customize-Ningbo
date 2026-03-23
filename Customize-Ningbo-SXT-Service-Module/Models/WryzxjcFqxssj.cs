using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_废气小时数据
    /// </summary>
    public partial class WryzxjcFqxssj
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）
        /// </summary>
        public string Pkbh { get; set; }
        /// <summary>
        /// 排口名称
        /// </summary>
        public string Pkmc { get; set; }
        /// <summary>
        /// 因子编号
        /// </summary>
        public string Yzbh { get; set; }
        /// <summary>
        /// 企业编号（对应T_SJZX_WRYZXJC_QYXX的QYBH）
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 监测时间
        /// </summary>
        public DateTime? Jcsj { get; set; }
        /// <summary>
        /// 监测值
        /// </summary>
        public decimal? Jcz { get; set; }
        /// <summary>
        /// 污染物排放量
        /// </summary>
        public decimal? Wrwpfl { get; set; }
        /// <summary>
        ///  超标状态：01 正常 02 预警 03 超标 04 异常 
        /// </summary>
        /// <summary>
        /// 超标状态（代码集：WRYZXJC_CBZT）
        /// </summary>
        public string Cbzt { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
        /// <summary>
        /// 所属地市
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 所属区县
        /// </summary>
        public string Ssqx { get; set; }
    }
}
