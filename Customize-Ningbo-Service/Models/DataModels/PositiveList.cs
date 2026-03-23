using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 正面清单及培育企业服务值记录
    /// </summary>
    public class PositiveList
    {
        /// <summary>
        /// 正面清单及培育企业服务值记录id
        /// </summary>
        public Guid PositiveListId { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid? PositiveListAreaId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string PositiveListAreaName { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public int PositiveListYear { get; set; }
        /// <summary>
        /// 队伍组建情况（0无组建1有组建）
        /// </summary>
        public int PositiveListTeam { get; set; }
        /// <summary>
        /// 培育企业数
        /// </summary>
        public int? PositiveListNurtureEnterprise { get; set; }
        /// <summary>
        /// 服务企业数
        /// </summary>
        public int? PositiveListServiceEnterprise { get; set; }
        /// <summary>
        /// 发现问题数
        /// </summary>
        public int? PositiveListProblemFound { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? PositiveListCreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? PositiveListCreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string PositiveListCreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? PositiveListUpdateTime { get; set; }
        /// <summary>
        /// 修改人Id
        /// </summary>
        public Guid? PositiveListUpdateId { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string PositiveListUpdateUser { get; set; }

    }
}
