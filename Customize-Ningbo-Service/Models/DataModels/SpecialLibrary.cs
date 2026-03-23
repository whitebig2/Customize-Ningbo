using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 专项行动库
    /// </summary>
    public class SpecialLibrary
    {
        ///<summary>
        ///
        ///</summary> 
        public Guid Id { get; set; }
        ///<summary>
        ///专项行动名称
        ///</summary> 
        public string Name { get; set; }
        ///<summary>
        ///开始时间
        ///</summary> 
        public DateTime StartTime { get; set; }
        ///<summary>
        ///结束时间
        ///</summary> 
        public DateTime EndTime { get; set; }
        ///<summary>
        ///类别（0市级，1省级，2部级）
        ///</summary> 
        public int Type { get; set; }
        ///<summary>
        ///详情
        ///</summary> 
        public string Detail { get; set; }
        ///<summary>
        ///创建人Id
        ///</summary> 
        [JsonIgnore]
        public Guid CreateId { get; set; }
        ///<summary>
        ///创建人名称
        ///</summary> 
        [JsonIgnore]
        public string CreateName { get; set; }
        ///<summary>
        ///创建时间
        ///</summary> 
        [JsonIgnore]
        public DateTime CreateTime { get; set; }
        ///<summary>
        ///更新人Id
        ///</summary> 
        [JsonIgnore]
        public Guid? UpdateId { get; set; }
        ///<summary>
        ///更新人名称
        ///</summary> 
        [JsonIgnore]
        public string UpdateName { get; set; }
        ///<summary>
        ///更新时间
        ///</summary> 
        [JsonIgnore]
        public DateTime? UpdateTime { get; set; }

    }
}
