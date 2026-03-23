using System;
using System.Collections.Generic;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    /// <summary>
    /// 环境应急环境安全隐患排查_整改情况	
    /// </summary>
    public partial class HjyjHjaqyhpcJcjl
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
        /// 企业名称
        /// </summary>
        public string Qymc { get; set; }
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
        /// 法人代表
        /// </summary>
        public string Frdb { get; set; }
        /// <summary>
        /// 环保管理人
        /// </summary>
        public string Hbglr { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string Lxdh { get; set; }
        /// <summary>
        /// 企业负责人
        /// </summary>
        public string Qyfzr { get; set; }
        /// <summary>
        /// 企业负责人联系电话
        /// </summary>
        public string Hzrdh { get; set; }
        /// <summary>
        /// 生产状态
        /// </summary>
        public string Scqk { get; set; }
        /// <summary>
        /// 检查类型（dqxc：定期巡查；jc：专项稽查）
        /// </summary>
        public string Jclb { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案(1:有;0:无)
        /// </summary>
        public string Yjya { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案_编制情况1规范;0:不规范)
        /// </summary>
        public string Yjyabzqk { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案_备案情况(1:是;0:否)
        /// </summary>
        public string Yjyabaqk { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案演练(1:有开展;0:无开展)
        /// </summary>
        public string Yjyayx { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案演练_时间(年月)
        /// </summary>
        public DateTime? Yjyayxsj { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案演练_总结情况(1:有;0:无)
        /// </summary>
        public string Yjyayxzjqk { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急物资管理(1; 有管理;0:无管理)
        /// </summary>
        public string Yjwzgl { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急物资管理配备情况(1：规范;0:不规范)
        /// </summary>
        public string Yjwzglsfgf { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急救援力量
        /// </summary>
        public string Yjjyll { get; set; }
        /// <summary>
        /// 环境风险防控制度_环境安全培训（1:有开展,0:无开展）
        /// </summary>
        public string Hjaqpx { get; set; }
        /// <summary>
        /// 环境风险防控制度_环境安全培训时间（年月）
        /// </summary>
        public DateTime? Hjaqpxsj { get; set; }
        /// <summary>
        /// 环境风险防控制度_环境安全培训总结情况(1：有总结;0:无总结)
        /// </summary>
        public string Hjaqsfzj { get; set; }
        /// <summary>
        /// 环境风险防控制度_环境安全隐患排查(1:有机制;0:没有机制)
        /// </summary>
        public string Hjaqyhpc { get; set; }
        /// <summary>
        /// 环境风险防控制度_环境安全隐患排查台账情况(1:健全;0:不健全)
        /// </summary>
        public string Hjaqtzqk { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急预案和应急预案演练公开情况
        /// </summary>
        public string Yjyaylgkqk { get; set; }
        /// <summary>
        /// 环境风险防控制度_突发环境事件信息通报机制
        /// </summary>
        public string Tfhjsjtbjz { get; set; }
        /// <summary>
        /// 环境风险防控制度_突发环境事件信息通报机制是否规范
        /// </summary>
        public string Tfhjsjtbjzsfgf { get; set; }
        /// <summary>
        /// 环境风险防控制度_应急救援力量_兼职队伍
        /// </summary>
        public string Jzdwll { get; set; }
        /// <summary>
        /// 环境风险防控措施_初期雨水收集系统(1:有;0:无)
        /// </summary>
        public string Cqysjxt { get; set; }
        /// <summary>
        /// 环境风险防控措施_初期雨水收集系统_是否可接入废水处理设施(1:可以;0:不可)
        /// </summary>
        public string Sfkjr { get; set; }
        /// <summary>
        /// 环境风险防控措施_事故废水应急池(1:有;0:无)
        /// </summary>
        public string Sfyyjc { get; set; }
        /// <summary>
        /// 环境风险防控措施_事故废水应急池个数
        /// </summary>
        public string Yyjcgs { get; set; }
        /// <summary>
        /// 环境风险防控措施_事故废水应急池总容量m3
        /// </summary>
        public string Yjczrl { get; set; }
        /// <summary>
        /// 环境风险防控措施_应急池容量(1:满足处置需要;0:不满足处置需要)
        /// </summary>
        public string Sfmzczxy { get; set; }
        /// <summary>
        /// 环境风险防控措施_应急池管理_收集系统是否为自流式(1:是;0:否)
        /// </summary>
        public string Sfwzls { get; set; }
        /// <summary>
        /// 环境风险防控措施_应急池管理_是否完全收集至处理设施(1:是;0:否)
        /// </summary>
        public string Sfsjclss { get; set; }
        /// <summary>
        /// 环境风险防控措施_应急池管理_日常是否保持足够缓冲容量(1:是;0:否)
        /// </summary>
        public string Sfbchcrl { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品罐区围堰(1:是;0:否)
        /// </summary>
        public string Whwy { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品罐区围堰是否规范(1:规范;0:不规范)
        /// </summary>
        public string Whwysfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品罐区切换阀(1:符合要求;0:不符合要求)
        /// </summary>
        public string Whqhf { get; set; }
        /// <summary>
        /// 环境风险防控措施_散装危化品专用仓库(1:有;0:无)
        /// </summary>
        public string Whck { get; set; }
        /// <summary>
        /// 环境风险防控措施_散装危化品专用仓库是否规范(1:规范;0:不规范)
        /// </summary>
        public string Whcksfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品装置区、装载区截流设施(1:有;0:无)
        /// </summary>
        public string Whzjlss { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品装置区、装载区截流设施是否规范(1:规范;0:不规范)
        /// </summary>
        public string Whzjlsssfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品装置区、装载区切换阀(1:有;0:无)
        /// </summary>
        public string Whzzqhf { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品装置区、装载区切换阀是否规范(1:规范;0:不规范)
        /// </summary>
        public string Whzzqhfsfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_厂区雨水口、冷却水口监视装置(1:有;0:无)
        /// </summary>
        public string Cqjszz { get; set; }
        /// <summary>
        /// 环境风险防控措施_厂区雨水口、冷却水口监视装置是否规范(1:规范;0:不规范)
        /// </summary>
        public string Cqjszzsfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_厂区雨水口、冷却水口应急阀门(1:有;0:无)
        /// </summary>
        public string Cqyjfm { get; set; }
        /// <summary>
        /// 环境风险防控措施_厂区雨水口、冷却水口应急阀门是否规范(1:规范;0:不规范)
        /// </summary>
        public string Cqyjfmsfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_生产废水总排口监视装置(1:有;0:无)
        /// </summary>
        public string Scfsjszz { get; set; }
        /// <summary>
        /// 环境风险防控措施_生产废水总排口切断装置(1:有;0:无)
        /// </summary>
        public string Scfsqdzz { get; set; }
        /// <summary>
        /// 环境风险防控措施_可燃或有毒气体泄漏报警装置(1:有;0:无)
        /// </summary>
        public string Krxlbjzz { get; set; }
        /// <summary>
        /// 环境风险防控措施_远程切断系统(1:有;0:无)
        /// </summary>
        public string Ycqdxt { get; set; }
        /// <summary>
        /// 环境风险防控措施_废水能全部输送至废水处理设施(1:是;0:否)
        /// </summary>
        public string Sszfsckss { get; set; }
        /// <summary>
        /// 环境风险防控措施_与周边重要环境风险受体的防护距离（1：符合，0：不符合环评和批复文件）
        /// </summary>
        public string Zbhjfxstfhjl { get; set; }
        /// <summary>
        /// 环境风险防控措施_有毒有害气体
        /// </summary>
        public string Ydyhqt { get; set; }
        /// <summary>
        /// 环境风险防控措施_有毒有害气体是否规范
        /// </summary>
        public string Ydyhqtsfgf { get; set; }
        /// <summary>
        /// 环境风险防控措施_危化品罐区切换阀是否规范
        /// </summary>
        public string Whqhfsfgf { get; set; }
        /// <summary>
        /// 污染治理措施_雨污分流_是否生产废水(1:是;0:否)
        /// </summary>
        public string Sfscfs { get; set; }
        /// <summary>
        /// 污染治理措施_雨污分流_生产废水专用排污沟（管）(1:有;0:无)
        /// </summary>
        public string Scfszypwg { get; set; }
        /// <summary>
        /// 污染治理措施_雨污分流_是否采用架空管线或明管套明沟(1:是;0:否)
        /// </summary>
        public string Sfcyjkgx { get; set; }
        /// <summary>
        /// 污染治理措施_废水处理设施运行(1:正常;0:不正常)
        /// </summary>
        public string Fsclssyx { get; set; }
        /// <summary>
        /// 污染治理措施_是否产生废气
        /// </summary>
        public string Sfcsfq { get; set; }
        /// <summary>
        /// 污染治理措施_废气处理设施运行(1:正常;0:不正常)
        /// </summary>
        public string Fqclssyx { get; set; }
        /// <summary>
        /// 污染治理措施_危废存储(1:有;0:无)
        /// </summary>
        public string Wfcc { get; set; }
        /// <summary>
        /// 污染治理措施_危废处置单位(1:有资质;0:没有资质)
        /// </summary>
        public string Wxczdw { get; set; }
        /// <summary>
        /// 污染治理措施_危废存储规范(1:规范;0:不规范)
        /// </summary>
        public string Ccgf { get; set; }
        /// <summary>
        /// 新发现环境安全隐患
        /// </summary>
        public decimal? Xfxaqyh { get; set; }
        /// <summary>
        /// 企业完成历史环境安全隐患整改
        /// </summary>
        public decimal? Lsaqyhzgwc { get; set; }
        /// <summary>
        /// 部门编号
        /// </summary>
        public string Bmbh { get; set; }
        /// <summary>
        /// 执法编号（关联移动执法现场执法编号）
        /// </summary>
        public string Xczfbh { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Bz { get; set; }
        /// <summary>
        /// 组织机构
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
