using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 执法规范化评估值
    /// </summary>
    public class Evaluate
    {
        /// <summary> 
        /// 执法规范化评估值记录id
        /// </summary>
        public Guid EvaluateId { get; set; }
        /// <summary> 
        /// 填报日期
        /// </summary>
        public DateTime EvaluateTime { get; set; }
        /// <summary> 
        /// 区域名称
        /// </summary>
        public string EvaluateAreaName { get; set; }
        /// <summary> 
        /// 区域id
        /// </summary>
        public Guid? EvaluateAreaId { get; set; }
        /// <summary> 
        /// 得分
        /// </summary>
        public double? EvaluateReal { get; set; }
        /// <summary> 
        /// 三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
        /// </summary>
        public int? EvaluateTitle { get; set; }
        /// <summary> 
        /// 时间类别（0上半年，1下半年）
        /// </summary>
        public int? EvaluateTimeType { get; set; }
        /// <summary> 
        /// 扣分原因
        /// </summary>
        public string EvaluateReason { get; set; }
        /// <summary> 
        /// 创建时间
        /// </summary>
        public DateTime? EvaluateCreateTime { get; set; }
        /// <summary> 
        /// 创建人id
        /// </summary>
        public Guid? EvaluateCreateId { get; set; }
        /// <summary> 
        /// 创建人
        /// </summary>
        public string EvaluateCreateUser { get; set; }
        /// <summary> 
        /// 更新时间
        /// </summary>
        public DateTime? EvaluateUpdateTime { get; set; }
        /// <summary> 
        /// 修改人
        /// </summary>
        public string EvaluateUpdateUser { get; set; }
        /// <summary> 
        /// 修改人id
        /// </summary>
        public Guid? EvaluateUpdateId { get; set; }

    }
}
