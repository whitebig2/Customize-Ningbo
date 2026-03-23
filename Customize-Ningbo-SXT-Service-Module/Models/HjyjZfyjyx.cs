using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急_政府应急演习
    /// </summary>
    public partial class HjyjZfyjyx
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Bt { get; set; }
        /// <summary>
        /// 所属省份
        /// </summary>
        public string Sssf { get; set; }
        /// <summary>
        /// 所属地市
        /// </summary>
        public string Ssds { get; set; }
        /// <summary>
        /// 所属区县
        /// </summary>
        public string Ssqx { get; set; }
        /// <summary>
        /// 主办单位
        /// </summary>
        public string Zbdw { get; set; }
        /// <summary>
        /// 主办单位类型
        /// </summary>
        public string Zbdwlx { get; set; }
        /// <summary>
        /// 演习地址
        /// </summary>
        public string Yxdz { get; set; }
        /// <summary>
        /// 演习时间
        /// </summary>
        public DateTime? Yxsj { get; set; }
        /// <summary>
        /// 演习结束时间
        /// </summary>
        public DateTime? Yxjssj { get; set; }
        /// <summary>
        /// 演习类型（代码集：HJYJ_YXLX）
        /// </summary>
        public string Yxlx { get; set; }
        /// <summary>
        /// 污染类别
        /// </summary>
        public string Wrlb { get; set; }
        /// <summary>
        /// 描述信息
        /// </summary>
        public string Msxx { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Cjr { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Xgr { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
    }
}
