using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急风险源应急预案
    /// </summary>
    public partial class HjyjFxyyjya
    {
        /// <summary>
        /// 序号
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 系统序号（关联T_SJZX_HJYJ_FXY的XH）
        /// </summary>
        public string Xtxh { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Bt { get; set; }
        /// <summary>
        /// 发布单位名称
        /// </summary>
        public string Fbdwmc { get; set; }
        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? Fbsj { get; set; }
        /// <summary>
        /// 备案时间
        /// </summary>
        public DateTime? Basj { get; set; }
        /// <summary>
        /// 预案类别（代码集：HJYJ_YALB）具体内容对应公共代码集接口中DMJBH=HJYJ_YALB的值
        /// </summary>
        public string Yalb { get; set; }
        /// <summary>
        /// 风险等级（代码集：HJYJ_FXYDJ ）具体内容对应公共代码集接口中DMJBH=HJYJ_FXYDJ的值
        /// </summary>
        public string Fxdj { get; set; }
        /// <summary>
        /// 预案编制类型（代码集：HJYJ_YABZLX）具体内容对应公共代码集接口中DMJBH=HJYJ_YABZLX的值
        /// </summary>
        public string Bzlx { get; set; }
        /// <summary>
        /// 描述信息
        /// </summary>
        public string Msxx { get; set; }
        /// <summary>
        /// 是否启动过预案
        /// </summary>
        public string Sfqdgya { get; set; }
        /// <summary>
        /// 是否有效（0：无效；1或者空：有效）
        /// </summary>
        public string Sfyx { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修订时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
        














    }
}
