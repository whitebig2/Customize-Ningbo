using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 加减分
    /// </summary>
    public class PlusminusGrade
    {
        ///<summary>
        ///加减分id
        ///</summary> 
        public Guid PlusminusGradeId { get; set; }
        ///<summary>
        ///区县Id
        ///</summary> 
        public Guid PlusminusGradeAreaId { get; set; }
        ///<summary>
        ///类别
        ///</summary> 
        public int? PlusminusGradeType { get; set; }
        ///<summary>
        ///加减分事由
        ///</summary> 
        public string PlusminusGradeCause { get; set; }
        ///<summary>
        ///开始时间
        ///</summary> 
        public DateTime PlusminusGradeStartTime { get; set; }
        ///<summary>
        ///结束时间
        ///</summary> 
        public DateTime PlusminusGradeEndTime { get; set; }
        ///<summary>
        ///1 加分，2减分
        ///</summary> 
        public int? PlusminusGradeIsAdd { get; set; }
        ///<summary>
        ///分值
        ///</summary> 
        public decimal PlusminusGradeScore { get; set; }
        ///<summary>
        ///创建时间
        ///</summary> 
        public DateTime PlusminusGradeCreateTime { get; set; }
        ///<summary>
        ///创建人
        ///</summary> 
        public string PlusminusGradeCreateUser { get; set; }
        ///<summary>
        ///创建人Id
        ///</summary> 
        public Guid PlusminusGradeCreateId { get; set; }
        ///<summary>
        ///更新时间
        ///</summary> 
        public DateTime? PlusminusGradeUpdateTime { get; set; }
        ///<summary>
        ///更新人
        ///</summary> 
        public string PlusminusGradeUpdateUser { get; set; }
        ///<summary>
        ///更新人Id
        ///</summary> 
        public Guid? PlusminusGradeUpdateId { get; set; }
        /// <summary>
        /// 区县名称
        /// </summary>
        public string PlusminusGradeAreaName { get; set; }

    }
}
