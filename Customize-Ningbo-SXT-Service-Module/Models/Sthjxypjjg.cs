using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 生态环境信用评价结果
    /// </summary>
    public partial class Sthjxypjjg
    {
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        public string Qytyshxydm { get; set; }
        /// <summary>
        /// 评价分值
        /// </summary>
        public int? Pjfz { get; set; }
        /// <summary>
        /// 评价等级
        /// </summary>
        public string Pjdj { get; set; }
        /// <summary>
        /// 评价时间
        /// </summary>
        public DateTime? Pjsj { get; set; }
        /// <summary>
        /// 序号（主键）
        /// </summary>
        public long? Id { get; set; }
        /// <summary>
        /// 行政区代码
        /// </summary>
        public string Xzqdm { get; set; }
        /// <summary>
        /// 行政区名称
        /// </summary>
        public string Xzqmc { get; set; }
        /// <summary>
        /// 所属地市
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 所属区县
        /// </summary>
        public string Ssds { get; set; }
    }
}
