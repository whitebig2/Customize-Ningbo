using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 移交案件反馈
    /// </summary>
    public class TransferFeedback
    {
        /// <summary>
        /// 移交案件反馈记录id
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// 移交案件记录id
        /// </summary>
        public Guid CaseId { get; set; }
        /// <summary>
        /// 上级id(预留)
        /// </summary>
        public Guid? TranSuperiorId{ get; set; }
        /// <summary>
        /// 上级类型（0责令整改-整改，1立案查处-案件处罚）
        /// </summary>
        public int? SuperiorType { get; set; }
        /// <summary>
        /// 是否处罚（0是，1不予处罚且整改到位，2证据不足不予处罚
        /// </summary>
        public int? IspPunish { get; set; }
        /// <summary>
        /// 处罚详情（处罚原因，不处罚原因）
        /// </summary>
        public string PunishReason { get; set; }
        /// <summary>
        /// 处罚金额
        /// </summary>
        public decimal? PunishAmount { get; set; }
        /// <summary>
        /// 是否整改（0否，1是，2需要长期整改）
        /// </summary>
        public int? IsRectification { get; set; }
        /// <summary>
        /// 整改详情
        /// </summary>
        public string RectificationReason { get; set; }
        /// <summary>
        /// 主办人
        /// </summary>
        public string Organiser { get; set; }
        /// <summary>
        /// 协办人
        /// </summary>
        public string Assistant { get; set; }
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
