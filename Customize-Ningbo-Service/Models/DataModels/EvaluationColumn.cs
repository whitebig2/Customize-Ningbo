using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 执法规则，规则栏目表（主要展示用，通过id和规则表进行匹配进行计算）
    /// </summary>
    public partial class EvaluationColumn
    {
        ///<summary>
        ///评估栏目
        ///</summary> 
        public Guid EvaluationColumnId { get; set; }
        ///<summary>
        ///栏目
        ///</summary> 
        public string EvaluationColumnColumn { get; set; }
        ///<summary>
        ///级别
        ///</summary> 
        public int? EvaluationColumnLevel { get; set; }
        ///<summary>
        ///父级id
        ///</summary> 
        public Guid? EvaluationColumnParentId { get; set; }
        ///<summary>
        ///责任处室id
        ///</summary> 
        public Guid? EvaluationColumnOfficeId { get; set; }
        ///<summary>
        ///填报人信息
        ///</summary> 
        public string EvaluationColumnInformant { get; set; }
        ///<summary>
        ///备注
        ///</summary> 
        public string EvaluationColumnRemark { get; set; }
        ///<summary>
        ///总分
        ///</summary> 
        public decimal? EvaluationColumnScore { get; set; }
        ///<summary>
        ///创建时间
        ///</summary> 
        public DateTime EvaluationColumnCreateTime { get; set; }
        ///<summary>
        ///创建人
        ///</summary> 
        public string EvaluationColumnCreateUser { get; set; }
        ///<summary>
        ///创建人id
        ///</summary> 
        public Guid EvaluationColumnCreateId { get; set; }
        ///<summary>
        ///更新时间
        ///</summary> 
        public DateTime? EvaluationColumnUpdateTime { get; set; }
        ///<summary>
        ///修改人
        ///</summary> 
        public string EvaluationColumnUpdateUser { get; set; }
        ///<summary>
        ///修改人id
        ///</summary> 
        public Guid? EvaluationColumnUpdateId { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        public string EvaluationColumnCode { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public string EvaluationColumnIndex { get; set; }
        /// <summary>
        /// 计算类型（0排名计分，1数量计分,2限值计分,3历史数据对比）
        /// </summary>
        public int? EvaluationColumnCalculationType { get; set; }
        /// <summary>
        /// 评估值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）
        /// </summary>
        public string EvaluationColumnCalculation { get; set; }

        ///<summary>
        ///排名顺序（0正序，1倒序）
        ///</summary> 
        public int? EvaluationColumnRankingOrder { get; set; }
        ///<summary>
        ///计算维度（0月统计。1季度统计，2半年统计3年度统计）
        ///</summary> 
        public int? EvaluationColumnCalculatedDimension { get; set; }

    }
}
