using Customize_Ningbo_Service.Models.DataModels;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 统计类，目前需要补分页
    /// </summary>
    public class StatisticsDal
    {

        private NingBoServeContext dbContext;
        DAL.AdditionalScoreDal additionalScoreDal;
        DAL.SpecialActionDAl specialActionDal;
        DAL.ActionProblemDal actionProblemDal;
        DAL.ProblemScoreDal problemScoreDal;


        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public StatisticsDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
            additionalScoreDal = new DAL.AdditionalScoreDal(dbContext);
            specialActionDal = new DAL.SpecialActionDAl(dbContext);
            actionProblemDal = new DAL.ActionProblemDal(dbContext);
            problemScoreDal = new DAL.ProblemScoreDal(dbContext);
        }

        #region 个人专项总汇3
        //数据为环境问题统计

        /// <summary>
        /// 统计个人专项总汇信息（从环境问题统计）
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetActionProblemStatistics(JObject json)
        {
            try
            {
                //主体为专项行动打分记录，关联专项行动信息，先按组别分组，再按处室分组
                dynamic js = json;
                int type = 2;//问题类型，因为目前只有环境问题（type=2），所以默认2
                if (js.type != null)
                {
                    type = js.type;//类型：环境问题2
                }
                Guid? officeId = js.officeId;//处室id
                Guid? groupId = js.groupId;//组别id
                Guid? userId = js.userId;//用户id
                string userNameKey = js.userNameKey;//用户关键字查查询
                DateTime? startTime = js.startTime;//开始时间
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;
                }
                else if (startTime.HasValue)
                {
                    //当传递开始时间，但年度没传时,因为需要按年度去取分组
                    year = startTime.Value.Year;
                }
                DateTime? endTime = js.endTime;//结束时间
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;

                //获取数据，统计环境问题数据
                using (var db = new NingBoServeContext())
                {
                    //处室信息通过处室清单过滤，不考虑变动,组别下面所有处室

                    //获取环境问题清单数据，先写逻辑后续再封装
                    var problemDataList = actionProblemDal.GetActionProblemsData(json);
                    ////环境问题id列表
                    var problemIds = problemDataList.Select(p => p.ActionProblemId).ToList();
                    var specialActionIds = problemDataList.Select(p => p.ActionProblemSpecialActionId).Distinct().ToList();
                    //获取环境问题对应的专项行动清单,因为标题从计划中取，所以要先取专项行动，再取计划
                    var classPlanIds = db.SpecialActions.Where(s => specialActionIds.Contains(s.SpecialActionId)).Select(s => s.SpecialActionActionClassPlanid).Distinct().ToList();
                    //var plianNameList = db.ActionClassPlans.Where(x => classPlanIds.Contains(x.ActionClassPlanId))
                    //                           .Select(x => new { name = x.ActionClassPlanName, id = x.ActionClassPlanId }).Distinct().ToList();
                    //因为需求取消过滤
                    var plianNameList = db.ActionClassPlans.Select(x => new { name = x.ActionClassPlanName, id = x.ActionClassPlanId }).Distinct().ToList();
                    //var classPlanInfo = db.SpecialActions.Where(s => specialActionIds.Contains(s.SpecialActionId))
                    //    .Select(s => new { classPlan = s.SpecialActionActionClassPlanid, specialActionId = s.SpecialActionId }).Distinct().ToList();
                    var classPlanInfo = (from s in db.SpecialActions
                                         join a in db.ActionClassPlans on s.SpecialActionActionClassPlanid equals a.ActionClassPlanId into sa
                                         from saa in sa.DefaultIfEmpty()
                                         where specialActionIds.Contains(s.SpecialActionId)
                                         select new
                                         {
                                             classPlan = s.SpecialActionActionClassPlanid,
                                             specialActionId = s.SpecialActionId,
                                             classPlanName = !string.IsNullOrEmpty(saa.ActionClassPlanName) ? saa.ActionClassPlanName : null
                                         }
                                        ).Distinct().ToList();



                    //获取个人打分信息，不需要考虑主副办
                    //var scoreDataList1 = db.ProblemScores.Where(s => problemIds.Contains(s.ProblemScoreProblemId)).ToList();
                    //if (userId.HasValue)
                    //{
                    //    scoreDataList1 = scoreDataList1.Where(p => p.ProblemScoreUserId == userId).ToList();
                    //}
                    ////从人员表中拿关联的处室信息
                    //var userIds = scoreDataList1.Select(s => s.ProblemScoreUserId).DefaultIfEmpty().ToList();
                    //var officeIds = db.Users.Where(u => userIds.Contains(u.UserId)).Select(u => u.UserOffice).Distinct().ToList();
                    //var officeList = db.Offices.Where(o => officeIds.Contains(o.OfficeId)).Select(o=>new { officeId = o.OfficeId, officeName=o.OfficeName }).ToList();
                    ////从新对处室id进行一遍过滤
                    //if (officeId.HasValue)
                    //{
                    //    officeList = officeList.Where(o => o.officeId == officeId).ToList();
                    //    var userIdsForOffice = db.Users.Where(u => u.UserOffice == officeId);

                    //}

                    //获取个人打分信息，不需要考虑主副办,同时做用户信息关联，用于处室过滤,要是逻辑有问题再做拆分处理，当处室被删除时会不会匹配出问题
                    var scoreDataList = (from p in db.ProblemScores
                                         join u in db.Users on p.ProblemScoreUserId equals u.UserId into pu
                                         from pua in pu.DefaultIfEmpty()
                                         where problemIds.Contains(p.ProblemScoreProblemId)
                                         select new
                                         {
                                             office = pua.UserOffice.HasValue ? pua.UserOffice : null,
                                             userId = p.ProblemScoreUserId,
                                             userName = p.ProblemScoreUserOldName,
                                             real = p.ProblemScoreReal,
                                             problemId = p.ProblemScoreProblemId
                                         }
                                         ).ToList();
                    if (officeId.HasValue)
                    {
                        scoreDataList = scoreDataList.Where(s => s.office == officeId).ToList();
                    }
                    if (userId.HasValue)
                    {
                        scoreDataList = scoreDataList.Where(s => s.userId == userId).ToList();
                    }
                    if (!string.IsNullOrEmpty(userNameKey))
                    {
                        scoreDataList = scoreDataList.Where(s => string.IsNullOrEmpty(s.userName) && s.userName.Contains(userNameKey)).ToList();
                    }

                    //需不需要考虑过滤，暂时后期取关联处室名称
                    var officeList = db.Offices.Select(o => new { officeId = o.OfficeId, officeName = o.OfficeName }).ToList();

                    //拼装数据，将关联处室，打分信息，环境问题做关联，专项行动下面同一个问题还需要做合并

                    var scoreInfoList = (from s in scoreDataList
                                         join p in problemDataList on s.problemId equals p.ActionProblemId into sp
                                         from spa in sp.DefaultIfEmpty()
                                         select new
                                         {
                                             groupTeamId = spa.ActionProblemActionGroupTeamId,//分组id
                                             groupTeamName = spa.ActionProblemActionGroupTeamName,//分组名称
                                             officeId = s.office,//处室id
                                             userId = s.userId,//用户id
                                             userName = s.userName,//用户名称
                                             real = s.real,//单问题得分
                                             problemId = s.problemId,//问题id
                                             specialActionId = spa.ActionProblemSpecialActionId,//专项行动id
                                         }
                        ).ToList();

                    if (scoreInfoList.Count() > 0)
                    {
                        //先按组别分组
                        var resultInfo = scoreInfoList.GroupBy(tempGroup => new
                        {
                            tempGroup.groupTeamId,
                            tempGroup.groupTeamName
                        }).Select(tempGroup => new
                        {
                            actionGroupTeamId = tempGroup.Key.groupTeamId,
                            actionGroupTeamName = tempGroup.Key.groupTeamName,
                            //再按处室分组
                            office = tempGroup.GroupBy(o => new
                            {
                                o.officeId,
                            }).Select(officeGorup => new
                            {
                                officeId = officeGorup.Key.officeId,
                                //当能匹配到对应处室信息时，匹配他处室的目标分，当不存在时，返回空
                                offName = officeList.Where(o => o.officeId == officeGorup.Key.officeId).Count() > 0 ?
                                officeList.Where(o => o.officeId == officeGorup.Key.officeId).FirstOrDefault().officeName : null,
                                //再按用户分组
                                userInfo = officeGorup.GroupBy(u => new
                                {
                                    u.userId,
                                    u.userName
                                }).Select(userGroup => new
                                {
                                    userId = userGroup.Key.userId,
                                    userName = userGroup.Key.userName,
                                    //再对专项行动进行分组,因为一个专项行动会有多个问题
                                    specialActionInfo = userGroup.GroupBy(s => new
                                    {
                                        s.specialActionId
                                    }).Select(specialActionGroup => new
                                    {
                                        classPlanId = classPlanInfo.Where(x => x.specialActionId == specialActionGroup.Key.specialActionId).Count() > 0 ?
                                    (Guid?)classPlanInfo.Where(x => x.specialActionId == specialActionGroup.Key.specialActionId).FirstOrDefault().classPlan : null
                                        ,

                                        //classPlanId =   specialActionGroup.Key.specialActionId,
                                        //匹配专项行动名称
                                        classPlanName = classPlanInfo.Where(x => x.specialActionId == specialActionGroup.Key.specialActionId).Count() > 0 ?
                                     classPlanInfo.Where(x => x.specialActionId == specialActionGroup.Key.specialActionId).FirstOrDefault().classPlanName : null,
                                        //classPlanName = plianNameList.Where(p => p.id == specialActionGroup.Key.specialActionId).Count() > 0 ?
                                        //             plianNameList.Where(p => p.id == specialActionGroup.Key.specialActionId).FirstOrDefault().name : null,
                                        scoreReality = specialActionGroup.Sum(s => s.real),
                                    }).ToList(),
                                    totalScore = userGroup.Sum(s => s.real),

                                })
                            })
                        }).ToList();

                        //分页处理
                        if (pageIndex > -1)
                        {
                            return new
                            {
                                title = plianNameList,
                                list = resultInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                                count = resultInfo.Count(),
                            };
                        }
                        else
                        {
                            return new
                            {
                                title = plianNameList,
                                list = resultInfo,
                                count = resultInfo.Count(),
                            };
                        }
                    }
                    else
                    {
                        return new { status = false, msg = "未查到相关数据" };
                    }
                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }

        #endregion

        #region 处室专项总汇1
        //基本没问题，可以写逻辑
        //数据为专项行动数据统计
        /// <summary>
        /// 专项行动处室总汇统计
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetSpecialActionStatistics(JObject json)
        {
            try
            {
                //主体为专项行动打分记录，关联专项行动信息，先按组别分组，再按处室分组
                dynamic js = json;
                Guid? groupOfficeId = js.groupOfficeId;//处室id
                Guid? groupId = js.groupId;//组别id

                DateTime? startTime = js.startTime;//开始时间
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;
                }
                else if (startTime.HasValue)
                {
                    //当传递开始时间，但年度没传时,因为需要按年度去取分组
                    year = startTime.Value.Year;
                }
                DateTime? endTime = js.endTime;//结束时间
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;

                //获取数据
                using (var db = new NingBoServeContext())
                {

                    var specialActionDataList = specialActionDal.getSpecialActionData(json);
                    var specialActionIds = specialActionDataList.Select(x => x.SpecialActionId).ToList();
                    //拿处室专项目标分
                    //所有处室信息
                    var officeList = db.Offices.Select(o => new { officeId = o.OfficeId, officeName = o.OfficeName }).ToList();
                    var officeInfoList = db.OfficeTeams.Where(o => o.OfficeTeamYear == year).ToList();
                    //过滤行动下面的打分数据
                    var scoreDataList = specialActionDal.getActionScoresData(specialActionIds, json);
                    var scoreInfo = (from a in scoreDataList
                                     join sa in specialActionDataList on a.ActionScoreActionId equals sa.SpecialActionId into asa
                                     from asaa in asa.DefaultIfEmpty()
                                     select new
                                     {
                                         actionId = asaa.SpecialActionId,
                                         startTime = asaa.SpecialActionStartTime,
                                         endTime = asaa.SpecialActionEndTime,
                                         //officeId = asaa.SpecialActionOfficeId,
                                         //officeName = asaa.SpecialActionOfficeOldName,
                                         actionClassPlanId = asaa.SpecialActionActionClassPlanid,//主要用来取专项行动名称
                                         actionGroupTeamId = a.ActionScoreActionGroupTeamId,
                                         actionGroupTeamName = a.ActionScoreActionGroupTeamName,
                                         //a.ActionScoreTarget,//单个专项行动目标分
                                         scoreReality = a.ActionScoreReality,//专项行动得分
                                     }
                        ).ToList();
                    var scoreInfoList = (from a in scoreInfo
                                         join sa in officeInfoList on a.actionGroupTeamId equals sa.OfficeTeamTeam into asa
                                         from asaa in asa.DefaultIfEmpty()
                                         select new
                                         {
                                             actionId = a.actionId,
                                             startTime = a.startTime,
                                             endTime = a.endTime,
                                             officeId = asaa.OfficeTeamOffice,
                                             officeName = asaa.OfficeTeamOffice.HasValue ? officeInfoList.Where(o => o.OfficeTeamOffice == asaa.OfficeTeamOffice).Count() > 0 ?
                                             officeList.Where(o => o.officeId == asaa.OfficeTeamOffice).FirstOrDefault().officeName : null : null,
                                             actionClassPlanId = a.actionClassPlanId,//主要用来取专项行动名称
                                             actionGroupTeamId = a.actionGroupTeamId,
                                             actionGroupTeamName = a.actionGroupTeamName,
                                             //a.ActionScoreTarget,//单个专项行动目标分
                                             scoreReality = a.scoreReality,//专项行动得分
                                         }
                                   ).ToList();
                    //处室过滤，因为涉及到组别处室过滤
                    if (groupOfficeId.HasValue)
                    {
                        scoreInfoList = scoreInfoList.Where(s => s.officeId == groupOfficeId).ToList();

                    }

                    //标题栏，获取专项行动列表，因为目前展示标题不存在起始时间，所以可以这样用
                    var classPlanIds = specialActionDataList.Select(x => x.SpecialActionActionClassPlanid).ToList();
                    //var plianNameList = db.ActionClassPlans.Where(x => classPlanIds.Contains(x.ActionClassPlanId))
                    //    .Select(x=>new {name=x.ActionClassPlanName,id=x.ActionClassPlanId }).Distinct().ToList();
                    //因新需求取消过滤 20220311
                    var plianNameList = db.ActionClassPlans.Select(x => new { name = x.ActionClassPlanName, id = x.ActionClassPlanId }).Distinct().ToList();
                    if (scoreInfoList.Count() > 0)
                    {
                        //先按组别分组
                        var resultInfo = scoreInfoList.GroupBy(tempGroup => new
                        {
                            tempGroup.actionGroupTeamId,
                            tempGroup.actionGroupTeamName
                        }).Select(tempGroup => new
                        {
                            actionGroupTeamId = tempGroup.Key.actionGroupTeamId,
                            actionGroupTeamName = tempGroup.Key.actionGroupTeamName,
                            //再按处室分组
                            office = tempGroup.GroupBy(o => new
                            {
                                o.officeId,
                                o.officeName
                            }).Select(officeGorup => new
                            {
                                officeId = officeGorup.Key.officeId,
                                offName = officeGorup.Key.officeName,
                                //当能匹配到对应处室信息时，匹配他处室的目标分，当不存在时，返回空
                                officeScoreTarget = (officeInfoList.Where(x => x.OfficeTeamOffice == officeGorup.Key.officeId
                                 && x.OfficeTeamTeam == tempGroup.Key.actionGroupTeamId
                                 && x.OfficeTeamYear == year).Count() > 0 ?
                                              officeInfoList.Where(x => x.OfficeTeamOffice == officeGorup.Key.officeId
                                               && x.OfficeTeamTeam == tempGroup.Key.actionGroupTeamId
                                               && x.OfficeTeamYear == year).FirstOrDefault().OfficeTeamSpecialNum : null),
                                //专项行动分值列表
                                specialActionInfo = officeGorup.Select(x => new
                                {
                                    classPlanId = x.actionClassPlanId,
                                    classPlanName = plianNameList.Where(p => p.id == x.actionClassPlanId).Count() > 0 ?
                                             plianNameList.Where(p => p.id == x.actionClassPlanId).FirstOrDefault().name : null,
                                    scoreReality = x.scoreReality,
                                }).ToList(),
                                ////计算总分
                                totalScore = officeGorup.Sum(x => x.scoreReality),
                            })
                        }).ToList();

                        //分页处理
                        if (pageIndex > -1)
                        {
                            return new
                            {
                                title = plianNameList,
                                list = resultInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                                count = resultInfo.Count(),
                            };
                        }
                        else
                        {
                            return new
                            {
                                title = plianNameList,
                                list = resultInfo,
                                count = resultInfo.Count(),
                            };
                        }
                    }
                    else
                    {
                        return new { status = false, msg = "未查到相关数据" };
                    }
                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }

        #endregion

        #region 典型案例统计 
        /// <summary>
        /// 典型案例，老结构，从用户关联取数据统计
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetTypicalCaseStatistics(JObject json)
        {
            try
            {
                dynamic js = json;
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;//年份
                }
                int? type = 3;
                if (js.type != null)
                {
                    type = js.type;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例,4直查案件）
                }

                Guid? officeId = js.officeId;//处室id
                string userNameKey = js.userNameKey;//执法人员关键字

                DateTime? startTime = js.startTime;//开始时间
                DateTime? endTime = js.endTime;//结束时间
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {

                    //取处室典型案例目标数
                    //因为处室详情里面带了年份，所以不需要从分组类别中取分组信息，如果需要则需要调整此块逻辑
                    var office = (from ot in db.OfficeTeams
                                  join o in db.Offices on ot.OfficeTeamOffice equals o.OfficeId into oto
                                  from otoa in oto.DefaultIfEmpty()
                                  where ot.OfficeTeamYear == year
                                  select new
                                  {
                                      otoa.OfficeName,
                                      otoa.OfficeLeader,
                                      otoa.OfficeId,
                                      ot.OfficeTeamClassicCaseQuantity,
                                      ot.OfficeTeamClassicCaseNum,
                                      ot.OfficeTeamDirectCaseQuantity,
                                      ot.OfficeTeamSpecialNum,
                                      ot.OfficeTeamTeam,
                                      ot.OfficeTeamYear
                                  }).ToList();
                    //处室id过滤
                    if (officeId.HasValue)
                    {
                        office = office.Where(o => o.OfficeId == officeId).ToList();
                    }

                    //if (office.)
                    //{

                    //}
                    //处室id列表
                    var officeIdList = office.Select(o => o.OfficeId).ToList();
                    //取人员列表,顺便处室过滤
                    var userLits = db.Users.Where(u => u.UserOffice.HasValue && officeIdList.Contains((Guid)u.UserOffice)).ToList();
                    //用户名关键字过滤
                    if (!string.IsNullOrEmpty(userNameKey))
                    {
                        userLits = userLits.Where(u => !string.IsNullOrEmpty(u.UserName) && u.UserName.Contains(userNameKey)).ToList();
                    }
                    //当用户列表

                    #region 另一种逻辑
                    //先找对应的分组id
                    //var groupId =( from ag in db.ActionGroups
                    //            join agt in db.ActionGroupTeams on ag.ActionGroupId equals agt.ActionGroupTeamGroup into agagt
                    //            from agagta in agagt.DefaultIfEmpty()
                    //            where ag.ActionGroupYear == year
                    //            select new
                    //            {
                    //                groupId = agagta.ActionGroupTeamId,//分组id
                    //                //groupName = agagta.ActionGroupTeamName,//分组名称
                    //            }).Select(x=>x.groupId).ToList();

                    //var office1 = from ot in db.OfficeTeams
                    //              join o in db.Offices on ot.OfficeTeamOffice equals o.OfficeId into oto
                    //              from otoa in oto.DefaultIfEmpty()
                    //              where ot.OfficeTeamTeam.HasValue && groupId.Contains((Guid)ot.OfficeTeamTeam)
                    //              select new
                    //              {
                    //                  otoa.OfficeName,
                    //                  otoa.OfficeLeader,
                    //                  otoa.OfficeId,
                    //                  ot.OfficeTeamClassicCaseQuantity,
                    //                  ot.OfficeTeamClassicCaseNum,
                    //                  ot.OfficeTeamDirectCaseQuantity,
                    //                  ot.OfficeTeamSpecialNum,
                    //                  ot.OfficeTeamTeam,
                    //                  ot.OfficeTeamYear
                    //              };



                    #endregion

                    //取个人典型案例数量，并按月统计

                    var additionalScoreInfo = db.AdditionalScores.Where(a => a.AdditionalScoreType == type).ToList();

                    if (startTime.HasValue)
                    {
                        additionalScoreInfo = additionalScoreInfo.Where(x => x.AdditionalScoreSendTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        additionalScoreInfo = additionalScoreInfo.Where(x => x.AdditionalScoreSendTime < endTime).ToList();
                    }
                    //
                    if (userLits.Count() > 0)
                    {

                        var info = from u in userLits
                                   join o in office on u.UserOffice equals o.OfficeId into uo
                                   from uoa in uo.DefaultIfEmpty()
                                   select new
                                   {
                                       userName = u.UserName,
                                       userId = u.UserId,
                                       officeId = uoa.OfficeId,
                                       officeName = uoa.OfficeName,
                                       targetsNumber = type == 3 ? uoa.OfficeTeamClassicCaseQuantity : uoa.OfficeTeamDirectCaseQuantity,
                                       monGourp = additionalScoreInfo.Where(a => a.AdditionalScoreUserId == u.UserId).
                                       GroupBy(a => a.AdditionalScoreSendTime.ToString("yyyy-MM"))
                                       .Select(a => new
                                       {
                                           time = a.Key,
                                           count = additionalScoreInfo.Where(x => x.AdditionalScoreSendTime.ToString("yyyy-MM") == a.Key && x.AdditionalScoreUserId == u.UserId)
                                           .Count()
                                       }),
                                       total = additionalScoreInfo.Where(a => a.AdditionalScoreUserId == u.UserId).Count()

                                   };
                        return info;
                    }
                    else
                    {
                        return "未找到用户信息";

                    }

                    //var userIdsList = userLits.Select(u => u.UserId).ToList();
                    //additionalScoreInfo = additionalScoreInfo.Where(x => userIdsList.Contains(x.AdditionalScoreUserId)).ToList();
                    //合并
                    //var info=from u in userLits
                    //join u


                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 典型案例,直查案件，通过type进行数据区分，统计人员从数据中分类
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetTypicalCaseStatisticsNew(JObject json)
        {
            try
            {
                dynamic js = json;
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）
                }
                int? type = 3;
                if (js.type != null)
                {
                    type = js.type;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）

                }
                Guid? officeId = js.officeId;//处室id
                //string userNameKey = js.userNameKey;//执法人员关键字
                //DateTime? startTime = js.startTime == null ? DateTime.Parse(year + "-01-01 00:00") : js.startTime;//开始时间，年初
                //DateTime? endTime = js.endTime == null ? DateTime.Parse((year + 1) + "-01-01 00:00") : js.endTime;//结束时间,下一年年末
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var dataList = additionalScoreDal.getAdditionalScoreData(json);

                    //取处室典型案例目标数

                    //因为所有过滤都已经在数据表中了做了留底，所以从数据中直接过滤
                    //var dataList = db.AdditionalScores.Where(a => a.AdditionalScoreType == type).ToList();
                    //数据过滤---基础部分
                    //if (startTime.HasValue)
                    //{
                    //    dataList = dataList.Where(x => x.AdditionalScoreStartTime >= startTime).ToList();
                    //}
                    //if (endTime.HasValue)
                    //{
                    //    dataList = dataList.Where(x => x.AdditionalScoreStartTime < endTime).ToList();
                    //}
                    //数据过滤--查询部分
                    //需要拿当前处室的目标分
                    var officeInfoList = db.OfficeTeams.Where(o => o.OfficeTeamYear == year).ToList();
                    if (officeId.HasValue)
                    {
                        officeInfoList = officeInfoList.Where(o => o.OfficeTeamOffice == officeId).ToList();
                        dataList = dataList.Where(d => d.AdditionalScoreOfficeId == officeId).ToList();
                    }
                    //if (!string.IsNullOrEmpty(userNameKey))
                    //{
                    //    dataList = dataList.Where(d => !string.IsNullOrEmpty(d.AdditionalScoreUserOldName) && d.AdditionalScoreUserOldName.Contains(userNameKey)).ToList();
                    //}



                    if (dataList.Count() > 0)
                    {

                        //还是需要关联处室，案例目标数
                        var resultInfo = from d in dataList
                                         group d by
                                         new
                                         {
                                             d.AdditionalScoreUserOldName,
                                             d.AdditionalScoreUserId,
                                             d.AdditionalScoreOfficeId,
                                             d.AdditionalScoreOfficeOldName
                                         }
                                         into a
                                         select new
                                         {
                                             userName = a.Key.AdditionalScoreUserOldName,
                                             userId = a.Key.AdditionalScoreUserId,
                                             officeId = a.Key.AdditionalScoreOfficeId,
                                             officeName = a.Key.AdditionalScoreOfficeOldName,
                                             //目标数，比较特殊，需要通过类型判断
                                             targetsNumber = officeInfoList.Where(x => x.OfficeTeamOffice == a.Key.AdditionalScoreOfficeId).Count() == 0 ? null :
                                             type == 3 ?
                                             officeInfoList.Where(x => x.OfficeTeamOffice == a.Key.AdditionalScoreOfficeId).FirstOrDefault().OfficeTeamClassicCaseQuantity :
                                             officeInfoList.Where(x => x.OfficeTeamOffice == a.Key.AdditionalScoreOfficeId).FirstOrDefault().OfficeTeamDirectCaseQuantity,
                                             monGourp = dataList.Where(d => d.AdditionalScoreOfficeOldName == a.Key.AdditionalScoreOfficeOldName &&
                                                 d.AdditionalScoreUserId == a.Key.AdditionalScoreUserId &&
                                                 d.AdditionalScoreOfficeId == a.Key.AdditionalScoreOfficeId &&
                                                 d.AdditionalScoreOfficeOldName == a.Key.AdditionalScoreOfficeOldName)
                                             .GroupBy(d => d.AdditionalScoreSendTime.ToString("yyyy-MM"))
                                             .Select(d => new
                                             {
                                                 time = d.Key,
                                                 count = d.Where(x => x.AdditionalScoreSendTime.ToString("yyyy-MM") == d.Key).Count()
                                             }),
                                             total = dataList.Where(d => d.AdditionalScoreOfficeOldName == a.Key.AdditionalScoreOfficeOldName &&
                                                 d.AdditionalScoreUserId == a.Key.AdditionalScoreUserId &&
                                                 d.AdditionalScoreOfficeId == a.Key.AdditionalScoreOfficeId &&
                                                 d.AdditionalScoreOfficeOldName == a.Key.AdditionalScoreOfficeOldName).Count()
                                         };
                        //return resultInfo;
                        //分页处理
                        if (pageIndex > -1)
                        {
                            return new
                            {
                                list = resultInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                                count = resultInfo.Count(),
                            };
                        }
                        else
                        {
                            return new
                            {
                                list = resultInfo,
                                count = resultInfo.Count(),
                            };
                        }
                    }
                    else
                    {
                        return new { status = false, msg = "未查到相关数据" };
                    }
                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }


        #endregion

        #region 量化评估统计
        //筛选条件 时间，处室，组别，人员
        //拆分，将每类数据的处室，分组，用户先拆分出来

        /// <summary>
        /// 量化评估统计
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetQuantitativeAssessment(JObject json)
        {
            try
            {
                //各种筛选条件
                dynamic js = json;
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）
                }
                //类型不需要传，因为要统计所有类型
                Guid? groupId = js.groupId;//组别id
                Guid? groupOfficeId = js.groupOfficeId;//处室id
                string userNameKey = js.userNameKey;//执法人员关键字
                Guid? userId = js.userId;//人员id
                DateTime? startTime = js.startTime == null ? DateTime.Parse(year + "-01-01 00:00") : js.startTime;//开始时间，年初
                DateTime? endTime = js.endTime == null ? DateTime.Parse((year + 1) + "-01-01 00:00") : js.endTime;//结束时间,下一年年末
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                //各个数据都单独获取，获取过滤完，再组装
                using (var db = new NingBoServeContext())
                {
                    #region 数据通用关联部分

                    //所有处室信息
                    var officeList = db.Offices.Select(o => new { officeId = o.OfficeId, officeName = o.OfficeName }).ToList();
                    //如何匹配组别信息
                    //拿处室专项目标分
                    var officeInfoList = db.OfficeTeams.Where(o => o.OfficeTeamYear == year).Select(o => new
                    {
                        officeId = o.OfficeTeamOffice,
                        teamId = o.OfficeTeamTeam,
                        officeScoreTarget = o.OfficeTeamSpecialNum,
                        caseNum = o.OfficeTeamClassicCaseNum,
                        caseQuantity = o.OfficeTeamClassicCaseQuantity,
                        directCaseQuantity = o.OfficeTeamDirectCaseQuantity,

                    }).ToList();
                    //组别分组列表
                    var groupTempList = (from a in db.ActionGroupTeams
                                         join b in db.ActionGroups on a.ActionGroupTeamGroup equals b.ActionGroupId into ab
                                         from aba in ab.DefaultIfEmpty()
                                         where aba.ActionGroupYear == year
                                         select new
                                         {
                                             groupId = a.ActionGroupTeamId,
                                             groupName = a.ActionGroupTeamName,
                                         }
                                        ).Distinct().ToList();
                    //目标和处室关联分组信息
                    //var officeTarget = db.OfficeTeams.Where(o => o.OfficeTeamYear == year).ToList();
                    //if (groupOfficeId.HasValue)
                    //{
                    //    officeInfoList = officeInfoList.Where(o => o.officeId == groupOfficeId).ToList();
                    //    //officeTarget = officeTarget.Where(o => o.OfficeTeamOffice == officeId).ToList();
                    //}

                    //用户目标分
                    var userInfoList = db.UserScores.Where(o => o.UserScoreYear == year).
                        Select(u => new
                        {
                            userId = u.UserScoreUser,
                            userScoreNumber = u.UserScoreNumber,
                        }).ToList();
                    #endregion



                    #region 专项行动部分，即处室部门
                    //获取专项行动数据（存在分组和处室列表）
                    var specialActionDataList = specialActionDal.getSpecialActionData(json);
                    //根据专项行动获取打分专项行动打分数据
                    var saIds = specialActionDataList.Select(s => s.SpecialActionId).Distinct().ToList();
                    var actionScoreDataList = specialActionDal.getActionScoresData(saIds, json);
                    //先将数据组装成理想状态，即组装成专项行动统计格式，即单条记录带处室和用户,数据逻辑问题
                    var actionScoreList =(from a in actionScoreDataList
                                           join sa in specialActionDataList on a.ActionScoreActionId equals sa.SpecialActionId into asa
                                           from asaa in asa.DefaultIfEmpty()
                                           select new
                                           {
                                               actionId = asaa.SpecialActionId,
                                               startTime = asaa.SpecialActionStartTime,
                                               endTime = asaa.SpecialActionEndTime,
                                               //officeId = asaa.SpecialActionOfficeId,
                                               //officeName = asaa.SpecialActionOfficeOldName,
                                               actionClassPlanId = asaa.SpecialActionActionClassPlanid,//主要用来取专项行动名称
                                               groupTeamId = a.ActionScoreActionGroupTeamId,
                                               groupTeamName = a.ActionScoreActionGroupTeamName,
                                               //a.ActionScoreTarget,//单个专项行动目标分
                                               scoreReality = a.ActionScoreReality,//专项行动得分
                                           }
                  ).ToList();
                    #region old，多处室存在异常
                    //var actionScoreInfoList = (from a in actionScoreList
                    //                            join sa in officeInfoList on a.groupTeamId equals sa.teamId 
                    //                           into asa
                    //                           from asaa in asa.DefaultIfEmpty()
                    //                           select new
                    //                           {
                    //                               actionId = a.actionId,
                    //                               startTime = a.startTime,
                    //                               endTime = a.endTime,
                    //                               officeId = asaa.officeId,
                    //                               officeName = asaa.officeId.HasValue ? officeList.Where(o => o.officeId == asaa.officeId).Count() > 0 ?
                    //                               officeList.Where(o => o.officeId == asaa.officeId).FirstOrDefault().officeName : null : null,
                    //                               actionClassPlanId = a.actionClassPlanId,//主要用来取专项行动名称
                    //                               groupTeamId = a.groupTeamId,
                    //                               groupTeamName = a.groupTeamName,
                    //                               //a.ActionScoreTarget,//单个专项行动目标分
                    //                               scoreReality = a.scoreReality,//专项行动得分
                    //                           }
                    //               ).ToList();
                    #endregion
                    var actionScoreInfoList = actionScoreList.Count()>0?(from o in officeInfoList
                                               join a in actionScoreList on o.teamId equals a.groupTeamId
                                              into oa
                                               from oao in oa.DefaultIfEmpty()
                                               select new
                                               {
                                                   actionId = oao.actionId,
                                                   startTime = oao.startTime,
                                                   endTime = oao.endTime,
                                                   officeId = o.officeId,
                                                   officeName = o.officeId.HasValue ? officeList.Where(o => o.officeId == o.officeId).Count() > 0 ?
                                                   officeList.Where(o => o.officeId == o.officeId).FirstOrDefault().officeName : null : null,
                                                   actionClassPlanId = oao.actionClassPlanId,//主要用来取专项行动名称
                                                   groupTeamId = oao.groupTeamId,
                                                   groupTeamName = oao.groupTeamName,
                                                   //a.ActionScoreTarget,//单个专项行动目标分
                                                   scoreReality = oao.scoreReality,//专项行动得分
                                               }
                                   ).ToList():null;
                    //处室过滤，因为涉及到组别处室过滤
                    if (groupOfficeId.HasValue&& actionScoreInfoList!=null)
                    {
                        actionScoreInfoList = actionScoreInfoList.Where(s => s.officeId == groupOfficeId).ToList();

                    }
                    //专项行动没有人员
                    #endregion


                    #region 环境问题部分，即个人数据部分
                    //取环境问题数据（存在处室和用户列表）
                    var problemDataList = actionProblemDal.GetActionProblemsData(json);
                    //只拿专项行动中包含的环境问题
                    problemDataList = problemDataList.Where(a => saIds.Contains(a.ActionProblemSpecialActionId)).ToList();
                    var problemIds = problemDataList.Select(s => s.ActionProblemId).Distinct().ToList();
                    var problemScoreDataList = (from p in db.ProblemScores
                                                join u in db.Users on p.ProblemScoreUserId equals u.UserId into pu
                                                from pua in pu.DefaultIfEmpty()
                                                where problemIds.Contains(p.ProblemScoreProblemId)
                                                select new
                                                {
                                                    officeId = pua.UserOffice.HasValue ? pua.UserOffice : null,
                                                    userId = p.ProblemScoreUserId,
                                                    userName = p.ProblemScoreUserOldName,
                                                    real = p.ProblemScoreReal,
                                                    problemId = p.ProblemScoreProblemId
                                                }
                                             ).ToList();
                    if (groupOfficeId.HasValue)
                    {
                        problemScoreDataList = problemScoreDataList.Where(s => s.officeId == groupOfficeId).ToList();
                    }
                    if (userId.HasValue)
                    {
                        problemScoreDataList = problemScoreDataList.Where(s => s.userId == userId).ToList();
                    }
                    if (!string.IsNullOrEmpty(userNameKey))
                    {
                        problemScoreDataList = problemScoreDataList.Where(s => string.IsNullOrEmpty(s.userName) && s.userName.Contains(userNameKey)).ToList();
                    }
                    //拼装数据，将关联处室，打分信息，环境问题做关联，专项行动下面同一个问题还需要做合并
                    var problemScoreInfoList = (from s in problemScoreDataList
                                                join p in problemDataList on s.problemId equals p.ActionProblemId into sp
                                                from spa in sp.DefaultIfEmpty()
                                                select new
                                                {
                                                    groupTeamId = spa.ActionProblemActionGroupTeamId,//分组id
                                                    groupTeamName = spa.ActionProblemActionGroupTeamName,//分组名称
                                                    officeId = s.officeId,//处室id
                                                                          //先组装处室名称，使数据结构统一
                                                    officeName = officeList.Where(o => o.officeId == s.officeId).Count() > 0 ?
                                                    officeList.Where(o => o.officeId == s.officeId).FirstOrDefault().officeName : null,

                                                    userId = s.userId,//用户id
                                                    userName = s.userName,//用户名称
                                                    real = s.real,//单问题得分
                                                    problemId = s.problemId,//问题id
                                                    specialActionId = spa.ActionProblemSpecialActionId,//专项行动id
                                                }
                        ).ToList();
                    if (groupId.HasValue)
                    {
                        problemScoreInfoList = problemScoreInfoList.Where(a => a.groupTeamId == groupId).ToList();
                    }

                    #endregion


                    #region 附加分数据
                    //获取附加分行动数据
                    var additionalScoreataList = additionalScoreDal.getAdditionalScoreData(json);
                    //给附加分进行分类，便于后期统计
                    var additionalScoreDataListInGourp = (from a in additionalScoreataList
                                                          join o in officeInfoList on a.AdditionalScoreOfficeId equals o.officeId into ao
                                                          from aoa in ao.DefaultIfEmpty()
                                                          select new
                                                          {
                                                              officeId = a.AdditionalScoreOfficeId,
                                                              officeName = a.AdditionalScoreOfficeOldName,
                                                              userId = a.AdditionalScoreUserId,
                                                              userName = a.AdditionalScoreUserOldName,
                                                              //aoa.OfficeTeamTeam,
                                                              groupTeamId = aoa.teamId.HasValue ? aoa.teamId : null,
                                                              groupTeamName = aoa.teamId.HasValue ?
                                                              groupTempList.Where(g => g.groupId == aoa.teamId).Count() > 0 ?
                                                              groupTempList.Where(g => g.groupId == aoa.teamId).FirstOrDefault().groupName : null : null,
                                                              score = a.AdditionalScoreScore,
                                                              type = a.AdditionalScoreType,
                                                              id = a.AdditionalScoreId,
                                                          }
                                          ).ToList();
                    if (groupId.HasValue)
                    {
                        additionalScoreDataListInGourp = additionalScoreDataListInGourp.Where(a => a.groupTeamId == groupId).ToList();
                    }
                    if (groupOfficeId.HasValue)
                    {
                        additionalScoreDataListInGourp = additionalScoreDataListInGourp.Where(a => a.officeId == groupOfficeId).ToList();
                    }
                    //获取所有赋分的主表id清单
                    var MainIdsList = additionalScoreDataListInGourp.Select(a => a.id).ToList();
                    //典型案例
                    var additionalScoreType3DataList = additionalScoreDataListInGourp.Where(a => a.type == 3).ToList();
                    var subType3DataList = db.AdditionalScoreSubs.Where(a => MainIdsList.Contains(a.AdditionalScoreSubMainId) && a.AdditionalScoreSubMainType == 3).ToList();

                    //直查案件
                    var additionalScoreType4DataList = additionalScoreDataListInGourp.Where(a => a.type == 4).ToList();
                    var subType4DataList = db.AdditionalScoreSubs.Where(a => MainIdsList.Contains(a.AdditionalScoreSubMainId) && a.AdditionalScoreSubMainType == 4).ToList();
                    //特别赋分
                    var additionalScoreType1DataList = additionalScoreDataListInGourp.Where(a => a.type == 1).ToList();
                    var subType1DataList = db.AdditionalScoreSubs.Where(a => MainIdsList.Contains(a.AdditionalScoreSubMainId) && a.AdditionalScoreSubMainType == 1).ToList();

                    ////获取所有特别加分的副办记录
                    //var subDataList = db.AdditionalScoreSubs.Where(a => MainIdsList.Contains(a.AdditionalScoreSubMainId)).ToList();

                    #endregion

                    //组装分组结构
                    var groupInfo = new List<Tuple<Guid?, string, Guid?, string, Guid?, string>>();
                    if (actionScoreInfoList!=null)
                    {
                        foreach (var actionScore in actionScoreInfoList)
                        {
                            groupInfo.Add(new(actionScore.groupTeamId, actionScore.groupTeamName, actionScore.officeId, actionScore.officeName, null, null));
                        }
                    }
                 
                    foreach (var problemScore in problemScoreInfoList)
                    {
                        groupInfo.Add(new(problemScore.groupTeamId, problemScore.groupTeamName, problemScore.officeId, problemScore.officeName, problemScore.userId, problemScore.userName));
                    }
                    foreach (var additionalScore in additionalScoreDataListInGourp)
                    {
                        groupInfo.Add(new(additionalScore.groupTeamId, additionalScore.groupTeamName, additionalScore.officeId, additionalScore.officeName, additionalScore.userId, additionalScore.userName));
                    }

                    groupInfo = groupInfo.Where(g => g.Item5.HasValue && g.Item1.HasValue && g.Item3.HasValue).Distinct().ToList();
                    if (groupInfo.Count() > 0)
                    {
                        var info = groupInfo.GroupBy(teamData => new
                        { //第一次按组别分组
                            groupTeamId = teamData.Item1,
                            groupTeamName = teamData.Item2
                        })
                            .Select(teamData => new
                            {
                                //分组结果
                                groupTeamId = teamData.Key.groupTeamId,
                                groupTeamName = teamData.Key.groupTeamName,
                                office = teamData.GroupBy(officeData => new
                                { //再按处室分组
                                    officeId = officeData.Item3,
                                    officeName = officeData.Item4
                                }).Select(officeData => new
                                {
                                    //处室分组结果，并取处室得分
                                    officeId = officeData.Key.officeId,
                                    officeName = officeData.Key.officeName,
                                    officeTarget = officeInfoList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                                    officeInfoList.Where(o => o.officeId == officeData.Key.officeId).FirstOrDefault() : null,
                                    //计算处室专项行动分
                                    officeSpecialAction = actionScoreInfoList==null?null: (actionScoreInfoList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                                    actionScoreInfoList.Where(o => o.officeId == officeData.Key.officeId).Sum(o => o.scoreReality) : null),
                                    //计算典型案例
                                    officeCaseCount = additionalScoreType3DataList.Where(o => o.officeId == officeData.Key.officeId).Count(),
                                    officeCaseNum = additionalScoreType3DataList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                                    additionalScoreType3DataList.Where(o => o.officeId == officeData.Key.officeId).Sum(o => o.score) : null,
                                    //计算直查案件
                                    officeDirectCount = additionalScoreType4DataList.Where(o => o.officeId == officeData.Key.officeId).Count(),
                                    officeDirectCaseNum = additionalScoreType4DataList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                                    additionalScoreType4DataList.Where(o => o.officeId == officeData.Key.officeId).Sum(o => o.score) : null,
                                    user = officeData.GroupBy(userData => new
                                    {
                                        //再按用户分组，算个人总分
                                        userId = userData.Item5,
                                        userName = userData.Item6
                                    }).Select(userData => new
                                    {
                                        //个人得分
                                        userId = userData.Key.userId,
                                        userName = userData.Key.userName,
                                        //获取个人目标分
                                        //未设置目标分该如何处理
                                        userScoreNumber = userInfoList.Where(u => u.userId == userData.Key.userId).Count() > 0 ?
                                        userInfoList.Where(u => u.userId == userData.Key.userId).FirstOrDefault().userScoreNumber.HasValue ?
                                        userInfoList.Where(u => u.userId == userData.Key.userId).FirstOrDefault().userScoreNumber : null : null,
                                        //环境问题分计算
                                        UserScore = problemScoreDataList.Where(u => u.userId == userData.Key.userId).Count() > 0 ?
                                        problemScoreDataList.Where(u => u.userId == userData.Key.userId).Sum(u => u.real) : null,
                                        //直查案件得分
                                        #region 直查案件得分
                                        userDirectNum =
                                        //当主办副办其中有一个存在记录时
                                        additionalScoreType4DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        ||
                                        subType4DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                        (
                                        //当主表存在数据时
                                        (additionalScoreType4DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        ?
                                        additionalScoreType4DataList.Where(o => o.userId == userData.Key.userId).Sum(o => o.score) : 0)
                                        +
                                        //当子表存在数据时
                                        (decimal)(subType4DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                        subType4DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Sum(s => s.AdditionalScoreSubReal) : 0)
                                        )
                                        : null,
                                        #endregion

                                        //典型案例
                                        #region 典型案例得分
                                        userCaseNum =
                                        additionalScoreType3DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        || subType3DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                        (
                                        //当主表存在数据时
                                        (additionalScoreType3DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        ?
                                        additionalScoreType3DataList.Where(o => o.userId == userData.Key.userId).Sum(o => o.score) : 0)
                                        +
                                        //当子表存在数据时
                                        (decimal)(subType3DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                        subType3DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Sum(s => s.AdditionalScoreSubReal) : 0)
                                        )
                                        : null,
                                        #endregion

                                        //特别赋分
                                        #region 特别赋分
                                        userSpecialNum =
                                        additionalScoreType1DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        || subType1DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                         (
                                        //当主表存在数据时
                                        (additionalScoreType1DataList.Where(o => o.userId == userData.Key.userId).Count() > 0
                                        ?
                                        additionalScoreType1DataList.Where(o => o.userId == userData.Key.userId).Sum(o => o.score) : 0)
                                        +
                                        (decimal)(subType1DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0
                                        ?
                                        subType1DataList.Where(s => s.AdditionalScoreSubUserId == userData.Key.userId).Sum(s => s.AdditionalScoreSubReal) : 0)
                                        ) : null,
                                        #endregion
                                    })
                                })
                            }
                            );
                        return info;
                    }
                    else
                    {
                        return new { status = false, msg = "未查到相关数据" };

                    }
                }


            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }


        #endregion

        #region 五类案件统计
        public object GetMilieuPunishStatistics(JObject json)
        {
            try
            {
                dynamic js = json;
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;
                }
                string areaName = js.areaName;//区域名称
                Guid? areaId = js.areaId;//区域id
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                //获取数据
                using (var db = new NingBoServeContext())
                {
                    var dataList = (from m in db.MilieuPunishes
                                    where m.MilieuPunishTime.Value.Year == year
                                    select new
                                    {
                                        areaName = m.MilieuPunishAreaName,//区域名称
                                        areaId = m.MilieuPunishAreaId,//区域id
                                        enterprise = m.MilieuPunishEnterprise,//企业名称
                                        summary = m.MilieuPunishSummary,//案由
                                        amount = m.MilieuPunishAmount,//处罚金额
                                        caseType = m.MilieuPunishCaseType,//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                                        time = m.MilieuPunishTime,//填报时间
                                        mon = m.MilieuPunishTime.HasValue ? m.MilieuPunishTime.Value.ToString("yyyyMM") : null,
                                    }
                             ).ToList();
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        dataList = dataList.Where(x => x.areaName == areaName).ToList();
                    }
                    if (areaId.HasValue)
                    {
                        dataList = dataList.Where(x => x.areaId == areaId).ToList();
                    }
                    if (dataList.Count > 0)
                    {
                        var resultInfo = dataList.GroupBy(monData => new
                        { //第一次按月时间分组
                            mon = monData.mon,
                        }).Select(monData => new
                        {
                            mon = monData.Key.mon,
                            caseList = monData.GroupBy(caseData => new
                            {
                                caseType = caseData.caseType,
                            }).Select(caseData => new
                            {
                                caseType = caseData.Key.caseType,
                                areaList = caseData.GroupBy(areaData => new
                                {
                                    areaName = areaData.areaName,
                                    areaId = areaData.areaId,
                                })
                                .Select(areaData => new
                                {
                                    areaName = areaData.Key.areaName,
                                    areaId = areaData.Key.areaId,
                                    count = areaData.Count(),
                                }
                                    )
                            })
                        }).ToList();
                        //分页处理
                        if (pageIndex > -1)
                        {
                            return new
                            {
                                list = resultInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                                count = resultInfo.Count(),
                            };
                        }
                        else
                        {
                            return new
                            {
                                list = resultInfo,
                                count = resultInfo.Count(),
                            };
                        }
                    }
                    else
                    {
                        return new { status = false, msg = "未查到相关数据" };

                    }

                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }

        }
        #endregion

        #region 执法量化直观图

        /// <summary>
        /// 执法量化直观图（个人部分）
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetUserIntuitiveMap(JObject json)
        {
            try
            {
                //接口不考虑跨年
                dynamic js = json;
                DateTime? startTime = js.startTime == null ? DateTime.Parse(DateTime.Now.Year + "-01-01 00:00") : js.startTime;//开始时间，年初
                DateTime? endTime = js.endTime == null ? DateTime.Parse(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-01 00:00") : js.endTime;//结束时间,下一年年末
                var year = startTime.HasValue ? startTime.Value.Year : DateTime.Now.Year;//主要用于取年数据
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                //获取数据
                using (var db = new NingBoServeContext())
                {
                    //计算总分
                    //基础信息列表
                    var userScoresList = db.UserScores.Where(u => u.UserScoreYear == year).ToList();

                    var userList = (from u in db.Users
                                    select new
                                    {
                                        userId = u.UserId,
                                        userName = u.UserName,
                                        officeId = u.UserOffice
                                    }
                                    ).ToList();
                    var officeList = (from o in db.Offices
                                      select new
                                      {
                                          officeId = o.OfficeId,
                                          officeName = o.OfficeName,
                                          officeLeader = o.OfficeLeader,
                                      }
                                    ).ToList();
                    var userIds = userList.Select(u => u.userId).ToList();
                    //先获取分数数据
                    #region 环境问题部分，即个人数据部分
                    //获取环境问题
                    var problemDataList = actionProblemDal.GetActionProblemsData(json);
                    var problemIds = problemDataList.Select(s => s.ActionProblemId).Distinct().ToList();
                    //获取环境问题对应打分数据，因为只涉及得分，所以只需要用户信息和得分
                    var problemScoreDataList = (from p in db.ProblemScores
                                                where problemIds.Contains(p.ProblemScoreProblemId)
                                                select new
                                                {
                                                    userId = p.ProblemScoreUserId,
                                                    userName = p.ProblemScoreUserOldName,
                                                    real = p.ProblemScoreReal,
                                                }
                                             ).ToList();

                    #endregion

                    #region 特殊赋分记录（包含特别赋分，直查案件，典型案例等）
                    //获取附加分行动数据
                    var additionalScoreataList = additionalScoreDal.getAdditionalScoreData(json);
                    //获取所有特别加分的副办记录
                    var MainIdsList = additionalScoreataList.Select(a => a.AdditionalScoreId).ToList();
                    var subDataList = db.AdditionalScoreSubs.Where(a => MainIdsList.Contains(a.AdditionalScoreSubMainId)).ToList();
                    #endregion

                    #region 计算个人完成率
                    var info = userList.GroupBy(officeData => new
                    {
                        //第一次先按处室分组
                        officeId = officeData.officeId
                    }).Select(officeData => new
                    {
                        //分组结果
                        officeId = officeData.Key.officeId,
                        officeName = officeData.Key.officeId.HasValue ?
                        (officeList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                        officeList.Where(o => o.officeId == officeData.Key.officeId).FirstOrDefault().officeName : null) : null,
                        officeLeader = officeData.Key.officeId.HasValue ?
                        (officeList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                        officeList.Where(o => o.officeId == officeData.Key.officeId).FirstOrDefault().officeLeader : null) : null,
                        userInfo = officeData.GroupBy(userData => new
                        {
                            //再按用户分组，算个人总分
                            userId = userData.userId,
                            userName = userData.userName
                        })
                         .Select(userData => new
                         {
                             userName = userData.Key.userName,
                             userId = userData.Key.userId,
                             targetScore = userScoresList.Where(u => u.UserScoreUser == userData.Key.userId).Count()>0?
                             userScoresList.Where(u => u.UserScoreUser == userData.Key.userId).FirstOrDefault().UserScoreNumber:0,
                             score =
                             //个人环境分
                             (
                             problemScoreDataList.Where(p => p.userId == userData.Key.userId).Count() > 0 ?
                             problemScoreDataList.Where(p => p.userId == userData.Key.userId).Sum(p => p.real) : 0
                             )
                             +
                             //个人赋分（包含特别赋分，直查案件，典型案例等）
                             (
                             additionalScoreataList.Where(p => p.AdditionalScoreUserId == userData.Key.userId).Count() > 0 ?
                             additionalScoreataList.Where(p => p.AdditionalScoreUserId == userData.Key.userId).Sum(p => p.AdditionalScoreScore) : 0
                             )
                             +
                             //个人赋分副办分数（包含特别赋分，直查案件，典型案例等）
                            (decimal)(
                             subDataList.Where(p => p.AdditionalScoreSubUserId == userData.Key.userId).Count() > 0 ?
                             subDataList.Where(p => p.AdditionalScoreSubUserId == userData.Key.userId).Sum(p => p.AdditionalScoreSubReal) : 0
                             )
                         }
                             )

                    }).ToList();
                    #endregion
                    return info;
                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }

        /// <summary>
        /// 执法量化直观图（处室部分）
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetOfficeIntuitiveMap(JObject json)
        {
            try
            {
                //接口不考虑跨年
                dynamic js = json;
                DateTime? startTime = js.startTime == null ? DateTime.Parse(DateTime.Now.Year + "-01-01 00:00") : js.startTime;//开始时间，年初
                DateTime? endTime = js.endTime == null ? DateTime.Parse(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-01 00:00") : js.endTime;//结束时间,下一年年末
                var year = startTime.HasValue ? startTime.Value.Year : DateTime.Now.Year;//主要用于取年数据
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                //获取数据
                using (var db = new NingBoServeContext())
                {
                    //计算总分
                    //基础信息列表
                    var officeScoresList = db.OfficeTeams.Where(u => u.OfficeTeamYear == year).ToList();
                    var officeList = (from o in db.Offices
                                      select new
                                      {
                                          officeId = o.OfficeId,
                                          officeName = o.OfficeName,
                                      }
                                    ).ToList();
                    //var officeIds = officeList.Select(u => u.officeId).ToList();
                    //获取分数数据
                    #region 专项行动部分，即处室部门
                    //获取专项行动数据（存在分组和处室列表）
                    var specialActionDataList = specialActionDal.getSpecialActionData(json);
                    //根据专项行动获取打分专项行动打分数据
                    var saIds = specialActionDataList.Select(s => s.SpecialActionId).Distinct().ToList();
                    var actionScoreDataList = specialActionDal.getActionScoresData(saIds, json);
                    //先将数据组装成理想状态，即组装成专项行动统计格式，即单条记录带处室和用户,数据逻辑问题
                    var actionScoreList = (from a in actionScoreDataList
                                           join sa in specialActionDataList on a.ActionScoreActionId equals sa.SpecialActionId into asa
                                           from asaa in asa.DefaultIfEmpty()
                                           select new
                                           {
                                               actionId = asaa.SpecialActionId,
                                               startTime = asaa.SpecialActionStartTime,
                                               endTime = asaa.SpecialActionEndTime,
                                               //officeId = asaa.SpecialActionOfficeId,
                                               //officeName = asaa.SpecialActionOfficeOldName,
                                               actionClassPlanId = asaa.SpecialActionActionClassPlanid,//主要用来取专项行动名称
                                               groupTeamId = a.ActionScoreActionGroupTeamId,
                                               groupTeamName = a.ActionScoreActionGroupTeamName,
                                               //a.ActionScoreTarget,//单个专项行动目标分
                                               scoreReality = a.ActionScoreReality,//专项行动得分
                                           }
                  ).ToList();
                
                    var actionScoreInfoList = actionScoreList.Count()>0?(from o in officeScoresList
                                               join a in actionScoreList on o.OfficeTeamTeam equals a.groupTeamId
                                              into oa
                                               from oao in oa.DefaultIfEmpty()
                                               select new 
                                               {
                                                   actionId = oao.actionId,
                                                   startTime = oao.startTime,
                                                   endTime = oao.endTime,
                                                   officeId = o.OfficeTeamOffice,
                                                   officeName = o.OfficeTeamOffice.HasValue ? officeList.Where(of => of.officeId == o.OfficeTeamOffice).Count() > 0 ?
                                                   officeList.Where(of => of.officeId == o.OfficeTeamOffice).FirstOrDefault().officeName : null : null,
                                                   actionClassPlanId = oao.actionClassPlanId,//主要用来取专项行动名称
                                                   groupTeamId = oao.groupTeamId,
                                                   groupTeamName = oao.groupTeamName,
                                                   //a.ActionScoreTarget,//单个专项行动目标分
                                                   scoreReality = oao.scoreReality,//专项行动得分
                                               }
                                   ).ToList():null;
                    #endregion

                    #region 特殊赋分记录（包含特别赋分，直查案件，典型案例等）
                    //获取附加分行动数据
                    var additionalScoreataList = additionalScoreDal.getAdditionalScoreData(json);
                    additionalScoreataList = additionalScoreataList.Where(a => a.AdditionalScoreType == 3).ToList();
                    #endregion
                    #region 计算处室完成率
                    var info = officeList.GroupBy(officeData => new
                    {
                        //处室分组
                        officeId = officeData.officeId,
                        officeName = officeData.officeName
                    }).Select(officeData => new
                    {
                        //分组结果
                        officeId = officeData.Key.officeId,
                        officeName = officeData.Key.officeName,
                        officeTarget = officeScoresList != null &&officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).Count() > 0 ?
                                    officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault() : null,
                        //targetScore = officeScoresList!=null|| officeScoresList.Where(a => a.OfficeTeamOffice == officeData.Key.officeId).Count() > 0 ?
                        //officeScoresList.Where(a => a.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault().OfficeTeamSpecialNum : 0,
                        targetScore = officeScoresList != null && officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).Count() > 0 ?
                                    (
                                    officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault().OfficeTeamSpecialNum.HasValue?
                                      officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault().OfficeTeamSpecialNum:0
                                    )
                                    +
                                    (
                                    officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault().OfficeTeamClassicCaseNum.HasValue ?
                                    officeScoresList.Where(o => o.OfficeTeamOffice == officeData.Key.officeId).FirstOrDefault().OfficeTeamClassicCaseNum:0
                                    )
                                    :0
                                  ,
                        score = actionScoreInfoList==null?0:
                        (
                        (
                        actionScoreInfoList.Where(a => a.officeId == officeData.Key.officeId).Count() > 0 ?
                        actionScoreInfoList.Where(a => a.officeId == officeData.Key.officeId).Sum(s => s.scoreReality):0
                        )
                        +
                        (
                        additionalScoreataList.Where(a=>a.AdditionalScoreOfficeId== officeData.Key.officeId).Count() > 0?
                        additionalScoreataList.Where(a => a.AdditionalScoreOfficeId == officeData.Key.officeId).Sum(a=>a.AdditionalScoreScore):0
                        )
                        )
                        //: 0)
                    }).ToList();
                    #endregion
                    return info;
                }
            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }

        /// <summary>
        /// 直查案件数量直观图部分
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object GetCountIntuitiveMap(JObject json) 
        {
            try
            {
                //接口不考虑跨年
                dynamic js = json;
                int type = js.type == null ? 4 : js.type;
                DateTime? startTime = js.startTime == null ? DateTime.Parse(DateTime.Now.Year + "-01-01 00:00") : js.startTime;//开始时间，年初
                DateTime? endTime = js.endTime == null ? DateTime.Parse(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-01 00:00") : js.endTime;//结束时间,下一年年末
                var year = startTime.HasValue ? startTime.Value.Year : DateTime.Now.Year;//主要用于取年数据
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                //获取数据
                using (var db = new NingBoServeContext()) 
                {
                    //基础信息部分
                    var userList = (from u in db.Users
                                    where u.UserOffice!=null 
                                    select new
                                    {
                                        userId = u.UserId,
                                        userName = u.UserName,
                                        officeId = u.UserOffice
                                    }
                                    ).ToList();
                    var officeList = (from o in db.Offices
                                      select new
                                      {
                                          officeId = o.OfficeId,
                                          officeName = o.OfficeName,
                                          officeLeader=o.OfficeLeader
                                      }
                                    ).ToList();
                    //var userIds = userList.Select(u => u.userId).ToList();
                    var data = db.AdditionalScores.Where(a => a.AdditionalScoreType==type
                    && a.AdditionalScoreSendTime>=startTime&& a.AdditionalScoreSendTime<endTime
                    ).ToList();
                    var mainIds = data.Select(d => d.AdditionalScoreId).ToList();

                    var dataSub = db.AdditionalScoreSubs.Where(a =>  a.AdditionalScoreSubMainType == type&& mainIds.Contains(a.AdditionalScoreSubMainId)).ToList();
                   
                    //var data = db.AdditionalScores.Where(a => userIds.Contains(a.AdditionalScoreUserId) && a.AdditionalScoreType == type).ToList();
                    //var dataSub = db.AdditionalScoreSubs.Where(a => userIds.Contains((Guid)a.AdditionalScoreSubUserId) && a.AdditionalScoreSubMainType == type).ToList();

                    #region 计算直查案件数
                    var info = userList.GroupBy(officeData => new
                    {
                        //第一次先按处室分组
                        officeId = officeData.officeId
                    }).Select(officeData => new
                    {
                        //分组结果
                        officeId = officeData.Key.officeId,
                        officeName = officeData.Key.officeId.HasValue ?
                        (officeList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                        officeList.Where(o => o.officeId == officeData.Key.officeId).FirstOrDefault().officeName : null) : null,
                        officeLeader = officeData.Key.officeId.HasValue ?
                        (officeList.Where(o => o.officeId == officeData.Key.officeId).Count() > 0 ?
                        officeList.Where(o => o.officeId == officeData.Key.officeId).FirstOrDefault().officeLeader : null) : null,
                        //officeCount =data.Where(a=>a.AdditionalScoreOfficeId== officeData.Key.officeId).Count(),//该字段存在问题，需要前端计算合并值
                        userInfo = officeData.GroupBy(userData => new
                        {
                            //再按用户分组
                            userId = userData.userId,
                            userName = userData.userName

                        })
                         .Select(userData => new
                         {
                             userName = userData.Key.userName,
                             userId = userData.Key.userId,
                             #region old 老方式不存在比例
                             //userMainCount = data.Where(a => a.AdditionalScoreUserId == userData.Key.userId).Count(),
                             //userSubCount = dataSub.Where(a => a.AdditionalScoreSubUserId == userData.Key.userId).Count(),
                             #endregion

                             #region 数据清单
                             //案件数量统计 - 目前的统计逻辑为“只统计直查案件的主办人案件数量”，
                             //需要调整为“统计直查案件的主办人及副办人案件数量，案件的数量根据
                             //1.若某案件主办为1人，副办为1人时，主办得到案件数量为0.7件，副办得到案件数量为0.3件；
                             //2.若某案件主办为1人，副办为2人时，主办得到案件数量为0.6件，副办每人各得案件数量为0.2件；副办人员不可多余2人”
                             //3.若无副办则记录数为1
                             
                             //主表计分
                             userCount = ( data.Where(d=>d.AdditionalScoreUserId== userData.Key.userId).Select(x=>new
                             {
                                 magnitude =
                                 dataSub.Where(s => s.AdditionalScoreSubMainId == x.AdditionalScoreId).Count()==0 ?
                                 //判断副办数量，当不存在副办时，主表数量记为1
                                 ((decimal)1.0)
                                 :
                                 (
                                 dataSub.Where(s => s.AdditionalScoreSubMainId == x.AdditionalScoreId).Count() == 1?
                                 //判断副办数量，当存在1条副办时，比例为0.7，2条时比例为0.6，目前不存在其他比例
                                 ((decimal)0.7)
                                 :
                                 ((decimal)0.6)
                                 )
                             }
                             ).Sum(s=>s.magnitude)//分值求和

                             //副办计分，既然能算出来，那就合并了，没必要由前端再去合并
                             + dataSub.Where(d => d.AdditionalScoreSubUserId == userData.Key.userId).Select(x => new
                             {
                                 //无数据，则不参与计算，有数据，则按主表id记录数量拆分比例
                                 magnitude =
                                 dataSub.Where(s => s.AdditionalScoreSubMainId == x.AdditionalScoreSubMainId).Count() == 1 ?
                                 //当该主办只存在一条副办记录时
                                 ((decimal)0.3)
                                 :
                                 //当该主办存在2条副办记录时，目前无其他情况
                                 ((decimal)0.2)
                             }
                             ).Sum(s => s.magnitude))

                             #endregion

                         }
                             )

                    }).ToList();
                    #endregion

                    return info;
                }

            }
            catch (Exception ex)
            {
                return new { status = false, msg = ex.Message };
            }
        }
        #endregion


    }
}
