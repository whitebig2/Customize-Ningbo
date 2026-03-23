using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急风险源应急装备
    /// </summary>
    public partial class HjyjFxyyjzb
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
        /// 装备名称
        /// </summary>
        public string Zbmc { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int? Sl { get; set; }
        /// <summary>
        /// 品牌
        /// </summary>
        public string Pp { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Jj { get; set; }
        /// <summary>
        /// 使用范围
        /// </summary>
        public string Syfw { get; set; }
        /// <summary>
        /// 标准配置参数
        /// </summary>
        public string Bzpzcs { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? Xgsj { get; set; }
    }
}
