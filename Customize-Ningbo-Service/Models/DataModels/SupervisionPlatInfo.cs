using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 执法平台信息
    /// </summary>
    public class SupervisionPlatInfo
    {
        /// <summary>
        /// 执法平台信息ID 
        /// </summary>

        public Guid SupervisionPlatID { get; set; }
        /// <summary>
        /// 区域ID
        /// </summary>
        public Guid? AreaID { get; set; }
        /// <summary>
        /// 一大类名称
        /// </summary>
        public string OneClassName { get; set; }
        /// <summary>
        /// 二大类名称
        /// </summary>
        public string TwoClassName { get; set; }
        /// <summary>
        /// 三大类名称
        /// </summary>
        public string ThreeClassName { get; set; }
        /// <summary>
        /// 数值
        /// </summary>
        public decimal? Value { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? SupervisionplatCreatetime { get; set; }
    }
}
