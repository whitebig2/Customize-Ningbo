using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 移动执法_掌上执法笔录信息表
    /// </summary>
    public partial class YdzfZszfblxx
    {
        /// <summary>
        /// 任务ID，唯一标识
        /// </summary>
        public string Rwid { get; set; }
        /// <summary>
        /// 现场执法编号(移动执法系统自用字段)
        /// </summary>
        public string Xczfbh { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public string Rwlx { get; set; }
        /// <summary>
        /// 任务code
        /// </summary>
        public string Rwdm { get; set; }
        /// <summary>
        /// 任务来源code
        /// </summary>
        public string Rwlydm { get; set; }
        /// <summary>
        /// 任务来源名称
        /// </summary>
        public string Rwlymc { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public string Rwzt { get; set; }
        /// <summary>
        /// 企业统一社会信用代码
        /// </summary>
        public string Tyshxydm { get; set; }
        /// <summary>
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
        /// <summary>
        /// 企业经度
        /// </summary>
        public string Qyjd { get; set; }
        /// <summary>
        /// 企业纬度
        /// </summary>
        public string Qywd { get; set; }
        /// <summary>
        /// 检查对象类型
        /// </summary>
        public string Jcdxlx { get; set; }
        /// <summary>
        /// 检查完成时间
        /// </summary>
        public DateTime? Jcwcsj { get; set; }
        /// <summary>
        /// 计划完成时间
        /// </summary>
        public DateTime? Jhwcsj { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        public DateTime? Cjsj { get; set; }
        /// <summary>
        /// 职能
        /// </summary>
        public string Zn { get; set; }
        /// <summary>
        /// 部门(多个以分号隔开)
        /// </summary>
        public string Bm { get; set; }
        /// <summary>
        /// 部门id(多个以分号隔开)
        /// </summary>
        public string Bmid { get; set; }
        /// <summary>
        /// 双随机任务UID
        /// </summary>
        public string Uid { get; set; }
        /// <summary>
        /// 掌上执法推送的动态检查表单内容详情JSON格式
        /// </summary>
        public string Json { get; set; }
        /// <summary>
        /// 部门组织的唯一编码(多个以, 号分割)
        /// </summary>
        public string Bmzzwybm { get; set; }
        /// <summary>
        /// 行政区划
        /// </summary>
        public string Xzqh { get; set; }
        /// <summary>
        /// 任务录入人姓名
        /// </summary>
        public string Lrrxm { get; set; }
        /// <summary>
        /// 执法人员
        /// </summary>
        public string Zfry { get; set; }
        /// <summary>
        /// 执法证号
        /// </summary>
        public string Zfzh { get; set; }
        /// <summary>
        /// 执法人员及联系电话(格式：张三#1234567890,李四#15102252910)
        /// </summary>
        public string Zfrylxdh { get; set; }
        /// <summary>
        /// 动态生成关联污染源编码(移动执法系统自用字段)
        /// </summary>
        public string Glwrybh { get; set; }
        /// <summary>
        /// 动态生成关联执法笔录编号(移动执法系统自用字段)
        /// </summary>
        public string Glzfblbh { get; set; }
        /// <summary>
        /// 备注(移动执法系统自用字段)
        /// </summary>
        public string Bz { get; set; }
    }
}
