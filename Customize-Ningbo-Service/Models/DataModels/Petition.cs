using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 环境信访评估值记录
    /// </summary>
    public class Petition
    {
        /// <summary>
        /// 环境信访评估值记录记录id
        /// </summary>
        public Guid PetitionId { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public DateTime PetitionTime { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string PetitionAreaName { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid? PetitionAreaId { get; set; }
        /// <summary>
        /// 信访总量/件
        /// </summary>
        public int? PetitionTotal { get; set; }
        /// <summary>
        /// 重复信访量/件
        /// </summary>
        public int? PetitionRepeat { get; set; }
        /// <summary>
        /// 平均办理时长/天
        /// </summary>
        public double? PetitionAvgDuration { get; set; }
        /// <summary>
        /// 信访办理质量（百分比）
        /// </summary>
        public double? PetitionQuality { get; set; }
        /// <summary>
        /// 信访问题未整个闭环/件
        /// </summary>
        public int? PetitionClosedLoop { get; set; }
        /// <summary>
        /// 转执法平台处置率
        /// </summary>
        public double? PetitionDisposalRate { get; set; }
        /// <summary>
        /// 信访满意率
        /// </summary>
        public double? PetitionSatisfactionRate { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? PetitionCreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? PetitionCreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string PetitionCreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? PetitionUpdateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string PetitionUpdateUser { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        public Guid? PetitionUpdateId { get; set; }
            

    }
}
