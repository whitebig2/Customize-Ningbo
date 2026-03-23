using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 自动监控查处数
    /// </summary>
    public class AutoMonNum
    {
        ///<summary>
        ///自动监控查处数Id
        ///</summary> 
        public Guid AutoMonNumId { get; set; }
        ///<summary>
        ///区县Id
        ///</summary> 
        public Guid AutoMonNumAreaId { get; set; }
        ///<summary>
        ///区县名称
        ///</summary> 
        public string AutoMonNumAreaName { get; set; }
        ///<summary>
        ///时间
        ///</summary> 
        public DateTime AutoMonNumTime { get; set; }
        ///<summary>
        ///自动监控站点数
        ///</summary> 
        public int? AutoMonNumSiteNum { get; set; }
        ///<summary>
        ///有效站点数
        ///</summary> 
        public int? AutoMonNumValidSiteNum { get; set; }
        ///<summary>
        ///超标督办数/件
        ///</summary> 
        public int? AutoMonNumOverHandleNum { get; set; }
        ///<summary>
        ///超标督办件办理数
        ///</summary> 
        public int? AutoMonNumManageNum { get; set; }
        ///<summary>
        ///超标督办办结数
        ///</summary> 
        public int? AutoMonNumEndNum { get; set; }
        ///<summary>
        ///自动监控超标报警数
        ///</summary> 
        public int? AutoMonNumWarningNum { get; set; }
        ///<summary>
        ///超标报警现场检查数
        ///</summary> 
        public int? AutoMonNumInspectNum { get; set; }
        ///<summary>
        ///未完成数
        ///</summary> 
        public int? AutoMonNumUnfinishedNum { get; set; }
        ///<summary>
        ///严重超标部督办数
        ///</summary> 
        public int? AutoMonNumSeverityPartNum { get; set; }
        ///<summary>
        ///严重超标省督办数
        ///</summary> 
        public int? AutoMonNumSeverityProvinceNum { get; set; }
        ///<summary>
        ///视频监控异常数
        ///</summary> 
        public int? AutoMonNumMonitoringNum { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public DateTime AutoMonNumCreateTime { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public string AutoMonNumCreateUser { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public Guid AutoMonNumCreateId { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public DateTime? AutoMonNumUpdateTime { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public string AutoMonNumUpdateUser { get; set; }
        ///<summary>
        ///
        ///</summary> 
        public Guid? AutoMonNumUpdateId { get; set; }
        /// <summary>
        /// 季度
        /// </summary>
        public int? AutoMonNumQuarter { get; set;  }
    }
}
