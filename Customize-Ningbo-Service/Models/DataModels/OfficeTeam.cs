using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项分组分组处室详情
    /// </summary>
    public partial class OfficeTeam
    {
        /// <summary>
        /// 记录id
        /// </summary>
        public Guid OfficeTeamId { get; set; }
        /// <summary>
        /// 关联处室id
        /// </summary>
        public Guid? OfficeTeamOffice { get; set; }
        /// <summary>
        /// 关联组别id
        /// </summary>
        public Guid? OfficeTeamTeam { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public int? OfficeTeamYear { get; set; }
        /// <summary>
        /// 专项目标分
        /// </summary>
        public decimal? OfficeTeamSpecialNum { get; set; }
        /// <summary>
        /// 典型案例个数
        /// </summary>
        public int? OfficeTeamClassicCaseQuantity { get; set; }
        /// <summary>
        /// 典型案例分值
        /// </summary>
        public decimal? OfficeTeamClassicCaseNum { get; set; }
        /// <summary>
        /// 直查案件个数
        /// </summary>
        public int? OfficeTeamDirectCaseQuantity { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? OfficeTeamCreateTime { get; set; }
    }
}
