using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急_环境安全隐患排查_整改情况
    /// </summary>
    public partial class HjyjHjaqyhpcZgqk
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 风险源序号
        /// </summary>
        public string Fxyxh { get; set; }
        /// <summary>
        /// 关联检查记录表的序号
        /// </summary>
        public string Xtxh { get; set; }
        /// <summary>
        /// 整改内容
        /// </summary>
        public string Zgnr { get; set; }
        /// <summary>
        /// 整改开始时间
        /// </summary>
        public DateTime? Zgkssj { get; set; }
        /// <summary>
        /// 整改截止时间
        /// </summary>
        public DateTime? Zgjzsj { get; set; }
        /// <summary>
        /// 整改天数
        /// </summary>
        public string Zgts { get; set; }
        /// <summary>
        /// 整改状态（整改完成，未整改）
        /// </summary>
        public string Zgzt { get; set; }
        /// <summary>
        /// 实际整改完成实际
        /// </summary>
        public DateTime? Sjwcsj { get; set; }
        /// <summary>
        /// 隐患等级（一般、重大）
        /// </summary>
        public string Yhdj { get; set; }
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
