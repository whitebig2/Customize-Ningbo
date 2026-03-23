using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 用户信息表
    /// </summary>
    public partial class User
    {
        /// <summary>
        /// 用户记录id
        /// </summary>
        public Guid UserId { get; set; }
        /// <summary>
        /// 人员姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 联系方式
        /// </summary>
        public string UserTel { get; set; }
        /// <summary>
        /// 所属处室
        /// </summary>
        public Guid? UserOffice { get; set; }
        /// <summary>
        /// 所属部门，目前不考虑同一处室不同部门，修改时，是否统一修改的问题
        /// </summary>
        public Guid? UserDepart { get; set; }
        /// <summary>
        /// 职务
        /// </summary>
        public string UserJob { get; set; }
        /// <summary>
        /// 用户创建时间
        /// </summary>
        public DateTime? UserCreateTime { get; set; }
        /// <summary>
        /// 用户更新时间
        /// </summary>
        public DateTime? UserUpdateTime { get; set; }
    }
}
