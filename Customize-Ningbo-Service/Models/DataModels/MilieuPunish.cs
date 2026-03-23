using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 环境行政处罚（五类案件统计）
    /// </summary>
    public class MilieuPunish
    {
        /// <summary>
        /// 环境行政处罚及刑事案件月报记录id
        /// </summary>
        public Guid MilieuPunishId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string MilieuPunishAreaName { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid? MilieuPunishAreaId { get; set; }
        /// <summary>
        /// 填报时间
        /// </summary>
        public DateTime? MilieuPunishTime { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string MilieuPunishEnterprise { get; set; }
        /// <summary>
        /// 案由
        /// </summary>
        public string MilieuPunishSummary { get; set; }
        /// <summary>
        /// 处罚金额
        /// </summary>
        public double? MilieuPunishAmount { get; set; }
        /// <summary>
        /// 五类案件类（-1：未选择，0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）(必填，每类数据有归属)
        /// </summary>
        public int MilieuPunishCaseType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? MilieuPunishCreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? MilieuPunishCreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string MilieuPunishCreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? MilieuPunishUpdateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string MilieuPunishUpdateUser { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        public Guid? MilieuPunishUpdateId { get; set; }
            

    }
}
