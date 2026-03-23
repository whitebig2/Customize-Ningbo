using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 局信息
    /// </summary>
    public class BureauInfo
    {
        /// <summary>
        /// 局ID
        /// </summary>
        public Guid BureauInfoId { get; set; }
        /// <summary>
        /// 局名称
        /// </summary>
        public string BureauInfoName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? BureauInfoCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? BureauInfoUpdateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string? BureauInfoCreateUser { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public Guid? BureauInfoCreateId { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string? BureauInfoUpdateUser { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public Guid? BureauInfoUpdateId { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int BureauInfoIndex { get; set; }
    }
}
