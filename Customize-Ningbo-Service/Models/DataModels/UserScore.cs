using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 用户目标分信息
    /// </summary>
    public partial class UserScore
    {
        /// <summary>
        /// 个人目标分记录id
        /// </summary>
        public Guid UserScoreId { get; set; }
        /// <summary>
        /// 关联用户id
        /// </summary>
        public Guid? UserScoreUser { get; set; }
        /// <summary>
        /// 评分年份
        /// </summary>
        public int? UserScoreYear { get; set; }
        /// <summary>
        /// 个人目标分
        /// </summary>
        public decimal? UserScoreNumber { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? UserScoreCreateTime { get; set; }
    }
}
