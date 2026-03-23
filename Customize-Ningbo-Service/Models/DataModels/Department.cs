using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 部门信息
    /// 目前只包含最基础的名称信息，因为处室中需要选择,但不考虑页面使用
    /// </summary>
    public class Department
    {
        /// <summary>
        /// 部门信息id
        /// </summary>
        public Guid DepartmentId { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        public string DepartmentName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DepartmentCreateTime { get; set; }
    }
}
