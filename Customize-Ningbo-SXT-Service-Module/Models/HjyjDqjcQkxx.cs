using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急_定期检查_情况信息
    /// </summary>
    public partial class HjyjDqjcQkxx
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
        /// 是否提交(YES:已提交; NO:未提交)
        /// </summary>
        public string Sftj { get; set; }
        /// <summary>
        /// 系统序号
        /// </summary>
        public string Xtxh { get; set; }
        /// <summary>
        /// 检查时间
        /// </summary>
        public DateTime? Jcsj { get; set; }
        /// <summary>
        /// 检查人员
        /// </summary>
        public string Jcry { get; set; }
        /// <summary>
        /// 检查事由
        /// </summary>
        public string Jcsy { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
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
        /// 经度
        /// </summary>
        public string Jd { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string Wd { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string Adrress { get; set; }
        /// <summary>
        /// ZC:正常,TC:停产,GT：关停
        /// </summary>
        public string Scqk { get; set; }
        /// <summary>
        /// 组织机构编号
        /// </summary>
        public string Orgid { get; set; }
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
