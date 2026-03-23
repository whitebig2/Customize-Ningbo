using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Customize_Ningbo_SXT_Service_Module.Models
{
    ///<summary>
    ///用电监控_设备信息表表
    /// </summary>
    public class YdjkSbjbxx
    {

        
        /// <summary>
        /// 设备编号
        /// </summary>
        public string equipId { get; set; }
        
        /// <summary>
        /// 设备名称
        /// </summary>
        public string equipName { get; set; }
        
        /// <summary>
        /// 企业名称
        /// </summary>
        public string companyName { get; set; }
        
        /// <summary>
        /// 额度功率
        /// </summary>
        public string ratedPower { get; set; }
        
        /// <summary>
        /// 有效功率
        /// </summary>
        public string effectPower { get; set; }
        
        /// <summary>
        /// 待机功率
        /// </summary>
        public string standbyPower { get; set; }
        
    }
  
}
