using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 企业自行监测_监测方案
    /// </summary>
    public partial class QyzxjcJcfa
    {
        /// <summary>
        /// 方案编号
        /// </summary>
        public string Vid { get; set; }
        /// <summary>
        /// 方案名称
        /// </summary>
        public string Famc { get; set; }
        /// <summary>
        /// 方案版本
        /// </summary>
        public string Version { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Cjr { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string Zt { get; set; }
        /// <summary>
        /// 企业ID
        /// </summary>
        public string Qybh { get; set; }
        /// <summary>
        /// 方案开始时间
        /// </summary>
        public DateTime? Fakssj { get; set; }
        /// <summary>
        /// 方案结束时间
        /// </summary>
        public DateTime? Fajssj { get; set; }
        /// <summary>
        /// 方案文件
        /// </summary>
        public string Fawj { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string Sheng { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string Shi { get; set; }
        /// <summary>
        /// 县
        /// </summary>
        public string Xian { get; set; }
        /// <summary>
        /// 质控措施
        /// </summary>
        public string Zkcs { get; set; }
        /// <summary>
        /// 备案状态
        /// </summary>
        public string Bazt { get; set; }
        /// <summary>
        /// 公开开始时间
        /// </summary>
        public DateTime? Gkkssj { get; set; }
        /// <summary>
        /// 公开结束时间
        /// </summary>
        public DateTime? Gkjssj { get; set; }
        /// <summary>
        /// 平面图
        /// </summary>
        public string Pmt { get; set; }
        /// <summary>
        /// 示意图
        /// </summary>
        public string Syt { get; set; }
        /// <summary>
        /// 方案盖章文件
        /// </summary>
        public string Fagzwj { get; set; }
        /// <summary>
        /// 正式方案审核状态（0.等待确认 1.已审核）
        /// </summary>
        public string Zsfashzt { get; set; }
        /// <summary>
        /// 审核地区
        /// </summary>
        public string Shdq { get; set; }
        /// <summary>
        /// 数据标记来源（0自行监测方案录入1监督性监测方案导入）
        /// </summary>
        public string Status { get; set; }
    }
}
