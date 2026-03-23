using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 加减分
    /// </summary>
    public class TheExposure
    {
        ///<summary>
        ///
        ///</summary> 
        public Guid TheExposureId { get; set; }
        ///<summary>
        ///区县Id
        ///</summary> 
        public Guid TheExposureAreaId { get; set; }
        ///<summary>
        ///区县名称
        ///</summary> 
        public string TheExposureAreaName { get; set; }
        ///<summary>
        ///时间
        ///</summary> 
        public DateTime? TheExposureTime { get; set; }
        ///<summary>
        ///事件名称
        ///</summary> 
        public string TheExposureEventName { get; set; }
        ///<summary>
        ///类别
        ///</summary> 
        public int? TheExposureType { get; set; }
        ///<summary>
        ///完成整改并结案(1是 2否)
        ///</summary> 
        public int? TheExposureIsFinish { get; set; }
        ///<summary>
        ///是否主动(1是 2否)
        ///</summary> 
        public int? TheExposureIsInitiative { get; set; }
        ///<summary>
        ///创建时间
        ///</summary> 
        public DateTime TheExposureCreateTime { get; set; }
        ///<summary>
        ///创建人
        ///</summary> 
        public string TheExposureCreateUser { get; set; }
        ///<summary>
        ///创建人Id
        ///</summary> 
        public Guid TheExposureCreateId { get; set; }
        ///<summary>
        ///更新时间
        ///</summary> 
        public DateTime? TheExposureUpdateTime { get; set; }
        ///<summary>
        ///更新人
        ///</summary> 
        public string TheExposureUpdateUser { get; set; }
        ///<summary>
        ///更新人Id
        ///</summary> 
        public Guid? TheExposureUpdateId { get; set; }

        ///<summary>
        ///备注
        ///</summary> 
        public string TheExposureBak { get; set; }


    }
}
