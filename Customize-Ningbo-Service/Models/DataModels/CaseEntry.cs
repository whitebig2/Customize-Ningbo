using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 案件录入情况及问题发现率
    /// </summary>
    public class CaseEntry
    {
        /// <summary>
        /// 案件录入情况及问题发现率记录id
        /// </summary>
        public Guid CaseEntryId { get; set; }
        /// <summary>
        /// 上报时间
        /// </summary>
        public DateTime CaseEntryTime { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid? CaseEntryAreaId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string CaseEntryAreaName { get; set; }
        /// <summary>
        /// 执法机构数量(个)
        /// </summary>
        public int? CaseEntryLawEnforcementAgencies { get; set; }
        /// <summary>
        /// 上报机构数量(个)
        /// </summary>
        public int? CaseEntryReportingAgency { get; set; }
        /// <summary>
        /// 执法人员数量(人)
        /// </summary>
        public int? CaseEntryLawEnforcementOfficers { get; set; }
        /// <summary>
        /// 上报机构占比(百分比)
        /// </summary>
        public double? CaseEntryInstitutionProportion { get; set; }
        /// <summary>
        /// 上报执法检查记录(条)
        /// </summary>
        public int? CaseEntryInspectionRecords { get; set; }
        /// <summary>
        /// 人均上报数量(条)
        /// </summary>
        public double? CaseEntryReportPerCapita { get; set; }
        /// <summary>
        /// 出动人数
        /// </summary>
        public int? CaseEntryNumberOfPeople { get; set; }
        /// <summary>
        /// 出动人次
        /// </summary>
        public int? CaseEntryVisits { get; set; }
        /// <summary>
        /// 执法人员活跃率
        /// </summary>
        public double? CaseEntryActiveRate { get; set; }
        /// <summary>
        /// 发现问题数量
        /// </summary>
        public int? CaseEntryQuestions { get; set; }
        /// <summary>
        /// 问题占比
        /// </summary>
        public double? CaseEntryQuestionsProportion { get; set; }
        /// <summary>
        /// 人均问题占比
        /// </summary>
        public double? CaseEntryQuestionsAvg { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CaseEntryRemark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CaseEntryCreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? CaseEntryCreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string CaseEntryCreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? CaseEntryUpdateTime { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        public Guid CaseEntryUpdateId { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string CaseEntryUpdateUser { get; set; }  

    }
}
