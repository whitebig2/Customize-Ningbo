using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 量化评估具体规则结构
    /// </summary>
    public partial class EvaluationRules
    {
        ///<summary>
        ///评估规则库记录id
        ///</summary> 
        public Guid EvaluationRulesId { get; set; }
        ///<summary>
        ///评估栏目记录id（主表id）
        ///</summary> 
        public Guid EvaluationRulesColumnId { get; set; }
        
        ///<summary>
        ///计分类型（0加分，1减分）
        ///</summary> 
        public int? EvaluationRulesScoringType { get; set; }
       
        ///<summary>
        ///排名位置（排名名次）
        ///</summary> 
        public int? EvaluationRulesRanking { get; set; }
       
        ///<summary>
        ///计分上限(不包含)
        ///</summary> 
        public decimal? EvaluationRulesUpperLimit { get; set; }
        ///<summary>
        ///计分下限(包含)
        ///</summary> 
        public decimal? EvaluationRulesLowerLimit { get; set; }
        ///<summary>
        ///规则所属类型（因为无法定制化，所以程序中限定）
        ///</summary> 
        public string EvaluationRulesCode { get; set; }
        ///<summary>
        ///扣分，加分具体分值
        ///</summary> 
        public decimal? EvaluationRulesScore { get; set; }
       
        ///<summary>
        ///历史数据计算类型（0均值，1合计，2最大值）
        ///</summary> 
        public int? EvaluationRulesHistoryType { get; set; }
        ///<summary>
        ///历史数据计算时长
        ///</summary> 
        public int? EvaluationRulesHistoryDuration { get; set; }
        ///<summary>
        ///历史数据计算时长类型（0分钟，1小时，2日，3月，4年）
        ///</summary> 
        public int? EvaluationRulesHistoryDurationType { get; set; }
        ///<summary>
        ///历史比较值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）
        ///</summary> 
        public string EvaluationRulesHistoryCalculation { get; set; }
        ///<summary>
        ///创建时间
        ///</summary> 
        public DateTime EvaluationRulesCreateTime { get; set; }
        ///<summary>
        ///创建人
        ///</summary> 
        public string EvaluationRulesCreateUser { get; set; }
        ///<summary>
        ///创建人id
        ///</summary> 
        public Guid EvaluationRulesCreateId { get; set; }
        ///<summary>
        ///更新时间
        ///</summary> 
        public DateTime? EvaluationRulesUpdateTime { get; set; }
        ///<summary>
        ///修改人
        ///</summary> 
        public string EvaluationRulesUpdateUser { get; set; }
        ///<summary>
        ///修改人id
        ///</summary> 
        public Guid? EvaluationRulesUpdateId { get; set; }
    }
}
