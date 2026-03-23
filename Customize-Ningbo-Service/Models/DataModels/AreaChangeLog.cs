using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 区域基础信息调整记录,多为预留字段
    /// </summary>
    public class AreaChangeLog
    {
        /// <summary>
        /// 区域核定人数变更记录id
        /// </summary>
        public Guid AreaChangeLogId { get; set; }
        /// <summary>
        /// 关联区域id
        /// </summary>
        public Guid AreaChangeLogAreaId { get; set; }
        /// <summary>
        /// 旧区域名称记录
        /// </summary>
        public string AreaChangeLogOldName { get; set; }
        /// <summary>
        /// 新区域名称记录
        /// </summary>
        public string AreaChangeLogNewName { get; set; }
        /// <summary>
        /// 旧区域核定人数记录
        /// </summary>
        public int? AreaChangeLogOldPeople { get; set; }
        /// <summary>
        /// 新区域核定人数记录
        /// </summary>
        public int? AreaChangeLogNewPeople { get; set; }
        /// <summary>
        /// 旧区域联系人记录
        /// </summary>
        public string AreaChangeLogOldContact { get; set; }
        /// <summary>
        /// 新区域联系人记录
        /// </summary>
        public string AreaChangeLogNewContact { get; set; }
        /// <summary>
        /// 旧区域联系电话记录
        /// </summary>
        public string AreaChangeLogOldTelephone { get; set; }
        /// <summary>
        /// 新区域联系电话记录
        /// </summary>
        public string AreaChangeLogNewTelephone { get; set; }
        /// <summary>
        /// 旧区域联系人id记录
        /// </summary>
        public Guid? AreaChangeLogOldContactId { get; set; }
        /// <summary>
        /// 新区域联系人id记录
        /// </summary>
        public Guid? AreaChangeLogNewContactId { get; set; }
        /// <summary>
        /// 数据历史记录时间
        /// </summary>
        public DateTime? AreaChangeLogOldTime { get; set; }
        /// <summary>
        /// 数据调整时间,新数据日期
        /// </summary>
        public DateTime? AreaChangeLogNewTime { get; set; }
        /// <summary>
        /// 数据记录调整时间记录
        /// </summary>
        public DateTime? AreaChangeLogTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? AreaChangeLogCreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? AreaChangeLogUpdateTime { get; set; }

        //----预留留底，查询调整历史用

        /// <summary>
        /// 创建用户
        /// </summary>
        public string AreaChangeLogUserName { get; set; }
        /// <summary>
        /// 创建时用户记录id
        /// </summary>
        public Guid? AreaChangeLogUserId { get; set; }
    }
}
