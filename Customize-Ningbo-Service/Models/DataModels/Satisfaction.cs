using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 满意度统计
    /// </summary>
    public class Satisfaction
    {
        ///<summary>
        ///
        ///</summary> 
        public Guid SatisfactionId { get; set; }
        ///<summary>
        ///满意度时间
        ///</summary> 
        public DateTime SatisfactionDate { get; set; }
        ///<summary>
        ///区县id
        ///</summary> 
        public Guid? SatisfactionAreaId { get; set; }

        ///<summary>
        ///得分
        ///</summary> 
        public decimal? SatisfactionScore { get; set; }
        ///<summary>
        ///满意度
        ///</summary> 
        public decimal? SatisfactionSatisfaction { get; set; }
        ///<summary>
        ///扣分原因
        ///</summary> 
        public string SatisfactionReason { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? SatisfactionCreateTime { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string SatisfactionCreateUser { get; set; }
        /// <summary>
        /// 创建人Id
        /// </summary>
        public Guid? SatisfactionCreateId { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? SatisfactionUpdateTime { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        public string SatisfactionUpdateUser { get; set; }
        /// <summary>
        /// 更新人Id
        /// </summary>
        public Guid? SatisfactionUpdateId { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string SatisfactionAreaName { get; set;  }
    }
}
