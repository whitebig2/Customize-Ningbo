using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动
    /// </summary>
    public class SpecialAction
    {
        /// <summary>
        /// 专项行动记录id
        /// </summary>
        public Guid SpecialActionId { get; set; }
        /// <summary>
        /// 专项行动开始时间
        /// </summary>
        public DateTime SpecialActionStartTime { get; set; }
        /// <summary>
        /// 专项行动结束时间
        /// </summary>
        public DateTime? SpecialActionEndTime { get; set; }
        /// <summary>
        /// 专项行动关联处室id
        /// </summary>
        public Guid SpecialActionOfficeId { get; set; }
        /// <summary>
        /// 专项行动基本要求
        /// </summary>
        public string SpecialActionBasicRequire { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? SpecialActionCreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? SpecialActionUpdateTime { get; set; }
        /// <summary>
        /// 关联计划id 必传
        /// </summary>
        public Guid SpecialActionActionClassPlanid { get; set; }

        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01

        /// <summary>
        /// 任务创建时处室名称
        /// </summary>
        public string SpecialActionOfficeOldName  { get; set; }
        /// <summary>
        /// 处室责任人名称
        /// </summary>
        public string SpecialActionOfficeLeaderName { get; set; }
        /// <summary>
        /// 处室责任人id
        /// </summary>
        public Guid? SpecialActionOfficeLeaderId { get; set; }
    }
}
