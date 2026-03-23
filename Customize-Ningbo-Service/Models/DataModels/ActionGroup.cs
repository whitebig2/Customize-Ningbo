using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项分组基础信息
    /// </summary>
    public partial class ActionGroup
    {
        /// <summary>
        /// 专项分组id
        /// </summary>
        public Guid ActionGroupId { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public int? ActionGroupYear { get; set; }
        /// <summary>
        /// 基本要求
        /// </summary>
        public string ActionGroupRequirement { get; set; }
    }
}
