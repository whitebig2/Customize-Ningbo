using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动分组打分记录表
    /// </summary>
    public class ActionScore
    {
        /// <summary>
        /// 打分记录id
        /// </summary>
        public Guid ActionScoreId { get; set; }
        /// <summary>
        /// 专项行动绩效要求（目标分）
        /// </summary>
        public decimal? ActionScoreTarget { get; set; }
        /// <summary>
        /// 专项行动绩效分（实际分）
        /// </summary>
        public decimal? ActionScoreReality { get; set; }
        /// <summary>
        /// 专项行动关联行动分组id
        /// </summary>
        public Guid ActionScoreActionGroupTeamId { get; set; }
        /// <summary>
        /// 专项行动关联id
        /// </summary>
        public Guid ActionScoreActionId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? ActionScoreCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? ActionScoreUpdateTime { get; set; }

        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
        /// <summary>
        /// 打分时任务分组名称
        /// </summary>
        public String ActionScoreActionGroupTeamName { get; set; }
    }
}
