using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动分类计划详情1
    /// </summary>
    public partial class ActionClassPlan
    {
        /// <summary>
        /// 专项行动id
        /// </summary>
        public Guid ActionClassPlanId { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public int? ActionClassPlanYear { get; set; }
        /// <summary>
        /// 计划名称
        /// </summary>
        public string ActionClassPlanName { get; set; }
        /// <summary>
        /// 计划类型 1-12:对应月份13其他14日常交办
        /// </summary>
        public int? ActionClassPlanType { get; set; }
        /// <summary>
        /// 负责人id
        /// </summary>
        public Guid? ActionClassPlanUser { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? ActionClassPlanCreateTime { get; set; }
    }
}
