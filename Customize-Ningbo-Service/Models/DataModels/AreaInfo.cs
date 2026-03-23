using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 区域信息，区县执法
    /// </summary>
    public class AreaInfo
    {
        /// <summary>
        /// 区域id
        /// </summary>
        public Guid AreaInfoId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaInfoName { get; set; }
        /// <summary>
        /// 区域核定人数
        /// </summary>
        public int? AreaInfoPeople { get; set; }
        /// <summary>
        /// 区域联系人
        /// </summary>
        public string AreaInfoContact { get; set; }
        /// <summary>
        /// 区域联系电话
        /// </summary>
        public string AreaInfoTelephone { get; set; }
        /// <summary>
        /// 区域联系人id
        /// </summary>
        public Guid? AreaInfoContactId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? AreaInfoCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? AreaInfoUpdateTime { get; set; } 

        //----预留留底，查询调整历史用

        /// <summary>
        /// 创建用户
        /// </summary>
        public string AreaInfoCreateUser { get; set; }
        /// <summary>
        /// 创建时用户记录id
        /// </summary>
        public Guid? AreaInfoCreateId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        public string AreaInfoUpdateUser { get; set; }
        /// <summary>
        /// 修改用户id
        /// </summary>
        public Guid? AreaInfoUpdateId { get; set; }

    }
}
