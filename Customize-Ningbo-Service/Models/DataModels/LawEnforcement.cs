using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 区域基础信息
    /// </summary>
    public class LawEnforcement
    {
        /// <summary>
        /// 执法力度id
        /// </summary>
        public Guid LawEnforcementId { get; set; }
        /// <summary>
        /// 执法力度记录时间
        /// </summary>
        public DateTime LawEnforcementTime { get; set; }
        /// <summary>
        /// 执法处罚金额
        /// </summary>
        public double? LawEnforcementAmount { get; set; }
        /// <summary>
        /// 案件数
        /// </summary>
        public int? LawEnforcementCasesNum { get; set; }
        /// <summary>
        /// 关联区域id
        /// </summary>
        public Guid? LawEnforcementAreaId { get; set; }
        /// <summary>
        /// 关联区域名称（录入时）
        /// </summary>
        public string LawEnforcementAreaName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? LawEnforcementCreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? LawEnforcementUpdateTime { get; set; }


        //----预留留底，查询调整历史用

        /// <summary>
        /// 创建用户
        /// </summary>
        public string LawEnforcementCreateUser { get; set; }
        /// <summary>
        /// 创建时用户记录id
        /// </summary>
        public Guid? LawEnforcementCreateId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        public string LawEnforcementUpdateUser { get; set; }
        /// <summary>
        /// 修改用户id
        /// </summary>
        public Guid? LawEnforcementUpdateId { get; set; }
    }
}
