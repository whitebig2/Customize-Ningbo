using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 移交案件
    /// </summary>
    public class TransferCase
    {
        ///<summary>
        ///移交案件记录id
        ///</summary> 
        public Guid Id { get; set; }
        ///<summary>
        ///区域id
        ///</summary> 
        public Guid AreaId { get; set; }
        ///<summary>
        ///区县名称
        ///</summary> 
        public string AreaName { get; set; }
        ///<summary>
        ///移交部门（0市级，1省级，2部级）
        ///</summary> 
        public int Department { get; set; }
        ///<summary>
        ///问题来源
        ///</summary> 
        public string ProblemSource { get; set; }
        ///<summary>
        ///企业名称
        ///</summary> 
        public string EnterpriseName { get; set; }
        ///<summary>
        ///检查时间
        ///</summary> 
        public DateTime CheckTime { get; set; }
        ///<summary>
        ///处理意见（0责令整改，1立案查处）
        ///</summary> 
        public int HandlingComments { get; set; }
        ///<summary>
        ///发现问题
        ///</summary> 
        public string FoundProblem { get; set; }
        ///<summary>
        ///答复期限
        ///</summary> 
        public DateTime ResponseTime { get; set; }
        ///<summary>
        ///预警期限
        ///</summary> 
        public DateTime? WarningTime { get; set; }
        ///<summary>
        ///任务扣分
        ///</summary> 
        public decimal? Deduction { get; set; }
        ///<summary>
        ///任务状态（0待处理-市局下发1待审核-区县反馈2已通过-市局审核通过3已驳回-市局审核未通过）
        ///</summary> 
        [JsonIgnore]
        public int State { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [JsonIgnore]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        [JsonIgnore]
        public Guid? CreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        [JsonIgnore]
        public string CreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [JsonIgnore]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        [JsonIgnore]
        public string UpdateUser { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        [JsonIgnore]
        public Guid? UpdateId { get; set; }
    }
}
