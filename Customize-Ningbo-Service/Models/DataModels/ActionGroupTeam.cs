using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项分组组别信息
    /// </summary>
    public partial class ActionGroupTeam
    {
        /// <summary>
        /// 组别id
        /// </summary>
        public Guid ActionGroupTeamId { get; set; }
        /// <summary>
        /// 分组id(分组信息表id)
        /// </summary>
        public Guid? ActionGroupTeamGroup { get; set; }
        /// <summary>
        /// 组别名称
        /// </summary>
        public string ActionGroupTeamName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? ActionGroupTeamCreateTime { get; set; }
        /// <summary>
        /// 分组排序字段
        /// </summary>
        public int? ActionGroupTeamSort { get; set; }
        
    }
}
