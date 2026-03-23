using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动关联带队领导信息
    /// </summary>
    public partial class ActionLeaders
    {
        /// <summary>
        /// 行动带队领导id
        /// </summary>
        public Guid ActionLeadersId { get; set; }
        /// <summary>
        /// 关联用户id
        /// </summary>
        public Guid ActionLeadersUserId { get; set; }
        /// <summary>
        /// 关联行动id
        /// </summary>
        public Guid ActionLeadersActionId { get; set; }

        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
        /// <summary>
        /// 任务创建时关联带队领导姓名
        /// </summary>
        public string ActionLeadersUserOldName { get; set; }

    }
}
