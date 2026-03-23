using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 移交案件反馈审核
    /// </summary>
    public class TransferAudit
    {

        /// <summary>
        /// 移交反馈审核记录id
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// 移交反馈记录id
        /// </summary>
        public Guid FeedbackId { get; set; }
        /// <summary>
        /// 审核详情
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditor { get; set; }
        /// <summary>
        /// 审核人id
        /// </summary>
        public Guid? AuditorId { get; set; }
        /// <summary>
        /// 审核部门
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 审核部门id
        /// </summary>
        public Guid? DepartmentId { get; set; }
        /// <summary>
        /// 审核状态（0审核未提供，1审核通过）
        /// </summary>
        public int State { get; set; }
        /// 创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 创建人id
        /// </summary>
        public Guid? CreateId { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string CreateUser { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string UpdateUser { get; set; }
        /// <summary>
        /// 修改人id
        /// </summary>
        public Guid? UpdateId { get; set; }
    }
}
