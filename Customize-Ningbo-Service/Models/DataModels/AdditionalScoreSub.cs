using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 赋分子类（用于存放副办信息记录）
    /// </summary>
    public class AdditionalScoreSub
    {
        /// <summary>
        /// 赋分子表记录id
        /// </summary>
        public Guid AdditionalScoreSubId { get; set; }
        /// <summary>
        /// 赋分类型（1:特别赋分3: 典型案例4:直查案件）
        /// </summary>
        public int? AdditionalScoreSubMainType { get; set; }
        /// <summary>
        /// 赋分记录id
        /// </summary>
        public Guid AdditionalScoreSubMainId { get; set; }
        /// <summary>
        /// 对应打分用户类型（0:主办人1:副办人）
        /// </summary>
        public int? AdditionalScoreSubUserType { get; set; }
        /// <summary>
        /// 关联用户id
        /// </summary>
        public Guid? AdditionalScoreSubUserId { get; set; }
        /// <summary>
        /// 任务创建时，用户名称
        /// </summary>
        public string AdditionalScoreSubUserName { get; set; }
        /// <summary>
        /// 问题实际得分
        /// </summary>
        public double? AdditionalScoreSubReal { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? AdditionalScoreSubCreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? AdditionalScoreSubUpdateTime { get; set; }
        //按需求新增，需要关联人员所在处室 。 2022 4.1新增需求，来源于产品

        /// <summary>
        /// 赋分人员对应处室id
        /// </summary>
        public Guid? AdditionalScoreSubOfficeId { get; set; }
        /// <summary>
        /// 赋分人员对应处室名称
        /// </summary>
        public string AdditionalScoreSubOfficeName { get; set; }
    }
}
