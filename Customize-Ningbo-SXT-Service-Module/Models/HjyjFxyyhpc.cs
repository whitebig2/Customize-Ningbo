using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急风险源隐患排查
    /// </summary>
    public partial class HjyjFxyyhpc
    {
        /// <summary>
        /// 风险源序号
        /// </summary>
        public string Fxyxh { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 整改内容
        /// </summary>
        public string Zgnr { get; set; }
        /// <summary>
        /// 整改开始时间
        /// </summary>
        public DateTime? Zgkssj { get; set; }
        /// <summary>
        /// 整改结束时间
        /// </summary>
        public DateTime? Zgwcsj { get; set; }
        /// <summary>
        /// 危害程度
        /// </summary>
        public string Whcd { get; set; }
        /// <summary>
        /// 整改序号
        /// </summary>
        public string Zgxh { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string Lx { get; set; }
        /// <summary>
        /// 检查时间
        /// </summary>
        public DateTime? Jcsj { get; set; }
        /// <summary>
        /// 整改状态(0:未整改;1:正在整改;2:已完成整改)
        /// </summary>
        public string Zgzt { get; set; }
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
        /// 实际完成时间
        /// </summary>
        public DateTime? Sjwcsj { get; set; }
        /// <summary>
        /// 提交状态(标识已完成，在主表提交的时候改为YES，默认为空)
        /// </summary>
        public string Tjzt { get; set; }
    }
}
