using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急风险源应急物资
    /// </summary>
    public partial class HjyjFxyyjwz
    {
        /// <summary>
        /// 序号（主键）
        /// </summary>
        public string Xh { get; set; }
        /// <summary>
        /// 系统序号（关联风险源表的XH）
        /// </summary>
        public string Xtxh { get; set; }
        /// <summary>
        /// 物资名称
        /// </summary>
        public string Wzmc { get; set; }
        /// <summary>
        /// 物资分类（代码集：HJYJ_WZFL）
        /// </summary>
        public string Wzfl { get; set; }
        /// <summary>
        /// 常备储量
        /// </summary>
        public int? Cbcl { get; set; }
        /// <summary>
        /// 现有数量
        /// </summary>
        public int? Xysl { get; set; }
        /// <summary>
        /// 所需数量
        /// </summary>
        public int? Sxsl { get; set; }
        /// <summary>
        /// 计量单位（代码集：JLDW）
        /// </summary>
        public string Jldw { get; set; }
        /// <summary>
        /// 品牌及型号
        /// </summary>
        public string Ppjxh { get; set; }
        /// <summary>
        /// 外部供应单位名称
        /// </summary>
        public string Wbgydw { get; set; }
        /// <summary>
        /// 外部供应单位联系人姓名
        /// </summary>
        public string Lxr { get; set; }
        /// <summary>
        /// 联系人电话
        /// </summary>
        public string Lxrdh { get; set; }
        /// <summary>
        /// 用途及注意事项
        /// </summary>
        public string Ytjzysx { get; set; }
        /// <summary>
        /// 物资管辖方式
        /// </summary>
        public string Wzgxfs { get; set; }
        /// <summary>
        /// 物资来源
        /// </summary>
        public string Wzly { get; set; }
    }
}
