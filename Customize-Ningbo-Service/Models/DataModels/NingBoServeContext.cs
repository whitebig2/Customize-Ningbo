using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;

#nullable disable

namespace Customize_Ningbo_Service.Models.DataModels
{
    public partial class NingBoServeContext : DbContext
    {
        public NingBoServeContext()
        {
        }

        public NingBoServeContext(DbContextOptions<NingBoServeContext> options)
            : base(options)
        {
        }

        #region 部分通用结构
        /// <summary>
        /// 通用文件上传类
        /// </summary>
        public virtual DbSet<UploadFiles> UploadFiles { get; set; }
        #endregion

        #region 基础信息部分
        /// <summary>
        /// 专项行动分类计划
        /// </summary>
        public virtual DbSet<ActionClassPlan> ActionClassPlans { get; set; }
        /// <summary>
        /// 专项分组基础信息
        /// </summary>
        public virtual DbSet<ActionGroup> ActionGroups { get; set; }
        /// <summary>
        /// 专项行动分组组别信息
        /// </summary>
        public virtual DbSet<ActionGroupTeam> ActionGroupTeams { get; set; }
        /// <summary>
        /// 处室信息
        /// </summary>
        public virtual DbSet<Office> Offices { get; set; }
        /// <summary>
        /// 专项分组处室详情
        /// </summary>
        public virtual DbSet<OfficeTeam> OfficeTeams { get; set; }
        /// <summary>
        /// 专项行动带队领导
        /// </summary>
        public virtual DbSet<TeamLeader> TeamLeaders { get; set; }
        /// <summary>
        /// 用户基础信息
        /// </summary>
        public virtual DbSet<User> Users { get; set; }
        /// <summary>
        /// 用户目标信息
        /// </summary>
        public virtual DbSet<UserScore> UserScores { get; set; }
        /// <summary>
        /// 部门基础信息
        /// </summary>
        public virtual DbSet<Department> Departments { get; set; }
        #endregion

        #region 绩效打分模块 2022-02-19
        /// <summary>
        /// 专项行动
        /// </summary>
        public virtual DbSet<SpecialAction> SpecialActions { get; set; }

        /// <summary>
        /// 专项行动打分
        /// </summary>
        public virtual DbSet<ActionScore> ActionScores { get; set; }

        /// <summary>
        /// 赋分记录（附加分）
        /// </summary>
        public virtual DbSet<AdditionalScore> AdditionalScores { get; set; }

        /// <summary>
        /// 赋分子表记录（记录赋分副办打分信息）
        /// </summary>
        public virtual DbSet<AdditionalScoreSub> AdditionalScoreSubs { get; set; }
        /// <summary>
        /// 专项行动下级问题（目前只有环境问题）
        /// </summary>
        public virtual DbSet<ActionProblem> ActionProblems { get; set; }

        /// <summary>
        /// 问题打分
        /// </summary>
        public virtual DbSet<ProblemScore> ProblemScores { get; set; }
        /// <summary>
        /// 专项行动带队领导
        /// </summary>
        public virtual DbSet<ActionLeaders> ActionLeaderss { get; set; }
        #endregion

        #region 区县基础信息部分
        /// <summary>
        /// 区域基础信息
        /// </summary>
        public virtual DbSet<AreaInfo> AreaInfos { get; set; }

        /// <summary>
        /// 执法力度信息
        /// </summary>
        public virtual DbSet<LawEnforcement> LawEnforcements { get; set; }

        /// <summary>
        /// 区域编写记录信息（修改日志）
        /// </summary>
        public virtual DbSet<AreaChangeLog> AreaChangeLogs { get; set; }

        /// <summary>
        /// 环境行政处罚信息（五类案件统计）
        /// </summary>
        public virtual DbSet<MilieuPunish> MilieuPunishes { get; set; }

        /// <summary>
        /// 正面清单及培育企业服务值记录
        /// </summary>
        public virtual DbSet<PositiveList> PositiveLists { get; set; }
        /// <summary>
        /// 满意度统计
        /// </summary>
        public virtual DbSet<Satisfaction> Satisfactions { get; set; }

        /// <summary>
        /// 执法规范化评估值
        /// </summary>
        public virtual DbSet<Evaluate> Evaluates { get; set; }
        /// <summary>
        /// 加减分
        /// </summary>
        public virtual DbSet<PlusminusGrade> PlusminusGrades { get; set; }

        /// <summary>
        /// 环境信访评估值
        /// </summary>
        public virtual DbSet<Petition> Petitions { get; set; }
        /// <summary>
        /// 曝光或挂牌督办问题数
        /// </summary>
        public virtual DbSet<TheExposure> TheExposures { get; set; }

        /// <summary>
        /// 案件录入情况及问题发现率
        /// </summary>
        public virtual DbSet<CaseEntry> CaseEntries { get; set; }
        /// <summary>
        /// 环境安全评估
        /// </summary>
        public virtual DbSet<EnvSafety> EnvSafetys { get; set; }
        /// <summary>
        /// 自动监控查处数
        /// </summary>
        public virtual DbSet<AutoMonNum> AutoMonNums { get; set; }

        /// <summary>
        /// 专项行动发现问题总汇
        /// </summary>
        public virtual DbSet<SpecialProblem> SpecialProblems { get; set; }
        #endregion

        #region 行政执法履职量化评估规则
        public virtual DbSet<EvaluationColumn> EvaluationColumns { get; set; }
        public virtual DbSet<EvaluationRules> EvaluationRuless { get; set; }
        #endregion

        #region 移交案件流程 20220621
        /// <summary>
        /// 移交案件
        /// </summary>
        public virtual DbSet<TransferCase> TransferCases { get; set; }
        /// <summary>
        /// 区县反馈
        /// </summary>
        public virtual DbSet<TransferFeedback> TransferFeedbacks { get; set; }
        /// <summary>
        /// 审核记录
        /// </summary>
        public virtual DbSet<TransferAudit> TransferAudits { get; set; }
        /// <summary>
        /// 专项行动库
        /// </summary>
        public virtual DbSet<SpecialLibrary> SpecialLibrarys { get; set; }
        #endregion

        #region 执法平台信息
        /// <summary>
        /// 执法平台信息
        /// </summary>
        public virtual DbSet<SupervisionPlatInfo> SupervisionPlatInfos { get; set; }
        /// <summary>
        /// 局信息
        /// </summary>
        public virtual DbSet<BureauInfo> BureauInfos { get; set; }

        #endregion

        /// <summary>
        /// 获取数据库配置
        /// </summary>
        /// <param name="optionsBuilder"></param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connstr = Startup.Configuration.GetConnectionString("NingBoServeContext");
                optionsBuilder.UseSqlServer(connstr);
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");
            #region 通用文件表
            modelBuilder.Entity<UploadFiles>(entity =>
            {
                entity.ToTable("uploadFiles");

                entity.HasComment("上传文件表（多级关联）");

                entity.Property(e => e.UploadFilesId)
                    .ValueGeneratedNever()
                    .HasColumnName("uploadFiles_id")
                    .HasComment("编号");
                entity.Property(e => e.UploadFilesSuperiorId)
                    .ValueGeneratedNever()
                    .HasColumnName("uploadFiles_superiorId")
                    .HasComment("上一级主键id（预留）");
                entity.Property(e => e.UploadFilesSuperiorType)
                    .HasColumnType("int")
                    .HasColumnName("uploadFiles_superiorType")
                    .HasComment("上级类别（预留）");
                entity.Property(e => e.UploadFilesAssociateId)
                    .ValueGeneratedNever()
                    .HasColumnName("uploadFiles_associateId")
                    .HasComment("关联id");
                entity.Property(e => e.UploadFilesAssociateType)
                    .HasColumnType("int")
                    .HasColumnName("uploadFiles_associateType")
                    .HasComment("关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)");
                entity.Property(e => e.UploadFilesUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("uploadFiles_updateTime")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("最后修改时间");
                entity.Property(e => e.UploadFilesCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("uploadFiles_createTime")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("创建时间");
                entity.Property(e => e.UploadFilesName)
                .HasMaxLength(500)
                    .HasColumnName("uploadFiles_name")
                    .HasComment("文件名");
                entity.Property(e => e.UploadFilesPath)
                .HasMaxLength(500)
                .HasColumnName("uploadFiles_path")
                .HasComment("路径");
                entity.Property(e => e.UploadFilesUploadTime)
                    .HasColumnType("datetime")
                    .HasColumnName("uploadFiles_uploadTime")
                    .HasComment("上传时间");
                entity.Property(e => e.UploadFilesFileType)
                    .HasMaxLength(50)
                    .HasColumnName("uploadFiles_fileType")
                    .HasComment("上传文件类型（预留，文件是否需要记录所属类型）");
                entity.Property(e => e.UploadFilesUploader)
                    .HasMaxLength(50)
                    .HasColumnName("uploadFiles_uploader")
                    .HasComment("上传人员（预留，文件是否需要记录上传人员）");
                entity.Property(e => e.UploadFilesCategory)
                    .HasMaxLength(50)
                    .HasColumnName("uploadFiles_category")
                    .HasComment("文件类别（预留，文件是否需要分类）");
                entity.Property(e => e.UploadFilesArchive)
                    .HasColumnType("int")
                    .HasColumnName("uploadFiles_archive")
                    .HasComment("是否归档（默认为0，1为已归档）");
                entity.Property(e => e.UploadFilesSize)
                    .HasColumnType("int")
                    .HasColumnName("uploadFiles_size")
                    .HasComment("文件大小");
                
            });
            #endregion

            #region 基础信息部分
            #region 专项行动分类计划详情
            modelBuilder.Entity<ActionClassPlan>(entity =>
            {
                entity.ToTable("actionClassPlan");

                entity.Property(e => e.ActionClassPlanId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionClassPlan_id")
                    .HasComment("专项行动计划id");

                entity.Property(e => e.ActionClassPlanCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionClassPlan_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.ActionClassPlanName)
                    .HasMaxLength(500)
                    .HasColumnName("actionClassPlan_name")
                    .HasComment("计划名称");

                entity.Property(e => e.ActionClassPlanType)
                    .HasColumnName("actionClassPlan_type")
                    .HasComment("1-12:对应月份13其他14日常交办");

                entity.Property(e => e.ActionClassPlanUser)
                    .HasColumnName("actionClassPlan_user")
                    .HasComment("负责人id");

                entity.Property(e => e.ActionClassPlanYear)
                    .HasColumnName("actionClassPlan_year")
                    .HasComment("年份");
            });
            #endregion

            #region 专项分组基础信息
            modelBuilder.Entity<ActionGroup>(entity =>
            {
                entity.ToTable("actionGroup");

                entity.Property(e => e.ActionGroupId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionGroup_id")
                    .HasComment("专项行动分组id");

                entity.Property(e => e.ActionGroupRequirement)
                    .HasColumnName("actionGroup_requirement")
                    .HasComment("基本要求");

                entity.Property(e => e.ActionGroupYear)
                    .HasColumnName("actionGroup_year")
                    .HasComment("年份");
            });
            #endregion

            #region 专项分组组别信息
            modelBuilder.Entity<ActionGroupTeam>(entity =>
            {
                entity.ToTable("actionGroupTeam");

                entity.Property(e => e.ActionGroupTeamId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionGroupTeam_id")
                    .HasComment("组别id");

                entity.Property(e => e.ActionGroupTeamCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionGroupTeam_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.ActionGroupTeamGroup)
                    .HasColumnName("actionGroupTeam_group")
                    .HasComment("分组id");

                entity.Property(e => e.ActionGroupTeamName)
                    .HasMaxLength(50)
                    .HasColumnName("actionGroupTeam_name")
                    .HasComment("组别名称");
                entity.Property(e => e.ActionGroupTeamSort)
             .HasColumnType("int")
             .HasColumnName("actionGroupTeam_sort")
             .HasComment("分组排序字段");
            });
            #endregion

            #region 处室基本信息
            modelBuilder.Entity<Office>(entity =>
            {
                entity.ToTable("office");

                entity.Property(e => e.OfficeId)
                    .ValueGeneratedNever()
                    .HasColumnName("office_id")
                    .HasComment("处室id");

                entity.Property(e => e.OfficeCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("office_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.OfficeDepart)
                    .HasColumnName("office_depart")
                    .HasComment("所属部门");

                entity.Property(e => e.OfficeLeader)
                    .HasColumnName("office_leader")
                    .HasComment("负责人");

                entity.Property(e => e.OfficeName)
                    .HasMaxLength(50)
                    .HasColumnName("office_name")
                    .HasComment("处室名称");
            });
            #endregion

            #region 专项分组分组处室详情
            modelBuilder.Entity<OfficeTeam>(entity =>
            {
                entity.ToTable("officeTeam");

                entity.Property(e => e.OfficeTeamId)
                    .ValueGeneratedNever()
                    .HasColumnName("officeTeam_id")
                    .HasComment("处室和组别关联表id");

                entity.Property(e => e.OfficeTeamClassicCaseNum)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("officeTeam_classicCaseNum")
                    .HasComment("典型案例分值");

                entity.Property(e => e.OfficeTeamClassicCaseQuantity)
                    .HasColumnName("officeTeam_classicCaseQuantity")
                    .HasComment("典型案例个数");

                entity.Property(e => e.OfficeTeamCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("officeTeam_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.OfficeTeamDirectCaseQuantity)
                    .HasColumnName("officeTeam_directCaseQuantity")
                    .HasComment("直查案件个数");

                entity.Property(e => e.OfficeTeamOffice)
                    .HasColumnName("officeTeam_office")
                    .HasComment("处室id");

                entity.Property(e => e.OfficeTeamSpecialNum)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("officeTeam_specialNum")
                    .HasComment("专项目标分");

                entity.Property(e => e.OfficeTeamTeam)
                    .HasColumnName("officeTeam_team")
                    .HasComment("关联组别id");

                entity.Property(e => e.OfficeTeamYear)
                    .HasColumnName("officeTeam_year")
                    .HasComment("年份");
            });

            modelBuilder.Entity<TeamLeader>(entity =>
            {
                entity.ToTable("teamLeader");

                entity.Property(e => e.TeamLeaderId)
                    .ValueGeneratedNever()
                    .HasColumnName("teamLeader_id")
                    .HasComment("队领导id");

                entity.Property(e => e.TeamLeaderUser)
                    .HasColumnName("teamLeader_user")
                    .HasComment("用户id");

                entity.Property(e => e.TeamLearderTeam)
                    .HasColumnName("teamLearder_team")
                    .HasComment("组别id");
            });
            #endregion

            #region 用户信息表
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("user");

                entity.Property(e => e.UserId)
                    .ValueGeneratedNever()
                    .HasColumnName("user_id")
                    .HasComment("人员id");

                entity.Property(e => e.UserCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("user_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.UserDepart)
                    .HasColumnName("user_depart")
                    .HasComment("部门");

                entity.Property(e => e.UserJob)
                    .HasMaxLength(50)
                    .HasColumnName("user_job")
                    .HasComment("职务");

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .HasColumnName("user_name")
                    .HasComment("人员姓名");

                entity.Property(e => e.UserOffice)
                    .HasColumnName("user_office")
                    .HasComment("处室");

                entity.Property(e => e.UserTel)
                    .HasMaxLength(50)
                    .HasColumnName("user_tel")
                    .HasComment("联系方式");

                entity.Property(e => e.UserUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("user_updateTime")
                    .HasComment("修改时间");
            });
            #endregion

            #region 用户目标分信息
            modelBuilder.Entity<UserScore>(entity =>
            {
                entity.ToTable("userScore");

                entity.Property(e => e.UserScoreId)
                    .ValueGeneratedNever()
                    .HasColumnName("userScore_id")
                    .HasComment("个人目标分id");

                entity.Property(e => e.UserScoreCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("userScore_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.UserScoreNumber)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("userScore_number")
                    .HasComment("个人目标分");

                entity.Property(e => e.UserScoreUser)
                    .HasColumnName("userScore_user")
                    .HasComment("用户id");

                entity.Property(e => e.UserScoreYear)
                    .HasColumnName("userScore_year")
                    .HasComment("年份");
            });
            #endregion

            #region 部门信息
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("department");

                entity.HasComment("部门信息(目前只存在最基础信息)");

                entity.Property(e => e.DepartmentId)
                    .ValueGeneratedNever()
                    .HasColumnName("department_id")
                    .HasComment("部门id");

                entity.Property(e => e.DepartmentCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("department_createTime")
                    .HasComment("创建时间");

                entity.Property(e => e.DepartmentName)
                    .HasMaxLength(50)
                    .HasColumnName("department_name")
                    .HasComment("部门名称");
            });
            #endregion
            #endregion

            #region 绩效打分部分

            #region 专项行动记录
            modelBuilder.Entity<SpecialAction>(entity =>
            {
                entity.ToTable("specialAction");

                entity.HasComment("专项行动记录信息表");

                entity.Property(e => e.SpecialActionId)
                    .ValueGeneratedNever()
                    .HasColumnName("specialAction_id")
                    .HasComment("专项行动记录id");
                entity.Property(e => e.SpecialActionActionClassPlanid)
                    .ValueGeneratedNever()
                    .HasColumnName("specialAction_actionClassPlanid")
                    .HasComment("专项行动关联计划id");
                entity.Property(e => e.SpecialActionStartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialAction_startTime")
                    .HasComment("专项行动开始时间");
                entity.Property(e => e.SpecialActionEndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialAction_endTime")
                    .HasComment("专项行动结束时间");
                entity.Property(e => e.SpecialActionOfficeId)
                    .HasColumnName("specialAction_officeId")
                    .HasComment("专项行动关联处室id");
                entity.Property(e => e.SpecialActionBasicRequire)
                    .HasMaxLength(4000)
                    .HasColumnName("specialAction_basicRequire")
                    .HasComment("专项行动基本要求");
                entity.Property(e => e.SpecialActionCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialAction_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.SpecialActionUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialAction_updateTime")
                    .HasComment("修改时间");
                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.SpecialActionOfficeOldName)
                    .HasMaxLength(50)
                    .HasColumnName("specialAction_officeOldName")
                    .HasComment("任务创建时处室名称");
                entity.Property(e => e.SpecialActionOfficeLeaderName)
                    .HasMaxLength(50)
                    .HasColumnName("specialAction_officeLeaderName")
                    .HasComment("处室责任人名称");
                entity.Property(e => e.SpecialActionOfficeLeaderId)
                    .HasMaxLength(50)
                    .HasColumnName("specialAction_officeLeaderId")
                    .HasComment("处室责任人名称");

            });
            modelBuilder.Entity<ActionLeaders>(entity =>
            {
                entity.ToTable("actionLeaders");

                entity.Property(e => e.ActionLeadersId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionLeaders_id")
                    .HasComment("行动带队领导id");

                entity.Property(e => e.ActionLeadersUserId)
                    .HasColumnName("actionLeaders_userId")
                    .HasComment("关联用户id");

                entity.Property(e => e.ActionLeadersActionId)
                    .HasColumnName("actionLeaders_actionId")
                    .HasComment("关联行动id");
                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.ActionLeadersUserOldName)
                    .HasMaxLength(50)
                    .HasColumnName("actionLeaders_userOldName")
                    .HasComment("任务创建时关联带队领导姓名");
            });
            #endregion

            #region 专项行动打分
            modelBuilder.Entity<ActionScore>(entity =>
            {
                entity.ToTable("actionScore");

                entity.HasComment("专项行动打分");

                entity.Property(e => e.ActionScoreId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionScore_id")
                    .HasComment("打分记录id");
                entity.Property(e => e.ActionScoreTarget)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("actionScore_target")
                    .HasComment("专项行动绩效要求（目标分）");
                entity.Property(e => e.ActionScoreReality)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("actionScore_reality")
                    .HasComment("专项行动绩效分（实际分）");
                entity.Property(e => e.ActionScoreActionGroupTeamId)
                    .HasColumnName("actionScore_actionGroupTeamId")
                    .HasComment("专项行动关联行动分组id");
                entity.Property(e => e.ActionScoreActionId)
                    .HasColumnName("actionScore_actionId")
                    .HasComment(" 专项行动关联id");
                entity.Property(e => e.ActionScoreCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionScore_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.ActionScoreUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionScore_updateTime")
                    .HasComment("修改时间");
                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.ActionScoreActionGroupTeamName)
                    .HasMaxLength(50)
                    .HasColumnName("actionScore_actionGroupTeamName")
                    .HasComment("打分时任务分组名称");
            });
            #endregion

            #region 赋分记录（附加分）
            modelBuilder.Entity<AdditionalScore>(entity =>
            {
                entity.ToTable("additionalScore");

                entity.HasComment("赋分记录（附加分）信息");

                entity.Property(e => e.AdditionalScoreId)
                    .ValueGeneratedNever()
                    .HasColumnName("additionalScore_id")
                    .HasComment("赋分记录id");
                entity.Property(e => e.AdditionalScoreType)
                    .HasColumnType("int")
                    .HasColumnName("additionalScore_type")
                    .HasComment("赋分类型（1:特别赋分3: 典型案例,4直查案件）必传");
                entity.Property(e => e.AdditionalScoreSubType)
                    .HasColumnType("int")
                    .HasColumnName("additionalScore_subType")
                    .HasComment("赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）");
                entity.Property(e => e.AdditionalScoreOfficeId)
                    .HasColumnName("additionalScore_officeId")
                    .HasComment("关联处室id");
                entity.Property(e => e.AdditionalScoreUserId)
                    .HasColumnName("AdditionalScore_userId")
                    .HasComment("关联用户id");
                entity.Property(e => e.AdditionalScoreDirections)
                .HasMaxLength(4000)
                    .HasColumnName("additionalScore_directions")
                    .HasComment("加分事由（加分说明）");
                entity.Property(e => e.AdditionalScoreScore)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("additionalScore_score")
                    .HasComment("赋分值");
                entity.Property(e => e.AdditionalScoreStartTime)
                  .HasColumnType("datetime")
                    .HasColumnName("additionalScore_startTime")
                    .HasComment(" 开始时间");
                entity.Property(e => e.AdditionalScoreEndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("AdditionalScore_endTime")
                    .HasComment("结束时间");
                entity.Property(e => e.AdditionalScoreCreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("additionalScore_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.AdditionalScoreUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("additionalScore_updateTime")
                    .HasComment("修改时间");
                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.AdditionalScoreUserOldName)
                    .HasMaxLength(50)
                    .HasColumnName("additionalScore_userOldName")
                    .HasComment("任务创建时，用户姓名");
                entity.Property(e => e.AdditionalScoreOfficeOldName)
                    .HasMaxLength(50)
                    .HasColumnName("additionalScore_officeOldName")
                    .HasComment("任务创建时，处室名称");
                //------2022.03.03新增需要，发文时间，所有时间匹配，统计都用该字段
                entity.Property(e => e.AdditionalScoreSendTime)
                    .HasColumnType("datetime")
                    .HasColumnName("additionalScore_sendTime")
                    .HasComment("发文时间");
            });
            #endregion

            #region 赋分子表新增（赋分副办记录）
            modelBuilder.Entity<AdditionalScoreSub>(entity =>
            {
                entity.ToTable("additionalScoreSub");

                entity.HasComment("赋分记录子表信息（用于记录赋分的副办信息）");

                entity.Property(e => e.AdditionalScoreSubId)
                    .ValueGeneratedNever()
                    .HasColumnName("additionalScoreSub_id")
                    .HasComment("赋分子表记录id");
                entity.Property(e => e.AdditionalScoreSubMainType)
                    .HasColumnType("int")
                    .HasColumnName("additionalScoreSub_mainType")
                    .HasComment("赋分类型（1:特别赋分3: 典型案例4: 直查案件）");
                entity.Property(e => e.AdditionalScoreSubMainId)
                    .HasColumnName("additionalScoreSub_mainId")
                    .HasComment("赋分记录id");
                entity.Property(e => e.AdditionalScoreSubUserType)
                    .HasColumnType("int")
                    .HasColumnName("additionalScoreSub_userType")
                    .HasComment("对应打分用户类型（0:主办人1: 副办人）");
                entity.Property(e => e.AdditionalScoreSubUserId)
                    .HasColumnName("additionalScoreSub_userId")
                    .HasComment("关联用户id");
                entity.Property(e => e.AdditionalScoreSubUserName)
                    .HasMaxLength(50)
                    .HasColumnName("additionalScoreSub_userName")
                    .HasComment(" 任务创建时，用户名称");
                entity.Property(e => e.AdditionalScoreSubReal)
                    .HasColumnType("decimal(18,6)")
                    .HasColumnName("additionalScoreSub_real")
                    .HasComment("问题实际得分");
                entity.Property(e => e.AdditionalScoreSubCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("additionalScoreSub_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.AdditionalScoreSubUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("additionalScoreSub_updateTime")
                    .HasComment("修改时间");
                entity.Property(e => e.AdditionalScoreSubOfficeId)
                    .HasColumnName("additionalScoreSub_officeId")
                    .HasComment("赋分人员对应处室id");
                entity.Property(e => e.AdditionalScoreSubOfficeName)
                    .HasMaxLength(100)
                    .HasColumnName("additionalScoreSub_officeName")
                    .HasComment(" 任务创建时，赋分人员对应处室名称");
            });
            #endregion

            #region 专项行动下级问题（目前只有环境问题）
            modelBuilder.Entity<ActionProblem>(entity =>
            {
                entity.ToTable("ActionProblem");

                entity.HasComment("专项行动下级问题（目前只有环境问题）");

                entity.Property(e => e.ActionProblemId)
                    .ValueGeneratedNever()
                    .HasColumnName("actionProblem_id")
                    .HasComment("专项行动问题记录id");
                entity.Property(e => e.ActionProblemType)
                    .HasColumnType("int")
                    .HasColumnName("actionProblem_type")
                    .HasComment("专项行动对应问题类型（2:环境问题）");
                entity.Property(e => e.ActionProblemActionGroupTeamId)
                    .HasColumnName("actionProblem_actionGroupTeamId")
                    .HasComment("专项行动分组id");
                entity.Property(e => e.ActionProblemCheckTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionProblem_checkTime")
                    .HasComment("检查时间（时间）");
                entity.Property(e => e.ActionProblemArea)
                    .HasMaxLength(60)
                    .HasColumnName("actionProblem_area")
                    .HasComment(" 区域（目前字符串，前端输入）");
                entity.Property(e => e.ActionProblemCheckEnterprise)
                    .HasMaxLength(150)
                    .HasColumnName("actionProblem_checkEnterprise")
                    .HasComment("检查企业");
                entity.Property(e => e.ActionProblemSuggestion)
                    .HasColumnType("int")
                    .HasColumnName("actionProblem_suggestion")
                    .HasComment("拟处理意见(0:建议立案、1:立行立改)");
                entity.Property(e => e.ActionProblemDescribe)
                    .HasMaxLength(4000)
                    .HasColumnName("actionProblem_describe")
                    .HasComment("问题描述");
                entity.Property(e => e.ActionProblemCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionProblem_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.ActionProblemUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionProblem_updateTime")
                    .HasComment("修改时间");
                entity.Property(e => e.ActionProblemSpecialActionId)
                    .HasColumnName("actionProblem_specialActionId")
                    .HasComment("专项行动id");
                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.ActionProblemActionGroupTeamName)
                    .HasMaxLength(50)
                    .HasColumnName("actionProblem_actionGroupTeamName")
                    .HasComment("任务创建时，关联组别名称");
                //-----20220322 新增需要，日期调整为开始结束时间
                entity.Property(e => e.ActionProblemStartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionProblem_startTime")
                    .HasComment("开始时间");
                entity.Property(e => e.ActionProblemEndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("actionProblem_endTime")
                    .HasComment("结束时间");
            });
            #endregion

            #region 问题打分
            modelBuilder.Entity<ProblemScore>(entity =>
            {
                entity.ToTable("problemScore");

                entity.HasComment("赋分记录（附加分）信息");

                entity.Property(e => e.ProblemScoreId)
                    .ValueGeneratedNever()
                    .HasColumnName("problemScore_id")
                    .HasComment("问题打分记录id");
                entity.Property(e => e.ProblemScoreUserType)
                    .HasColumnType("int")
                    .HasColumnName("problemScore_userType")
                    .HasComment("对应打分用户类型（0:主办人1:副办人） 必传");
                entity.Property(e => e.ProblemScoreUserId)
                    .HasColumnName("problemScore_userId")
                    .HasComment("关联用户id");
                entity.Property(e => e.ProblemScoreProblemId)
                    .HasColumnName("problemScore_problemId")
                    .HasComment("关联问题id");
                entity.Property(e => e.ProblemScoreReal)
                    .HasColumnType("decimal(18,6)")
                    .HasColumnName("problemScore_real")
                    .HasComment("问题实际得分");
                entity.Property(e => e.ProblemScoreCreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("problemScore_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.ProblemScoreUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("problemScore_updateTime")
                    .HasComment("修改时间");

                //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                entity.Property(e => e.ProblemScoreUserOldName)
                    .HasMaxLength(50)
                    .HasColumnName("problemScore_userOldName")
                    .HasComment(" 任务创建时，用户名称");
            });
            #endregion

            #endregion

            #region 区县基础信息部分

            #region 区域基础信息
            modelBuilder.Entity<AreaInfo>(entity =>
            {
                entity.ToTable("areaInfo");

                entity.HasComment("区域基础信息");

                entity.Property(e => e.AreaInfoId)
                    .ValueGeneratedNever()
                    .HasColumnName("areaInfo_id")
                    .HasComment("区域id");
                entity.Property(e => e.AreaInfoName)
                    .HasColumnName("areaInfo_name")
                    .HasComment("区域名称");
                entity.Property(e => e.AreaInfoPeople)
                    .HasColumnType("int")
                    .HasColumnName("areaInfo_people")
                    .HasComment("区域核定人数");
                entity.Property(e => e.AreaInfoContact)
                    .HasColumnName("areaInfo_contact")
                    .HasComment("区域联系人");
                entity.Property(e => e.AreaInfoTelephone)
                    .HasColumnName("areaInfo_telephone")
                    .HasComment("区域联系电话");
                entity.Property(e => e.AreaInfoContactId)
                    .HasColumnName("areaInfo_contactId")
                    .HasComment("区域联系人id");
                entity.Property(e => e.AreaInfoCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaInfo_createTime")
                    .HasComment("修改时间");
                entity.Property(e => e.AreaInfoUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaInfo_updateTime")
                    .HasComment("修改时间");

                //----预留留底，查询调整历史用
                entity.Property(e => e.AreaInfoCreateUser)
                    .HasColumnName("areaInfo_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.AreaInfoCreateId)
                    .HasColumnName("areaInfo_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.AreaInfoUpdateUser)
                    .HasColumnName("areaInfo_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.AreaInfoUpdateId)
                    .HasColumnName("areaInfo_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 执法力度信息
            modelBuilder.Entity<LawEnforcement>(entity =>
            {
                entity.ToTable("lawEnforcement");

                entity.HasComment("执法力度信息");

                entity.Property(e => e.LawEnforcementId)
                    .ValueGeneratedNever()
                    .HasColumnName("lawEnforcement_id")
                    .HasComment("执法力度id");
                entity.Property(e => e.LawEnforcementTime)
                 .HasColumnType("datetime")
                    .HasColumnName("lawEnforcement_time")
                    .HasComment("执法力度记录时间");
                entity.Property(e => e.LawEnforcementAmount)
                    .HasColumnType("decimal(18,6)")
                    .HasColumnName("lawEnforcement_amount")
                    .HasComment("执法处罚金额");
                entity.Property(e => e.LawEnforcementCasesNum)
                  .HasColumnType("int")
                    .HasColumnName("lawEnforcement_casesNum")
                    .HasComment("案件数");
                entity.Property(e => e.LawEnforcementAreaId)
                    .HasColumnName("lawEnforcement_areaId")
                    .HasComment("关联区域id");
                entity.Property(e => e.LawEnforcementAreaName)
                    .HasColumnName("lawEnforcement_areaName")
                    .HasComment("关联区域名称（录入时）");
                entity.Property(e => e.LawEnforcementCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lawEnforcement_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.LawEnforcementUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("lawEnforcement_updateTime")
                    .HasComment("更新时间");

                //----预留留底，查询调整历史用
                entity.Property(e => e.LawEnforcementCreateUser)
                    .HasColumnName("lawEnforcement_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.LawEnforcementCreateId)
                    .HasColumnName("lawEnforcement_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.LawEnforcementUpdateUser)
                    .HasColumnName("lawEnforcement_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.LawEnforcementUpdateId)
                    .HasColumnName("lawEnforcement_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 区域信息变更记录
            modelBuilder.Entity<AreaChangeLog>(entity =>
            {
                entity.ToTable("areaChangeLog");

                entity.HasComment("区域信息变更记录信息");

                entity.Property(e => e.AreaChangeLogId)
                    .ValueGeneratedNever()
                    .HasColumnName("areaChangeLog_id")
                    .HasComment("区域核定人数变更记录id");
                entity.Property(e => e.AreaChangeLogAreaId)
                    .HasColumnName("areaChangeLog_areaId")
                    .HasComment("关联区域id");
                entity.Property(e => e.AreaChangeLogOldName)
                    .HasColumnName("areaChangeLog_oldName")
                    .HasComment("旧区域名称记录");
                entity.Property(e => e.AreaChangeLogNewName)
                    .HasColumnName("areaChangeLog_newName")
                    .HasComment("新区域名称记录");
                entity.Property(e => e.AreaChangeLogOldPeople)
                    .HasColumnType("int")
                    .HasColumnName("areaChangeLog_oldPeople")
                    .HasComment("旧区域核定人数记录");
                entity.Property(e => e.AreaChangeLogNewPeople)
                    .HasColumnType("int")
                    .HasColumnName("areaChangeLog_newPeople")
                    .HasComment("新区域核定人数记录");
                entity.Property(e => e.AreaChangeLogOldContact)
                    .HasColumnName("areaChangeLog_oldContact")
                    .HasComment("旧区域联系人记录");

                entity.Property(e => e.AreaChangeLogNewContact)
                    .HasColumnName("areaChangeLog_newContact")
                    .HasComment("新区域联系人记录");
                entity.Property(e => e.AreaChangeLogOldTelephone)
                    .HasColumnName("areaChangeLog_oldTelephone")
                    .HasComment("旧区域联系电话记录");
                entity.Property(e => e.AreaChangeLogNewTelephone)
                    .HasColumnName("areaChangeLog_newTelephone")
                    .HasComment("新区域联系电话记录");
                entity.Property(e => e.AreaChangeLogOldContactId)
                    .HasColumnName("areaChangeLog_oldContactId")
                    .HasComment("旧区域联系人id记录");
                entity.Property(e => e.AreaChangeLogNewContactId)
                    .HasColumnName("areaChangeLog_newContactId")
                    .HasComment("新区域联系人id记录");
                entity.Property(e => e.AreaChangeLogOldTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaChangeLog_oldTime")
                    .HasComment("数据历史记录时间");
                entity.Property(e => e.AreaChangeLogNewTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaChangeLog_newTime")
                    .HasComment(" 数据调整时间,新数据日期");
                entity.Property(e => e.AreaChangeLogTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaChangeLog_time")
                    .HasComment(" 数据记录调整时间记录");
                entity.Property(e => e.AreaChangeLogCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaChangeLog_createTime")
                    .HasComment("修改时间");
                entity.Property(e => e.AreaChangeLogUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("areaChangeLog_updateTime")
                    .HasComment("更新时间");
                //----预留留底，查询调整历史用
                entity.Property(e => e.AreaChangeLogUserName)
                               .HasColumnName("areaChangeLog_userName")
                               .HasComment("创建用户");
                entity.Property(e => e.AreaChangeLogUserId)
                               .HasColumnName("areaChangeLog_userId")
                               .HasComment("创建时用户记录id");
            });
            #endregion

            #region 环境行政处罚（五类案件统计）
            modelBuilder.Entity<MilieuPunish>(entity =>
            {
                entity.ToTable("milieuPunish");

                entity.HasComment("环境行政处罚（五类案件统计）");

                entity.Property(e => e.MilieuPunishId)
                    .ValueGeneratedNever()
                    .HasColumnName("milieuPunish_id")
                    .HasComment("环境行政处罚及刑事案件月报记录id");
                entity.Property(e => e.MilieuPunishAreaName)
                    .HasColumnName("milieuPunish_areaName")
                    .HasComment("区域名称");
                entity.Property(e => e.MilieuPunishAreaId)
                    .HasColumnName("milieuPunish_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.MilieuPunishTime)
                    .HasColumnType("datetime")
                    .HasColumnName("milieuPunish_time")
                    .HasComment("填报时间");
                entity.Property(e => e.MilieuPunishEnterprise)
                    .HasColumnName("milieuPunish_enterprise")
                    .HasComment("企业名称");
                entity.Property(e => e.MilieuPunishSummary)
                    .HasColumnName("milieuPunish_summary")
                    .HasComment("案由");
                entity.Property(e => e.MilieuPunishAmount)
                    .HasColumnType("decimal(18,6)")
                    .HasColumnName("milieuPunish_amount")
                    .HasComment("处罚金额");
                entity.Property(e => e.MilieuPunishCaseType)
                    .HasColumnName("milieuPunish_caseType")
                    .HasComment("五类案件类（-1：未选择，0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）(必填，每类数据有归属)");
                entity.Property(e => e.MilieuPunishCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("milieuPunish_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.MilieuPunishCreateId)
                    .HasColumnName("milieuPunish_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.MilieuPunishCreateUser)
                    .HasColumnName("milieuPunish_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.MilieuPunishUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("milieuPunish_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.MilieuPunishUpdateId)
                    .HasColumnName("milieuPunish_updateId")
                    .HasComment("修改用户id");
                entity.Property(e => e.MilieuPunishUpdateUser)
                    .HasColumnName("milieuPunish_updateUser")
                    .HasComment("修改用户");
            });
            #endregion

            #region 满意度统计
            modelBuilder.Entity<Satisfaction>(entity =>
            {
                entity.ToTable("satisfaction");

                entity.HasComment("满意度统计");

                entity.Property(e => e.SatisfactionId)
                    .ValueGeneratedNever()
                    .HasColumnName("satisfaction_id")
                    .HasComment("id");
                entity.Property(e => e.SatisfactionDate)
                    .HasColumnType("datetime")
                    .HasColumnName("satisfaction_date")
                    .HasComment("满意度时间");
                entity.Property(e => e.SatisfactionAreaId)
                    .HasColumnName("satisfaction_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.SatisfactionScore)
                    .HasColumnType("numeric(18,6)")
                    .HasColumnName("satisfaction_score")
                    .HasComment("得分");
                entity.Property(e => e.SatisfactionSatisfaction)
                    .HasColumnType("numeric(18,6)")
                    .HasColumnName("satisfaction_satisfaction")
                    .HasComment("满意度");
                entity.Property(e => e.SatisfactionReason)
                    .HasColumnName("satisfaction_reason")
                    .HasComment("扣分原因");
                entity.Property(e => e.SatisfactionCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("satisfaction_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.SatisfactionCreateUser)
                    .HasColumnName("satisfaction_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.SatisfactionCreateId)
                    .HasColumnName("satisfaction_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.SatisfactionUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("satisfaction_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.SatisfactionUpdateUser)
                    .HasColumnName("satisfaction_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.SatisfactionUpdateId)
                    .HasColumnName("satisfaction_updateId")
                    .HasComment("更新人id");
                entity.Property(e => e.SatisfactionAreaName)
                    .HasColumnName("satisfaction_areaName")
                    .HasComment("区域名称");
            });
            #endregion

            #region 正面清单及培育企业服务值记录
            modelBuilder.Entity<PositiveList>(entity =>
            {
                entity.ToTable("positiveList");

                entity.HasComment("正面清单及培育企业服务值记录");

                entity.Property(e => e.PositiveListId)
                    .ValueGeneratedNever()
                    .HasColumnName("positiveList_id")
                    .HasComment("正面清单及培育企业服务值记录id");
                entity.Property(e => e.PositiveListAreaId)
                    .HasColumnName("positiveList_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.PositiveListAreaName)
                .HasMaxLength(50)
                    .HasColumnName("positiveList_areaName")
                    .HasComment("区域名称");
                entity.Property(e => e.PositiveListYear)
                  .HasColumnType("int")
                    .HasColumnName("positiveList_year")
                    .HasComment("年份");
                entity.Property(e => e.PositiveListTeam)
               .HasColumnType("int")
                 .HasColumnName("positiveList_team")
                 .HasComment("队伍组建情况（0无组建1有组建）");
                entity.Property(e => e.PositiveListNurtureEnterprise)
               .HasColumnType("int")
                 .HasColumnName("positiveList_nurtureEnterprise")
                 .HasComment("培育企业数");
                entity.Property(e => e.PositiveListServiceEnterprise)
                    .HasColumnType("int")
                      .HasColumnName("positiveList_serviceEnterprise")
                      .HasComment("服务企业数");
                entity.Property(e => e.PositiveListProblemFound)
                   .HasColumnType("int")
                     .HasColumnName("positiveList_problemFound")
                     .HasComment("发现问题数");
                entity.Property(e => e.PositiveListCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("positiveList_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.PositiveListCreateUser)
                    .HasColumnName("positiveList_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.PositiveListCreateId)
                    .HasColumnName("positiveList_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.PositiveListUpdateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("positiveList_updateTime")
                   .HasComment("更新时间");
                entity.Property(e => e.PositiveListUpdateUser)
                    .HasColumnName("positiveList_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.PositiveListUpdateId)
                    .HasColumnName("positiveList_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 加减分
            modelBuilder.Entity<PlusminusGrade>(entity =>
            {
                entity.ToTable("plusminusGrade");

                entity.HasComment("加减分");

                entity.Property(e => e.PlusminusGradeId)
                    .ValueGeneratedNever()
                    .HasColumnName("plusminusGrade_id")
                    .HasComment("id");
                entity.Property(e => e.PlusminusGradeAreaId)
                    .HasColumnName("plusminusGrade_areaId")
                    .HasComment("区县Id");
                entity.Property(e => e.PlusminusGradeType)
                    .HasColumnType("int")
                    .HasColumnName("plusminusGrade_type")
                    .HasComment("类别");
                entity.Property(e => e.PlusminusGradeCause)
                    .HasColumnName("plusminusGrade_cause")
                    .HasComment("加减分事由");
                entity.Property(e => e.PlusminusGradeStartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("plusminusGrade_startTime")
                    .HasComment("开始时间");
                entity.Property(e => e.PlusminusGradeEndTime)
                   .HasColumnType("datetime")
                   .HasColumnName("plusminusGrade_endTime")
                   .HasComment("结束时间");
                entity.Property(e => e.PlusminusGradeIsAdd)
                    .HasColumnName("plusminusGrade_isAdd")
                    .HasColumnType("int")
                    .HasComment("1 加分，2减分");
                entity.Property(e => e.PlusminusGradeScore)
                    .HasColumnType("decimal(18,6)")
                    .HasColumnName("plusminusGrade_score")
                    .HasComment("分值");
                entity.Property(e => e.PlusminusGradeCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("plusminusGrade_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.PlusminusGradeCreateUser)
                    .HasColumnName("plusminusGrade_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.PlusminusGradeCreateId)
                    .HasColumnName("plusminusGrade_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.PlusminusGradeUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("plusminusGrade_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.PlusminusGradeUpdateUser)
                    .HasColumnName("plusminusGrade_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.PlusminusGradeUpdateId)
                    .HasColumnName("plusminusGrade_updateId")
                    .HasComment("更新人id");
                entity.Property(e => e.PlusminusGradeAreaName)
                    .HasColumnName("plusminusGrade_areaName")
                    .HasComment("区县名称");

            });
            #endregion

            #region 执法规范化评估值
            modelBuilder.Entity<Evaluate>(entity =>
            {
                entity.ToTable("evaluate");

                entity.HasComment("执法规范化评估值");

                entity.Property(e => e.EvaluateId)
                    .ValueGeneratedNever()
                    .HasColumnName("evaluate_id")
                    .HasComment("执法规范化评估值记录id");
                entity.Property(e => e.EvaluateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluate_time")
                    .HasComment("填报日期");
                entity.Property(e => e.EvaluateAreaId)
                    .HasColumnName("evaluate_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.EvaluateAreaName)
                    .HasMaxLength(50)
                    .HasColumnName("evaluate_areaName")
                    .HasComment("区域名称");
                entity.Property(e => e.EvaluateReal)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("evaluate_real")
                    .HasComment("得分");
                entity.Property(e => e.EvaluateTitle)
                    .HasColumnType("int")
                    .HasColumnName("evaluate_title")
                    .HasComment("三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）");
                entity.Property(e => e.EvaluateTimeType)
                    .HasColumnType("int")
                    .HasColumnName("evaluate_timeType")
                    .HasComment("时间类别（0上半年，1下半年）");
                entity.Property(e => e.EvaluateReason)
                    .HasMaxLength(1000)
                    .HasColumnName("evaluate_reason")
                    .HasComment("扣分原因");
                entity.Property(e => e.EvaluateCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluate_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.EvaluateCreateUser)
                    .HasColumnName("evaluate_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.EvaluateCreateId)
                    .HasColumnName("evaluate_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.EvaluateUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluate_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.EvaluateUpdateUser)
                    .HasColumnName("evaluate_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.EvaluateUpdateId)
                    .HasColumnName("evaluate_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 曝光或挂牌督办问题数
            modelBuilder.Entity<TheExposure>(entity =>
            {
                entity.ToTable("theExposure");

                entity.HasComment("曝光或挂牌督办问题数");

                entity.Property(e => e.TheExposureId)
                    .ValueGeneratedNever()
                    .HasColumnName("theExposure_id")
                    .HasComment("id");
                entity.Property(e => e.TheExposureAreaId)
                    .HasColumnName("theExposure_areaId")
                    .HasComment("区县Id");
                entity.Property(e => e.TheExposureAreaName)
                    .HasColumnName("theExposure_areaName")
                    .HasComment("区县名称");
                entity.Property(e => e.TheExposureTime)
                    .HasColumnType("datetime")
                    .HasColumnName("theExposure_time")
                    .HasComment("时间");
                entity.Property(e => e.TheExposureEventName)
                    .HasColumnName("theExposure_eventName")
                    .HasComment("事件名称");
                entity.Property(e => e.TheExposureType)
                    .HasColumnType("int")
                    .HasColumnName("theExposure_type")
                    .HasComment("类别 1：部限批或挂牌-3,2：省限批或挂牌-2,3：被中央曝光或批示-3,4：被省曝光或批示-2,5：被市曝光或批示-1");
                entity.Property(e => e.TheExposureIsFinish)
                   .HasColumnName("theExposure_isFinish")
                   .HasColumnType("int")
                   .HasComment("完成整改并结案(1是 2否)");
                entity.Property(e => e.TheExposureIsInitiative)
                    .HasColumnType("int")
                    .HasColumnName("theExposure_isInitiative")
                    .HasComment("是否主动(1是 2否)");
                entity.Property(e => e.TheExposureCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("theExposure_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.TheExposureCreateUser)
                    .HasColumnName("theExposure_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.TheExposureCreateId)
                    .HasColumnName("theExposure_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.TheExposureUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("theExposure_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.TheExposureUpdateUser)
                    .HasColumnName("theExposure_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.TheExposureUpdateId)
                    .HasColumnName("theExposure_updateId")
                    .HasComment("更新人id");
                entity.Property(e => e.TheExposureBak)
                .HasColumnName("theExposure_bak")
                .HasComment("备注");


            });
            #endregion

            #region 环境信访评估值记录
            modelBuilder.Entity<Petition>(entity =>
            {
                entity.ToTable("petition");

                entity.HasComment("环境信访评估值记录");

                entity.Property(e => e.PetitionId)
                    .ValueGeneratedNever()
                    .HasColumnName("petition_id")
                    .HasComment("执法规范化评估值记录id");
                entity.Property(e => e.PetitionTime)
                    .HasColumnType("datetime")
                    .HasColumnName("petition_time")
                    .HasComment("年份");
                entity.Property(e => e.PetitionAreaName)
                    .HasMaxLength(50)
                    .HasColumnName("petition_areaName")
                    .HasComment("区域名称");
                entity.Property(e => e.PetitionAreaId)
                    .HasColumnName("petition_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.PetitionTotal)
                    .HasColumnType("int")
                    .HasColumnName("petition_total")
                    .HasComment("信访总量/ 件");
                entity.Property(e => e.PetitionRepeat)
                    .HasColumnType("int")
                    .HasColumnName("petition_repeat")
                    .HasComment("重复信访量/ 件");
                entity.Property(e => e.PetitionAvgDuration)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("petition_avgDuration")
                    .HasComment("平均办理时长/ 天");
                entity.Property(e => e.PetitionQuality)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("petition_quality")
                    .HasComment("信访办理质量（百分比）");
                entity.Property(e => e.PetitionClosedLoop)
                    .HasColumnType("int")
                    .HasColumnName("petition_closedLoop")
                    .HasComment("信访问题未整个闭环/ 件");
                entity.Property(e => e.PetitionDisposalRate)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("petition_disposalRate")
                    .HasComment("转执法平台处置率");
                entity.Property(e => e.PetitionSatisfactionRate)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("petition_satisfactionRate")
                    .HasComment("信访满意率");
                entity.Property(e => e.PetitionCreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("petition_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.PetitionCreateUser)
                    .HasColumnName("petition_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.PetitionCreateId)
                    .HasColumnName("petition_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.PetitionUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("petition_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.PetitionUpdateUser)
                    .HasColumnName("petition_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.PetitionUpdateId)
                    .HasColumnName("petition_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 环境安全评估值
            modelBuilder.Entity<EnvSafety>(entity =>
            {
                entity.ToTable("envSafety");

                entity.HasComment("环境安全评估值");

                entity.Property(e => e.EnvSafetyId)
                    .ValueGeneratedNever()
                    .HasColumnName("envSafety_id")
                    .HasComment("id");
                entity.Property(e => e.EnvSafetyAreaId)
                    .HasColumnName("envSafety_areaId")
                    .HasComment("区县Id");
                entity.Property(e => e.EnvSafetyAreaName)
                    .HasColumnName("envSafety_areaName")
                    .HasComment("区县名称");
                entity.Property(e => e.EnvSafetyTime)
                    .HasColumnType("datetime")
                    .HasColumnName("envSafety_time")
                    .HasComment("时间");
                entity.Property(e => e.EnvSafetyKeyRiskSource)
                    .HasColumnType("int")
                    .HasColumnName("envSafety_keyRiskSource")
                    .HasComment("重点风险源");
                entity.Property(e => e.EnvSafetyKeyRiskNum)
                    .HasColumnType("int")
                    .HasColumnName("envSafety_keyRiskNum")
                    .HasComment("重点 风险源隐患数");
                entity.Property(e => e.EnvSafetyAbarbeitungNum)
                   .HasColumnType("int")
                   .HasColumnName("envSafety_abarbeitungNum")
                   .HasComment("整改完成数");
                entity.Property(e => e.EnvSafetyAbarbeitungRate)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("envSafety_abarbeitungRate")
                    .HasComment("整改完成率");
                entity.Property(e => e.EnvSafetyOverdueNum)
                    .HasColumnType("int")
                    .HasColumnName("envSafety_overdueNum")
                    .HasComment("超期整改数");
                entity.Property(e => e.EnvSafetyOverdueRate)
                   .HasColumnType("decimal(18, 6)")
                   .HasColumnName("envSafety_overdueRate")
                   .HasComment("超期整改率");
                entity.Property(e => e.EnvSafetyCreateTime)
                  .HasColumnType("datetime")
                  .HasColumnName("envSafety_createTime")
                  .HasComment("创建时间");
                entity.Property(e => e.EnvSafetyCreateUser)
                    .HasColumnName("envSafety_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.EnvSafetyCreateId)
                    .HasColumnName("envSafety_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.EnvSafetyUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("envSafety_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.EnvSafetyUpdateUser)
                    .HasColumnName("envSafety_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.EnvSafetyUpdateId)
                    .HasColumnName("envSafety_updateId")
                    .HasComment("更新人id");


            });
            #endregion

            #region 自动监控查处数
            modelBuilder.Entity<AutoMonNum>(entity =>
            {
                entity.ToTable("autoMonNum");

                entity.HasComment("自动监控查处数");

                entity.Property(e => e.AutoMonNumId)
                    .ValueGeneratedNever()
                    .HasColumnName("autoMonNum_id")
                    .HasComment("id");
                entity.Property(e => e.AutoMonNumAreaId)
                    .HasColumnName("autoMonNum_areaId")
                    .HasComment("区县Id");
                entity.Property(e => e.AutoMonNumAreaName)
                    .HasColumnName("autoMonNum_areaName")
                    .HasComment("区县名称");
                entity.Property(e => e.AutoMonNumTime)
                    .HasColumnType("datetime")
                    .HasColumnName("autoMonNum_time")
                    .HasComment("时间");
                entity.Property(e => e.AutoMonNumSiteNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_siteNum")
                    .HasComment("自动监控站点数");
                entity.Property(e => e.AutoMonNumValidSiteNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_validSiteNum")
                    .HasComment("有效站点数");
                entity.Property(e => e.AutoMonNumOverHandleNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_overHandleNum")
                    .HasComment("超标督办数/件");
                entity.Property(e => e.AutoMonNumManageNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_manageNum")
                    .HasComment("超标督办件办理数");
                entity.Property(e => e.AutoMonNumEndNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_endNum")
                    .HasComment("超标督办办结数");
                entity.Property(e => e.AutoMonNumWarningNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_warningNum")
                    .HasComment("自动监控超标报警数");
                entity.Property(e => e.AutoMonNumInspectNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_inspectNum")
                    .HasComment("超标报警现场检查数");
                entity.Property(e => e.AutoMonNumUnfinishedNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_unfinishedNum")
                    .HasComment("未完成数");
                entity.Property(e => e.AutoMonNumSeverityPartNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_severityPartNum")
                    .HasComment("严重超标部督办数");
                entity.Property(e => e.AutoMonNumSeverityProvinceNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_severityProvinceNum")
                    .HasComment("严重超标省督办数");
                entity.Property(e => e.AutoMonNumMonitoringNum)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_monitoringNum")
                    .HasComment("视频监控异常数");
                entity.Property(e => e.AutoMonNumCreateTime)
                  .HasColumnType("datetime")
                  .HasColumnName("autoMonNum_createTime")
                  .HasComment("创建时间");
                entity.Property(e => e.AutoMonNumCreateUser)
                    .HasColumnName("autoMonNum_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.AutoMonNumCreateId)
                    .HasColumnName("autoMonNum_createId")
                    .HasComment("创建人id");
                entity.Property(e => e.AutoMonNumUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("autoMonNum_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.AutoMonNumUpdateUser)
                    .HasColumnName("autoMonNum_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.AutoMonNumUpdateId)
                    .HasColumnName("autoMonNum_updateId")
                    .HasComment("更新人id");
                entity.Property(e => e.AutoMonNumQuarter)
                    .HasColumnType("int")
                    .HasColumnName("autoMonNum_quarter")
                    .HasComment("季度");



            });
            #endregion

            #region 案件录入情况及问题发现率
            modelBuilder.Entity<CaseEntry>(entity =>
            {
                entity.ToTable("caseEntry");

                entity.HasComment("案件录入情况及问题发现率");

                entity.Property(e => e.CaseEntryId)
                    .ValueGeneratedNever()
                    .HasColumnName("caseEntry_id")
                    .HasComment("案件录入情况及问题发现率记录id");
                entity.Property(e => e.CaseEntryTime)
                    .HasColumnType("datetime")
                    .HasColumnName("caseEntry_time")
                    .HasComment("上报时间");
                entity.Property(e => e.CaseEntryAreaName)
                    .HasMaxLength(50)
                    .HasColumnName("caseEntry_areaName")
                    .HasComment("区域名称");
                entity.Property(e => e.CaseEntryAreaId)
                    .HasColumnName("caseEntry_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.CaseEntryLawEnforcementAgencies)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_lawEnforcementAgencies")
                    .HasComment("执法机构数量(个)");
                entity.Property(e => e.CaseEntryReportingAgency)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_reportingAgency")
                    .HasComment("上报机构数量(个)");
                entity.Property(e => e.CaseEntryLawEnforcementOfficers)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_lawEnforcementOfficers")
                    .HasComment("执法人员数量(人)");
                entity.Property(e => e.CaseEntryInstitutionProportion)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("caseEntry_institutionProportion")
                    .HasComment("上报机构占比(百分比)");
                entity.Property(e => e.CaseEntryInspectionRecords)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_inspectionRecords")
                    .HasComment("上报执法检查记录(条)");
                entity.Property(e => e.CaseEntryReportPerCapita)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("caseEntry_reportPerCapita")
                    .HasComment("人均上报数量(条)");
                entity.Property(e => e.CaseEntryNumberOfPeople)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_numberOfPeople")
                    .HasComment("出动人数");
                entity.Property(e => e.CaseEntryVisits)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_visits")
                    .HasComment("出动人次");
                entity.Property(e => e.CaseEntryActiveRate)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("caseEntry_activeRate")
                    .HasComment("执法人员活跃率");
                entity.Property(e => e.CaseEntryQuestions)
                    .HasColumnType("int")
                    .HasColumnName("caseEntry_questions")
                    .HasComment("发现问题数量");
                entity.Property(e => e.CaseEntryQuestionsProportion)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("caseEntry_questionsProportion")
                    .HasComment("问题占比");
                entity.Property(e => e.CaseEntryQuestionsAvg)
                    .HasColumnType("decimal(18, 6)")
                    .HasColumnName("caseEntry_questionsAvg")
                    .HasComment("人均问题占比");
                entity.Property(e => e.CaseEntryRemark)
                    .HasMaxLength(1000)
                    .HasColumnName("caseEntry_remark")
                    .HasComment("备注");
                entity.Property(e => e.CaseEntryCreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("caseEntry_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.CaseEntryCreateUser)
                    .HasColumnName("caseEntry_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.CaseEntryCreateId)
                    .HasColumnName("caseEntry_createId")
                    .HasComment("创建时用户记录id");
                entity.Property(e => e.CaseEntryUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("caseEntry_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.CaseEntryUpdateUser)
                    .HasColumnName("caseEntry_updateUser")
                    .HasComment("修改用户");
                entity.Property(e => e.CaseEntryUpdateId)
                    .HasColumnName("caseEntry_updateId")
                    .HasComment("修改用户id");
            });
            #endregion

            #region 专项行动发现问题总汇
            modelBuilder.Entity<SpecialProblem>(entity =>
           {
               entity.ToTable("specialProblem");

               entity.HasComment("专项行动发现问题总汇");

               entity.Property(e => e.SpecialProblemId)
                   .ValueGeneratedNever()
                   .HasColumnName("specialProblem_id")
                   .HasComment("专项行动发现问题总汇记录id");
               entity.Property(e => e.SpecialProblemTime)
                   .HasColumnType("datetime")
                   .HasColumnName("specialProblem_time")
                   .HasComment("填报时间");
               entity.Property(e => e.SpecialProblemAreaName)
                   .HasMaxLength(50)
                   .HasColumnName("specialProblem_areaName")
                   .HasComment("区域名称");
               entity.Property(e => e.SpecialProblemAreaId)
                   .HasColumnName("specialProblem_areaId")
                   .HasComment("区域id");
               entity.Property(e => e.SpecialProblemPlanName)
               .HasMaxLength(200)
                   .HasColumnName("specialProblem_planName")
                   .HasComment("专项行动计划名称");
               entity.Property(e => e.SpecialProblemEnterprise)
               .HasMaxLength(200)
                   .HasColumnName("specialProblem_enterprise")
                   .HasComment("企业名称");
               entity.Property(e => e.SpecialProblemProblemFound)
               .HasMaxLength(1000)
                   .HasColumnName("specialProblem_problemFound")
                   .HasComment("发现环境问题");
               entity.Property(e => e.SpecialProblemProblemType)
                   .HasColumnType("int")
                   .HasColumnName("specialProblem_problemType")
                   .HasComment("问题类型(0涉水，1涉气，2管理，3其他，4涉固废)");
               entity.Property(e => e.SpecialProblemFileCase)
                   .HasColumnType("int")
                   .HasColumnName("specialProblem_fileCase")
                   .HasComment("是否立案处罚(0否,1是)");
               entity.Property(e => e.SpecialProblemReason)
                   .HasMaxLength(2000)
                   .HasColumnName("specialProblem_reason")
                   .HasComment("处罚理由");
               entity.Property(e => e.SpecialProblemAmount)
                    .HasColumnType("decimal(18, 6)")
                   .HasColumnName("specialProblem_amount")
                   .HasComment("处罚金额");
               entity.Property(e => e.SpecialProblemCaseType)
                   .HasColumnType("int")
                   .HasColumnName("specialProblem_caseType")
                   .HasComment("是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）");
               entity.Property(e => e.SpecialProblemMeasure)
                   .HasMaxLength(2000)
                   .HasColumnName("specialProblem_measure")
                   .HasComment("整改措施");
               entity.Property(e => e.SpecialProblemRectification)
                   .HasColumnType("int")
                   .HasColumnName("specialProblem_rectification")
                   .HasComment("是否整改完毕(0否,1是)");
               entity.Property(e => e.SpecialProblemTimeLimit)
                   .HasColumnType("datetime")
                   .HasColumnName("specialProblem_timeLimit")
                   .HasComment("整改期限");
               entity.Property(e => e.SpecialProblemCreateTime)
                  .HasColumnType("datetime")
                  .HasColumnName("specialProblem_createTime")
                  .HasComment("创建时间");
               entity.Property(e => e.SpecialProblemCreateUser)
                   .HasColumnName("specialProblem_createUser")
                   .HasComment("创建用户");
               entity.Property(e => e.SpecialProblemCreateId)
                   .HasColumnName("specialProblem_createId")
                   .HasComment("创建时用户记录id");
               entity.Property(e => e.SpecialProblemUpdateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("specialProblem_updateTime")
                   .HasComment("更新时间");
               entity.Property(e => e.SpecialProblemUpdateUser)
                   .HasColumnName("specialProblem_updateUser")
                   .HasComment("修改用户");
               entity.Property(e => e.SpecialProblemUpdateId)
                   .HasColumnName("specialProblem_updateId")
                   .HasComment("修改用户id");
           });
            #endregion

            #endregion

            #region 行政执法履职量化评估规则
            modelBuilder.Entity<EvaluationColumn>(entity =>
            {
                entity.ToTable("EvaluationColumn");

                entity.HasComment("执法规则，规则栏目表（主要展示用，通过id和规则表进行匹配进行计算）");

                entity.Property(e => e.EvaluationColumnId)
                    .ValueGeneratedNever()
                    .HasColumnName("evaluationColumn_id")
                    .HasComment("问题打分记录id");
                entity.Property(e => e.EvaluationColumnColumn)
                    .HasColumnName("evaluationColumn_column")
                    .HasComment("栏目");
                entity.Property(e => e.EvaluationColumnLevel)
                    .HasColumnType("int")
                    .HasColumnName("evaluationColumn_level")
                    .HasComment("级别");
                entity.Property(e => e.EvaluationColumnParentId)
                    .HasColumnName("evaluationColumn_parentId")
                    .HasComment("父级id");
                entity.Property(e => e.EvaluationColumnOfficeId)
                    .HasColumnName("evaluationColumn_officeId")
                    .HasComment("责任处室id");
                entity.Property(e => e.EvaluationColumnInformant)
                   .HasColumnName("evaluationColumn_informant")
                   .HasComment("填报人信息");
                entity.Property(e => e.EvaluationColumnRemark)
                    .HasColumnName("evaluationColumn_remark")
                    .HasComment("备注");
                entity.Property(e => e.EvaluationColumnScore)
                    .HasColumnName("evaluationColumn_score")
                    .HasComment("总分");
                entity.Property(e => e.EvaluationColumnCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluationColumn_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.EvaluationColumnCreateUser)
                    .HasColumnName("evaluationColumn_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.EvaluationColumnCreateId)
                   .HasColumnName("evaluationColumn_createId")
                   .HasComment("创建人id");
                entity.Property(e => e.EvaluationColumnUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluationColumn_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.EvaluationColumnUpdateUser)
                    .HasColumnName("evaluationColumn_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.EvaluationColumnUpdateId)
                   .HasColumnName("evaluationColumn_updateId")
                   .HasComment("更新人id");
                entity.Property(e => e.EvaluationColumnCode)
                  .HasColumnName("evaluationColumn_code")
                  .HasComment("标识");
                entity.Property(e => e.EvaluationColumnIndex)
                  .HasColumnName("evaluationColumn_index")
                  .HasComment("序号");
                entity.Property(e => e.EvaluationColumnCalculationType)
                  .HasColumnType("int")
                  .HasColumnName("evaluationColumn_calculationType")
                  .HasComment("计算类型（0排名计分，1数量计分,2限值计分,3历史数据对比）");
                entity.Property(e => e.EvaluationColumnCalculation)
                  .HasColumnName("evaluationColumn_calculation")
                  .HasComment("评估值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）");
                entity.Property(e => e.EvaluationColumnRankingOrder)
                    .HasColumnType("int")
                    .HasColumnName("evaluationColumn_rankingOrder")
                    .HasComment("排名顺序（0正序，1倒序）");
                entity.Property(e => e.EvaluationColumnCalculatedDimension)
                    .HasColumnType("int")
                    .HasColumnName("evaluationColumn_calculatedDimension")
                    .HasComment("计算维度（0月统计。1季度统计，2半年统计3年度统计）");
            });

            modelBuilder.Entity<EvaluationRules>(entity =>
            {
                entity.ToTable("EvaluationRules");

                entity.HasComment("量化评估具体规则结构");

                entity.Property(e => e.EvaluationRulesId)
                    .ValueGeneratedNever()
                    .HasColumnName("evaluationRules_id")
                    .HasComment("评估规则库记录id");
                entity.Property(e => e.EvaluationRulesColumnId)
                    .HasColumnName("evaluationRules_columnId")
                    .HasComment("评估栏目记录id（主表id）");

                entity.Property(e => e.EvaluationRulesScoringType)
                    .HasColumnType("int")
                    .HasColumnName("evaluationRules_scoringType")
                    .HasComment("计分类型（0加分，1减分）");

                entity.Property(e => e.EvaluationRulesRanking)
                   .HasColumnType("int")
                   .HasColumnName("evaluationRules_ranking")
                   .HasComment("排名位置（排名名次）");

                entity.Property(e => e.EvaluationRulesUpperLimit)
                    .HasColumnType("decimal")
                    .HasColumnName("evaluationRules_upperLimit")
                    .HasComment("计分上限(不包含)");
                entity.Property(e => e.EvaluationRulesLowerLimit)
                    .HasColumnType("decimal")
                    .HasColumnName("evaluationRules_lowerLimit")
                    .HasComment("计分下限(包含)");
                entity.Property(e => e.EvaluationRulesCode)
                    .HasColumnName("evaluationRules_code")
                    .HasComment("规则所属类型（因为无法定制化，所以程序中限定）");
                entity.Property(e => e.EvaluationRulesScore)
                    .HasColumnType("decimal")
                    .HasColumnName("evaluationRules_score")
                    .HasComment("扣分，加分具体分值");
                entity.Property(e => e.EvaluationRulesHistoryType)
                    .HasColumnType("int")
                    .HasColumnName("evaluationRules_historyType")
                    .HasComment("历史数据计算类型（0均值，1合计，2最大值）");
                entity.Property(e => e.EvaluationRulesHistoryDuration)
                    .HasColumnType("int")
                    .HasColumnName("evaluationRules_historyDuration")
                    .HasComment("历史数据计算时长");
                entity.Property(e => e.EvaluationRulesHistoryDurationType)
                    .HasColumnType("int")
                    .HasColumnName("evaluationRules_historyDurationType")
                    .HasComment("历史数据计算时长类型（0分钟，1小时，2日，3月，4年）");
                entity.Property(e => e.EvaluationRulesHistoryCalculation)
                    .HasColumnName("evaluationRules_historyCalculation")
                    .HasComment("历史比较值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）");
                entity.Property(e => e.EvaluationRulesCreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluationRules_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.EvaluationRulesCreateUser)
                    .HasColumnName("evaluationRules_createUser")
                    .HasComment("创建人");
                entity.Property(e => e.EvaluationRulesCreateId)
                   .HasColumnName("evaluationRules_createId")
                   .HasComment("创建人id");
                entity.Property(e => e.EvaluationRulesUpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("evaluationRules_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.EvaluationRulesUpdateUser)
                    .HasColumnName("evaluationRules_updateUser")
                    .HasComment("更新人");
                entity.Property(e => e.EvaluationRulesUpdateId)
                   .HasColumnName("evaluationRules_updateId")
                   .HasComment("更新人id");
            });
            #endregion

            #region 移交案件流程 20220621
            modelBuilder.Entity<TransferCase>(entity =>
            {
                entity.ToTable("transferCase");
                entity.HasComment("移交案件信息");
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("transferCase_id")
                    .HasComment("移交案件记录id");
                entity.Property(e => e.AreaId)
                    .HasColumnName("transferCase_areaId")
                    .HasComment("区域id");
                entity.Property(e => e.AreaName)
                    .HasColumnName("transferCase_areaName")
                    .HasComment("区县名称");
                entity.Property(e => e.Department)
                    .HasColumnType("int")
                    .HasColumnName("transferCase_department")
                    .HasComment("移交部门（0市级，1省级，2部级）");
                entity.Property(e => e.ProblemSource)
                    .HasColumnName("transferCase_problemSource")
                    .HasComment("问题来源");
                entity.Property(e => e.EnterpriseName)
                    .HasColumnName("transferCase_enterpriseName")
                    .HasComment("企业名称");
                entity.Property(e => e.CheckTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferCase_checkTime")
                    .HasComment("检查时间");
                entity.Property(e => e.HandlingComments)
                    .HasColumnType("int")
                    .HasColumnName("transferCase_handlingComments")
                    .HasComment("处理意见（0责令整改，1立案查处）");
                entity.Property(e => e.FoundProblem)
                    .HasColumnName("transferCase_foundProblem")
                    .HasComment("发现问题");
                entity.Property(e => e.ResponseTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferCase_responseTime")
                    .HasComment("答复期限");
                entity.Property(e => e.WarningTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferCase_warningTime")
                    .HasComment("预警期限");
                entity.Property(e => e.Deduction)
                    .HasColumnName("transferCase_deduction")
                    .HasComment("任务扣分");
                entity.Property(e => e.State)
                    .HasColumnType("int")
                    .HasColumnName("transferCase_state")
                    .HasComment("任务状态（0待处理-市局下发1待审核-区县反馈2已通过-市局审核通过3已驳回-市局审核未通过）");
                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferCase_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.CreateUser)
                    .HasColumnName("transferCase_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.CreateId)
                    .HasColumnName("transferCase_createId")
                    .HasComment("创建用户id");
                entity.Property(e => e.UpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferCase_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.UpdateUser)
                    .HasColumnName("transferCase_updateUser")
                    .HasComment("更新用户");
                entity.Property(e => e.UpdateId)
                    .HasColumnName("transferCase_updateId")
                    .HasComment("更新用户id");
            });

            modelBuilder.Entity<TransferAudit>(entity =>
            {
                entity.ToTable("transferAudit");
                entity.HasComment("移交案件审核");
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("transferAudit_id")
                    .HasComment("移交反馈审核记录id");
                entity.Property(e => e.FeedbackId)
                    .HasColumnName("transferAudit_feedbackId")
                    .HasComment("移交反馈记录id");
                entity.Property(e => e.Reason)
                    .HasColumnName("transferAudit_reason")
                    .HasComment("审核详情");
                entity.Property(e => e.Auditor)
                    .HasColumnName("transferAudit_auditor")
                    .HasComment("审核人");
                entity.Property(e => e.AuditorId)
                    .HasColumnName("transferAudit_auditorId")
                    .HasComment("审核人id");
                entity.Property(e => e.Department)
                    .HasColumnName("transferAudit_department")
                    .HasComment("审核部门");
                entity.Property(e => e.DepartmentId)
                   .HasColumnName("transferAudit_departmentId")
                   .HasComment("审核部门id");
                entity.Property(e => e.State)
                   .HasColumnType("int")
                   .HasColumnName("transferAudit_state")
                   .HasComment("审核状态（0审核未提供，1审核通过）");
                entity.Property(e => e.CreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("transferAudit_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.CreateUser)
                    .HasColumnName("transferAudit_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.CreateId)
                    .HasColumnName("transferAudit_createId")
                    .HasComment("创建用户id");
                entity.Property(e => e.UpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferAudit_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.UpdateUser)
                    .HasColumnName("transferAudit_updateUser")
                    .HasComment("更新用户");
                entity.Property(e => e.UpdateId)
                    .HasColumnName("transferAudit_updateId")
                    .HasComment("更新用户id");
            });
            modelBuilder.Entity<TransferFeedback>(entity =>
            {
                entity.ToTable("transferFeedback");
                entity.HasComment("移交案件反馈");
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("transferFeedback_id")
                    .HasComment("移交案件反馈记录id");
                entity.Property(e => e.CaseId)
                    .HasColumnName("transferFeedback_caseId")
                    .HasComment("移交案件记录id");
                entity.Property(e => e.TranSuperiorId)
                    .HasColumnName("transferFeedback_superiorId")
                    .HasComment("上级id(预留)");
                entity.Property(e => e.SuperiorType)
                    .HasColumnType("int")
                    .HasColumnName("transferFeedback_superiorType")
                    .HasComment("上级类型（0责令整改-整改，1立案查处-案件处罚）");
                entity.Property(e => e.IspPunish)
                   .HasColumnType("int")
                   .HasColumnName("transferFeedback_ispPunish")
                   .HasComment("是否处罚（0是，1不予处罚且整改到位，2证据不足不予处罚");
                entity.Property(e => e.PunishReason)
                   .HasColumnName("transferFeedback_punishReason")
                   .HasComment("处罚详情（处罚原因，不处罚原因）");
                entity.Property(e => e.PunishAmount)
                   .HasColumnName("transferFeedback_punishAmount")
                   .HasComment("处罚金额");
                entity.Property(e => e.IsRectification)
                   .HasColumnType("int")
                   .HasColumnName("transferFeedback_isRectification")
                   .HasComment("是否整改（0否，1是，2需要长期整改）");
                entity.Property(e => e.RectificationReason)
                   .HasColumnName("transferFeedback_rectificationReason")
                   .HasComment("整改详情");
                entity.Property(e => e.Organiser)
                   .HasColumnName("transferFeedback_organiser")
                   .HasComment("主办人");
                entity.Property(e => e.Assistant)
                   .HasColumnName("transferFeedback_assistant")
                   .HasComment("协办人");
                entity.Property(e => e.CreateTime)
                   .HasColumnType("datetime")
                   .HasColumnName("transferFeedback_createTime")
                   .HasComment("创建时间");
                entity.Property(e => e.CreateUser)
                    .HasColumnName("transferFeedback_createUser")
                    .HasComment("创建用户");
                entity.Property(e => e.CreateId)
                    .HasColumnName("transferFeedback_createId")
                    .HasComment("创建用户id");
                entity.Property(e => e.UpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("transferFeedback_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.UpdateUser)
                    .HasColumnName("transferFeedback_updateUser")
                    .HasComment("更新用户");
                entity.Property(e => e.UpdateId)
                    .HasColumnName("transferFeedback_updateId")
                    .HasComment("更新用户id");
            });
            modelBuilder.Entity<SpecialLibrary>(entity =>
            {
                entity.ToTable("specialLibrary");
                entity.HasComment("专项行动库");
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("specialLibrary_id")
                    .HasComment("Id");
                entity.Property(e => e.Name)
                    .HasColumnName("specialLibrary_name")
                    .HasComment("专项行动名称");
                entity.Property(e => e.StartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialLibrary_startTime")
                    .HasComment("专项行动时间");
                entity.Property(e => e.EndTime)
                   .HasColumnType("datetime")
                   .HasColumnName("specialLibrary_endTime")
                   .HasComment("专项行动时间");
                entity.Property(e => e.Type)
                    .HasColumnType("int")
                    .HasColumnName("specialLibrary_type")
                    .HasComment("类别（0市级，1省级，2部级）");
                entity.Property(e => e.Detail)
                    .HasColumnName("specialLibrary_detail")
                    .HasComment("详情");
                entity.Property(e => e.CreateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialLibrary_createTime")
                    .HasComment("创建时间");
                entity.Property(e => e.CreateName)
                    .HasColumnName("specialLibrary_createName")
                    .HasComment("创建用户");
                entity.Property(e => e.CreateId)
                    .HasColumnName("specialLibrary_createId")
                    .HasComment("创建用户id");
                entity.Property(e => e.UpdateTime)
                    .HasColumnType("datetime")
                    .HasColumnName("specialLibrary_updateTime")
                    .HasComment("更新时间");
                entity.Property(e => e.UpdateName)
                    .HasColumnName("specialLibrary_updateName")
                    .HasComment("更新用户");
                entity.Property(e => e.UpdateId)
                    .HasColumnName("specialLibrary_updateId")
                    .HasComment("更新用户id");

            });
            #endregion

            #region 执法平台信息

            modelBuilder.Entity<SupervisionPlatInfo>(entity =>
               {
                   entity.ToTable("supervisionPlatInfo");
                   entity.HasComment("执法平台信息");
                   entity.HasKey(e => e.SupervisionPlatID);
                   entity.Property(e => e.SupervisionPlatID)                   
                   .HasColumnName("supervisionplat_id")
                   .HasComment("ID");
                   entity.Property(e => e.AreaID)
                   .ValueGeneratedNever()
                   .HasColumnName("area_id")
                   .HasComment("区域ID");
                   entity.Property(e => e.OneClassName)
                   .HasMaxLength(100)
                   .HasColumnName("oneclass_name")
                   .HasComment("一大类");
                   entity.Property(e => e.TwoClassName)
                   .HasMaxLength(100)
                   .HasColumnName("twoclass_name")
                   .HasComment("二大类");
                   entity.Property(e => e.ThreeClassName)
                   .HasMaxLength(100)
                   .HasColumnName("threeclass_name")
                   .HasComment("三大类");
                   entity.Property(e => e.Value)
                   .HasColumnType("decimal(18,6)")
                   .HasColumnName("value")
                   .HasComment("数值");
                   entity.Property(e => e.SupervisionplatCreatetime)
                   .HasColumnType("datetime")
                   .HasColumnName("supervisionplat_createtime")
                   .HasComment("创建时间");
               });

            modelBuilder.Entity<BureauInfo>(entity => 
            {
                entity.ToTable("bureauInfo");
                entity.HasComment("局信息");
                entity.HasKey(e => e.BureauInfoId);
                entity.Property(e => e.BureauInfoId)
                .ValueGeneratedNever()
                .HasColumnName("bureauInfo_id")
                .HasComment("局ID");
                entity.Property(e => e.BureauInfoName)
                .HasColumnName("bureauInfo_name")
                .HasMaxLength(50)
                .HasComment("局名称");
                entity.Property(e => e.BureauInfoCreateTime)
                .HasColumnType("datetime")
                .HasColumnName("bureauInfo_createTime")
                .HasComment("创建时间");
                entity.Property(e => e.BureauInfoUpdateTime)
                .HasColumnType("datetime")
                .HasColumnName("bureauInfo_updateTime")
                .HasComment("更新时间");
                entity.Property(e => e.BureauInfoCreateUser)
                .HasColumnName("bureauInfo_createUser")
                .HasMaxLength(50)
                .HasComment("创建人");
                entity.Property(e => e.BureauInfoCreateId)
                .HasColumnName("bureauInfo_createId")
                .HasComment("创建人id");
                entity.Property(e => e.BureauInfoUpdateUser)
                .HasColumnName("bureauInfo_updateUser")
                .HasMaxLength(50)
                .HasComment("修改人");
                entity.Property(e => e.BureauInfoUpdateId)
                .HasColumnName("bureauInfo_updateId")
                .HasComment("修改人id");
                entity.Property(e => e.BureauInfoIndex)
                .HasColumnType("int")
                .HasColumnName("bureauInfo_index")
                .HasComment("排序");
            });

            #endregion

            



            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
