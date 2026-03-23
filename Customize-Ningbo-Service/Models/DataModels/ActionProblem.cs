using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动问题（专项行动对应下级子问题信息）（目前只有环境问题）
    /// </summary>
    public class ActionProblem
    {
        /// <summary>
        /// 专项行动问题记录id
        /// </summary>
        public Guid ActionProblemId { get; set; }
        /// <summary>
        /// 专项行动对应问题类型（2:环境问题）
        /// </summary>
        public int ActionProblemType { get; set; }
        /// <summary>
        /// 专项行动分组id
        /// </summary>
        public Guid? ActionProblemActionGroupTeamId { get; set; }
        /// <summary>
        /// 检查时间（时间）
        /// </summary>
        public DateTime? ActionProblemCheckTime { get; set; }
        /// <summary>
        /// 区域（目前字符串，前端输入）
        /// </summary>
        public string ActionProblemArea { get; set; }
        /// <summary>
        /// 检查企业
        /// </summary>
        public string ActionProblemCheckEnterprise { get; set; }
        /// <summary>
        /// 拟处理意见(0:建议立案、1:立行立改)
        /// </summary>
        public int? ActionProblemSuggestion { get; set; }
        /// <summary>
        /// 问题描述
        /// </summary>
        public string ActionProblemDescribe { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? ActionProblemCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? ActionProblemUpdateTime { get; set; }
        /// <summary>
        /// 专项行动id必传
        /// </summary>
        public Guid ActionProblemSpecialActionId { get; set; }
        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-02
        /// <summary>
        /// 任务创建时，关联组别名称
        /// </summary>
        public string ActionProblemActionGroupTeamName { get; set; }

        //------20220322 新增需求 增加开始时间和结束时间
        /// <summary>
        /// 检查开始时间
        /// </summary>
        public DateTime? ActionProblemStartTime { get; set; }

        /// <summary>
        /// 检查结束时间
        /// </summary>
        public DateTime? ActionProblemEndTime { get; set; }

    }
}
