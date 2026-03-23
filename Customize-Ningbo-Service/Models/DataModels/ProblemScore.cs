using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 问题跟踪评分信息
    /// </summary>
    public class ProblemScore
    {
        /// <summary>
        /// 问题打分记录id
        /// </summary>
        public Guid ProblemScoreId { get; set; }
        /// <summary>
        /// 对应打分用户类型（0:主办人1:副办人） 必传
        /// </summary>
        public int ProblemScoreUserType { get; set; }
        /// <summary>
        /// 关联用户id
        /// </summary>
        public Guid ProblemScoreUserId { get; set; }
        /// <summary>
        /// 问题记录id
        /// </summary>
        public Guid ProblemScoreProblemId { get; set; }
        
        /// <summary>
        /// 问题实际得分
        /// </summary>
        public decimal? ProblemScoreReal { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? ProblemScoreCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? ProblemScoreUpdateTime { get; set; }
        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
        /// <summary>
        /// 任务创建时，用户名称
        /// </summary>
        public string ProblemScoreUserOldName { get; set; }


    }
}
