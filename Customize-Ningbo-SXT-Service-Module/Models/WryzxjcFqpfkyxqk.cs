using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 污染源在线监测_废气排放口运行情况
    /// </summary>
    public partial class WryzxjcFqpfkyxqk
    {
        /// <summary>
        /// 序号(排口编号)
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 污染源编码
        /// </summary>
        public string Wrybm { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? Kssj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? Jssj { get; set; }
        /// <summary>
        /// 类型（1:日 2:周3：月4：季5:年）暂定全部为日
        /// </summary>
        public string DataType { get; set; }
        /// <summary>
        /// 应连小时
        /// </summary>
        public string Ylxs { get; set; }
        /// <summary>
        /// 实连小时
        /// </summary>
        public string Slxs { get; set; }
        /// <summary>
        /// 因子数
        /// </summary>
        public string Yzs { get; set; }
        /// <summary>
        /// 应得数
        /// </summary>
        public string Yds { get; set; }
        /// <summary>
        /// 实得数
        /// </summary>
        public string Sds { get; set; }
        /// <summary>
        /// 有效数
        /// </summary>
        public string Yxs { get; set; }
        /// <summary>
        /// 超标数
        /// </summary>
        public string Cbs { get; set; }
        /// <summary>
        /// 连网率
        /// </summary>
        public string Lwl { get; set; }
        /// <summary>
        /// 有效率
        /// </summary>
        public string Yxl { get; set; }
        /// <summary>
        /// 超标率
        /// </summary>
        public string Cbl { get; set; }
        /// <summary>
        /// 交换时间
        /// </summary>
        public DateTime? Jhsj { get; set; }
    }
}
