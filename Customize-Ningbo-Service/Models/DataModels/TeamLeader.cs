using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动分组领导
    /// </summary>
    public partial class TeamLeader
    {
        /// <summary>
        /// 记录id
        /// </summary>
        public Guid TeamLeaderId { get; set; }
        /// <summary>
        /// 带队领导id
        /// </summary>
        public Guid? TeamLeaderUser { get; set; }
        /// <summary>
        /// 关联组别id
        /// </summary>
        public Guid? TeamLearderTeam { get; set; }
    }
}
