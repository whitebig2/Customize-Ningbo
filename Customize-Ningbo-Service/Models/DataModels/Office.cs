using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 处室基本信息
    /// </summary>
    public partial class Office
    {
        /// <summary>
        /// 处室id
        /// </summary>
        public Guid OfficeId { get; set; }
        /// <summary>
        /// 处室名称
        /// </summary>
        public string OfficeName { get; set; }
        /// <summary>
        /// 所属部门
        /// </summary>
        public Guid? OfficeDepart { get; set; }
        /// <summary>
        /// 处室负责人
        /// </summary>
        public Guid? OfficeLeader { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? OfficeCreateTime { get; set; }
    }
}
