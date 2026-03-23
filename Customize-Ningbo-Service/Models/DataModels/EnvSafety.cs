using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 环境安全评估
    /// </summary>
    public class EnvSafety
    {
        ///<summary>
        ///环境安全Id
        ///</summary> 
        public Guid EnvSafetyId { get; set; }
        ///<summary>
        ///时间
        ///</summary> 
        public DateTime EnvSafetyTime { get; set; }
        ///<summary>
        ///区域Id
        ///</summary> 
        public Guid EnvSafetyAreaId { get; set; }
        ///<summary>
        ///区县名称
        ///</summary> 
        public string EnvSafetyAreaName { get; set; }
        ///<summary>
        ///重点风险源
        ///</summary> 
        public int? EnvSafetyKeyRiskSource { get; set; }
        ///<summary>
        ///重点 风险源隐患数
        ///</summary> 
        public int? EnvSafetyKeyRiskNum { get; set; }
        ///<summary>
        ///整改完成数
        ///</summary> 
        public int? EnvSafetyAbarbeitungNum { get; set; }
        ///<summary>
        ///整改完成率
        ///</summary> 
        public decimal? EnvSafetyAbarbeitungRate { get; set; }
        ///<summary>
        ///超期整改数
        ///</summary> 
        public int? EnvSafetyOverdueNum { get; set; }
        ///<summary>
        ///超期整改率
        ///</summary> 
        public decimal? EnvSafetyOverdueRate { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public DateTime EnvSafetyCreateTime { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public string EnvSafetyCreateUser { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public Guid EnvSafetyCreateId { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public DateTime? EnvSafetyUpdateTime { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public string EnvSafetyUpdateUser { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public Guid? EnvSafetyUpdateId { get; set; }

    }
}
