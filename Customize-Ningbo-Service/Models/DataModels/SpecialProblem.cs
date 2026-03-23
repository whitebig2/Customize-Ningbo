using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动发现问题总汇
    /// </summary>
    public class SpecialProblem
    {
        /// <summary>
        /// 专项行动发现问题总汇记录id
        /// </summary>
        public Guid SpecialProblemId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string SpecialProblemAreaName { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid? SpecialProblemAreaId { get; set; }
        /// <summary>
        /// 填报时间
        /// </summary>
        public DateTime? SpecialProblemTime { get; set; }
        /// <summary>
        /// 专项行动计划名称
        /// </summary>
        public string SpecialProblemPlanName { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string SpecialProblemEnterprise { get; set; }
        /// <summary>
        /// 发现环境问题
        /// </summary>
        public string SpecialProblemProblemFound { get; set; }
        /// <summary>
        /// 问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
        /// </summary>
        public int? SpecialProblemProblemType { get; set; }
        /// <summary>
        /// 是否立案处罚(0否,1是)
        /// </summary>
        public int? SpecialProblemFileCase { get; set; }
        /// <summary>
        /// 处罚理由
        /// </summary>
        public string SpecialProblemReason { get; set; }
        /// <summary>
        /// 处罚金额
        /// </summary>
        public double? SpecialProblemAmount { get; set; }
        /// <summary>
        /// 是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
        /// </summary>
        public int? SpecialProblemCaseType { get; set; }
        /// <summary>
        /// 整改措施
        /// </summary>
        public string SpecialProblemMeasure { get; set; }
        /// <summary>
        /// 是否整改完毕(0否,1是)
        /// </summary>
        public int? SpecialProblemRectification { get; set; }
        /// <summary>
        /// 整改期限
        /// </summary>
        public DateTime? SpecialProblemTimeLimit { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? SpecialProblemCreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? SpecialProblemCreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string SpecialProblemCreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? SpecialProblemUpdateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string SpecialProblemUpdateUser { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        public Guid? SpecialProblemUpdateId { get; set; }
    }
}
