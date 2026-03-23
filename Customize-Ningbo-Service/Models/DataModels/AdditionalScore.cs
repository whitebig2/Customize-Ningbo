using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 赋分（附加分）信息1:特别赋分3: 典型案例(为了编号统一),4直查案件(20220304新增)
    /// </summary>
    public class AdditionalScore
    {
        /// <summary>
        /// 赋分记录id
        /// </summary>
        public Guid AdditionalScoreId { get; set; }
        /// <summary>
        ///  赋分类型（1:特别赋分3: 典型案例,4直查案件）必传
        /// </summary>
        public int AdditionalScoreType { get; set; }
        /// <summary>
        ///  赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
        /// </summary>
        public int? AdditionalScoreSubType { get; set; }
        /// <summary>
        ///  关联处室id
        /// </summary>
        public Guid AdditionalScoreOfficeId { get; set; }
        /// <summary>
        ///  关联用户id
        /// </summary>
        public Guid AdditionalScoreUserId { get; set; }

        /// <summary>
        ///  加分事由（加分说明）
        /// </summary>
        public string AdditionalScoreDirections { get; set; }
        /// <summary>
        ///  开始时间
        /// </summary>
        public DateTime AdditionalScoreStartTime { get; set; }
        /// <summary>
        ///  结束时间
        /// </summary>
        public DateTime? AdditionalScoreEndTime { get; set; }
        /// <summary>
        ///  赋分值
        /// </summary>
        public decimal? AdditionalScoreScore { get; set; }
        /// <summary>
        ///  创建时间
        /// </summary>
        public DateTime? AdditionalScoreCreateTime { get; set; }
        /// <summary>
        ///  修改时间
        /// </summary>
        public DateTime? AdditionalScoreUpdateTime { get; set; }


        //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
        /// <summary>
        /// 任务创建时，用户姓名
        /// </summary>
        public String AdditionalScoreUserOldName { get; set; }
        /// <summary>
        /// 任务创建时，处室名称
        /// </summary>
        public String AdditionalScoreOfficeOldName { get; set; }

        //------2022.03.03新增需要，发文时间，所有时间匹配，统计都用该字段
        /// <summary>
        /// 发文时间，所有查询统计改成这个字段
        /// </summary>
        public DateTime AdditionalScoreSendTime { get; set; }
    }
}
