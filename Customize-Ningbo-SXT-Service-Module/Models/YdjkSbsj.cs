using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Customize_Ningbo_SXT_Service_Module.Models
{
    ///<summary>
    ///用电监控_设备数据表表
    /// </summary>
    public class YdjkSbsj
    {

        
        /// <summary>
        /// 设备编号
        /// </summary>
        public string equipId { get; set; }
        
        /// <summary>
        /// 运行时间
        /// </summary>
        public DateTime dateTime { get; set; }
        
        /// <summary>
        /// 有功功率
        /// </summary>
        public string activePower { get; set; }
        
        /// <summary>
        /// 无功功率
        /// </summary>
        public string reactivePower { get; set; }
        
        /// <summary>
        /// 总功率因数
        /// </summary>
        public string totalPowerFactor { get; set; }
        
        /// <summary>
        /// 总有攻电量示值
        /// </summary>
        public string activeEnergyValue { get; set; }
        
        /// <summary>
        /// 总无功电量示值
        /// </summary>
        public string reactiveEnergyValue { get; set; }
        
        /// <summary>
        /// A项电压
        /// </summary>
        public string aphaseVoltage { get; set; }
        
        /// <summary>
        /// B项电压
        /// </summary>
        public string bphaseVoltage { get; set; }
        
        /// <summary>
        /// C项电压
        /// </summary>
        public string cphaseVoltage { get; set; }
        
        /// <summary>
        /// A项电流
        /// </summary>
        public string aphaseCurrent { get; set; }
        
        /// <summary>
        /// B项电流
        /// </summary>
        public string bphaseCurrent { get; set; }
        
        /// <summary>
        /// C项电流
        /// </summary>
        public string cphaseCurrent { get; set; }
        
    }

  
      
    
}
