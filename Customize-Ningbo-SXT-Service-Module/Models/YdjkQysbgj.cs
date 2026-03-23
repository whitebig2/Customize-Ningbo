using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Customize_Ningbo_SXT_Service_Module.Models
{
    ///<summary>
    ///用电监控_企业设备告警表表
    /// </summary>
    public class YdjkQysbgj
    {      
        /// <summary>
        /// 所属区域
        /// </summary>
        public string divisionName { get; set; }
        
        /// <summary>
        /// 监管企业数
        /// </summary>
        public int? companyNum { get; set; }
        
        /// <summary>
        /// 设施数量
        /// </summary>
        public int? equipNum { get; set; }
        
        /// <summary>
        /// 告警数量
        /// </summary>
        public int? warnNum { get; set; }
        
        /// <summary>
        /// 告警处置率
        /// </summary>
        public string warnDealRate { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? totalTime { get; set; }


        public decimal? punishNum { get; set; }

    }


}
