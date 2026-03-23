using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace Customize_Ningbo_SXT_Service_Module.Models
{
    public partial class SXTContext : DbContext
    {
        public SXTContext()
        {
        }

        public SXTContext(DbContextOptions<SXTContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// 固废管理_产生台账
        /// </summary>
        public virtual DbSet<GfglCstz> GfglCstz { get; set; }
        /// <summary>
        /// 固废管理_固体废物转移联单
        /// </summary>
        public virtual DbSet<GfglGtfwzyld> GfglGtfwzyld { get; set; }
        /// <summary>
        /// 固废管理_企业信息
        /// </summary>
        public virtual DbSet<GfglQyxx> GfglQyxx { get; set; }
        /// <summary>
        /// 固废管理_危险废物经营许可证
        /// </summary>
        public virtual DbSet<GfglWxfwjyxkz> GfglWxfwjyxkz { get; set; }
        /// <summary>
        /// 固废管理_危险废物名录
        /// </summary>
        public virtual DbSet<GfglWxfwml> GfglWxfwml { get; set; }
        /// <summary>
        /// 固废管理_危险废物转移联单
        /// </summary>
        public virtual DbSet<GfglWxfwzyld> GfglWxfwzyld { get; set; }
        /// <summary>
        /// 固废管理_危险废物转移联单_废物信息
        /// </summary>
        public virtual DbSet<GfglWxfwzyldFwxx> GfglWxfwzyldFwxx { get; set; }
        /// <summary>
        /// 固废管理_一般工业固废名录
        /// </summary>
        public virtual DbSet<GfglYbgygfml> GfglYbgygfml { get; set; }
        /// <summary>
        /// 环境应急_定期检查_情况信息
        /// </summary>
        public virtual DbSet<HjyjDqjcQkxx> HjyjDqjcQkxx { get; set; }
        /// <summary>
        /// 环境应急风险源评估等级
        /// </summary>
        public virtual DbSet<HjyjFxypgdj> HjyjFxypgdj { get; set; }
        /// <summary>
        /// 环境应急_风险源信息
        /// </summary>
        public virtual DbSet<HjyjFxyxx> HjyjFxyxx { get; set; }
        /// <summary>
        /// 环境应急风险源隐患排查
        /// </summary>
        public virtual DbSet<HjyjFxyyhpc> HjyjFxyyhpc { get; set; }
        /// <summary>
        /// 环境应急风险源应急物资
        /// </summary>
        public virtual DbSet<HjyjFxyyjwz> HjyjFxyyjwz { get; set; }
        /// <summary>
        /// 环境应急风险源应急预案
        /// </summary>
        public virtual DbSet<HjyjFxyyjya> HjyjFxyyjya { get; set; }
        /// <summary>
        /// 环境应急风险源应急演习
        /// </summary>
        public virtual DbSet<HjyjFxyyjyx> HjyjFxyyjyx { get; set; }
        /// <summary>
        /// 环境应急风险源应急装备
        /// </summary>
        public virtual DbSet<HjyjFxyyjzb> HjyjFxyyjzb { get; set; }
        /// <summary>
        /// 环境应急环境安全隐患排查_整改情况
        /// </summary>
        public virtual DbSet<HjyjHjaqyhpcJcjl> HjyjHjaqyhpcJcjl { get; set; }
        /// <summary>
        /// 环境应急_环境安全隐患排查_整改情况
        /// </summary>
        public virtual DbSet<HjyjHjaqyhpcZgqk> HjyjHjaqyhpcZgqk { get; set; }
        /// <summary>
        /// 环境应急环境事件
        /// </summary>
        public virtual DbSet<HjyjHjsj> HjyjHjsj { get; set; }
        /// <summary>
        /// 环境应急_政府应急预案
        /// </summary>
        public virtual DbSet<HjyjZfyjya> HjyjZfyjya { get; set; }
        /// <summary>
        /// 环境应急_政府应急演习
        /// </summary>
        public virtual DbSet<HjyjZfyjyx> HjyjZfyjyx { get; set; }
        /// <summary>
        /// 监督性监测_废气_手工数据
        /// </summary>
        public virtual DbSet<JdxjcFqSgsj> JdxjcFqSgsj { get; set; }
        /// <summary>
        /// 监督性监测_废水_手工数据
        /// </summary>
        public virtual DbSet<JdxjcFsSgsj> JdxjcFsSgsj { get; set; }
        /// <summary>
        /// 监督性监测_无组织_手工数据
        /// </summary>
        public virtual DbSet<JdxjcWzzSgsj> JdxjcWzzSgsj { get; set; }
        /// <summary>
        /// 监督性监测_周边_手工数据
        /// </summary>
        public virtual DbSet<JdxjcZbSgsj> JdxjcZbSgsj { get; set; }
        /// <summary>
        /// 监督性监测_噪声_手工数据
        /// </summary>
        public virtual DbSet<JdxjcZsSgsj> JdxjcZsSgsj { get; set; }
        /// <summary>
        /// 企业自行监测_厂界噪声监测点
        /// </summary>
        public virtual DbSet<QyzxjcCjzsjcd> QyzxjcCjzsjcd { get; set; }
        /// <summary>
        /// 企业自行监测_厂界噪声手工监测结果
        /// </summary>
        public virtual DbSet<QyzxjcCjzssgjcjg> QyzxjcCjzssgjcjg { get; set; }
        /// <summary>
        /// 企业自行监测_废气监测点
        /// </summary>
        public virtual DbSet<QyzxjcFqjcd> QyzxjcFqjcd { get; set; }
        /// <summary>
        /// 企业自行监测_废气手工监测结果
        /// </summary>
        public virtual DbSet<QyzxjcFqsgjcjg> QyzxjcFqsgjcjg { get; set; }
        /// <summary>
        /// 企业自行监测_废气在线监测结果
        /// </summary>
        public virtual DbSet<QyzxjcFqzxjcjg> QyzxjcFqzxjcjg { get; set; }
        /// <summary>
        /// 企业自行监测_废水监测点
        /// </summary>
        public virtual DbSet<QyzxjcFsjcd> QyzxjcFsjcd { get; set; }
        /// <summary>
        /// 企业自行监测_废水手工监测结果
        /// </summary>
        public virtual DbSet<QyzxjcFssgjcjg> QyzxjcFssgjcjg { get; set; }
        /// <summary>
        ///  企业自行监测_废水在线监测结果
        /// </summary>
        public virtual DbSet<QyzxjcFszxjcjg> QyzxjcFszxjcjg { get; set; }
        /// <summary>
        /// 企业自行监测_监测方案
        /// </summary>
        public virtual DbSet<QyzxjcJcfa> QyzxjcJcfa { get; set; }
        /// <summary>
        /// 企业自行监测_企业基本信息
        /// </summary>
        public virtual DbSet<QyzxjcQyjbxx> QyzxjcQyjbxx { get; set; }
        /// <summary>
        /// 企业自行监测_无组织监测点
        /// </summary>
        public virtual DbSet<QyzxjcWzzjcd> QyzxjcWzzjcd { get; set; }
        /// <summary>
        /// 企业自行监测_无组织手工监测结果
        /// </summary>
        public virtual DbSet<QyzxjcWzzsgjcjg> QyzxjcWzzsgjcjg { get; set; }
        /// <summary>
        /// 企业自行监测_周边环境监测点
        /// </summary>
        public virtual DbSet<QyzxjcZbhjjcd> QyzxjcZbhjjcd { get; set; }
        /// <summary>
        /// 企业自行监测_周边环境手工监测结果
        /// </summary>
        public virtual DbSet<QyzxjcZbhjsgjcjg> QyzxjcZbhjsgjcjg { get; set; }
        /// <summary>
        /// 生态环境信用评价结果
        /// </summary>
        public virtual DbSet<Sthjxypjjg> Sthjxypjjg { get; set; }
        /// <summary>
        /// 污染源在线监测_废气督办
        /// </summary>
        public virtual DbSet<WryzxjcFqdb> WryzxjcFqdb { get; set; }
        /// <summary>
        /// 废气告警确认信息
        /// </summary>
        public virtual DbSet<WryzxjcFqgjqrxx> WryzxjcFqgjqrxx { get; set; }
        /// <summary>
        /// 污染源在线监测_废气排放口
        /// </summary>
        public virtual DbSet<WryzxjcFqpfk> WryzxjcFqpfk { get; set; }
        /// <summary>
        /// 污染源在线监测_废气排放口运行情况
        /// </summary>
        public virtual DbSet<WryzxjcFqpfkyxqk> WryzxjcFqpfkyxqk { get; set; }
        /// <summary>
        /// 污染源在线监测_废气排口运行情况_年数据
        /// </summary>
        public virtual DbSet<WryzxjcFqpkyxqkNsj> WryzxjcFqpkyxqkNsj { get; set; }
        /// <summary>
        /// 废气日告警
        /// </summary>
        public virtual DbSet<WryzxjcFqrgj> WryzxjcFqrgj { get; set; }
        /// <summary>
        /// 污染源在线监测_废气日数据
        /// </summary>
        public virtual DbSet<WryzxjcFqrsj> WryzxjcFqrsj { get; set; }
        /// <summary>
        /// 废气小时告警
        /// </summary>
        public virtual DbSet<WryzxjcFqxsgj> WryzxjcFqxsgj { get; set; }
        /// <summary>
        /// 污染源在线监测_废气小时数据
        /// </summary>
        public virtual DbSet<WryzxjcFqxssj> WryzxjcFqxssj { get; set; }
        /// <summary>
        /// 污染源在线监测_废气督办
        /// </summary>
        public virtual DbSet<WryzxjcFsdb> WryzxjcFsdb { get; set; }
        /// <summary>
        /// 废水告警确认信息
        /// </summary>
        public virtual DbSet<WryzxjcFsgjqrxx> WryzxjcFsgjqrxx { get; set; }
        /// <summary>
        /// 污染源在线监测_废水排放口
        /// </summary>
        public virtual DbSet<WryzxjcFspfk> WryzxjcFspfk { get; set; }
        /// <summary>
        /// 污染源在线监测_废水排放口运行情况
        /// </summary>
        public virtual DbSet<WryzxjcFspfkyxqk> WryzxjcFspfkyxqk { get; set; }
        /// <summary>
        /// 污染源在线监测_废水排口运行情况_年数据
        /// </summary>
        public virtual DbSet<WryzxjcFspkyxqkNsj> WryzxjcFspkyxqkNsj { get; set; }
        /// <summary>
        /// 废水日告警
        /// </summary>
        public virtual DbSet<WryzxjcFsrgj> WryzxjcFsrgj { get; set; }
        /// <summary>
        /// 污染源在线监测_废水日数据
        /// </summary>
        public virtual DbSet<WryzxjcFsrsj> WryzxjcFsrsj { get; set; }
        /// <summary>
        /// 废水小时告警
        /// </summary>
        public virtual DbSet<WryzxjcFsxsgj> WryzxjcFsxsgj { get; set; }
        /// <summary>
        /// 污染源在线监测_废水小时数据
        /// </summary>
        public virtual DbSet<WryzxjcFsxssj> WryzxjcFsxssj { get; set; }
        /// <summary>
        /// 污染源在线监测_监测因子
        /// </summary>
        public virtual DbSet<WryzxjcJcyz> WryzxjcJcyz { get; set; }
        /// <summary>
        /// 污染源在线监测_排口与因子关联表
        /// </summary>
        public virtual DbSet<WryzxjcPkyzglb> WryzxjcPkyzglb { get; set; }
        /// <summary>
        /// 污染源在线监测_区域排放口运行情况
        /// </summary>
        public virtual DbSet<WryzxjcQypfkyxqk> WryzxjcQypfkyxqk { get; set; }
        /// <summary>
        /// 污染源在线监测_企业信息
        /// </summary>
        public virtual DbSet<WryzxjcQyxx> WryzxjcQyxx { get; set; }
        /// <summary>
        /// 行政处罚_基本信息
        /// </summary>
        public virtual DbSet<XzcfJbxx> XzcfJbxx { get; set; }
        /// <summary>
        /// 移动执法_掌上执法笔录信息表
        /// </summary>
        public virtual DbSet<YdzfZszfblxx> YdzfZszfblxx { get; set; }
        /// <summary>
        /// 环境信访案件基本信息
        /// </summary>
        public virtual DbSet<YwsjHjxfajjbxx> YwsjHjxfajjbxx { get; set; }
        /// <summary>
        /// 项目审批基本信息
        /// </summary>
        public virtual DbSet<YwsjXmspjbxx> YwsjXmspjbxx { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("data source=sql;initial catalog=ZjSzMidDb2;persist security info=True;user id=websa;password=Azura123-");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Chinese_PRC_CI_AS");

            modelBuilder.Entity<GfglCstz>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_CSTZ");

                entity.HasComment("固废管理_产生台账");

                entity.Property(e => e.Bz)
                    .HasMaxLength(255)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cslzj)
                    .HasMaxLength(255)
                    .HasColumnName("CSLZJ")
                    .HasComment("产生量总计");

                entity.Property(e => e.Dnxxcsl)
                    .HasMaxLength(255)
                    .HasColumnName("DNXXCSL")
                    .HasComment("当年线下产生量");

                entity.Property(e => e.Dnxxczl)
                    .HasMaxLength(255)
                    .HasColumnName("DNXXCZL")
                    .HasComment("当年线下处置量");

                entity.Property(e => e.Dqkcl)
                    .HasMaxLength(255)
                    .HasColumnName("DQKCL")
                    .HasComment("当前库存量");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(255)
                    .HasColumnName("FWDM")
                    .HasComment("对应危险废物名录的废物代码");

                entity.Property(e => e.Fwlx)
                    .HasMaxLength(255)
                    .HasColumnName("FWLX")
                    .HasComment("1：危险废物；2：一般工业固废");

                entity.Property(e => e.Fwmc)
                    .HasMaxLength(255)
                    .HasColumnName("FWMC")
                    .HasComment("废物名称");

                entity.Property(e => e.Kclbg)
                    .HasMaxLength(255)
                    .HasColumnName("KCLBG")
                    .HasComment("库存量变更");

                entity.Property(e => e.Qyxh)
                    .HasMaxLength(255)
                    .HasColumnName("QYXH")
                    .HasComment("产生单位序号");

                entity.Property(e => e.Syncsl)
                    .HasMaxLength(255)
                    .HasColumnName("SYNCSL")
                    .HasComment("上一年产生量");

                entity.Property(e => e.Synczl)
                    .HasMaxLength(255)
                    .HasColumnName("SYNCZL")
                    .HasComment("上一年处置量");

                entity.Property(e => e.Synkcl)
                    .HasMaxLength(255)
                    .HasColumnName("SYNKCL")
                    .HasComment("上一年库存量");

                entity.Property(e => e.Wtlyczl)
                    .HasMaxLength(255)
                    .HasColumnName("WTLYCZL")
                    .HasComment("委托利用处置量总计");

                entity.Property(e => e.Xh)
                    .HasMaxLength(255)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Xxkcl)
                    .HasMaxLength(255)
                    .HasColumnName("XXKCL")
                    .HasComment("线下库存量");

                entity.Property(e => e.Zxlyczl)
                    .HasMaxLength(255)
                    .HasColumnName("ZXLYCZL")
                    .HasComment("自行利用处置量总计");
            });

            modelBuilder.Entity<GfglGtfwzyld>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_GTFWZYLD");

                entity.HasComment("固废管理_固体废物转移联单");

                entity.Property(e => e.Bz)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZFS")
                    .HasComment("包装方式");

                entity.Property(e => e.Cph)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CPH")
                    .HasComment("车牌号");

                entity.Property(e => e.Csdwdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CSDWDZ")
                    .HasComment("产生单位地址");

                entity.Property(e => e.Csdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CSDWMC")
                    .HasComment("产生单位名称");

                entity.Property(e => e.Csdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CSDWXH")
                    .HasComment("产生单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Czdwdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CZDWDZ")
                    .HasComment("处置单位地址");

                entity.Property(e => e.Czdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CZDWMC")
                    .HasComment("处置单位名称");

                entity.Property(e => e.Czdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CZDWXH")
                    .HasComment("处置单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Czfy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CZFY")
                    .HasComment("处置费用（万元）");

                entity.Property(e => e.Fwczfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWCZFS")
                    .HasComment("对应公共代码集表代码集为GFGL_FWLYCZFS的码值");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDM")
                    .HasComment("废物代码");

                entity.Property(e => e.Fwdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDW")
                    .HasComment("废物单位");

                entity.Property(e => e.Fwmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWMC")
                    .HasComment("废物名称");

                entity.Property(e => e.Fwxt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWXT")
                    .HasComment("对应公共代码集表代码集为GFGL_FWXT的码值");

                entity.Property(e => e.Fyr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FYR")
                    .HasComment("发运人");

                entity.Property(e => e.Jjyyjcs)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("JJYYJCS")
                    .HasComment("禁忌与应急措施");

                entity.Property(e => e.Jsr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JSR")
                    .HasComment("接收人");

                entity.Property(e => e.Jsrq)
                    .HasColumnType("datetime")
                    .HasColumnName("JSRQ")
                    .HasComment("接收日期");

                entity.Property(e => e.Jssl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JSSL")
                    .HasComment("接收数量（吨）");

                entity.Property(e => e.Ldbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LDBH")
                    .HasComment("联单的唯一编码");

                entity.Property(e => e.Ldzt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LDZT")
                    .HasComment("联单状态");

                entity.Property(e => e.Wymd)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("WYMD")
                    .HasComment("外运目的");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Ydd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YDD")
                    .HasComment("运达地");

                entity.Property(e => e.Ysdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YSDWMC")
                    .HasComment("运输单位名称");

                entity.Property(e => e.Ysdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSDWXH")
                    .HasComment("运输单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Ysqrrq)
                    .HasColumnType("datetime")
                    .HasColumnName("YSQRRQ")
                    .HasComment("运输确认日期");

                entity.Property(e => e.Ysrydh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSRYDH")
                    .HasComment("运输人员电话");

                entity.Property(e => e.Ysryxm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSRYXM")
                    .HasComment("运输人员姓名");

                entity.Property(e => e.Zyjhxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYJHXH")
                    .HasComment("对应转移计划的唯一序号");

                entity.Property(e => e.Zylx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYLX")
                    .HasComment("1：省内转移；2：跨省转移");

                entity.Property(e => e.Zyrq)
                    .HasColumnType("datetime")
                    .HasColumnName("ZYRQ")
                    .HasComment("转移日期");

                entity.Property(e => e.Zysl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYSL")
                    .HasComment("转移数量（吨）");

                entity.Property(e => e.Zywxtx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYWXTX")
                    .HasComment("对应公共代码集表代码集为GFGL_WXTX的码值");

                entity.Property(e => e.Zyyhcf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYYHCF")
                    .HasComment("主要有害成分");
            });

            modelBuilder.Entity<GfglQyxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_QYXX");

                entity.HasComment("固废管理_企业信息");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Dzyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DZYX")
                    .HasComment("电子邮箱");

                entity.Property(e => e.Fddbr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FDDBR")
                    .HasComment("法定代表人");

                entity.Property(e => e.Frdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FRDH")
                    .HasComment("法人电话");

                entity.Property(e => e.Gfcznl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GFCZNL")
                    .HasComment("固废处置能力");

                entity.Property(e => e.Gfglr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GFGLR")
                    .HasComment("固废管理人");

                entity.Property(e => e.Gfglrdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GFGLRDH")
                    .HasComment("固废管理人电话");

                entity.Property(e => e.Gxgs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GXGS")
                    .HasComment("管辖归属");

                entity.Property(e => e.Hbfzr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HBFZR")
                    .HasComment("环保负责人");

                entity.Property(e => e.Hbfzrdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HBFZRDH")
                    .HasComment("环保负责人电话");

                entity.Property(e => e.Hbtz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("HBTZ")
                    .HasComment("环保投资");

                entity.Property(e => e.Hydm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HYDM")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Hymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HYMC")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Jd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度，十进制的小数，小数点后保留6位，例如120.224709");

                entity.Property(e => e.Jgjb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JGJB")
                    .HasComment("对应公共代码集表代码集为JGJB的码值");

                entity.Property(e => e.Lsgx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LSGX")
                    .HasComment("隶属关系");

                entity.Property(e => e.Qygm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYGM")
                    .HasComment("对应公共代码集表代码集为WRY_QYGM的码值");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Scjycsdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("SCJYCSDZ")
                    .HasComment("生产经营场所地址");

                entity.Property(e => e.Sczt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCZT")
                    .HasComment("对应公共代码集表代码集为WRY_SCZT的码值");

                entity.Property(e => e.Sfwfcsdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFWFCSDW")
                    .HasComment("是否危废产生单位");

                entity.Property(e => e.Sfwfczdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFWFCZDW")
                    .HasComment("是否危废处置单位");

                entity.Property(e => e.Sfybgygfcsdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYBGYGFCSDW")
                    .HasComment("是否一般工业固废产生单位");

                entity.Property(e => e.Sfybgygfczdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYBGYGFCZDW")
                    .HasComment("是否一般工业固废处置单位");

                entity.Property(e => e.Sfylfwcsdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYLFWCSDW")
                    .HasComment("是否医疗废物产生单位");

                entity.Property(e => e.Sfylfwczdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYLFWCZDW")
                    .HasComment("是否医疗废物处置单位");

                entity.Property(e => e.Sfysdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYSDW")
                    .HasComment("是否运输单位");

                entity.Property(e => e.Sfzdy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFZDY")
                    .HasComment("是否重点源");

                entity.Property(e => e.Sfzx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFZX")
                    .HasComment("是否注销");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("6位行政区划代码，参照GB/T 2260-2017");

                entity.Property(e => e.Ssjd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSJD")
                    .HasComment("所属街道");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("6位行政区划代码，参照GB/T 2260-2017");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("6位行政区划代码，参照GB/T 2260-2017");

                entity.Property(e => e.Szgyyq)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SZGYYQ")
                    .HasComment("所在工业园区");

                entity.Property(e => e.Tcrq)
                    .HasColumnType("datetime")
                    .HasColumnName("TCRQ")
                    .HasComment("投产日期");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Wd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度，十进制的小数，小数点后保留6位，例如30.273295");

                entity.Property(e => e.Wryjs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYJS")
                    .HasComment("污染源介绍");

                entity.Property(e => e.Wz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WZ")
                    .HasComment("网址");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yyzzzch)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YYZZZCH")
                    .HasComment("营业执照注册号");

                entity.Property(e => e.Yzbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBM")
                    .HasComment("邮政编码");

                entity.Property(e => e.Zcdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("ZCDZ")
                    .HasComment("注册地址");

                entity.Property(e => e.Zclx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZCLX")
                    .HasComment("对应公共代码集表代码集为WRY_ZCLX的码值");

                entity.Property(e => e.Ztz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("ZTZ")
                    .HasComment("总投资");

                entity.Property(e => e.Zxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZXSJ")
                    .HasComment("注销时间");

                entity.Property(e => e.Zxyy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZXYY")
                    .HasComment("注销原因");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });

            modelBuilder.Entity<GfglWxfwjyxkz>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_WXFWJYXKZ");

                entity.HasComment("固废管理_危险废物经营许可证");

                entity.Property(e => e.Bz)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Dwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWMC")
                    .HasComment("单位名称");

                entity.Property(e => e.Dwzcdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("DWZCDZ")
                    .HasComment("单位注册地址");

                entity.Property(e => e.Frdb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FRDB")
                    .HasComment("法人代表");

                entity.Property(e => e.Frlxdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FRLXDH")
                    .HasComment("法人联系电话");

                entity.Property(e => e.Fzrq)
                    .HasColumnType("datetime")
                    .HasColumnName("FZRQ")
                    .HasComment("发证日期");

                entity.Property(e => e.Jyxkzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JYXKZBH")
                    .HasComment("经营许可证编号");

                entity.Property(e => e.Jyxkzfzjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JYXKZFZJG")
                    .HasComment("经营许可证发证机关");

                entity.Property(e => e.JyxkzyxqJs)
                    .HasColumnType("datetime")
                    .HasColumnName("JYXKZYXQ_JS")
                    .HasComment("经营许可证有效期结束");

                entity.Property(e => e.JyxkzyxqKs)
                    .HasColumnType("datetime")
                    .HasColumnName("JYXKZYXQ_KS")
                    .HasComment("经营许可证有效期开始");

                entity.Property(e => e.Lxr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LXR")
                    .HasComment("联系人");

                entity.Property(e => e.Lxrdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LXRDH")
                    .HasComment("联系人电话");

                entity.Property(e => e.Orgid)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ORGID")
                    .HasComment("机构代码");

                entity.Property(e => e.Pxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PXH")
                    .HasComment("排序号");

                entity.Property(e => e.Sblx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SBLX")
                    .HasComment("申报类型");

                entity.Property(e => e.Scssdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("SCSSDZ")
                    .HasComment("生产设施地址");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效");

                entity.Property(e => e.Sqnr)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("SQNR")
                    .HasComment("申请内容");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssjd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSJD")
                    .HasComment("所属街道");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xkzlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XKZLX")
                    .HasComment("许可证类型");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号");
            });

            modelBuilder.Entity<GfglWxfwml>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_WXFWML");

                entity.HasComment("固废管理_危险废物名录");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDM")
                    .HasComment("废物代码");

                entity.Property(e => e.Fwlb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWLB")
                    .HasComment("废物类别");

                entity.Property(e => e.Hyly)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HYLY")
                    .HasComment("行业来源");

                entity.Property(e => e.Mlbb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("MLBB")
                    .HasComment("名录版本");

                entity.Property(e => e.Wxfw)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("WXFW")
                    .HasComment("危险废物");

                entity.Property(e => e.Wxtx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WXTX")
                    .HasComment("危险特性");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");
            });

            modelBuilder.Entity<GfglWxfwzyld>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_WXFWZYLD");

                entity.HasComment("固废管理_危险废物转移联单");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZFS")
                    .HasComment("包装方式");

                entity.Property(e => e.Cph)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CPH")
                    .HasComment("车牌号");

                entity.Property(e => e.Csdwdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CSDWDZ")
                    .HasComment("产生单位地址");

                entity.Property(e => e.Csdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CSDWMC")
                    .HasComment("产生单位名称");

                entity.Property(e => e.Csdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CSDWXH")
                    .HasComment("产生单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Czdwdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CZDWDZ")
                    .HasComment("处置单位地址");

                entity.Property(e => e.Czdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CZDWMC")
                    .HasComment("处置单位名称");

                entity.Property(e => e.Czdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CZDWXH")
                    .HasComment("处置单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Czfy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CZFY")
                    .HasComment("处置费用（万元）");

                entity.Property(e => e.Fwczfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWCZFS")
                    .HasComment("对应公共代码集表代码集为GFGL_FWLYCZFS的码值");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDM")
                    .HasComment("废物代码");

                entity.Property(e => e.Fwdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDW")
                    .HasComment("废物单位");

                entity.Property(e => e.Fwlb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWLB")
                    .HasComment("废物类别");

                entity.Property(e => e.Fwmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWMC")
                    .HasComment("废物名称");

                entity.Property(e => e.Fwxt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWXT")
                    .HasComment("对应公共代码集表代码集为GFGL_FWXT的码值");

                entity.Property(e => e.Fyr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FYR")
                    .HasComment("发运人");

                entity.Property(e => e.Jjyyjcs)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("JJYYJCS")
                    .HasComment("禁忌与应急措施");

                entity.Property(e => e.Jsr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JSR")
                    .HasComment("接收人");

                entity.Property(e => e.Jsrq)
                    .HasColumnType("datetime")
                    .HasColumnName("JSRQ")
                    .HasComment("接收日期");

                entity.Property(e => e.Jssl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JSSL")
                    .HasComment("接收数量（吨）");

                entity.Property(e => e.Jyxkzh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JYXKZH")
                    .HasComment("经营许可证号");

                entity.Property(e => e.Ldbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LDBH")
                    .HasComment("联单的唯一编码");

                entity.Property(e => e.Ldzt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LDZT")
                    .HasComment("联单状态");

                entity.Property(e => e.Wymd)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("WYMD")
                    .HasComment("外运目的");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Ydd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YDD")
                    .HasComment("运达地");

                entity.Property(e => e.Ysdwmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YSDWMC")
                    .HasComment("运输单位名称");

                entity.Property(e => e.Ysdwxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSDWXH")
                    .HasComment("运输单位序号，对应企业信息的唯一序号");

                entity.Property(e => e.Ysqrrq)
                    .HasColumnType("datetime")
                    .HasColumnName("YSQRRQ")
                    .HasComment("运输确认日期");

                entity.Property(e => e.Ysrydh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSRYDH")
                    .HasComment("运输人员电话");

                entity.Property(e => e.Ysryxm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YSRYXM")
                    .HasComment("运输人员姓名");

                entity.Property(e => e.Zyjhxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYJHXH")
                    .HasComment("对应危险废物转移计划的唯一序号");

                entity.Property(e => e.Zylx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYLX")
                    .HasComment("1：省内转移；2：跨省转移");

                entity.Property(e => e.Zyrq)
                    .HasColumnType("datetime")
                    .HasColumnName("ZYRQ")
                    .HasComment("转移日期");

                entity.Property(e => e.Zysl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYSL")
                    .HasComment("转移数量（吨）");

                entity.Property(e => e.Zywxtx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYWXTX")
                    .HasComment("对应公共代码集表代码集为GFGL_WXTX的码值");

                entity.Property(e => e.Zyyhcf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZYYHCF")
                    .HasComment("主要有害成分");
            });

            modelBuilder.Entity<GfglWxfwzyldFwxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_WXFWZYLD_FWXX");

                entity.HasComment("固废管理_危险废物转移联单_废物信息");

                entity.Property(e => e.Bz)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzfs)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("BZFS")
                    .HasComment("包装方式");

                entity.Property(e => e.Bzsl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("BZSL")
                    .HasComment("包装数量");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Czfy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CZFY")
                    .HasComment("处置费用（万元）");

                entity.Property(e => e.Fwczfs)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FWCZFS")
                    .HasComment("废物处置方式");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FWDM")
                    .HasComment("废物代码");

                entity.Property(e => e.Fwlb)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FWLB")
                    .HasComment("废物类别");

                entity.Property(e => e.Fwmc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FWMC")
                    .HasComment("废物名称");

                entity.Property(e => e.Fwxt)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FWXT")
                    .HasComment("废物形态");

                entity.Property(e => e.Jjyyjcs)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("JJYYJCS")
                    .HasComment("禁忌与应急措施");

                entity.Property(e => e.Jssl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("JSSL")
                    .HasComment("接收数量（吨）");

                entity.Property(e => e.Ldxh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("LDXH")
                    .HasComment("联单序号");

                entity.Property(e => e.Orgid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ORGID")
                    .HasComment("机构代码");

                entity.Property(e => e.Wymd)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WYMD")
                    .HasComment("外运目的");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Zysl)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZYSL")
                    .HasComment("转移数量（吨）");

                entity.Property(e => e.Zyyhcf)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZYYHCF")
                    .HasComment("主要有害成分");
            });

            modelBuilder.Entity<GfglYbgygfml>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("GFGL_YBGYGFML");

                entity.HasComment("固废管理_一般工业固废名录");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Fwdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWDM")
                    .HasComment("废物代码");

                entity.Property(e => e.Fwmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWMC")
                    .HasComment("废物名称");

                entity.Property(e => e.Fwms)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FWMS")
                    .HasComment("废物描述");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");
            });

            modelBuilder.Entity<HjyjDqjcQkxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_DQJC_QKXX");

                entity.Property(e => e.Adrress)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ADRRESS")
                    .HasComment("地址");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Fxyxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXYXH")
                    .HasComment("风险源序号");

                entity.Property(e => e.Jcry)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCRY")
                    .HasComment("检查人员");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("检查时间");

                entity.Property(e => e.Jcsy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCSY")
                    .HasComment("检查事由");

                entity.Property(e => e.Jd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Orgid)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ORGID")
                    .HasComment("组织机构编号");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Scqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCQK")
                    .HasComment("ZC:正常,TC:停产,GT：关停");

                entity.Property(e => e.Sftj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFTJ")
                    .HasComment("是否提交(YES:已提交;NO:未提交)");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Wd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号");
            });

            modelBuilder.Entity<HjyjFxypgdj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYPGDJ");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Clyljlbz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("CLYLJLBZ")
                    .HasComment("环境风险物质存量与临界量比值（Q）");

                entity.Property(e => e.Fxdj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXDJ")
                    .HasComment("风险评估等级（代码集：HJYJ_FXPGDJ）具体内容对应公共代码集接口中DMJBH=HJYJ_FXPGDJ的值");

                entity.Property(e => e.Fxkzsp)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("FXKZSP")
                    .HasComment("风险控制水平（M）值");

                entity.Property(e => e.Fxkzspdj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXKZSPDJ")
                    .HasComment("风险控制水平（M）等级");

                entity.Property(e => e.Fxymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXYMC")
                    .HasComment("风险源名称");

                entity.Property(e => e.Hjfxst)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HJFXST")
                    .HasComment("环境风险受体（E）评估");

                entity.Property(e => e.Ljlbzdj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LJLBZDJ")
                    .HasComment("临界量比值（Q）等级");

                entity.Property(e => e.Pgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("PGSJ")
                    .HasComment("评估时间");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号（对应风险源表的XH）");
            });

            modelBuilder.Entity<HjyjFxyxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYXX");

                entity.HasComment("环境应急_风险源信息");

                entity.Property(e => e.Bz)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Cqmj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CQMJ")
                    .HasComment("厂区面积（m2）");

                entity.Property(e => e.Dsfpgfxdj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DSFPGFXDJ")
                    .HasComment("第三方评估风险等级，对应公共代码集表代码集为HJYJ_FXPGDJ的码值");

                entity.Property(e => e.Dwdz)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DWDZ")
                    .HasComment("单位地址");

                entity.Property(e => e.Frdb)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FRDB")
                    .HasComment("法人代表");

                entity.Property(e => e.Fxdj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FXDJ")
                    .HasComment("风险源等级（代码集：HJYJ_FXYDJ）具体内容对应公共代码集接口中DMJBH=“HJYJ_FXYDJ”的值");

                entity.Property(e => e.Fxymc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FXYMC")
                    .HasComment("风险源名称");

                entity.Property(e => e.Gyyqmc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GYYQMC")
                    .HasComment("所在工业L园区名称");

                entity.Property(e => e.Gyzcz)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GYZCZ")
                    .HasComment("工业总产值（万元）");

                entity.Property(e => e.Hbfzr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("HBFZR")
                    .HasComment("环保负责人");

                entity.Property(e => e.Hbfzrdh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("HBFZRDH")
                    .HasComment("环保负责人电话");

                entity.Property(e => e.Hydm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("HYDM")
                    .HasComment("行业代码");

                entity.Property(e => e.Hymc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("HYMC")
                    .HasComment("行业名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Lxdh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("LXDH")
                    .HasComment("联系电话");

                entity.Property(e => e.Lxr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("LXR")
                    .HasComment("联系人");

                entity.Property(e => e.Nscsj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("NSCSJ")
                    .HasComment("年生产时间（小时）");

                entity.Property(e => e.Pwxkzbh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PWXKZBH")
                    .HasComment("排污许可证编号");

                entity.Property(e => e.Pxh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PXH")
                    .HasComment("排序号");

                entity.Property(e => e.Qyjj)
                    .IsUnicode(false)
                    .HasColumnName("QYJJ")
                    .HasComment("企业简介");

                entity.Property(e => e.Scgy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SCGY")
                    .HasComment("生产工艺");

                entity.Property(e => e.Scqk)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SCQK")
                    .HasComment("生产情况");

                entity.Property(e => e.Sftfhjsg)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SFTFHJSG")
                    .HasComment("是否发生过突发环境事件");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Sfzdwxy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SFZDWXY")
                    .HasComment("是否重大危险源");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssjd)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSJD")
                    .HasComment("所属街道");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Swdjh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SWDJH")
                    .HasComment("税务登记号");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Wd)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Wsaqfhsffhyq)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WSAQFHSFFHYQ")
                    .HasComment("卫生或安全防护距离是否符合要求");

                entity.Property(e => e.Wxfwzdcsdw)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WXFWZDCSDW")
                    .HasComment("是否省级以上危险废物重点产生单位");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yjjyll)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("YJJYLL")
                    .HasComment("应急救援力量");

                entity.Property(e => e.Yyzzzch)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("YYZZZCH")
                    .HasComment("营业执照注册号");

                entity.Property(e => e.Zbdh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZBDH")
                    .HasComment("值班电话");

                entity.Property(e => e.Zdjgqy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZDJGQY")
                    .HasComment("是否省环境安全重点监管企业");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });

            modelBuilder.Entity<HjyjFxyyhpc>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYYHPC");

                entity.Property(e => e.Fxyxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXYXH")
                    .HasComment("风险源序号");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("检查时间");

                entity.Property(e => e.Lx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LX")
                    .HasComment("类型");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Sjwcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("SJWCSJ")
                    .HasComment("实际完成时间");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Tjzt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TJZT")
                    .HasComment("提交状态(标识已完成，在主表提交的时候改为YES，默认为空)");

                entity.Property(e => e.Whcd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHCD")
                    .HasComment("危害程度");

                entity.Property(e => e.Zgkssj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZGKSSJ")
                    .HasComment("整改开始时间");

                entity.Property(e => e.Zgnr)
                    .IsUnicode(false)
                    .HasColumnName("ZGNR")
                    .HasComment("整改内容");

                entity.Property(e => e.Zgwcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZGWCSJ")
                    .HasComment("整改结束时间");

                entity.Property(e => e.Zgxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZGXH")
                    .HasComment("整改序号");

                entity.Property(e => e.Zgzt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZGZT")
                    .HasComment("整改状态(0:未整改;1:正在整改;2:已完成整改)");
            });

            modelBuilder.Entity<HjyjFxyyjwz>(entity =>
            {
                entity.HasKey(e => e.Xh);

                entity.ToTable("HJYJ_FXYYJWZ");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号（主键）");

                entity.Property(e => e.Cbcl)
                    .HasColumnName("CBCL")
                    .HasComment("常备储量");

                entity.Property(e => e.Jldw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JLDW")
                    .HasComment("计量单位（代码集：JLDW）");

                entity.Property(e => e.Lxr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LXR")
                    .HasComment("外部供应单位联系人姓名");

                entity.Property(e => e.Lxrdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LXRDH")
                    .HasComment("联系人电话");

                entity.Property(e => e.Ppjxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PPJXH")
                    .HasComment("品牌及型号");

                entity.Property(e => e.Sxsl)
                    .HasColumnName("SXSL")
                    .HasComment("所需数量");

                entity.Property(e => e.Wbgydw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WBGYDW")
                    .HasComment("外部供应单位名称");

                entity.Property(e => e.Wzfl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WZFL")
                    .HasComment("物资分类（代码集：HJYJ_WZFL）");

                entity.Property(e => e.Wzgxfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WZGXFS")
                    .HasComment("物资管辖方式");

                entity.Property(e => e.Wzly)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WZLY")
                    .HasComment("物资来源");

                entity.Property(e => e.Wzmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WZMC")
                    .HasComment("物资名称");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号（关联风险源表的XH）");

                entity.Property(e => e.Xysl)
                    .HasColumnName("XYSL")
                    .HasComment("现有数量");

                entity.Property(e => e.Ytjzysx)
                    .IsUnicode(false)
                    .HasColumnName("YTJZYSX")
                    .HasComment("用途及注意事项");
            });

            modelBuilder.Entity<HjyjFxyyjya>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYYJYA");

                entity.Property(e => e.Basj)
                    .HasColumnType("datetime")
                    .HasColumnName("BASJ")
                    .HasComment("备案时间");

                entity.Property(e => e.Bt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BT")
                    .HasComment("标题");

                entity.Property(e => e.Bzlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZLX")
                    .HasComment("预案编制类型（代码集：HJYJ_YABZLX）具体内容对应公共代码集接口中DMJBH=HJYJ_YABZLX的值");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Fbdwmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FBDWMC")
                    .HasComment("发布单位名称");

                entity.Property(e => e.Fbsj)
                    .HasColumnType("datetime")
                    .HasColumnName("FBSJ")
                    .HasComment("发布时间");

                entity.Property(e => e.Fxdj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXDJ")
                    .HasComment("风险等级（代码集：HJYJ_FXYDJ ）具体内容对应公共代码集接口中DMJBH=HJYJ_FXYDJ的值");

                entity.Property(e => e.Msxx)
                    .IsUnicode(false)
                    .HasColumnName("MSXX")
                    .HasComment("描述信息");

                entity.Property(e => e.Sfqdgya)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SFQDGYA")
                    .IsFixedLength(true)
                    .HasComment("是否启动过预案");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修订时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号（关联T_SJZX_HJYJ_FXY的XH）");

                entity.Property(e => e.Yalb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YALB")
                    .HasComment("预案类别（代码集：HJYJ_YALB）具体内容对应公共代码集接口中DMJBH=HJYJ_YALB的值");
            });

            modelBuilder.Entity<HjyjFxyyjyx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYYJYX");

                entity.Property(e => e.Bt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BT")
                    .HasComment("标题");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Msxx)
                    .IsUnicode(false)
                    .HasColumnName("MSXX")
                    .HasComment("描述信息");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Wrlb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRLB")
                    .HasComment("污染类别");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("对应风险源的唯一序号");

                entity.Property(e => e.Yxdz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YXDZ")
                    .HasComment("演习地址");

                entity.Property(e => e.Yxjb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YXJB")
                    .HasComment("演习级别（省级、市级、县级）");

                entity.Property(e => e.Yxjssj)
                    .HasColumnType("datetime")
                    .HasColumnName("YXJSSJ")
                    .HasComment("演习结束时间");

                entity.Property(e => e.Yxlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YXLX")
                    .HasComment("演习类型（代码集：HJYJ_YXLX）");

                entity.Property(e => e.Yxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("YXSJ")
                    .HasComment("演习时间");
            });

            modelBuilder.Entity<HjyjFxyyjzb>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_FXYYJZB");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzpzcs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZPZCS")
                    .HasComment("标准配置参数");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Jj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JJ")
                    .HasComment("简介");

                entity.Property(e => e.Pp)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PP")
                    .HasComment("品牌");

                entity.Property(e => e.Sl)
                    .HasColumnName("SL")
                    .HasComment("数量");

                entity.Property(e => e.Syfw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SYFW")
                    .HasComment("使用范围");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("系统序号（关联T_SJZX_HJYJ_FXY的XH）");

                entity.Property(e => e.Zbmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZBMC")
                    .HasComment("装备名称");
            });

            modelBuilder.Entity<HjyjHjaqyhpcJcjl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_HJAQYHPC_JCJL");

                entity.Property(e => e.Adrress)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ADRRESS")
                    .HasComment("地址");

                entity.Property(e => e.Bmbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BMBH")
                    .HasComment("部门编号");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Ccgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CCGF")
                    .HasComment("污染治理措施_危废存储规范(1:规范;0:不规范)");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Cqjszz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CQJSZZ")
                    .HasComment("环境风险防控措施_厂区雨水口、冷却水口监视装置(1:有;0:无)");

                entity.Property(e => e.Cqjszzsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CQJSZZSFGF")
                    .HasComment("环境风险防控措施_厂区雨水口、冷却水口监视装置是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Cqyjfm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CQYJFM")
                    .HasComment("环境风险防控措施_厂区雨水口、冷却水口应急阀门(1:有;0:无)");

                entity.Property(e => e.Cqyjfmsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CQYJFMSFGF")
                    .HasComment("环境风险防控措施_厂区雨水口、冷却水口应急阀门是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Cqysjxt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CQYSJXT")
                    .HasComment("环境风险防控措施_初期雨水收集系统(1:有;0:无)");

                entity.Property(e => e.Fqclssyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FQCLSSYX")
                    .HasComment("污染治理措施_废气处理设施运行(1:正常;0:不正常)");

                entity.Property(e => e.Frdb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FRDB")
                    .HasComment("法人代表");

                entity.Property(e => e.Fsclssyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FSCLSSYX")
                    .HasComment("污染治理措施_废水处理设施运行(1:正常;0:不正常)");

                entity.Property(e => e.Fxyxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FXYXH")
                    .HasComment("风险源序号");

                entity.Property(e => e.Hbglr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HBGLR")
                    .HasComment("环保管理人");

                entity.Property(e => e.Hjaqpx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HJAQPX")
                    .HasComment("环境风险防控制度_环境安全培训（1:有开展,0:无开展）");

                entity.Property(e => e.Hjaqpxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("HJAQPXSJ")
                    .HasComment("环境风险防控制度_环境安全培训时间（年月）");

                entity.Property(e => e.Hjaqsfzj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HJAQSFZJ")
                    .HasComment("环境风险防控制度_环境安全培训总结情况(1：有总结;0:无总结)");

                entity.Property(e => e.Hjaqtzqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HJAQTZQK")
                    .HasComment("环境风险防控制度_环境安全隐患排查台账情况(1:健全;0:不健全)");

                entity.Property(e => e.Hjaqyhpc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HJAQYHPC")
                    .HasComment("环境风险防控制度_环境安全隐患排查(1:有机制;0:没有机制)");

                entity.Property(e => e.Hzrdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("HZRDH")
                    .HasComment("企业负责人联系电话");

                entity.Property(e => e.Jclb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCLB")
                    .HasComment("检查类型（dqxc：定期巡查；jc：专项稽查）");

                entity.Property(e => e.Jcry)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCRY")
                    .HasComment("检查人员");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("检查时间");

                entity.Property(e => e.Jcsy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCSY")
                    .HasComment("检查事由");

                entity.Property(e => e.Jd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Jzdwll)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JZDWLL")
                    .HasComment("环境风险防控制度_应急救援力量_兼职队伍");

                entity.Property(e => e.Krxlbjzz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("KRXLBJZZ")
                    .HasComment("环境风险防控措施_可燃或有毒气体泄漏报警装置(1:有;0:无)");

                entity.Property(e => e.Lsaqyhzgwc)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("LSAQYHZGWC")
                    .HasComment("企业完成历史环境安全隐患整改");

                entity.Property(e => e.Lxdh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LXDH")
                    .HasComment("联系电话");

                entity.Property(e => e.Orgid)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ORGID")
                    .HasComment("组织机构");

                entity.Property(e => e.Qyfzr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYFZR")
                    .HasComment("企业负责人");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Scfsjszz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCFSJSZZ")
                    .HasComment("环境风险防控措施_生产废水总排口监视装置(1:有;0:无)");

                entity.Property(e => e.Scfsqdzz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCFSQDZZ")
                    .HasComment("环境风险防控措施_生产废水总排口切断装置(1:有;0:无)");

                entity.Property(e => e.Scfszypwg)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCFSZYPWG")
                    .HasComment("污染治理措施_雨污分流_生产废水专用排污沟（管）(1:有;0:无)");

                entity.Property(e => e.Scqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCQK")
                    .HasComment("生产状态");

                entity.Property(e => e.Sfbchcrl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFBCHCRL")
                    .HasComment("环境风险防控措施_应急池管理_日常是否保持足够缓冲容量(1:是;0:否)");

                entity.Property(e => e.Sfcsfq)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFCSFQ")
                    .HasComment("污染治理措施_是否产生废气");

                entity.Property(e => e.Sfcyjkgx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFCYJKGX")
                    .HasComment("污染治理措施_雨污分流_是否采用架空管线或明管套明沟(1:是;0:否)");

                entity.Property(e => e.Sfkjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFKJR")
                    .HasComment("环境风险防控措施_初期雨水收集系统_是否可接入废水处理设施(1:可以;0:不可)");

                entity.Property(e => e.Sfmzczxy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFMZCZXY")
                    .HasComment("环境风险防控措施_应急池容量(1:满足处置需要;0:不满足处置需要)");

                entity.Property(e => e.Sfscfs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFSCFS")
                    .HasComment("污染治理措施_雨污分流_是否生产废水(1:是;0:否)");

                entity.Property(e => e.Sfsjclss)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFSJCLSS")
                    .HasComment("环境风险防控措施_应急池管理_是否完全收集至处理设施(1:是;0:否)");

                entity.Property(e => e.Sfwzls)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFWZLS")
                    .HasComment("环境风险防控措施_应急池管理_收集系统是否为自流式(1:是;0:否)");

                entity.Property(e => e.Sfyyjc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYYJC")
                    .HasComment("环境风险防控措施_事故废水应急池(1:有;0:无)");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Sszfsckss)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSZFSCKSS")
                    .HasComment("环境风险防控措施_废水能全部输送至废水处理设施(1:是;0:否)");

                entity.Property(e => e.Tfhjsjtbjz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TFHJSJTBJZ")
                    .HasComment("环境风险防控制度_突发环境事件信息通报机制");

                entity.Property(e => e.Tfhjsjtbjzsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TFHJSJTBJZSFGF")
                    .HasComment("环境风险防控制度_突发环境事件信息通报机制是否规范");

                entity.Property(e => e.Wd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Wfcc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WFCC")
                    .HasComment("污染治理措施_危废存储(1:有;0:无)");

                entity.Property(e => e.Whck)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHCK")
                    .HasComment("环境风险防控措施_散装危化品专用仓库(1:有;0:无)");

                entity.Property(e => e.Whcksfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHCKSFGF")
                    .HasComment("环境风险防控措施_散装危化品专用仓库是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Whqhf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHQHF")
                    .HasComment("环境风险防控措施_危化品罐区切换阀(1:符合要求;0:不符合要求)");

                entity.Property(e => e.Whqhfsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHQHFSFGF")
                    .HasComment("环境风险防控措施_危化品罐区切换阀是否规范");

                entity.Property(e => e.Whwy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHWY")
                    .HasComment("环境风险防控措施_危化品罐区围堰(1:是;0:否)");

                entity.Property(e => e.Whwysfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHWYSFGF")
                    .HasComment("环境风险防控措施_危化品罐区围堰是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Whzjlss)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHZJLSS")
                    .HasComment("环境风险防控措施_危化品装置区、装载区截流设施(1:有;0:无)");

                entity.Property(e => e.Whzjlsssfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHZJLSSSFGF")
                    .HasComment("环境风险防控措施_危化品装置区、装载区截流设施是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Whzzqhf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHZZQHF")
                    .HasComment("环境风险防控措施_危化品装置区、装载区切换阀(1:有;0:无)");

                entity.Property(e => e.Whzzqhfsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WHZZQHFSFGF")
                    .HasComment("环境风险防控措施_危化品装置区、装载区切换阀是否规范(1:规范;0:不规范)");

                entity.Property(e => e.Wxczdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WXCZDW")
                    .HasComment("污染治理措施_危废处置单位(1:有资质;0:没有资质)");

                entity.Property(e => e.Xczfbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XCZFBH")
                    .HasComment("执法编号（关联移动执法现场执法编号）");

                entity.Property(e => e.Xfxaqyh)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("XFXAQYH")
                    .HasComment("新发现环境安全隐患");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Ycqdxt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YCQDXT")
                    .HasComment("环境风险防控措施_远程切断系统(1:有;0:无)");

                entity.Property(e => e.Ydyhqt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YDYHQT")
                    .HasComment("环境风险防控措施_有毒有害气体");

                entity.Property(e => e.Ydyhqtsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YDYHQTSFGF")
                    .HasComment("环境风险防控措施_有毒有害气体是否规范");

                entity.Property(e => e.Yjczrl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJCZRL")
                    .HasComment("环境风险防控措施_事故废水应急池总容量m3");

                entity.Property(e => e.Yjjyll)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJJYLL")
                    .HasComment("环境风险防控制度_应急救援力量");

                entity.Property(e => e.Yjwzgl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJWZGL")
                    .HasComment("环境风险防控制度_应急物资管理(1;有管理;0:无管理)");

                entity.Property(e => e.Yjwzglsfgf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJWZGLSFGF")
                    .HasComment("环境风险防控制度_应急物资管理配备情况(1：规范;0:不规范)");

                entity.Property(e => e.Yjya)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYA")
                    .HasComment("环境风险防控制度_应急预案(1:有;0:无)");

                entity.Property(e => e.Yjyabaqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYABAQK")
                    .HasComment("环境风险防控制度_应急预案_备案情况(1:是;0:否)");

                entity.Property(e => e.Yjyabzqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYABZQK")
                    .HasComment("环境风险防控制度_应急预案_编制情况1规范;0:不规范)");

                entity.Property(e => e.Yjyaylgkqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYAYLGKQK")
                    .HasComment("环境风险防控制度_应急预案和应急预案演练公开情况");

                entity.Property(e => e.Yjyayx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYAYX")
                    .HasComment("环境风险防控制度_应急预案演练(1:有开展;0:无开展)");

                entity.Property(e => e.Yjyayxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("YJYAYXSJ")
                    .HasComment("环境风险防控制度_应急预案演练_时间(年月)");

                entity.Property(e => e.Yjyayxzjqk)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YJYAYXZJQK")
                    .HasComment("环境风险防控制度_应急预案演练_总结情况(1:有;0:无)");

                entity.Property(e => e.Yyjcgs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YYJCGS")
                    .HasComment("环境风险防控措施_事故废水应急池个数");

                entity.Property(e => e.Zbhjfxstfhjl)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJFXSTFHJL")
                    .HasComment("环境风险防控措施_与周边重要环境风险受体的防护距离（1：符合，0：不符合环评和批复文件）");
            });

            modelBuilder.Entity<HjyjHjaqyhpcZgqk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_HJAQYHPC_ZGQK");

                entity.HasComment("环境应急_环境安全隐患排查_整改情况");

                entity.Property(e => e.Bz)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Fxyxh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("FXYXH")
                    .HasComment("风险源序号");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Sjwcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("SJWCSJ")
                    .HasComment("实际整改完成实际");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xtxh)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XTXH")
                    .HasComment("关联检查记录表的序号");

                entity.Property(e => e.Yhdj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("YHDJ")
                    .HasComment("隐患等级（一般、重大）");

                entity.Property(e => e.Zgjzsj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZGJZSJ")
                    .HasComment("整改截止时间");

                entity.Property(e => e.Zgkssj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZGKSSJ")
                    .HasComment("整改开始时间");

                entity.Property(e => e.Zgnr)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZGNR")
                    .HasComment("整改内容");

                entity.Property(e => e.Zgts)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZGTS")
                    .HasComment("整改天数");

                entity.Property(e => e.Zgzt)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("ZGZT")
                    .HasComment("整改状态（整改完成，未整改）");
            });

            modelBuilder.Entity<HjyjHjsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_HJSJ");

                entity.Property(e => e.Fsjd)
                    .HasColumnName("FSJD")
                    .HasComment("发生季度");

                entity.Property(e => e.Fsnf)
                    .HasColumnName("FSNF")
                    .HasComment("发生年份");

                entity.Property(e => e.Fssj)
                    .HasColumnType("datetime")
                    .HasColumnName("FSSJ")
                    .HasComment("发生时间");

                entity.Property(e => e.Jd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Sjjb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SJJB")
                    .HasComment("事件级别（代码集：HJYJ_SJJB）");

                entity.Property(e => e.Sjmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SJMC")
                    .HasComment("事件名称");

                entity.Property(e => e.Sjms)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SJMS")
                    .HasComment("事件描述");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("省");

                entity.Property(e => e.Wd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");
            });

            modelBuilder.Entity<HjyjZfyjya>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_ZFYJYA");

                entity.Property(e => e.Basj)
                    .HasColumnType("datetime")
                    .HasColumnName("BASJ")
                    .HasComment("备案时间");

                entity.Property(e => e.Bt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BT")
                    .HasComment("标题");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZLX")
                    .HasComment("预案编制类型");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Fbdwmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FBDWMC")
                    .HasComment("发布单位名称");

                entity.Property(e => e.Fbsj)
                    .HasColumnType("datetime")
                    .HasColumnName("FBSJ")
                    .HasComment("发布时间");

                entity.Property(e => e.Msxx)
                    .IsUnicode(false)
                    .HasColumnName("MSXX")
                    .HasComment("描述信息");

                entity.Property(e => e.Sfqdgya)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFQDGYA")
                    .HasComment("是否启动过预案");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssjg)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSJG")
                    .HasComment("所属机构");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Sylx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SYLX")
                    .HasComment("适用类型");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yalb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YALB")
                    .HasComment("预案类别");
            });

            modelBuilder.Entity<HjyjZfyjyx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HJYJ_ZFYJYX");

                entity.Property(e => e.Bt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BT")
                    .HasComment("标题");

                entity.Property(e => e.Bz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Msxx)
                    .IsUnicode(false)
                    .HasColumnName("MSXX")
                    .HasComment("描述信息");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Wrlb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRLB")
                    .HasComment("污染类别");

                entity.Property(e => e.Xgr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XGR")
                    .HasComment("修改人");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yxdz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YXDZ")
                    .HasComment("演习地址");

                entity.Property(e => e.Yxjssj)
                    .HasColumnType("datetime")
                    .HasColumnName("YXJSSJ")
                    .HasComment("演习结束时间");

                entity.Property(e => e.Yxlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YXLX")
                    .HasComment("演习类型（代码集：HJYJ_YXLX）");

                entity.Property(e => e.Yxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("YXSJ")
                    .HasComment("演习时间");

                entity.Property(e => e.Zbdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZBDW")
                    .HasComment("主办单位");

                entity.Property(e => e.Zbdwlx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZBDWLX")
                    .HasComment("主办单位类型");
            });

            modelBuilder.Entity<JdxjcFqSgsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("JDXJC_FQ_SGSJ");

                entity.HasComment("监督性监测_废气_手工数据");

                entity.Property(e => e.Bdbf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BDBF")
                    .HasComment("比对排放同时选中1");

                entity.Property(e => e.Bjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BJCYY")
                    .HasComment("不检测原因");

                entity.Property(e => e.Bz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Dbsggms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSGGMS")
                    .HasComment("地表水感官描述");

                entity.Property(e => e.Dbsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSLL")
                    .HasComment("地表水流量");

                entity.Property(e => e.Dbsywpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWPFW")
                    .HasComment("地表水有无漂浮物");

                entity.Property(e => e.Dbsywy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWY")
                    .HasComment("地表水有无油");

                entity.Property(e => e.Dxsjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSJS")
                    .HasComment("地下水井深");

                entity.Property(e => e.Dxssw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSSW")
                    .HasComment("地下水水位");

                entity.Property(e => e.Fqhyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQHYL")
                    .HasComment("废气含氧量");

                entity.Property(e => e.Fqll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLL")
                    .HasComment("废气流量");

                entity.Property(e => e.Fqls)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLS")
                    .HasComment("废气流速");

                entity.Property(e => e.Fqsc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSC")
                    .HasComment("废气实测结果");

                entity.Property(e => e.Fqscfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSCFH")
                    .HasComment("废气生成符合");

                entity.Property(e => e.Fqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSD")
                    .HasComment("废气湿度");

                entity.Property(e => e.Fqsl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSL")
                    .HasComment("废气排放速率");

                entity.Property(e => e.Fqwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQWD")
                    .HasComment("废气温度 （废气与废水的温度）");

                entity.Property(e => e.Fqzs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQZS")
                    .HasComment("废气折算结果/废气比对自动平均值");

                entity.Property(e => e.Fsgzfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSGZFH")
                    .HasComment("废水工作负荷");

                entity.Property(e => e.Fsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSJCJG")
                    .HasComment("废水进口浓度");

                entity.Property(e => e.Fsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSLL")
                    .HasComment("废水流量");

                entity.Property(e => e.Fszs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSZS")
                    .HasComment("暂无");

                entity.Property(e => e.Hjkqfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFS")
                    .HasComment("环境空气风速");

                entity.Property(e => e.Hjkqfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFX")
                    .HasComment("环境空气风向");

                entity.Property(e => e.Hjkqqw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQW")
                    .HasComment("环境空气气温");

                entity.Property(e => e.Hjkqqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQY")
                    .HasComment("环境空气气压");

                entity.Property(e => e.Hjkqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQSD")
                    .HasComment("环境空气湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("ID");

                entity.Property(e => e.Idx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("IDX")
                    .HasComment("排序");

                entity.Property(e => e.Jcdid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDID")
                    .HasComment("监测点ID");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcffid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFID")
                    .HasComment("监测方法ID");

                entity.Property(e => e.Jcffmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFMC")
                    .HasComment("检测方法名称");

                entity.Property(e => e.Jclx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCLX")
                    .HasComment("监测类型");

                entity.Property(e => e.Jcrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMID")
                    .HasComment("监测项目ID");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Pfjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFJG")
                    .HasComment("排放数据结果集合");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("暂无");

                entity.Property(e => e.Pfsbid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBID")
                    .HasComment("排放设备ID");

                entity.Property(e => e.Pfsbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBMC")
                    .HasComment("排放设备名称");

                entity.Property(e => e.Pqtbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PQTBH")
                    .HasComment("暂无");

                entity.Property(e => e.Qyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYID")
                    .HasComment("企业ID");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID");

                entity.Property(e => e.Rwqyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWQYID")
                    .HasComment("对应任务企业表的ID");

                entity.Property(e => e.Sbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBMC")
                    .HasComment("设备名称");

                entity.Property(e => e.Sbxh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBXH")
                    .HasComment("设备序号");

                entity.Property(e => e.Sccs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCCS")
                    .HasComment("生产厂商");

                entity.Property(e => e.Sfbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFBD")
                    .HasComment("是否比对 1比对，0排放");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfjcpf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFJCPF")
                    .HasComment("是否监测排放 0 比对，1排放");

                entity.Property(e => e.Sfpj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFPJ")
                    .HasComment("暂无");

                entity.Property(e => e.Slcbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLCBBS")
                    .HasComment("速率超标倍数");

                entity.Property(e => e.Slxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLXZ")
                    .HasComment("速率限值");

                entity.Property(e => e.Sxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXZB")
                    .HasComment("废气比对平均值上限指标");

                entity.Property(e => e.Synciud)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCIUD")
                    .HasComment("暂无");

                entity.Property(e => e.Syncprocode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCPROCODE")
                    .HasComment("暂无");

                entity.Property(e => e.Synctime)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCTIME")
                    .HasComment("时间戳");

                entity.Property(e => e.Trcysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRCYSD")
                    .HasComment("土壤采样深度");

                entity.Property(e => e.Trdzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRDZW")
                    .HasComment("土壤pH值");

                entity.Property(e => e.Trsf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRSF")
                    .HasComment("土壤水分");

                entity.Property(e => e.Trtrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRLYQK")
                    .HasComment("土壤利用类型");

                entity.Property(e => e.Trtrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wzzfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFS")
                    .HasComment("无组织风速");

                entity.Property(e => e.Wzzfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFX")
                    .HasComment("无组织风向");

                entity.Property(e => e.Wzzjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZJCJG")
                    .HasComment("无组织监测结果");

                entity.Property(e => e.Wzzwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZWD")
                    .HasComment("无组织温度");

                entity.Property(e => e.Wzzyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZYL")
                    .HasComment("无组织压力");

                entity.Property(e => e.Xxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XXZB")
                    .HasComment("废气比对平均值下限指标");

                entity.Property(e => e.Zbhjjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJJCJG")
                    .HasComment("周边环境监测结果");

                entity.Property(e => e.Zbxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMID")
                    .HasComment("指标项目id");

                entity.Property(e => e.Zbxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMMC")
                    .HasComment("指标项目名称");

                entity.Property(e => e.Zsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSFS")
                    .HasComment("噪声风速");

                entity.Property(e => e.Zsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJG")
                    .HasComment("噪声监测结果");

                entity.Property(e => e.Zsjcjgy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJGY")
                    .HasComment("周边环境噪声夜间是否超标");

                entity.Property(e => e.Zssy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSSY")
                    .HasComment("噪声声源");
            });

            modelBuilder.Entity<JdxjcFsSgsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("JDXJC_FS_SGSJ");

                entity.HasComment("监督性监测_废水_手工数据");

                entity.Property(e => e.Bdbf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BDBF")
                    .HasComment("比对排放同时选中1");

                entity.Property(e => e.Bjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BJCYY")
                    .HasComment("不检测原因");

                entity.Property(e => e.Bz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Dbsggms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSGGMS")
                    .HasComment("地表水感官描述");

                entity.Property(e => e.Dbsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSLL")
                    .HasComment("地表水流量");

                entity.Property(e => e.Dbsywpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWPFW")
                    .HasComment("地表水有无漂浮物");

                entity.Property(e => e.Dbsywy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWY")
                    .HasComment("地表水有无油");

                entity.Property(e => e.Dxsjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSJS")
                    .HasComment("地下水井深");

                entity.Property(e => e.Dxssw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSSW")
                    .HasComment("地下水水位");

                entity.Property(e => e.Fqhyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQHYL")
                    .HasComment("废气含氧量");

                entity.Property(e => e.Fqll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLL")
                    .HasComment("废气流量");

                entity.Property(e => e.Fqls)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLS")
                    .HasComment("废气流速");

                entity.Property(e => e.Fqsc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSC")
                    .HasComment("废气实测结果");

                entity.Property(e => e.Fqscfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSCFH")
                    .HasComment("废气生成符合");

                entity.Property(e => e.Fqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSD")
                    .HasComment("废气湿度");

                entity.Property(e => e.Fqsl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSL")
                    .HasComment("废气排放速率");

                entity.Property(e => e.Fqwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQWD")
                    .HasComment("废气温度 （废气与废水的温度）");

                entity.Property(e => e.Fqzs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQZS")
                    .HasComment("废气折算结果/废气比对自动平均值");

                entity.Property(e => e.Fsgzfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSGZFH")
                    .HasComment("废水工作负荷");

                entity.Property(e => e.Fsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSJCJG")
                    .HasComment("废水进口浓度");

                entity.Property(e => e.Fsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSLL")
                    .HasComment("废水流量");

                entity.Property(e => e.Fszs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSZS")
                    .HasComment("暂无");

                entity.Property(e => e.Hjkqfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFS")
                    .HasComment("环境空气风速");

                entity.Property(e => e.Hjkqfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFX")
                    .HasComment("环境空气风向");

                entity.Property(e => e.Hjkqqw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQW")
                    .HasComment("环境空气气温");

                entity.Property(e => e.Hjkqqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQY")
                    .HasComment("环境空气气压");

                entity.Property(e => e.Hjkqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQSD")
                    .HasComment("环境空气湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("ID");

                entity.Property(e => e.Idx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("IDX")
                    .HasComment("排序");

                entity.Property(e => e.Jcdid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDID")
                    .HasComment("监测点ID");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcffid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFID")
                    .HasComment("监测方法ID");

                entity.Property(e => e.Jcffmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFMC")
                    .HasComment("检测方法名称");

                entity.Property(e => e.Jclx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCLX")
                    .HasComment("监测类型");

                entity.Property(e => e.Jcrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMID")
                    .HasComment("监测项目ID");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Pfjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFJG")
                    .HasComment("排放数据结果集合");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("暂无");

                entity.Property(e => e.Pfsbid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBID")
                    .HasComment("排放设备ID");

                entity.Property(e => e.Pfsbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBMC")
                    .HasComment("排放设备名称");

                entity.Property(e => e.Pqtbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PQTBH")
                    .HasComment("暂无");

                entity.Property(e => e.Qyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYID")
                    .HasComment("企业ID");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID");

                entity.Property(e => e.Rwqyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWQYID")
                    .HasComment("对应任务企业表的ID");

                entity.Property(e => e.Sbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBMC")
                    .HasComment("设备名称");

                entity.Property(e => e.Sbxh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBXH")
                    .HasComment("设备序号");

                entity.Property(e => e.Sccs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCCS")
                    .HasComment("生产厂商");

                entity.Property(e => e.Sfbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFBD")
                    .HasComment("是否比对 1比对，0排放");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfjcpf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFJCPF")
                    .HasComment("是否监测排放 0 比对，1排放");

                entity.Property(e => e.Sfpj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFPJ")
                    .HasComment("暂无");

                entity.Property(e => e.Slcbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLCBBS")
                    .HasComment("速率超标倍数");

                entity.Property(e => e.Slxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLXZ")
                    .HasComment("速率限值");

                entity.Property(e => e.Sxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXZB")
                    .HasComment("废气比对平均值上限指标");

                entity.Property(e => e.Synciud)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCIUD")
                    .HasComment("暂无");

                entity.Property(e => e.Syncprocode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCPROCODE")
                    .HasComment("暂无");

                entity.Property(e => e.Synctime)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCTIME")
                    .HasComment("时间戳");

                entity.Property(e => e.Trcysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRCYSD")
                    .HasComment("土壤采样深度");

                entity.Property(e => e.Trdzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRDZW")
                    .HasComment("土壤pH值");

                entity.Property(e => e.Trsf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRSF")
                    .HasComment("土壤水分");

                entity.Property(e => e.Trtrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRLYQK")
                    .HasComment("土壤利用类型");

                entity.Property(e => e.Trtrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wzzfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFS")
                    .HasComment("无组织风速");

                entity.Property(e => e.Wzzfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFX")
                    .HasComment("无组织风向");

                entity.Property(e => e.Wzzjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZJCJG")
                    .HasComment("无组织监测结果");

                entity.Property(e => e.Wzzwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZWD")
                    .HasComment("无组织温度");

                entity.Property(e => e.Wzzyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZYL")
                    .HasComment("无组织压力");

                entity.Property(e => e.Xxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XXZB")
                    .HasComment("废气比对平均值下限指标");

                entity.Property(e => e.Zbhjjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJJCJG")
                    .HasComment("周边环境监测结果");

                entity.Property(e => e.Zbxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMID")
                    .HasComment("指标项目id");

                entity.Property(e => e.Zbxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMMC")
                    .HasComment("指标项目名称");

                entity.Property(e => e.Zsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSFS")
                    .HasComment("噪声风速");

                entity.Property(e => e.Zsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJG")
                    .HasComment("噪声监测结果");

                entity.Property(e => e.Zsjcjgy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJGY")
                    .HasComment("周边环境噪声夜间是否超标");

                entity.Property(e => e.Zssy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSSY")
                    .HasComment("噪声声源");
            });

            modelBuilder.Entity<JdxjcWzzSgsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("JDXJC_WZZ_SGSJ");

                entity.HasComment("监督性监测_无组织_手工数据");

                entity.Property(e => e.Bdbf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BDBF")
                    .HasComment("比对排放同时选中1");

                entity.Property(e => e.Bjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BJCYY")
                    .HasComment("不检测原因");

                entity.Property(e => e.Bz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Dbsggms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSGGMS")
                    .HasComment("地表水感官描述");

                entity.Property(e => e.Dbsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSLL")
                    .HasComment("地表水流量");

                entity.Property(e => e.Dbsywpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWPFW")
                    .HasComment("地表水有无漂浮物");

                entity.Property(e => e.Dbsywy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWY")
                    .HasComment("地表水有无油");

                entity.Property(e => e.Dxsjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSJS")
                    .HasComment("地下水井深");

                entity.Property(e => e.Dxssw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSSW")
                    .HasComment("地下水水位");

                entity.Property(e => e.Fqhyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQHYL")
                    .HasComment("废气含氧量");

                entity.Property(e => e.Fqll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLL")
                    .HasComment("废气流量");

                entity.Property(e => e.Fqls)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLS")
                    .HasComment("废气流速");

                entity.Property(e => e.Fqsc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSC")
                    .HasComment("废气实测结果");

                entity.Property(e => e.Fqscfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSCFH")
                    .HasComment("废气生成符合");

                entity.Property(e => e.Fqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSD")
                    .HasComment("废气湿度");

                entity.Property(e => e.Fqsl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSL")
                    .HasComment("废气排放速率");

                entity.Property(e => e.Fqwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQWD")
                    .HasComment("废气温度 （废气与废水的温度）");

                entity.Property(e => e.Fqzs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQZS")
                    .HasComment("废气折算结果/废气比对自动平均值");

                entity.Property(e => e.Fsgzfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSGZFH")
                    .HasComment("废水工作负荷");

                entity.Property(e => e.Fsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSJCJG")
                    .HasComment("废水进口浓度");

                entity.Property(e => e.Fsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSLL")
                    .HasComment("废水流量");

                entity.Property(e => e.Fszs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSZS")
                    .HasComment("暂无");

                entity.Property(e => e.Hjkqfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFS")
                    .HasComment("环境空气风速");

                entity.Property(e => e.Hjkqfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFX")
                    .HasComment("环境空气风向");

                entity.Property(e => e.Hjkqqw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQW")
                    .HasComment("环境空气气温");

                entity.Property(e => e.Hjkqqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQY")
                    .HasComment("环境空气气压");

                entity.Property(e => e.Hjkqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQSD")
                    .HasComment("环境空气湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("ID");

                entity.Property(e => e.Idx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("IDX")
                    .HasComment("排序");

                entity.Property(e => e.Jcdid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDID")
                    .HasComment("监测点ID");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcffid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFID")
                    .HasComment("监测方法ID");

                entity.Property(e => e.Jcffmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFMC")
                    .HasComment("检测方法名称");

                entity.Property(e => e.Jclx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCLX")
                    .HasComment("监测类型");

                entity.Property(e => e.Jcrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMID")
                    .HasComment("监测项目ID");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Pfjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFJG")
                    .HasComment("排放数据结果集合");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("暂无");

                entity.Property(e => e.Pfsbid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBID")
                    .HasComment("排放设备ID");

                entity.Property(e => e.Pfsbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBMC")
                    .HasComment("排放设备名称");

                entity.Property(e => e.Pqtbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PQTBH")
                    .HasComment("暂无");

                entity.Property(e => e.Qyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYID")
                    .HasComment("企业ID");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID");

                entity.Property(e => e.Rwqyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWQYID")
                    .HasComment("对应任务企业表的ID");

                entity.Property(e => e.Sbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBMC")
                    .HasComment("设备名称");

                entity.Property(e => e.Sbxh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBXH")
                    .HasComment("设备序号");

                entity.Property(e => e.Sccs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCCS")
                    .HasComment("生产厂商");

                entity.Property(e => e.Sfbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFBD")
                    .HasComment("是否比对 1比对，0排放");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfjcpf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFJCPF")
                    .HasComment("是否监测排放 0 比对，1排放");

                entity.Property(e => e.Sfpj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFPJ")
                    .HasComment("暂无");

                entity.Property(e => e.Slcbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLCBBS")
                    .HasComment("速率超标倍数");

                entity.Property(e => e.Slxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLXZ")
                    .HasComment("速率限值");

                entity.Property(e => e.Sxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXZB")
                    .HasComment("废气比对平均值上限指标");

                entity.Property(e => e.Synciud)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCIUD")
                    .HasComment("暂无");

                entity.Property(e => e.Syncprocode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCPROCODE")
                    .HasComment("暂无");

                entity.Property(e => e.Synctime)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCTIME")
                    .HasComment("时间戳");

                entity.Property(e => e.Trcysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRCYSD")
                    .HasComment("土壤采样深度");

                entity.Property(e => e.Trdzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRDZW")
                    .HasComment("土壤pH值");

                entity.Property(e => e.Trsf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRSF")
                    .HasComment("土壤水分");

                entity.Property(e => e.Trtrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRLYQK")
                    .HasComment("土壤利用类型");

                entity.Property(e => e.Trtrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wzzfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFS")
                    .HasComment("无组织风速");

                entity.Property(e => e.Wzzfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFX")
                    .HasComment("无组织风向");

                entity.Property(e => e.Wzzjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZJCJG")
                    .HasComment("无组织监测结果");

                entity.Property(e => e.Wzzwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZWD")
                    .HasComment("无组织温度");

                entity.Property(e => e.Wzzyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZYL")
                    .HasComment("无组织压力");

                entity.Property(e => e.Xxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XXZB")
                    .HasComment("废气比对平均值下限指标");

                entity.Property(e => e.Zbhjjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJJCJG")
                    .HasComment("周边环境监测结果");

                entity.Property(e => e.Zbxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMID")
                    .HasComment("指标项目id");

                entity.Property(e => e.Zbxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMMC")
                    .HasComment("指标项目名称");

                entity.Property(e => e.Zsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSFS")
                    .HasComment("噪声风速");

                entity.Property(e => e.Zsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJG")
                    .HasComment("噪声监测结果");

                entity.Property(e => e.Zsjcjgy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJGY")
                    .HasComment("周边环境噪声夜间是否超标");

                entity.Property(e => e.Zssy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSSY")
                    .HasComment("噪声声源");
            });

            modelBuilder.Entity<JdxjcZbSgsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("JDXJC_ZB_SGSJ");

                entity.HasComment("监督性监测_周边_手工数据");

                entity.Property(e => e.Bdbf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BDBF")
                    .HasComment("比对排放同时选中1");

                entity.Property(e => e.Bjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BJCYY")
                    .HasComment("不检测原因");

                entity.Property(e => e.Bz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Dbsggms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSGGMS")
                    .HasComment("地表水感官描述");

                entity.Property(e => e.Dbsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSLL")
                    .HasComment("地表水流量");

                entity.Property(e => e.Dbsywpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWPFW")
                    .HasComment("地表水有无漂浮物");

                entity.Property(e => e.Dbsywy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWY")
                    .HasComment("地表水有无油");

                entity.Property(e => e.Dxsjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSJS")
                    .HasComment("地下水井深");

                entity.Property(e => e.Dxssw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSSW")
                    .HasComment("地下水水位");

                entity.Property(e => e.Fqhyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQHYL")
                    .HasComment("废气含氧量");

                entity.Property(e => e.Fqll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLL")
                    .HasComment("废气流量");

                entity.Property(e => e.Fqls)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLS")
                    .HasComment("废气流速");

                entity.Property(e => e.Fqsc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSC")
                    .HasComment("废气实测结果");

                entity.Property(e => e.Fqscfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSCFH")
                    .HasComment("废气生成符合");

                entity.Property(e => e.Fqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSD")
                    .HasComment("废气湿度");

                entity.Property(e => e.Fqsl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSL")
                    .HasComment("废气排放速率");

                entity.Property(e => e.Fqwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQWD")
                    .HasComment("废气温度 （废气与废水的温度）");

                entity.Property(e => e.Fqzs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQZS")
                    .HasComment("废气折算结果/废气比对自动平均值");

                entity.Property(e => e.Fsgzfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSGZFH")
                    .HasComment("废水工作负荷");

                entity.Property(e => e.Fsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSJCJG")
                    .HasComment("废水进口浓度");

                entity.Property(e => e.Fsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSLL")
                    .HasComment("废水流量");

                entity.Property(e => e.Fszs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSZS")
                    .HasComment("暂无");

                entity.Property(e => e.Hjkqfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFS")
                    .HasComment("环境空气风速");

                entity.Property(e => e.Hjkqfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFX")
                    .HasComment("环境空气风向");

                entity.Property(e => e.Hjkqqw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQW")
                    .HasComment("环境空气气温");

                entity.Property(e => e.Hjkqqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQY")
                    .HasComment("环境空气气压");

                entity.Property(e => e.Hjkqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQSD")
                    .HasComment("环境空气湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("ID");

                entity.Property(e => e.Idx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("IDX")
                    .HasComment("排序");

                entity.Property(e => e.Jcdid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDID")
                    .HasComment("监测点ID");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcffid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFID")
                    .HasComment("监测方法ID");

                entity.Property(e => e.Jcffmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFMC")
                    .HasComment("检测方法名称");

                entity.Property(e => e.Jclx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCLX")
                    .HasComment("监测类型");

                entity.Property(e => e.Jcrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMID")
                    .HasComment("监测项目ID");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Pfjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFJG")
                    .HasComment("排放数据结果集合");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("暂无");

                entity.Property(e => e.Pfsbid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBID")
                    .HasComment("排放设备ID");

                entity.Property(e => e.Pfsbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBMC")
                    .HasComment("排放设备名称");

                entity.Property(e => e.Pqtbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PQTBH")
                    .HasComment("暂无");

                entity.Property(e => e.Qyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYID")
                    .HasComment("企业ID");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID");

                entity.Property(e => e.Rwqyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWQYID")
                    .HasComment("对应任务企业表的ID");

                entity.Property(e => e.Sbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBMC")
                    .HasComment("设备名称");

                entity.Property(e => e.Sbxh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBXH")
                    .HasComment("设备序号");

                entity.Property(e => e.Sccs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCCS")
                    .HasComment("生产厂商");

                entity.Property(e => e.Sfbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFBD")
                    .HasComment("是否比对 1比对，0排放");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfjcpf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFJCPF")
                    .HasComment("是否监测排放 0 比对，1排放");

                entity.Property(e => e.Sfpj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFPJ")
                    .HasComment("暂无");

                entity.Property(e => e.Slcbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLCBBS")
                    .HasComment("速率超标倍数");

                entity.Property(e => e.Slxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLXZ")
                    .HasComment("速率限值");

                entity.Property(e => e.Sxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXZB")
                    .HasComment("废气比对平均值上限指标");

                entity.Property(e => e.Synciud)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCIUD")
                    .HasComment("暂无");

                entity.Property(e => e.Syncprocode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCPROCODE")
                    .HasComment("暂无");

                entity.Property(e => e.Synctime)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCTIME")
                    .HasComment("时间戳");

                entity.Property(e => e.Trcysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRCYSD")
                    .HasComment("土壤采样深度");

                entity.Property(e => e.Trdzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRDZW")
                    .HasComment("土壤pH值");

                entity.Property(e => e.Trsf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRSF")
                    .HasComment("土壤水分");

                entity.Property(e => e.Trtrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRLYQK")
                    .HasComment("土壤利用类型");

                entity.Property(e => e.Trtrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wzzfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFS")
                    .HasComment("无组织风速");

                entity.Property(e => e.Wzzfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFX")
                    .HasComment("无组织风向");

                entity.Property(e => e.Wzzjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZJCJG")
                    .HasComment("无组织监测结果");

                entity.Property(e => e.Wzzwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZWD")
                    .HasComment("无组织温度");

                entity.Property(e => e.Wzzyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZYL")
                    .HasComment("无组织压力");

                entity.Property(e => e.Xxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XXZB")
                    .HasComment("废气比对平均值下限指标");

                entity.Property(e => e.Zbhjjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJJCJG")
                    .HasComment("周边环境监测结果");

                entity.Property(e => e.Zbxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMID")
                    .HasComment("指标项目id");

                entity.Property(e => e.Zbxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMMC")
                    .HasComment("指标项目名称");

                entity.Property(e => e.Zsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSFS")
                    .HasComment("噪声风速");

                entity.Property(e => e.Zsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJG")
                    .HasComment("噪声监测结果");

                entity.Property(e => e.Zsjcjgy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJGY")
                    .HasComment("周边环境噪声夜间是否超标");

                entity.Property(e => e.Zssy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSSY")
                    .HasComment("噪声声源");
            });

            modelBuilder.Entity<JdxjcZsSgsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("JDXJC_ZS_SGSJ");

                entity.HasComment("监督性监测_噪声_手工数据");

                entity.Property(e => e.Bdbf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BDBF")
                    .HasComment("比对排放同时选中1");

                entity.Property(e => e.Bjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BJCYY")
                    .HasComment("不检测原因");

                entity.Property(e => e.Bz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Dbsggms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSGGMS")
                    .HasComment("地表水感官描述");

                entity.Property(e => e.Dbsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSLL")
                    .HasComment("地表水流量");

                entity.Property(e => e.Dbsywpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWPFW")
                    .HasComment("地表水有无漂浮物");

                entity.Property(e => e.Dbsywy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBSYWY")
                    .HasComment("地表水有无油");

                entity.Property(e => e.Dxsjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSJS")
                    .HasComment("地下水井深");

                entity.Property(e => e.Dxssw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXSSW")
                    .HasComment("地下水水位");

                entity.Property(e => e.Fqhyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQHYL")
                    .HasComment("废气含氧量");

                entity.Property(e => e.Fqll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLL")
                    .HasComment("废气流量");

                entity.Property(e => e.Fqls)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQLS")
                    .HasComment("废气流速");

                entity.Property(e => e.Fqsc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSC")
                    .HasComment("废气实测结果");

                entity.Property(e => e.Fqscfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSCFH")
                    .HasComment("废气生成符合");

                entity.Property(e => e.Fqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSD")
                    .HasComment("废气湿度");

                entity.Property(e => e.Fqsl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQSL")
                    .HasComment("废气排放速率");

                entity.Property(e => e.Fqwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQWD")
                    .HasComment("废气温度 （废气与废水的温度）");

                entity.Property(e => e.Fqzs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FQZS")
                    .HasComment("废气折算结果/废气比对自动平均值");

                entity.Property(e => e.Fsgzfh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSGZFH")
                    .HasComment("废水工作负荷");

                entity.Property(e => e.Fsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSJCJG")
                    .HasComment("废水进口浓度");

                entity.Property(e => e.Fsll)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSLL")
                    .HasComment("废水流量");

                entity.Property(e => e.Fszs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FSZS")
                    .HasComment("暂无");

                entity.Property(e => e.Hjkqfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFS")
                    .HasComment("环境空气风速");

                entity.Property(e => e.Hjkqfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQFX")
                    .HasComment("环境空气风向");

                entity.Property(e => e.Hjkqqw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQW")
                    .HasComment("环境空气气温");

                entity.Property(e => e.Hjkqqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQQY")
                    .HasComment("环境空气气压");

                entity.Property(e => e.Hjkqsd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQSD")
                    .HasComment("环境空气湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("ID");

                entity.Property(e => e.Idx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("IDX")
                    .HasComment("排序");

                entity.Property(e => e.Jcdid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDID")
                    .HasComment("监测点ID");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcffid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFID")
                    .HasComment("监测方法ID");

                entity.Property(e => e.Jcffmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCFFMC")
                    .HasComment("检测方法名称");

                entity.Property(e => e.Jclx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCLX")
                    .HasComment("监测类型");

                entity.Property(e => e.Jcrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMID")
                    .HasComment("监测项目ID");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Pfjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFJG")
                    .HasComment("排放数据结果集合");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("暂无");

                entity.Property(e => e.Pfsbid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBID")
                    .HasComment("排放设备ID");

                entity.Property(e => e.Pfsbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFSBMC")
                    .HasComment("排放设备名称");

                entity.Property(e => e.Pqtbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PQTBH")
                    .HasComment("暂无");

                entity.Property(e => e.Qyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYID")
                    .HasComment("企业ID");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID");

                entity.Property(e => e.Rwqyid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWQYID")
                    .HasComment("对应任务企业表的ID");

                entity.Property(e => e.Sbmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBMC")
                    .HasComment("设备名称");

                entity.Property(e => e.Sbxh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SBXH")
                    .HasComment("设备序号");

                entity.Property(e => e.Sccs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCCS")
                    .HasComment("生产厂商");

                entity.Property(e => e.Sfbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFBD")
                    .HasComment("是否比对 1比对，0排放");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfjcpf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFJCPF")
                    .HasComment("是否监测排放 0 比对，1排放");

                entity.Property(e => e.Sfpj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFPJ")
                    .HasComment("暂无");

                entity.Property(e => e.Slcbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLCBBS")
                    .HasComment("速率超标倍数");

                entity.Property(e => e.Slxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SLXZ")
                    .HasComment("速率限值");

                entity.Property(e => e.Sxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXZB")
                    .HasComment("废气比对平均值上限指标");

                entity.Property(e => e.Synciud)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCIUD")
                    .HasComment("暂无");

                entity.Property(e => e.Syncprocode)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCPROCODE")
                    .HasComment("暂无");

                entity.Property(e => e.Synctime)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SYNCTIME")
                    .HasComment("时间戳");

                entity.Property(e => e.Trcysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRCYSD")
                    .HasComment("土壤采样深度");

                entity.Property(e => e.Trdzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRDZW")
                    .HasComment("土壤pH值");

                entity.Property(e => e.Trsf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRSF")
                    .HasComment("土壤水分");

                entity.Property(e => e.Trtrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRLYQK")
                    .HasComment("土壤利用类型");

                entity.Property(e => e.Trtrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TRTRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wzzfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFS")
                    .HasComment("无组织风速");

                entity.Property(e => e.Wzzfx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZFX")
                    .HasComment("无组织风向");

                entity.Property(e => e.Wzzjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZJCJG")
                    .HasComment("无组织监测结果");

                entity.Property(e => e.Wzzwd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZWD")
                    .HasComment("无组织温度");

                entity.Property(e => e.Wzzyl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WZZYL")
                    .HasComment("无组织压力");

                entity.Property(e => e.Xxzb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XXZB")
                    .HasComment("废气比对平均值下限指标");

                entity.Property(e => e.Zbhjjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBHJJCJG")
                    .HasComment("周边环境监测结果");

                entity.Property(e => e.Zbxmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMID")
                    .HasComment("指标项目id");

                entity.Property(e => e.Zbxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZBXMMC")
                    .HasComment("指标项目名称");

                entity.Property(e => e.Zsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSFS")
                    .HasComment("噪声风速");

                entity.Property(e => e.Zsjcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJG")
                    .HasComment("噪声监测结果");

                entity.Property(e => e.Zsjcjgy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSJCJGY")
                    .HasComment("周边环境噪声夜间是否超标");

                entity.Property(e => e.Zssy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSSY")
                    .HasComment("噪声声源");
            });

            modelBuilder.Entity<QyzxjcCjzsjcd>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_CJZSJCD");

                entity.HasComment("企业自行监测_厂界噪声监测点");

                entity.Property(e => e.JcdId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCD_ID")
                    .HasComment("主键");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.Wd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xian)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");
            });

            modelBuilder.Entity<QyzxjcCjzssgjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_CJZSSGJCJG");

                entity.HasComment("企业自行监测_厂界噪声手工监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Cysj)
                    .HasColumnType("datetime")
                    .HasColumnName("CYSJ")
                    .HasComment("采样时间");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.Fs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FS")
                    .HasComment("风速");

                entity.Property(e => e.Id)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Pcdw)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PCDW")
                    .HasComment("频次单位（代码集：QYZXJC_RWPC）");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfcq)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SFCQ")
                    .HasComment("是否超期");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产；）");

                entity.Property(e => e.Sy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SY")
                    .HasComment("声源");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<QyzxjcFqjcd>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FQJCD");

                entity.HasComment("企业自行监测_废气监测点");

                entity.Property(e => e.Cd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CD")
                    .HasComment("长度");

                entity.Property(e => e.JcdId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_ID")
                    .HasComment("主键");

                entity.Property(e => e.JcdPx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_PX")
                    .HasComment("排序序号");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcdptmj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDPTMJ")
                    .HasComment("监测断面面积");

                entity.Property(e => e.Jcdwz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDWZ")
                    .HasComment("监测点位置");

                entity.Property(e => e.Jd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Kd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KD")
                    .HasComment("宽度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.Wd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xian)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");

                entity.Property(e => e.Ydxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YDXZ")
                    .HasComment("烟道形状");

                entity.Property(e => e.Zj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZJ")
                    .HasComment("直径");
            });

            modelBuilder.Entity<QyzxjcFqsgjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FQSGJCJG");

                entity.HasComment("企业自行监测_废气手工监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Cysj)
                    .HasColumnType("datetime")
                    .HasColumnName("CYSJ")
                    .HasComment("采样时间");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.Hanyangliang)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HANYANGLIANG")
                    .HasComment("含氧量");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Liuliang)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LIULIANG")
                    .HasComment("流量");

                entity.Property(e => e.Liusu)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LIUSU")
                    .HasComment("流速");

                entity.Property(e => e.Pcdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCDW")
                    .HasComment("频次单位（代码集：XYPJ_PJDJ）");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scfuhe)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCFUHE")
                    .HasComment("生产负荷");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标（0：达标；1：超标；）");

                entity.Property(e => e.Sfcq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCQ")
                    .HasComment("是否超期（0：未超期；1：超期；）");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产；）");

                entity.Property(e => e.Shidu)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHIDU")
                    .HasComment("湿度");

                entity.Property(e => e.Wendu)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WENDU")
                    .HasComment("温度");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<QyzxjcFqzxjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FQZXJCJG");

                entity.HasComment("企业自行监测_废气在线监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(255)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(255)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(255)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(255)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(255)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(255)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.Hanyangliang)
                    .HasMaxLength(255)
                    .HasColumnName("HANYANGLIANG")
                    .HasComment("含氧量");

                entity.Property(e => e.Id)
                    .HasMaxLength(255)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(255)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(255)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcrq)
                    .HasColumnType("datetime")
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(255)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(255)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Liuliang)
                    .HasMaxLength(255)
                    .HasColumnName("LIULIANG")
                    .HasComment("流量");

                entity.Property(e => e.Liusu)
                    .HasMaxLength(255)
                    .HasColumnName("LIUSU")
                    .HasComment("流速");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(255)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(255)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scfuhe)
                    .HasMaxLength(255)
                    .HasColumnName("SCFUHE")
                    .HasComment("生产负荷");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(255)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(255)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(255)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产；）");

                entity.Property(e => e.Shidu)
                    .HasMaxLength(255)
                    .HasColumnName("SHIDU")
                    .HasComment("湿度");

                entity.Property(e => e.Wendu)
                    .HasMaxLength(255)
                    .HasColumnName("WENDU")
                    .HasComment("温度");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(255)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(255)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(255)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(255)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(255)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(255)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<QyzxjcFsjcd>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FSJCD");

                entity.HasComment("企业自行监测_废水监测点");

                entity.Property(e => e.JcdId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_ID")
                    .HasComment("主键");

                entity.Property(e => e.JcdPx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_PX")
                    .HasComment("排序序号");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Pskbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PSKBH")
                    .HasComment("排水口编号");

                entity.Property(e => e.Psklx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PSKLX")
                    .HasComment("排口/进口类型（代码集：QYZXJC_PKJKLX）");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Sfxypkhjk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFXYPKHJK")
                    .HasComment("是否现有排口或进口");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.Xian)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");
            });

            modelBuilder.Entity<QyzxjcFssgjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FSSGJCJG");

                entity.HasComment("企业自行监测_废水手工监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Cysj)
                    .HasColumnType("datetime")
                    .HasColumnName("CYSJ")
                    .HasComment("采样时间");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.Gzfuhe)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("GZFUHE")
                    .HasComment("工作负荷");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("监测结果编号");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcxmdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMDW")
                    .HasComment("监测项目单位（代码集：QYZXJC_JCXMDW）");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Ksrq)
                    .HasColumnType("datetime")
                    .HasColumnName("KSRQ")
                    .HasComment("开始采样日期");

                entity.Property(e => e.Liuliang)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LIULIANG")
                    .HasComment("流量");

                entity.Property(e => e.Pcdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCDW")
                    .HasComment("频次单位（代码集：QYZXJC_RWPC）");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Pfljszsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFLJSZSND")
                    .HasComment("排放量计算折算浓度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标（1：是；0：否）");

                entity.Property(e => e.Sfcq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCQ")
                    .HasComment("是否超期");

                entity.Property(e => e.Sfsydwcpjzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFSYDWCPJZL")
                    .HasComment("是否采用单位产品基准量");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产）");

                entity.Property(e => e.Sjzsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SJZSND")
                    .HasComment("实际折算浓度");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<QyzxjcFszxjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_FSZXJCJG");

                entity.HasComment("企业自行监测_废水在线监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Gzfuhe)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GZFUHE")
                    .HasComment("工作负荷");

                entity.Property(e => e.Id)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcrq)
                    .HasColumnType("datetime")
                    .HasColumnName("JCRQ")
                    .HasComment("监测日期");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcxmdw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("JCXMDW")
                    .HasComment("监测项目单位");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Liuliang)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LIULIANG")
                    .HasComment("流量");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值几小时一次");

                entity.Property(e => e.Pfljszsnd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFLJSZSND")
                    .HasComment("排放量计算折算浓度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：停产；1：停产）");

                entity.Property(e => e.Sjzsnd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SJZSND")
                    .HasComment("实际折算浓度");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");
            });

            modelBuilder.Entity<QyzxjcJcfa>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_JCFA");

                entity.HasComment("企业自行监测_监测方案");

                entity.Property(e => e.Bazt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BAZT")
                    .HasComment("备案状态");

                entity.Property(e => e.Cjr)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CJR")
                    .HasComment("创建人");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Fagzwj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FAGZWJ")
                    .HasComment("方案盖章文件");

                entity.Property(e => e.Fajssj)
                    .HasColumnType("datetime")
                    .HasColumnName("FAJSSJ")
                    .HasComment("方案结束时间");

                entity.Property(e => e.Fakssj)
                    .HasColumnType("datetime")
                    .HasColumnName("FAKSSJ")
                    .HasComment("方案开始时间");

                entity.Property(e => e.Famc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FAMC")
                    .HasComment("方案名称");

                entity.Property(e => e.Fawj)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("FAWJ")
                    .HasComment("方案文件");

                entity.Property(e => e.Gkjssj)
                    .HasColumnType("datetime")
                    .HasColumnName("GKJSSJ")
                    .HasComment("公开结束时间");

                entity.Property(e => e.Gkkssj)
                    .HasColumnType("datetime")
                    .HasColumnName("GKKSSJ")
                    .HasComment("公开开始时间");

                entity.Property(e => e.Pmt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PMT")
                    .HasComment("平面图");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业ID");

                entity.Property(e => e.Shdq)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHDQ")
                    .HasComment("审核地区");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.Status)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("STATUS")
                    .HasComment("数据标记来源（0自行监测方案录入1监督性监测方案导入）");

                entity.Property(e => e.Syt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SYT")
                    .HasComment("示意图");

                entity.Property(e => e.Version)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("VERSION")
                    .HasComment("方案版本");

                entity.Property(e => e.Vid)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("VID")
                    .HasComment("方案编号");

                entity.Property(e => e.Xian)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");

                entity.Property(e => e.Zkcs)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("ZKCS")
                    .HasComment("质控措施");

                entity.Property(e => e.Zsfashzt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZSFASHZT")
                    .HasComment("正式方案审核状态（0.等待确认 1.已审核）");

                entity.Property(e => e.Zt)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZT")
                    .HasComment("状态");
            });

            modelBuilder.Entity<QyzxjcQyjbxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_QYJBXX");

                entity.HasComment("企业自行监测_企业基本信息");

                entity.Property(e => e.Cym)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CYM")
                    .HasComment("曾用名");

                entity.Property(e => e.Devphone)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DEVPHONE")
                    .HasComment("法人固定电话");

                entity.Property(e => e.Devtelephone)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DEVTELEPHONE")
                    .HasComment("法人移动电话");

                entity.Property(e => e.Dwpmsytcfwz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWPMSYTCFWZ")
                    .HasComment("单位平面示意图存放位置");

                entity.Property(e => e.Engineeers)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ENGINEEERS")
                    .HasComment("技术负责人");

                entity.Property(e => e.Frdbxm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FRDBXM")
                    .HasComment("法人代表姓名");

                entity.Property(e => e.Gtjssj)
                    .HasColumnType("datetime")
                    .HasColumnName("GTJSSJ")
                    .HasComment("关停结束时间");

                entity.Property(e => e.Gtqssj)
                    .HasColumnType("datetime")
                    .HasColumnName("GTQSSJ")
                    .HasComment("关停起始时间");

                entity.Property(e => e.Gtyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("GTYY")
                    .HasComment("关停原因");

                entity.Property(e => e.Hblxrcz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HBLXRCZ")
                    .HasComment("环保联系人传真");

                entity.Property(e => e.Hblxrdh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HBLXRDH")
                    .HasComment("环保联系人电话");

                entity.Property(e => e.Hblxrdzyx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HBLXRDZYX")
                    .HasComment("环保联系人电子邮箱");

                entity.Property(e => e.Hblxrsjh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HBLXRSJH")
                    .HasComment("环保联系人手机号");

                entity.Property(e => e.Hblxrxm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HBLXRXM")
                    .HasComment("环保联系人姓名");

                entity.Property(e => e.Hy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HY")
                    .HasComment("海域（代码集：QYZXJC_HY）");

                entity.Property(e => e.Hylb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYLB")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Hylb2)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYLB2")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Hylb3)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYLB3")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Hylb4)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYLB4")
                    .HasComment("参照国民经济行业分类(GB/T 4754-2017)");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("编号");

                entity.Property(e => e.Istype)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ISTYPE")
                    .HasComment("1注销，2撤销");

                entity.Property(e => e.Isvoc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ISVOC")
                    .HasComment("是否为VOC企业");

                entity.Property(e => e.Jctcny)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCTCNY")
                    .HasComment("建成投产年月");

                entity.Property(e => e.Kzjbfq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KZJBFQ")
                    .HasComment("控制级别（废气）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选");

                entity.Property(e => e.Kzjbfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KZJBFS")
                    .HasComment("控制级别（废水）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选");

                entity.Property(e => e.Kzjbwf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KZJBWF")
                    .HasComment("控制级别（危废）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选");

                entity.Property(e => e.Kzjbxq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KZJBXQ")
                    .HasComment("控制级别（规模化畜禽养殖场）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选");

                entity.Property(e => e.Kzjbzjs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("KZJBZJS")
                    .HasComment("控制级别（重金属）0000 千百十个分别表示国控、省控、市控、其他是否选中，1表示选中、0表示未选");

                entity.Property(e => e.Lkq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LKQ")
                    .HasComment("三区十群");

                entity.Property(e => e.Ly)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LY")
                    .HasComment("流域（代码集：QYZXJC_LY）");

                entity.Property(e => e.Mllb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("MLLB")
                    .HasComment("A.水环境；B.大气环境；C.土壤环境；D.声环境；E.其他");

                entity.Property(e => e.Nd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ND")
                    .HasComment("登记的年度");

                entity.Property(e => e.Nsbd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("NSBD")
                    .HasComment("南水北调（代码集：QYZXJC_NSBD）");

                entity.Property(e => e.Pwxkzbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PWXKZBH")
                    .HasComment("排污许可证编号");

                entity.Property(e => e.Pwxkzfzrq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PWXKZFZRQ")
                    .HasComment("排污许可证发证日期");

                entity.Property(e => e.Qybm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBM")
                    .HasComment("单位编码");

                entity.Property(e => e.Qygmdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYGMDM")
                    .HasComment("企业规模代码（代码集：QYZXJC_QYGM）");

                entity.Property(e => e.Qylb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYLB")
                    .HasComment("企业类别（代码集：QYZXJC_QYLB）");

                entity.Property(e => e.Qylx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYLX")
                    .HasComment("企业类型（代码集：QYZXJC_QYLX）");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Qywz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYWZ")
                    .HasComment("企业网址");

                entity.Property(e => e.Qyxxdz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("QYXXDZ")
                    .HasComment("企业详细地址");

                entity.Property(e => e.Qyxxdzxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYXXDZXZ")
                    .HasComment("企业详细地址（乡镇）");

                entity.Property(e => e.Qyyzbm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYYZBM")
                    .HasComment("企业邮政编码");

                entity.Property(e => e.Qyzxjddu)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXJDDU")
                    .HasComment("企业中心经度（度）");

                entity.Property(e => e.Qyzxjdfen)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXJDFEN")
                    .HasComment("企业中心经度（分）");

                entity.Property(e => e.Qyzxjdmiao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXJDMIAO")
                    .HasComment("企业中心经度（秒）");

                entity.Property(e => e.Qyzxwddu)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXWDDU")
                    .HasComment("企业中心纬度（度）");

                entity.Property(e => e.Qyzxwdfen)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXWDFEN")
                    .HasComment("企业中心纬度（分）");

                entity.Property(e => e.Qyzxwdmiao)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYZXWDMIAO")
                    .HasComment("企业中心纬度（秒）");

                entity.Property(e => e.Sfgt)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFGT")
                    .HasComment("是否关停");

                entity.Property(e => e.Sfzdqy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFZDQY")
                    .HasComment("是否重点企业");

                entity.Property(e => e.Shfwm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHFWM")
                    .HasComment("社会服务码");

                entity.Property(e => e.Ssjt)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SSJT")
                    .HasComment("所属集团");

                entity.Property(e => e.Sxkq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SXKQ")
                    .HasComment("三峡库区（代码集：QYZXJC_SXKQ）");

                entity.Property(e => e.Wrylb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WRYLB")
                    .HasComment("污染源类别");

                entity.Property(e => e.Wsclclb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WSCLCLB")
                    .HasComment("污水处理厂类别（代码集：QYZXJC_WSCLCLB）");

                entity.Property(e => e.Xzqhdmsheng)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMSHENG")
                    .HasComment("行政区划代码（省）");

                entity.Property(e => e.Xzqhdmsheng5)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMSHENG5")
                    .HasComment("监督性管理单位 省");

                entity.Property(e => e.Xzqhdmshi)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMSHI")
                    .HasComment("行政区划代码（市）");

                entity.Property(e => e.Xzqhdmshi5)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMSHI5")
                    .HasComment("监督性管理单位 市");

                entity.Property(e => e.Xzqhdmxian)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMXIAN")
                    .HasComment("行政区划代码（县）");

                entity.Property(e => e.Xzqhdmxian5)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDMXIAN5")
                    .HasComment("监督性管理单位 县");

                entity.Property(e => e.Zclxdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZCLXDM")
                    .HasComment("注册类型代码（代码集：ZCLX）");

                entity.Property(e => e.Zdhyb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZDHYB")
                    .HasComment("重点行业信息存放表");

                entity.Property(e => e.Zdysx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZDYSX")
                    .HasComment("自定义属性（代码集：QYZXJC_ZDYSX）");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });

            modelBuilder.Entity<QyzxjcWzzjcd>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_WZZJCD");

                entity.HasComment("企业自行监测_无组织监测点");

                entity.Property(e => e.JcdId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_ID")
                    .HasComment("主键");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.Wd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xian)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");
            });

            modelBuilder.Entity<QyzxjcWzzsgjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_WZZSGJCJG");

                entity.HasComment("企业自行监测_无组织手工监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Cysj)
                    .HasColumnType("datetime")
                    .HasColumnName("CYSJ")
                    .HasComment("采样时间");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.Fs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FS")
                    .HasComment("风速");

                entity.Property(e => e.Fx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FX")
                    .HasComment("风向");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Pcdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCDW")
                    .HasComment("频次单位（代码集：QYZXJC_RWPC）");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfcq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCQ")
                    .HasComment("是否超期");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产；）");

                entity.Property(e => e.Wd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("温度");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Yl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YL")
                    .HasComment("压力");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<QyzxjcZbhjjcd>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_ZBHJJCD");

                entity.HasComment("企业自行监测_周边环境监测点");

                entity.Property(e => e.JcdId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCD_ID")
                    .HasComment("主键");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Sheng)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHENG")
                    .HasComment("省");

                entity.Property(e => e.Shi)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SHI")
                    .HasComment("市");

                entity.Property(e => e.VId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("V_ID")
                    .HasComment("方案编号");

                entity.Property(e => e.Wd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xian)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XIAN")
                    .HasComment("县");
            });

            modelBuilder.Entity<QyzxjcZbhjsgjcjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("QYZXJC_ZBHJSGJCJG");

                entity.HasComment("企业自行监测_周边环境手工监测结果");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CBYY")
                    .HasComment("超标原因");

                entity.Property(e => e.Cpcl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPCL")
                    .HasComment("产品产量");

                entity.Property(e => e.Cpdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPDW")
                    .HasComment("产品单位");

                entity.Property(e => e.Cpmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CPMC")
                    .HasComment("产品名称");

                entity.Property(e => e.Cysj)
                    .HasColumnType("datetime")
                    .HasColumnName("CYSJ")
                    .HasComment("采样时间");

                entity.Property(e => e.DbsGgms)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBS_GGMS")
                    .HasComment("感官描述");

                entity.Property(e => e.DbsLl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBS_LL")
                    .HasComment("流量");

                entity.Property(e => e.DbsYwpfw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBS_YWPFW")
                    .HasComment("有无漂浮物");

                entity.Property(e => e.DbsYwy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DBS_YWY")
                    .HasComment("有无油");

                entity.Property(e => e.Dwcpjzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DWCPJZL")
                    .HasComment("单位产品基准量");

                entity.Property(e => e.DxsJs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXS_JS")
                    .HasComment("井深");

                entity.Property(e => e.DxsSw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DXS_SW")
                    .HasComment("水位");

                entity.Property(e => e.HjkqFs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQ_FS")
                    .HasComment("风速");

                entity.Property(e => e.HjkqFx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQ_FX")
                    .HasComment("风向");

                entity.Property(e => e.HjkqQw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQ_QW")
                    .HasComment("气温");

                entity.Property(e => e.HjkqQy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQ_QY")
                    .HasComment("气压");

                entity.Property(e => e.HjkqSd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJKQ_SD")
                    .HasComment("湿度");

                entity.Property(e => e.Id)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ID")
                    .HasComment("数据唯一标识");

                entity.Property(e => e.Jcdbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDBH")
                    .HasComment("监测点编号");

                entity.Property(e => e.Jcdmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDMC")
                    .HasComment("监测点名称");

                entity.Property(e => e.Jcxmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCXMMC")
                    .HasComment("监测项目名称");

                entity.Property(e => e.Jsgs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSGS")
                    .HasComment("计算公式");

                entity.Property(e => e.Pcdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCDW")
                    .HasComment("频次单位");

                entity.Property(e => e.Pcz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PCZ")
                    .HasComment("频次值");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Scnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SCND")
                    .HasComment("实测浓度");

                entity.Property(e => e.Sfcb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCB")
                    .HasComment("是否超标");

                entity.Property(e => e.Sfcq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFCQ")
                    .HasComment("是否超期");

                entity.Property(e => e.Sftc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SFTC")
                    .HasComment("是否停产（0：未停产；1：停产；）");

                entity.Property(e => e.TrCysd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TR_CYSD")
                    .HasComment("采样深度");

                entity.Property(e => e.TrDzw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TR_DZW")
                    .HasComment("动植物");

                entity.Property(e => e.TrSf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TR_SF")
                    .HasComment("水分");

                entity.Property(e => e.TrTrlyqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TR_TRLYQK")
                    .HasComment("土壤利用情况");

                entity.Property(e => e.TrTrys)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TR_TRYS")
                    .HasComment("土壤颜色");

                entity.Property(e => e.Wjcyy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WJCYY")
                    .HasComment("未监测原因");

                entity.Property(e => e.Xzsx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZSX")
                    .HasComment("限值上限");

                entity.Property(e => e.Xzxx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZXX")
                    .HasComment("限值下限");

                entity.Property(e => e.Zhsfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZHSFS")
                    .HasComment("折算方式");

                entity.Property(e => e.ZsFs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZS_FS")
                    .HasComment("环境噪声风速");

                entity.Property(e => e.ZsSy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZS_SY")
                    .HasComment("声源");

                entity.Property(e => e.Zsnd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSND")
                    .HasComment("折算浓度");

                entity.Property(e => e.Zsxs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSXS")
                    .HasComment("折算系数");
            });

            modelBuilder.Entity<Sthjxypjjg>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("STHJXYPJJG");

                entity.HasComment("生态环境信用评价结果");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasComment("序号（主键）");

                entity.Property(e => e.Pjdj)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PJDJ")
                    .HasComment("评价等级");

                entity.Property(e => e.Pjfz)
                    .HasColumnName("PJFZ")
                    .HasComment("评价分值");

                entity.Property(e => e.Pjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("PJSJ")
                    .HasComment("评价时间");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Qytyshxydm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("QYTYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属区县");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属地市");

                entity.Property(e => e.Xzqdm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XZQDM")
                    .HasComment("行政区代码");

                entity.Property(e => e.Xzqmc)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("XZQMC")
                    .HasComment("行政区名称");
            });

            modelBuilder.Entity<WryzxjcFqdb>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQDB");

                entity.HasComment("污染源在线监测_废气督办");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbcs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBCS")
                    .HasComment("督办次数");

                entity.Property(e => e.Dbid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DBID")
                    .HasComment("督办ID");

                entity.Property(e => e.Dbyy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DBYY")
                    .HasComment("督办原因");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFqgjqrxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQGJQRXX");

                entity.HasComment("废气告警确认信息");

                entity.Property(e => e.Cbbs)
                    .HasMaxLength(500)
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbhscbyynr)
                    .HasMaxLength(500)
                    .HasColumnName("CBHSCBYYNR")
                    .HasComment("超标核实超标原因内容");

                entity.Property(e => e.Cbxsjl)
                    .HasMaxLength(500)
                    .HasColumnName("CBXSJL")
                    .HasComment("超标小时记录");

                entity.Property(e => e.Cxcs)
                    .HasMaxLength(500)
                    .HasColumnName("CXCS")
                    .HasComment("持续次数");

                entity.Property(e => e.Dcuiid)
                    .HasMaxLength(500)
                    .HasColumnName("DCUIID")
                    .HasComment("UIID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Hsqkcbyy)
                    .HasMaxLength(500)
                    .HasColumnName("HSQKCBYY")
                    .HasComment("核实情况超标原因");

                entity.Property(e => e.Hsr)
                    .HasMaxLength(500)
                    .HasColumnName("HSR")
                    .HasComment("核实人");

                entity.Property(e => e.Hssj)
                    .HasColumnType("date")
                    .HasColumnName("HSSJ")
                    .HasComment("核实时间");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("date")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jhzt)
                    .HasMaxLength(500)
                    .HasColumnName("JHZT")
                    .HasComment("JHZT");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(500)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rksj)
                    .HasColumnType("date")
                    .HasColumnName("RKSJ")
                    .HasComment("入库时间");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Scjlsj)
                    .HasColumnType("date")
                    .HasColumnName("SCJLSJ")
                    .HasComment("生成记录时间");

                entity.Property(e => e.Sfhfzc)
                    .HasMaxLength(500)
                    .HasColumnName("SFHFZC")
                    .HasComment("是否恢复正常");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(500)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");

                entity.Property(e => e.Zdcb)
                    .HasMaxLength(500)
                    .HasColumnName("ZDCB")
                    .HasComment("重点超标");

                entity.Property(e => e.Zdndz)
                    .HasMaxLength(500)
                    .HasColumnName("ZDNDZ")
                    .HasComment("最大浓度值");
            });

            modelBuilder.Entity<WryzxjcFqpfk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQPFK");

                entity.HasComment("污染源在线监测_废气排放口");

                entity.Property(e => e.Bzpazxs)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BZPAZXS")
                    .HasComment("标志牌安装形式");

                entity.Property(e => e.Ccbh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CCBH")
                    .HasComment("设备出厂编号");

                entity.Property(e => e.Cknj)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CKNJ")
                    .HasComment("出口内径");

                entity.Property(e => e.Csfsbm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("CSFSBM")
                    .HasComment("燃烧方式编码");

                entity.Property(e => e.Cyfs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CYFS")
                    .HasComment("采样方式");

                entity.Property(e => e.Gzcd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("GZCD")
                    .HasComment("关注程度(1:重点,2:非重点,3:非污染源)");

                entity.Property(e => e.Ip)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("IP")
                    .HasComment("IP地址");

                entity.Property(e => e.Jd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Kqglxs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("KQGLXS")
                    .HasComment("空气过量系数");

                entity.Property(e => e.Lsclwz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LSCLWZ")
                    .HasComment("流速测量位置");

                entity.Property(e => e.Lsclwzpqtjmj)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LSCLWZPQTJMJ")
                    .HasComment("流速测量位置排气筒截面积");

                entity.Property(e => e.Lwzt)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LWZT")
                    .HasComment("联网状态（1表示在线，2表示通信中断，3表示未联网）");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("排放口编号");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Pfkbmb)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKBMB")
                    .HasComment("排放口编码B");

                entity.Property(e => e.Pfkgd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PFKGD")
                    .HasComment("排放口高度");

                entity.Property(e => e.Pfklx)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PFKLX")
                    .HasComment("排放口类型(1:工艺废气；2:燃烧废气)");

                entity.Property(e => e.Pfkmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKMC")
                    .HasComment("排放口名称");

                entity.Property(e => e.Pfkwz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKWZ")
                    .HasComment("排放口位置");

                entity.Property(e => e.Pfkxkzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKXKZBH")
                    .HasComment("排放口许可证编号");

                entity.Property(e => e.Pfqkbm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PFQKBM")
                    .HasComment("排放情况编码（1在用，2停用，3撤除）");

                entity.Property(e => e.Ptgxskz)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PTGXSKZ")
                    .HasComment("皮托管系数K值");

                entity.Property(e => e.Qgnqlbbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QGNQLBBM")
                    .HasComment("气功能区类别编码");

                entity.Property(e => e.Rjxthj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RJXTHJ")
                    .HasComment("软件系统环境");

                entity.Property(e => e.Rlflbm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("RLFLBM")
                    .HasComment("燃料分类编码");

                entity.Property(e => e.Scyxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCYXH")
                    .HasComment("数采仪序号");

                entity.Property(e => e.Sdcxs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SDCXS")
                    .HasComment("速度场系数");

                entity.Property(e => e.Sflkq)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SFLKQ")
                    .HasComment("是否两控区(0:都不是；1:酸雨控制区；2:二氧化硫控制区；3:都是)");

                entity.Property(e => e.Sjpfl)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("SJPFL")
                    .HasComment("设计排放量");

                entity.Property(e => e.Ssjl)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("SSJL")
                    .HasComment("输送距离（m）");

                entity.Property(e => e.Txfs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TXFS")
                    .HasComment("通讯方式");

                entity.Property(e => e.Txxy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TXXY")
                    .HasComment("通讯协议");

                entity.Property(e => e.Wd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xzqhdm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("XZQHDM")
                    .HasComment("行政区划编码");

                entity.Property(e => e.Yqcywz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YQCYWZ")
                    .HasComment("烟气采样位置");

                entity.Property(e => e.Yssj)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("YSSJ")
                    .HasComment("验收时间");
            });

            modelBuilder.Entity<WryzxjcFqpfkyxqk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQPFKYXQK");

                entity.HasComment("污染源在线监测_废气排放口运行情况");

                entity.Property(e => e.Cbl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBL")
                    .HasComment("超标率");

                entity.Property(e => e.Cbs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBS")
                    .HasComment("超标数");

                entity.Property(e => e.DataType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasComment("类型（1:日 2:周3：月4：季5:年）暂定全部为日");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Lwl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LWL")
                    .HasComment("连网率");

                entity.Property(e => e.Sds)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SDS")
                    .HasComment("实得数");

                entity.Property(e => e.Slxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SLXS")
                    .HasComment("实连小时");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号(排口编号)");

                entity.Property(e => e.Yds)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YDS")
                    .HasComment("应得数");

                entity.Property(e => e.Ylxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YLXS")
                    .HasComment("应连小时");

                entity.Property(e => e.Yxl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXL")
                    .HasComment("有效率");

                entity.Property(e => e.Yxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXS")
                    .HasComment("有效数");

                entity.Property(e => e.Yzs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YZS")
                    .HasComment("因子数");
            });

            modelBuilder.Entity<WryzxjcFqpkyxqkNsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQPKYXQK_NSJ");

                entity.HasComment("污染源在线监测_废气排口运行情况_年数据");

                entity.Property(e => e.Cbl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBL")
                    .HasComment("超标率");

                entity.Property(e => e.Cbs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBS")
                    .HasComment("超标数");

                entity.Property(e => e.DataType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasComment("数据类型");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Lwl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LWL")
                    .HasComment("联网率");

                entity.Property(e => e.Sds)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SDS")
                    .HasComment("实得数");

                entity.Property(e => e.Slxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SLXS")
                    .HasComment("实连小时");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yds)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YDS")
                    .HasComment("应得数");

                entity.Property(e => e.Ylxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YLXS")
                    .HasComment("应连小时");

                entity.Property(e => e.Yxl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXL")
                    .HasComment("有效率");

                entity.Property(e => e.Yxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXS")
                    .HasComment("有效数");

                entity.Property(e => e.Yzs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YZS")
                    .HasComment("因子数");
            });

            modelBuilder.Entity<WryzxjcFqrgj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQRGJ");

                entity.HasComment("废气日告警");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Gjid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GJID")
                    .HasComment("告警值ID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Ndbjsx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJSX")
                    .HasComment("浓度报警上限");

                entity.Property(e => e.Ndbjxx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJXX")
                    .HasComment("浓度报警下限");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFqrsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQRSJ");

                entity.HasComment("污染源在线监测_废气日数据");

                entity.Property(e => e.Cbzt)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBZT")
                    .HasComment("超标状态");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcz)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("JCZ")
                    .HasComment("检测值");

                entity.Property(e => e.Pkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PKBH")
                    .HasComment("排口序号");

                entity.Property(e => e.Pkmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PKMC")
                    .HasComment("排口名称");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号（对应T_SJZX_WRYZXJC_QYXX的QYBH）");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Wrwpfl)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("WRWPFL")
                    .HasComment("污染物排放量");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("膝盖时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号（对应表T_SJZX_WRYZXJC_JCYZ的YZBH）");

                entity.Property(e => e.Yzmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZMC")
                    .HasComment("因子名称");
            });

            modelBuilder.Entity<WryzxjcFqxsgj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQXSGJ");

                entity.HasComment("废气小时告警");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cxcs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CXCS")
                    .HasComment("持续次数");

                entity.Property(e => e.Gjid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GJID")
                    .HasComment("告警值ID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Ndbjsx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJSX")
                    .HasComment("浓度报警上限");

                entity.Property(e => e.Ndbjxx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJXX")
                    .HasComment("浓度报警下限");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFqxssj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FQXSSJ");

                entity.HasComment("污染源在线监测_废气小时数据");

                entity.Property(e => e.Cbzt)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBZT")
                    .HasComment("超标状态（代码集：WRYZXJC_CBZT）");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcz)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("JCZ")
                    .HasComment("监测值");

                entity.Property(e => e.Pkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PKBH")
                    .HasComment("排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）");

                entity.Property(e => e.Pkmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PKMC")
                    .HasComment("排口名称");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号（对应T_SJZX_WRYZXJC_QYXX的QYBH）");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Wrwpfl)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("WRWPFL")
                    .HasComment("污染物排放量");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号");
            });

            modelBuilder.Entity<WryzxjcFsdb>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSDB");

                entity.HasComment("污染源在线监测_废水督办");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cbcs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBCS")
                    .HasComment("督办次数");

                entity.Property(e => e.Dbid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DBID")
                    .HasComment("督办ID");

                entity.Property(e => e.Dbyy)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("DBYY")
                    .HasComment("督办原因");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFsgjqrxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSGJQRXX");

                entity.HasComment("废水告警确认信息");

                entity.Property(e => e.Cbhscbyynr)
                    .HasMaxLength(500)
                    .HasColumnName("CBHSCBYYNR")
                    .HasComment("超标核实超标原因内容");

                entity.Property(e => e.Cbxsjl)
                    .HasMaxLength(500)
                    .HasColumnName("CBXSJL")
                    .HasComment("超标小时记录");

                entity.Property(e => e.Cxcs)
                    .HasMaxLength(500)
                    .HasColumnName("CXCS")
                    .HasComment("持续次数");

                entity.Property(e => e.Dcuiid)
                    .HasMaxLength(500)
                    .HasColumnName("DCUIID")
                    .HasComment("UIID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Hsqkcbyy)
                    .HasMaxLength(500)
                    .HasColumnName("HSQKCBYY")
                    .HasComment("核实情况超标原因");

                entity.Property(e => e.Hsr)
                    .HasMaxLength(500)
                    .HasColumnName("HSR")
                    .HasComment("核实人");

                entity.Property(e => e.Hssj)
                    .HasColumnType("date")
                    .HasColumnName("HSSJ")
                    .HasComment("核实时间");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("date")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jhzt)
                    .HasMaxLength(500)
                    .HasColumnName("JHZT")
                    .HasComment("JHZT");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(500)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rksj)
                    .HasColumnType("date")
                    .HasColumnName("RKSJ")
                    .HasComment("RKSJ");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Scjlsj)
                    .HasColumnType("date")
                    .HasColumnName("SCJLSJ")
                    .HasComment("生成记录时间");

                entity.Property(e => e.Sfhfzc)
                    .HasMaxLength(500)
                    .HasColumnName("SFHFZC")
                    .HasComment("是否恢复正常");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(500)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");

                entity.Property(e => e.Zdcb)
                    .HasMaxLength(500)
                    .HasColumnName("ZDCB")
                    .HasComment("重点超标");

                entity.Property(e => e.Zdndz)
                    .HasMaxLength(500)
                    .HasColumnName("ZDNDZ")
                    .HasComment("最大浓度值");
            });

            modelBuilder.Entity<WryzxjcFspfk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSPFK");

                entity.HasComment("污染源在线监测_废水排放口");

                entity.Property(e => e.Bzpazxs)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BZPAZXS")
                    .HasComment("标志牌安装形式");

                entity.Property(e => e.Gzcd)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("GZCD")
                    .HasComment("关注程度(1:重点,2:非重点,3:非污染源)");

                entity.Property(e => e.Jd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Lybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("LYBH")
                    .HasComment("流域编码");

                entity.Property(e => e.Pfkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKBH")
                    .HasComment("排放口编号");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Pfkmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKMC")
                    .HasComment("排放口名称");

                entity.Property(e => e.Pfkwz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PFKWZ")
                    .HasComment("排放口位置");

                entity.Property(e => e.Pfkxkzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PFKXKZBH")
                    .HasComment("排放口许可证编号");

                entity.Property(e => e.Pfqkbm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PFQKBM")
                    .HasComment("排放情况编码（1在用，2停用，3撤除）");

                entity.Property(e => e.Pfqxbm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("PFQXBM")
                    .HasComment("排放去向编码（1直排，2纳管，3回用、4、规上、5、规下、6、入海）");

                entity.Property(e => e.Scyxh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SCYXH")
                    .HasComment("数采仪序号");

                entity.Property(e => e.Sygnlbbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SYGNLBBM")
                    .HasComment("水域功能区类别编码");

                entity.Property(e => e.Wd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("污染源编码");
            });

            modelBuilder.Entity<WryzxjcFspfkyxqk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSPFKYXQK");

                entity.HasComment("污染源在线监测_废水排放口运行情况");

                entity.Property(e => e.Cbl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBL")
                    .HasComment("超标率");

                entity.Property(e => e.Cbs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBS")
                    .HasComment("超标数");

                entity.Property(e => e.DataType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasComment("类型（1:日 2:周3：月4：季5:年）暂定全部为日");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始日期");

                entity.Property(e => e.Lwl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LWL")
                    .HasComment("联网率");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("排放口编码");

                entity.Property(e => e.Ylxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YLXS")
                    .HasComment("应连小时");

                entity.Property(e => e.Yxl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXL")
                    .HasComment("有效率");

                entity.Property(e => e.Yxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXS")
                    .HasComment("有效数");

                entity.Property(e => e.Yzs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YZS")
                    .HasComment("因子数");
            });

            modelBuilder.Entity<WryzxjcFspkyxqkNsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSPKYXQK_NSJ");

                entity.HasComment("污染源在线监测_废水排口运行情况_年数据");

                entity.Property(e => e.Cbl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBL")
                    .HasComment("超标率");

                entity.Property(e => e.Cbs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBS")
                    .HasComment("超标数");

                entity.Property(e => e.DataType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasComment("类型（1:日 2:周3：月4：季5:年）暂定全部为日");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Lwl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LWL")
                    .HasComment("联网率");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Ydsjs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YDSJS")
                    .HasComment("应得数据");

                entity.Property(e => e.Ylxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YLXS")
                    .HasComment("应连小时");

                entity.Property(e => e.Yxl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXL")
                    .HasComment("有效率");

                entity.Property(e => e.Yxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXS")
                    .HasComment("有效数");

                entity.Property(e => e.Yzs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YZS")
                    .HasComment("因子数");
            });

            modelBuilder.Entity<WryzxjcFsrgj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSRGJ");

                entity.HasComment("废水日告警");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Gjid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GJID")
                    .HasComment("告警值ID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Ndbjsx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJSX")
                    .HasComment("浓度报警上限");

                entity.Property(e => e.Ndbjxx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJXX")
                    .HasComment("浓度报警下限");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFsrsj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSRSJ");

                entity.HasComment("污染源在线监测_废水日数据");

                entity.Property(e => e.Cbzt)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBZT")
                    .HasComment("超标状态（代码集：WRYZXJC_CBZT）具体内容对应公共代码集接口中DMJBH='WRYZXJC_CBZT'的值");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcz)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("JCZ")
                    .HasComment("监测值");

                entity.Property(e => e.Pkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PKBH")
                    .HasComment("排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）");

                entity.Property(e => e.Pkmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PKMC")
                    .HasComment("排口名称");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号（对应T_SJZX_WRYZXJC_QYXX的QYBH）");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Wrwpfl)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("WRWPFL")
                    .HasComment("污染物排放量");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号（对应表T_SJZX_WRYZXJC_JCYZ的YZBH）");
            });

            modelBuilder.Entity<WryzxjcFsxsgj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSXSGJ");

                entity.HasComment("废水小时告警");

                entity.Property(e => e.Cbbs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CBBS")
                    .HasComment("超标倍数");

                entity.Property(e => e.Cxcs)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("CXCS")
                    .HasComment("持续次数");

                entity.Property(e => e.Gjid)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("GJID")
                    .HasComment("告警ID");

                entity.Property(e => e.Gjz)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("GJZ")
                    .HasComment("告警值");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Ndbjsx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJSX")
                    .HasComment("浓度报警上限");

                entity.Property(e => e.Ndbjxx)
                    .HasColumnType("decimal(18, 8)")
                    .HasColumnName("NDBJXX")
                    .HasComment("浓度报警下限");

                entity.Property(e => e.Pfkbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("PFKBM")
                    .HasComment("排放口编码");

                entity.Property(e => e.Rq)
                    .HasColumnType("datetime")
                    .HasColumnName("RQ")
                    .HasComment("日期");

                entity.Property(e => e.Wrwbm)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("WRWBM")
                    .HasComment("污染物编码");
            });

            modelBuilder.Entity<WryzxjcFsxssj>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_FSXSSJ");

                entity.HasComment("污染源在线监测_废水小时数据");

                entity.Property(e => e.Cbzt)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBZT")
                    .HasComment("超标状态（代码集：WRYZXJC_CBZT）");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Jcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCSJ")
                    .HasComment("监测时间");

                entity.Property(e => e.Jcz)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("JCZ")
                    .HasComment("检测值");

                entity.Property(e => e.Pkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PKBH")
                    .HasComment("排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）");

                entity.Property(e => e.Pkmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PKMC")
                    .HasComment("排口名称");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号（对应T_SJZX_WRYZXJC_QYXX的QYBH）");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Wrwpfl)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("WRWPFL")
                    .HasComment("污染物排放量");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号");

                entity.Property(e => e.Yzmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZMC")
                    .HasComment("因子名称");
            });

            modelBuilder.Entity<WryzxjcJcyz>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_JCYZ");

                entity.HasComment("污染源在线监测_监测因子");

                entity.Property(e => e.Bz)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Dw)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DW")
                    .HasComment("单位");

                entity.Property(e => e.Gbbm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GBBM")
                    .HasComment("国标编码");

                entity.Property(e => e.Pxh)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PXH")
                    .HasComment("排序号");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Sfzsyz)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFZSYZ")
                    .IsFixedLength(true)
                    .HasComment("是否折算因子");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号");

                entity.Property(e => e.Yzmc)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZMC")
                    .HasComment("因子名称");
            });

            modelBuilder.Entity<WryzxjcPkyzglb>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_PKYZGLB");

                entity.HasComment("污染源在线监测_排口与因子关联表");

                entity.Property(e => e.Bz)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Bzz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("BZZ")
                    .HasComment("标准值");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Pfbz)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("PFBZ")
                    .HasComment("排放标准");

                entity.Property(e => e.Pkbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PKBH")
                    .HasComment("排口编号（对应表T_SJZX_WRYZXJC_PKXX的PKBH）");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Sxysf)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SXYSF")
                    .HasComment("上限运算符");

                entity.Property(e => e.Sxz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("SXZ")
                    .HasComment("上限值");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xxysf)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("XXYSF")
                    .HasComment("下限运算符");

                entity.Property(e => e.Xxz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("XXZ")
                    .HasComment("下限值");

                entity.Property(e => e.Yzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YZBH")
                    .HasComment("因子编号（对应表T_SJZX_WRYZXJC_JCYZ的YZBH）");
            });

            modelBuilder.Entity<WryzxjcQypfkyxqk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_QYPFKYXQK");

                entity.HasComment("污染源在线监测_区域排放口运行情况");

                entity.Property(e => e.Cbl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBL")
                    .HasComment("超标率");

                entity.Property(e => e.Cbs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CBS")
                    .HasComment("超标数");

                entity.Property(e => e.Jhsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHSJ")
                    .HasComment("交换时间");

                entity.Property(e => e.Jssj)
                    .HasColumnType("datetime")
                    .HasColumnName("JSSJ")
                    .HasComment("结束时间");

                entity.Property(e => e.Kssj)
                    .HasColumnType("datetime")
                    .HasColumnName("KSSJ")
                    .HasComment("开始时间");

                entity.Property(e => e.Lwl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LWL")
                    .HasComment("联网率");

                entity.Property(e => e.Sjlx)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("SJLX")
                    .HasComment("类型（1:日 2:周3：月4：季5:年）暂定全部为日");

                entity.Property(e => e.Wzl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("WZL")
                    .HasComment("完整率");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Ylxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YLXS")
                    .HasComment("应连小时");

                entity.Property(e => e.Yxl)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXL")
                    .HasComment("有效率");

                entity.Property(e => e.Yxlzds90)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXLZDS90")
                    .HasComment("超90%有效率站点数");

                entity.Property(e => e.Yxlzds99)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXLZDS99")
                    .HasComment("超99%有效率站点数");

                entity.Property(e => e.Yxs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YXS")
                    .HasComment("有效数");

                entity.Property(e => e.Yzs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("YZS")
                    .HasComment("因子数");

                entity.Property(e => e.Zdlx)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZDLX")
                    .HasComment("重点类型（1：重点，2：非重点，9：全部）");

                entity.Property(e => e.Zds)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ZDS")
                    .HasComment("站点数");
            });

            modelBuilder.Entity<WryzxjcQyxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("WRYZXJC_QYXX");

                entity.HasComment("污染源在线监测_企业信息");

                entity.Property(e => e.Bz)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Dzyx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DZYX")
                    .HasComment("电子邮箱");

                entity.Property(e => e.Fddbr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FDDBR")
                    .HasComment("法定代表人");

                entity.Property(e => e.Frsfz)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FRSFZ")
                    .HasComment("法人身份证");

                entity.Property(e => e.Hbfzr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("HBFZR")
                    .HasComment("环保负责人");

                entity.Property(e => e.Hbfzrdh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("HBFZRDH")
                    .HasComment("环保负责人电话");

                entity.Property(e => e.Hydm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("HYDM")
                    .HasComment("行业代码");

                entity.Property(e => e.Hymc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("HYMC")
                    .HasComment("行业名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Jgjb)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("JGJB")
                    .HasComment("监管级别（代码集：JGJB）具体内容对应公共代码集接口中DMJBH='JGJB'的值");

                entity.Property(e => e.Khyh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("KHYH")
                    .HasComment("开户银行");

                entity.Property(e => e.Lsgx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LSGX")
                    .HasComment("隶属关系（代码集：LSGX）具体内容对应公共代码集接口中DMJBH='LSGX'的值");

                entity.Property(e => e.Lxdh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LXDH")
                    .HasComment("联系电话");

                entity.Property(e => e.Lxr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("LXR")
                    .HasComment("联系人");

                entity.Property(e => e.Mnscys)
                    .HasColumnName("MNSCYS")
                    .HasComment("每年生产月数");

                entity.Property(e => e.Pwxkzbh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("PWXKZBH")
                    .HasComment("排污许可证编号");

                entity.Property(e => e.Pxh)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("PXH")
                    .HasComment("排序号");

                entity.Property(e => e.Qybh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYBH")
                    .HasComment("企业编号");

                entity.Property(e => e.Qydz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("QYDZ")
                    .HasComment("企业地址");

                entity.Property(e => e.Qyhbbb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYHBBB")
                    .HasComment("企业环保部门");

                entity.Property(e => e.Qyjc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYJC")
                    .HasComment("企业简称");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Qymj)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("QYMJ")
                    .HasComment("企业面积");

                entity.Property(e => e.Qywz)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("QYWZ")
                    .HasComment("企业网址");

                entity.Property(e => e.Sfdlqy)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFDLQY")
                    .IsFixedLength(true)
                    .HasComment("30万千瓦电力企业");

                entity.Property(e => e.Sfyx)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SFYX")
                    .IsFixedLength(true)
                    .HasComment("是否有效（0：无效；1或者空：有效）");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssjd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSJD")
                    .HasComment("所属街道");

                entity.Property(e => e.Ssly)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SSLY")
                    .HasComment("所属流域");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所属省份");

                entity.Property(e => e.Swdjh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("SWDJH")
                    .HasComment("税务登记号");

                entity.Property(e => e.Tcrq)
                    .HasColumnType("datetime")
                    .HasColumnName("TCRQ")
                    .HasComment("投产日期");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Wd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Wrylx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("WRYLX")
                    .HasComment("污染源类别（代码集：WRY_WRYLB）具体内容对应公共代码集接口中DMJBH='WRY_WRYLB'的值");

                entity.Property(e => e.Xgsj)
                    .HasColumnType("datetime")
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Yhzh)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YHZH")
                    .HasComment("银行账号");

                entity.Property(e => e.Yyzzzch)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("YYZZZCH")
                    .HasComment("营业执照注册号");

                entity.Property(e => e.Yzbm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("YZBM")
                    .HasComment("邮政编码");

                entity.Property(e => e.Zclx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ZCLX")
                    .HasComment("注册类型（代码集：ZCLX）具体内容对应公共代码集接口中DMJBH='ZCLX'的值");

                entity.Property(e => e.Zshbjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZSHBJG")
                    .HasComment("直属环保机构");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });

            modelBuilder.Entity<XzcfJbxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("XZCF_JBXX");

                entity.HasComment("行政处罚_基本信息");

                entity.Property(e => e.Bgdh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("BGDH")
                    .HasComment("办公电话");

                entity.Property(e => e.Cfyj)
                    .IsUnicode(false)
                    .HasColumnName("CFYJ")
                    .HasComment("处罚依据");

                entity.Property(e => e.Cfzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CFZL")
                    .HasComment("处罚种类（代码集：XZCF_CFZL）");

                entity.Property(e => e.Cfztssjb)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("CFZTSSJB")
                    .HasComment("处罚主体所属级别（代码集：XZCF_CFZTSSJB）");

                entity.Property(e => e.Dcjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("DCJG")
                    .HasComment("调查机构");

                entity.Property(e => e.Dsrmc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DSRMC")
                    .HasComment("当事人名称");

                entity.Property(e => e.Dsrxm)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DSRXM")
                    .HasComment("当事人姓名");

                entity.Property(e => e.Dsrxx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DSRXX")
                    .HasComment("当事人信息");

                entity.Property(e => e.Dsrxz)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("DSRXZ")
                    .HasComment("当事人性质");

                entity.Property(e => e.Dz)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("DZ")
                    .HasComment("地址");

                entity.Property(e => e.Fddbr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("FDDBR")
                    .HasComment("法定代表人");

                entity.Property(e => e.Fj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FJ")
                    .HasComment("附件");

                entity.Property(e => e.Fkse)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("FKSE")
                    .HasComment("罚款数额（万元）");

                entity.Property(e => e.Jaqk)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JAQK")
                    .HasComment("结案情况");

                entity.Property(e => e.Jdswh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JDSWH")
                    .HasComment("决定书文号");

                entity.Property(e => e.Jdxdrq)
                    .HasColumnType("datetime")
                    .HasColumnName("JDXDRQ")
                    .HasComment("决定下达日期");

                entity.Property(e => e.Lah)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LAH")
                    .HasComment("立案号");

                entity.Property(e => e.Larq)
                    .HasColumnType("datetime")
                    .HasColumnName("LARQ")
                    .HasComment("立案日期");

                entity.Property(e => e.Nd)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ND")
                    .HasComment("年度");

                entity.Property(e => e.Sfzh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SFZH")
                    .HasComment("身份证号");

                entity.Property(e => e.Sj)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SJ")
                    .HasComment("手机");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Tbdwlxdh)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TBDWLXDH")
                    .HasComment("填报单位联系电话");

                entity.Property(e => e.Tbdwlxr)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TBDWLXR")
                    .HasComment("填报单位联系人");

                entity.Property(e => e.Tbsj)
                    .HasColumnType("datetime")
                    .HasColumnName("TBSJ")
                    .HasComment("填报时间");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Wfajlx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WFAJLX")
                    .HasComment("违法案件类型");

                entity.Property(e => e.Xh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xzmlzl)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZMLZL")
                    .HasComment("行政命令种类");

                entity.Property(e => e.Yyzzzch)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YYZZZCH")
                    .HasComment("营业执照注册号");

                entity.Property(e => e.Zcjddxgc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZCJDDXGC")
                    .HasComment("作出决定的相关材料");

                entity.Property(e => e.Zywfxw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZYWFXW")
                    .HasComment("主要违法行为（代码集：XZCF_ZYWFXW）");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });

            modelBuilder.Entity<YdzfZszfblxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("YDZF_ZSZFBLXX");

                entity.HasComment("移动执法_掌上执法笔录信息表");

                entity.Property(e => e.Bm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BM")
                    .HasComment("部门(多个以分号隔开)");

                entity.Property(e => e.Bmid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BMID")
                    .HasComment("部门id(多个以分号隔开)");

                entity.Property(e => e.Bmzzwybm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("BMZZWYBM")
                    .HasComment("部门组织的唯一编码(多个以,号分割)");

                entity.Property(e => e.Bz)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("BZ")
                    .HasComment("备注(移动执法系统自用字段)");

                entity.Property(e => e.Cjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("CJSJ")
                    .HasComment("任务创建时间");

                entity.Property(e => e.Glwrybh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("GLWRYBH")
                    .HasComment("动态生成关联污染源编码(移动执法系统自用字段)");

                entity.Property(e => e.Glzfblbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("GLZFBLBH")
                    .HasComment("动态生成关联执法笔录编号(移动执法系统自用字段)");

                entity.Property(e => e.Jcdxlx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JCDXLX")
                    .HasComment("检查对象类型");

                entity.Property(e => e.Jcwcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JCWCSJ")
                    .HasComment("检查完成时间");

                entity.Property(e => e.Jhwcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("JHWCSJ")
                    .HasComment("计划完成时间");

                entity.Property(e => e.Json)
                    .IsUnicode(false)
                    .HasColumnName("JSON")
                    .HasComment("掌上执法推送的动态检查表单内容详情JSON格式");

                entity.Property(e => e.Lrrxm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LRRXM")
                    .HasComment("任务录入人姓名");

                entity.Property(e => e.Qyjd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYJD")
                    .HasComment("企业经度");

                entity.Property(e => e.Qymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYMC")
                    .HasComment("企业名称");

                entity.Property(e => e.Qywd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QYWD")
                    .HasComment("企业纬度");

                entity.Property(e => e.Rwdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWDM")
                    .HasComment("任务code");

                entity.Property(e => e.Rwid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWID")
                    .HasComment("任务ID，唯一标识");

                entity.Property(e => e.Rwlx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWLX")
                    .HasComment("任务类型");

                entity.Property(e => e.Rwlydm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWLYDM")
                    .HasComment("任务来源code");

                entity.Property(e => e.Rwlymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWLYMC")
                    .HasComment("任务来源名称");

                entity.Property(e => e.Rwzt)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("RWZT")
                    .HasComment("任务状态");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("企业统一社会信用代码");

                entity.Property(e => e.Uid)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("UID")
                    .HasComment("双随机任务UID");

                entity.Property(e => e.Xczfbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XCZFBH")
                    .HasComment("现场执法编号(移动执法系统自用字段)");

                entity.Property(e => e.Xzqh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XZQH")
                    .HasComment("行政区划");

                entity.Property(e => e.Zfry)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZFRY")
                    .HasComment("执法人员");

                entity.Property(e => e.Zfrylxdh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZFRYLXDH")
                    .HasComment("执法人员及联系电话(格式：张三#1234567890,李四#15102252910)");

                entity.Property(e => e.Zfzh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZFZH")
                    .HasComment("执法证号");

                entity.Property(e => e.Zn)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZN")
                    .HasComment("职能");
            });

            modelBuilder.Entity<YwsjHjxfajjbxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("YWSJ_HJXFAJJBXX");

                entity.HasComment("环境信访案件基本信息");

                entity.Property(e => e.Bjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("BJSJ")
                    .HasComment("办结时间");

                entity.Property(e => e.Bjyj)
                    .HasMaxLength(500)
                    .HasColumnName("BJYJ")
                    .HasComment("办结意见");

                entity.Property(e => e.Blbm)
                    .HasMaxLength(500)
                    .HasColumnName("BLBM")
                    .HasComment("办理部门");

                entity.Property(e => e.Blr)
                    .HasMaxLength(500)
                    .HasColumnName("BLR")
                    .HasComment("办理人");

                entity.Property(e => e.Blsm)
                    .HasMaxLength(500)
                    .HasColumnName("BLSM")
                    .HasComment("办理说明");

                entity.Property(e => e.Blzt)
                    .HasMaxLength(500)
                    .HasColumnName("BLZT")
                    .HasComment("办理状态");

                entity.Property(e => e.Bslyj)
                    .HasMaxLength(500)
                    .HasColumnName("BSLYJ")
                    .HasComment("不受理意见");

                entity.Property(e => e.Btsdx)
                    .HasMaxLength(500)
                    .HasColumnName("BTSDX")
                    .HasComment("被投诉对象");

                entity.Property(e => e.Dcqk)
                    .HasMaxLength(500)
                    .HasColumnName("DCQK")
                    .HasComment("调查情况");

                entity.Property(e => e.Dcsj)
                    .HasColumnType("datetime")
                    .HasColumnName("DCSJ")
                    .HasComment("调查时间");

                entity.Property(e => e.Hfnr)
                    .HasMaxLength(500)
                    .HasColumnName("HFNR")
                    .HasComment("回复内容");

                entity.Property(e => e.Hfsj)
                    .HasMaxLength(500)
                    .HasColumnName("HFSJ")
                    .HasComment("回复时间");

                entity.Property(e => e.Hymc)
                    .HasMaxLength(500)
                    .HasColumnName("HYMC")
                    .HasComment("行业名称");

                entity.Property(e => e.Jblx)
                    .HasMaxLength(500)
                    .HasColumnName("JBLX")
                    .HasComment("举报类型");

                entity.Property(e => e.Sjczbj)
                    .HasMaxLength(500)
                    .HasColumnName("SJCZBJ")
                    .HasComment("数据操作标记（I:新增、U:更新、D:删除）");

                entity.Property(e => e.Sjgl_Sjly)
                    .HasMaxLength(500)
                    .HasColumnName("SJGL_SJLY")
                    .HasComment("数据来源");

                entity.Property(e => e.Sjgxsj)
                    .HasColumnType("datetime")
                    .HasColumnName("SJGXSJ")
                    .HasComment("数据更新时间");

                entity.Property(e => e.Slbm)
                    .HasMaxLength(500)
                    .HasColumnName("SLBM")
                    .HasComment("受理部门");

                entity.Property(e => e.Slr)
                    .HasMaxLength(500)
                    .HasColumnName("SLR")
                    .HasComment("受理人");

                entity.Property(e => e.Slsj)
                    .HasMaxLength(500)
                    .HasColumnName("SLSJ")
                    .HasComment("受理时间");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(500)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(500)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Szdz)
                    .HasMaxLength(500)
                    .HasColumnName("SZDZ")
                    .HasComment("地址");

                entity.Property(e => e.Tsnr)
                    .HasMaxLength(500)
                    .HasColumnName("TSNR")
                    .HasComment("投诉内容");

                entity.Property(e => e.Tsr)
                    .HasMaxLength(500)
                    .HasColumnName("TSR")
                    .HasComment("投诉人");

                entity.Property(e => e.Tsrdh)
                    .HasMaxLength(500)
                    .HasColumnName("TSRDH")
                    .HasComment("投诉人电话");

                entity.Property(e => e.Tssj)
                    .HasColumnType("datetime")
                    .HasColumnName("TSSJ")
                    .HasComment("投诉时间");

                entity.Property(e => e.Tszt)
                    .HasMaxLength(500)
                    .HasColumnName("TSZT")
                    .HasComment("投诉状态");

                entity.Property(e => e.Wrlx)
                    .HasMaxLength(500)
                    .HasColumnName("WRLX")
                    .HasComment("污染类型");

                entity.Property(e => e.Wrlxzl)
                    .HasMaxLength(500)
                    .HasColumnName("WRLXZL")
                    .HasComment("污染类型名称");

                entity.Property(e => e.Xfly)
                    .HasMaxLength(500)
                    .HasColumnName("XFLY")
                    .HasComment("信访来源");

                entity.Property(e => e.Zhbjsj)
                    .HasColumnType("datetime")
                    .HasColumnName("ZHBJSJ")
                    .HasComment("最后办结时间");
            });

            modelBuilder.Entity<YwsjXmspjbxx>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("YWSJ_XMSPJBXX");

                entity.HasComment("项目审批基本信息");

                entity.Property(e => e.Cjsj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("CJSJ")
                    .HasComment("创建时间");

                entity.Property(e => e.Frdb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("FRDB")
                    .HasComment("法人代表");

                entity.Property(e => e.Hbztz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("HBZTZ")
                    .HasComment("环保总投资（万元）");

                entity.Property(e => e.Hjyxpjhylb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HJYXPJHYLB")
                    .HasComment("环境影响评价行业类别（代码集：XMSP_HJYXPJHYLB）");

                entity.Property(e => e.Hpdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HPDW")
                    .HasComment("环评单位");

                entity.Property(e => e.Hppfwh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HPPFWH")
                    .HasComment("环评批复文号");

                entity.Property(e => e.Hpspjg)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HPSPJG")
                    .HasComment("环评审批机关");

                entity.Property(e => e.Hpwjlb)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HPWJLB")
                    .HasComment("环评文件类别（代码集：XMSP_HPWJLB）");

                entity.Property(e => e.Hydm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYDM")
                    .HasComment("行业代码");

                entity.Property(e => e.Hymc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("HYMC")
                    .HasComment("行业名称");

                entity.Property(e => e.Jd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JD")
                    .HasComment("经度");

                entity.Property(e => e.Jsdd)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("JSDD")
                    .HasComment("建设地点");

                entity.Property(e => e.Jsdw)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSDW")
                    .HasComment("建设单位");

                entity.Property(e => e.Jsdwdz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSDWDZ")
                    .HasComment("建设单位地址");

                entity.Property(e => e.Jsnrjgm)
                    .IsUnicode(false)
                    .HasColumnName("JSNRJGM")
                    .HasComment("建设内容及规模");

                entity.Property(e => e.Jsxz)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JSXZ")
                    .HasComment("建设性质（代码集：JSXZ）");

                entity.Property(e => e.Jzmj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("JZMJ")
                    .HasComment("建筑面积（平方米）");

                entity.Property(e => e.Lxr)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LXR")
                    .HasComment("联系人");

                entity.Property(e => e.Lxrdh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("LXRDH")
                    .HasComment("联系人电话");

                entity.Property(e => e.Pwxkzbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("PWXKZBH")
                    .HasComment("排污许可证编号");

                entity.Property(e => e.Slrq)
                    .HasColumnType("datetime")
                    .HasColumnName("SLRQ")
                    .HasComment("受理日期");

                entity.Property(e => e.Sprq)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SPRQ")
                    .HasComment("审批日期");

                entity.Property(e => e.Spy)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SPY")
                    .HasComment("审批员");

                entity.Property(e => e.Ssds)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SSDS")
                    .HasComment("所属地市");

                entity.Property(e => e.Ssjd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SSJD")
                    .HasComment("所属街道");

                entity.Property(e => e.Ssqx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SSQX")
                    .HasComment("所属区县");

                entity.Property(e => e.Sssf)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SSSF")
                    .HasComment("所在省");

                entity.Property(e => e.Swdjh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("SWDJH")
                    .HasComment("税务登记号");

                entity.Property(e => e.Tyshxydm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TYSHXYDM")
                    .HasComment("统一社会信用代码");

                entity.Property(e => e.Wd)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WD")
                    .HasComment("纬度");

                entity.Property(e => e.Wrybm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("WRYBM")
                    .HasComment("污染源编码");

                entity.Property(e => e.Xgsj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XGSJ")
                    .HasComment("修改时间");

                entity.Property(e => e.Xh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XH")
                    .HasComment("序号");

                entity.Property(e => e.Xmbh)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XMBH")
                    .HasComment("项目编号");

                entity.Property(e => e.Xmlx)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XMLX")
                    .HasComment("项目类型（代码集：XMSP_XMLX）");

                entity.Property(e => e.Xmmc)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("XMMC")
                    .HasComment("项目名称");

                entity.Property(e => e.Xmztz)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("XMZTZ")
                    .HasComment("项目总投资（万元）");

                entity.Property(e => e.Yyzzzch)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("YYZZZCH")
                    .HasComment("营业执照注册号");

                entity.Property(e => e.Zdmj)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZDMJ")
                    .HasComment("占地面积（平方米）");

                entity.Property(e => e.Zzjgdm)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("ZZJGDM")
                    .HasComment("组织机构代码");
            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
