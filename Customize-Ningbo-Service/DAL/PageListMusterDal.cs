using Customize_Ningbo_Service.Models.DataModels;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 统计用，查询列表加载类集合
    /// </summary>
    public class PageListMusterDal
    {
        private NingBoServeContext dbContext;
        DAL.AdditionalScoreDal additionalScoreDal;
        DAL.SpecialActionDAl specialActionDAl;
        DAL.ActionProblemDal actionProblemDal;
        DAL.ProblemScoreDal problemScoreDal;
        DAL.OfficeDal officeDal;
        DAL.SpecialActionDAl specialActionDal;

        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public PageListMusterDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
            additionalScoreDal = new DAL.AdditionalScoreDal(dbContext);
            specialActionDAl = new DAL.SpecialActionDAl(dbContext);
            actionProblemDal = new DAL.ActionProblemDal(dbContext);
            problemScoreDal = new DAL.ProblemScoreDal(dbContext);
            officeDal = new DAL.OfficeDal(dbContext);
            specialActionDal = new DAL.SpecialActionDAl(dbContext);
        }

        #region 典型案例过滤筛选
        /// <summary>
        /// 返回典型案例关联用户名列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> getAdditionalScoreUserList(JObject json)
        {
            try
            {
                var dataInfo = additionalScoreDal.getAdditionalScoreData(json);
                //同时过滤不为空的数据
                return dataInfo.Select(x => new { userName = x.AdditionalScoreUserOldName, userId = x.AdditionalScoreUserId }).Distinct().Where(x => !string.IsNullOrEmpty(x.userName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 返回典型案例关联处室列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> getAdditionalScoreOfficeList(JObject json)
        {
            try
            {
                var dataInfo = additionalScoreDal.getAdditionalScoreData(json);
                return dataInfo.Select(x => new { officeName = x.AdditionalScoreOfficeOldName, officeId = x.AdditionalScoreOfficeId }).Distinct().Where(x => !string.IsNullOrEmpty(x.officeName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion


        #region 处室专项查询过滤
        /// <summary>
        /// 返回专项行动汇总关联处室列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getSpecialActionOfficeList(JObject json)
        {
            try
            {
                var dataInfo = specialActionDAl.getSpecialActionData(json);
                return dataInfo.Select(x => new { officeName = x.SpecialActionOfficeOldName, officeId = x.SpecialActionOfficeId }).Distinct().Where(x => !string.IsNullOrEmpty(x.officeName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 返回专项行动关联组别名称和id
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getSpecialActionGourpTempList(JObject json)
        {
            try
            {
                var dataInfo = specialActionDAl.getSpecialActionData(json);
                var specialActionIds = dataInfo.Select(x => x.SpecialActionId).ToList();
                //过滤行动下面的打分数据
                var scoreDataList = specialActionDAl.getActionScoresData(specialActionIds, json);
                return scoreDataList.Select(x => new { groupTempName = x.ActionScoreActionGroupTeamName, groupTempId = x.ActionScoreActionGroupTeamId }).Distinct().Where(x => !string.IsNullOrEmpty(x.groupTempName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

        #region 个人总汇查询过滤
        /// <summary>
        /// 返回个人总汇分组列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getActionProblemGroupTempList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = actionProblemDal.GetActionProblemsData(json);
                //同时过滤不为空的数据
                return problemDataLits.Select(x => new { groupTeamName = x.ActionProblemActionGroupTeamName, groupTeamId = x.ActionProblemActionGroupTeamId }).Distinct().Where(x => !string.IsNullOrEmpty(x.groupTeamName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 返回个人总汇用户列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getActionProblemUserList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = actionProblemDal.GetActionProblemsData(json);
                var problemIds = problemDataLits.Select(p => p.ActionProblemId).ToList();
                var scoreDataList = problemScoreDal.GetProblemScoreData(json, problemIds);
                return scoreDataList.Select(s => new { userName = s.ProblemScoreUserOldName, userId = s.ProblemScoreUserId }).Distinct().Where(x => !string.IsNullOrEmpty(x.userName)).ToList();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 返回个人总汇处室列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getActionProblemOfficeList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = actionProblemDal.GetActionProblemsData(json);
                var problemIds = problemDataLits.Select(p => p.ActionProblemId).ToList();
                var scoreDataList = problemScoreDal.GetProblemScoreData(json, problemIds);
                var userIds = scoreDataList.Select(p => p.ProblemScoreUserId).ToList();
                var officeDataList = officeDal.GetOffices(json, userIds);
                return officeDataList.Select(s => new { officeName = s.OfficeName, officeId = s.OfficeId }).Distinct().Where(x => !string.IsNullOrEmpty(x.officeName)).ToList();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        #endregion


        #region 专项总汇
        /// <summary>
        /// 专项总汇数据分组列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getAggregateGroupTempList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = getAggregateData(json);
                //同时过滤不为空的数据
                return problemDataLits.Select(x => new { groupTeamName = x.Item2, groupTeamId = x.Item1 }).Distinct().Where(x => !string.IsNullOrEmpty(x.groupTeamName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        /// <summary>
        /// 获取专项行动用户列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getAggregateOfficeList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = getAggregateData(json);
                //同时过滤不为空的数据
                return problemDataLits.Select(x => new { officeName = x.Item4, officeId = x.Item3 }).Distinct().Where(x => !string.IsNullOrEmpty(x.officeName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取专项行动人员列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getAggregateUserList(JObject json)
        {
            try
            {
                //获取环境问题清单数据，先写逻辑后续再封装
                var problemDataLits = getAggregateData(json);
                //同时过滤不为空的数据
                return problemDataLits.Select(x => new { userName = x.Item6, userId = x.Item5 }).Distinct().Where(x => !string.IsNullOrEmpty(x.userName));
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取分组信息列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public List<Tuple<Guid?, string, Guid?, string, Guid?, string>> getAggregateData(JObject json)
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
 

                #endregion

                #region 专项行动部分，即处室部门
                //获取专项行动数据（存在分组和处室列表）
                var specialActionDataList = specialActionDal.getSpecialActionData(json);
                //根据专项行动获取打分专项行动打分数据
                var saIds = specialActionDataList.Select(s => s.SpecialActionId).Distinct().ToList();
                var actionScoreDataList = specialActionDal.getActionScoresData(saIds, json);
                //先将数据组装成理想状态，即组装成专项行动统计格式，即单条记录带处室和用户
                var actionScoreInfoList = (from a in actionScoreDataList
                                           join sa in specialActionDataList on a.ActionScoreActionId equals sa.SpecialActionId into asa
                                           from asaa in asa.DefaultIfEmpty()
                                           select new
                                           {
                                               actionId = asaa.SpecialActionId,
                                               startTime = asaa.SpecialActionStartTime,
                                               endTime = asaa.SpecialActionEndTime,
                                               officeId = asaa.SpecialActionOfficeId,
                                               officeName = asaa.SpecialActionOfficeOldName,
                                               actionClassPlanId = asaa.SpecialActionActionClassPlanid,//主要用来取专项行动名称
                                               groupTeamId = a.ActionScoreActionGroupTeamId,
                                               groupTeamName = a.ActionScoreActionGroupTeamName,
                                               //a.ActionScoreTarget,//单个专项行动目标分
                                               scoreReality = a.ActionScoreReality,//专项行动得分
                                           }
              ).ToList();
                //处室过滤，因为涉及到组别处室过滤
                if (groupOfficeId.HasValue)
                {
                    actionScoreInfoList = actionScoreInfoList.Where(s => s.officeId == groupOfficeId).ToList();

                }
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
                #endregion

                //组装分组结构
                var groupInfo = new List<Tuple<Guid?, string, Guid?, string, Guid?, string>>();
                foreach (var actionScore in actionScoreInfoList)
                {
                    groupInfo.Add(new(actionScore.groupTeamId, actionScore.groupTeamName, actionScore.officeId, actionScore.officeName, null, null));
                }
                foreach (var problemScore in problemScoreInfoList)
                {
                    groupInfo.Add(new(problemScore.groupTeamId, problemScore.groupTeamName, problemScore.officeId, problemScore.officeName, problemScore.userId, problemScore.userName));
                }
                foreach (var additionalScore in additionalScoreDataListInGourp)
                {
                    groupInfo.Add(new(additionalScore.groupTeamId, additionalScore.groupTeamName, additionalScore.officeId, additionalScore.officeName, additionalScore.userId, additionalScore.userName));
                }
                groupInfo = groupInfo.Where(g => g.Item5.HasValue).Distinct().ToList();
                if (groupId.HasValue)
                {
                    groupInfo = groupInfo.Where(s => s.Item1 == groupId).ToList();
                }
                if (groupOfficeId.HasValue)
                {
                    groupInfo = groupInfo.Where(s => s.Item3 == groupOfficeId).ToList();
                }
                if (userId.HasValue)
                {
                    groupInfo = groupInfo.Where(s => s.Item5 == userId).ToList();
                }
                if (!string.IsNullOrEmpty(userNameKey))
                {
                    groupInfo = groupInfo.Where(s => string.IsNullOrEmpty(s.Item6) && s.Item6.Contains(userNameKey)).ToList();
                }
                return groupInfo;
            }
           
        }
        #endregion

        #region 其他查询
        /// <summary>
        /// 按分组年份，查询用户列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public object getGroupTeamUser(JObject json)
        {
            try
            {
                dynamic js = json;
                //类型不需要传，因为要统计所有类型
                Guid? groupTeamId = js.groupTeamId;//组别id
                int year = DateTime.Now.Year;//年份
                if (js.year != null)
                {
                    year = js.year;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）
                }
                //获取组别id
                using (var db = new NingBoServeContext())
                {
                    var officeList= db.OfficeTeams.Where(o => o.OfficeTeamYear == year).ToList();
                    if (groupTeamId.HasValue)
                    {
                        officeList=officeList.Where(o => o.OfficeTeamTeam == groupTeamId).ToList();
                    }
                    var officeIds = officeList.Select(o => o.OfficeTeamOffice).ToList();

                    var userList = db.Users.Where(u => officeIds.Contains(u.UserOffice)).Select(u => new { userName = u.UserName, userId = u.UserId }).ToList();
                    return userList;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

    }
}
