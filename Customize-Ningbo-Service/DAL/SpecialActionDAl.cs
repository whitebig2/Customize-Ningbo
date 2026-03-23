using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 专项行动信息处理
    /// </summary>
    public class SpecialActionDAl
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public SpecialActionDAl(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 添加更新专项行动信息
        /// 只负责基础信息新增，绩效分部分在打分actionScoreDal类里面处理
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:专项行动记录id(new当更新时，传递旧id)，*actionClassPlanid:关联计划id,officeId:*处室关联id,*tartTime:开始时间,endTime:结束时间,basicRequire:基本要求}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> AddOrUpdateSpecialAction(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                Guid officeId = js.oficeId;//关联处室id
                using (var db = new NingBoServeContext())
                {
                    SpecialAction i = null;

                    if (rstate == "add") i = new SpecialAction();
                    else i = await (from u in db.SpecialActions
                                    where u.SpecialActionId == id
                                    select u).FirstOrDefaultAsync();

                    i.SpecialActionId = id;//专项行动记录id

                    i.SpecialActionActionClassPlanid = js.actionClassPlanid;//专项行动关联计划id
                    i.SpecialActionOfficeId = officeId;//关联处室id
                    //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                    i.SpecialActionOfficeOldName = js.officeOldName;//任务创建时，处室名称
                    i.SpecialActionOfficeLeaderId = js.officeLeaderId;//任务创建时，处室责任人id
                    i.SpecialActionOfficeLeaderName = js.officeLeaderName;//任务创建时，处室责任人姓名

                    i.SpecialActionStartTime = js.startTime;//开始时间
                    i.SpecialActionEndTime = js.endTime;//结束时间
                    i.SpecialActionBasicRequire = js.basicRequire;//基本要求
          
                    //当新增时，创建入库时间，当修改时，调整修改时间
                    if (rstate == "add") i.SpecialActionCreateTime = DateTime.Now;//创建时间
                    else i.SpecialActionUpdateTime = DateTime.Now;//更新时间

                    if (rstate == "add") db.SpecialActions.Add(i);

                    //带队领导，关联打分部分在打分类里处理，入库分组需要传递年份
                    
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取专项行动列表
        /// </summary>
        /// <param name="json">
        /// {type:关联类型(0专项行动,1特别赋分,2环境问题,3典型案例),key:搜索关键字(仅限计划标题),startTime:开始时间，endTime:结束时间，pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        ///  需要调整{count:数量,list:[{userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}]}
        /// </returns>
        public async Task<object> getSpecialActionList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)
                //过滤条件先做获取
                string key = js.key;
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                //分页应该放在外层？
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    //获取专项行动的数据
                    var t = await (from x in db.SpecialActions
                                   join a in db.ActionClassPlans on x.SpecialActionActionClassPlanid equals a.ActionClassPlanId into xa//关联的原因是因为需要进行数据过滤
                                   from xai in xa.DefaultIfEmpty()
                                   select new
                                   {
                                       specialActionId = x.SpecialActionId,
                                       planName = xai.ActionClassPlanName,
                                       planId=x.SpecialActionActionClassPlanid,
                                       //teamLeaderId=x.SpecialActionTeamLeaderId,
                                       startTime = x.SpecialActionStartTime,
                                       endTime = x.SpecialActionEndTime,
                                       officeId = x.SpecialActionOfficeId,
                                       basicRequire=x.SpecialActionBasicRequire,
                                       createTime = x.SpecialActionCreateTime,
                                       updateTime = x.SpecialActionUpdateTime,
                                   }).ToListAsync();
                    //数据条件过滤
                    if (!string.IsNullOrEmpty(key))
                    {
                        t = t.Where(x => x.planName.Contains(key)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        t = t.Where(x => x.startTime>=startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        t = t.Where(x => x.startTime < endTime).ToList();
                    }
                    //关联相关信息，如果优化的话，将返回结构固定，关键字查询放在外层

                    //先获取关联数据
                    //专项行动id列表
                    var ids = t.Select(x => x.specialActionId).ToList();
                    //获取文件列表
                    var fileList = db.UploadFiles.Where(x => ids.Contains(x.UploadFilesAssociateId) && x.UploadFilesAssociateType == type).ToList();
                    //相关绩效分列表,因为分组信息不多，所以做到一起关联查询 取所有分组信息的打分记录
                    //拼接数据需要所有的年度分组，所以取打分信息时，不考虑年份分组，只在展示时候才用到
                    var scoreList = (from s in db.ActionScores
                                     join gt in db.ActionGroupTeams on s.ActionScoreActionGroupTeamId equals gt.ActionGroupTeamId into sgt
                                     from sgta in sgt.DefaultIfEmpty()
                                     //join g in db.ActionGroups  on sgta.ActionGroupTeamGroup equals g.ActionGroupId into sgtag
                                     //from sgtaga in sgtag.DefaultIfEmpty()
                                     where ids.Contains(s.ActionScoreActionId)
                                     select new
                                     {
                                         actionId= s.ActionScoreActionId,//行动id
                                         actionScoreId= s.ActionScoreId,//打分记录id
                                         //year=sgtaga.ActionGroupYear,//分组年份
                                         groupTeamId =s.ActionScoreActionGroupTeamId,//分组id
                                         groupTeamName= sgta.ActionGroupTeamName,//分组名称
                                         reality= s.ActionScoreReality,//分组专项行动绩效分
                                         target= s.ActionScoreTarget//分组专项行动目标分
                                     }).ToList();
                    //var scoreList=dbContext.ActionScores.Where(x=>ids.Contains(x.ActionScoreActionId)).ToList();
                    //分组信息
                    //var groupIdList = scoreList.Select(s => s.ActionScoreActionGroupTeamId).Distinct().ToList();
                    //var groupList = dbContext.ActionGroupTeams.Where(x => groupIdList.Contains(x.ActionGroupTeamId)).ToList();
                    //关联处室 后续是否需要考虑处室过滤，领导过滤
                    var officeIds = t.Select(x => x.officeId).ToList();
                    //需要关联带队责任人姓名
                    var officeList = (from o in db.Offices
                                      join u in db.Users on o.OfficeLeader equals u.UserId into ou
                                      from oua in ou.DefaultIfEmpty()
                                      select new
                                      {
                                          officeId=o.OfficeId,
                                          officeName=o.OfficeName,
                                          officeDepart = o.OfficeDepart,
                                          officeLeaderId= o.OfficeLeader,
                                          officeLeaderName=oua.UserName,
                                          //oua.UserJob,//预留
                                          //oua.UserTel,//预留
                                      }
                                     ).ToList();
                        //db.Offices.Where(x => officeIds.Contains(x.OfficeId)).ToList();

                    //关联带队领导信息
      
                    var teamLeaderList=(from l in db.ActionLeaderss 
                                        join u in db.Users on l.ActionLeadersUserId equals u.UserId into lu
                                        from lua in lu.DefaultIfEmpty()
                                        where ids.Contains(l.ActionLeadersActionId)
                                        select new 
                                        {
                                            actionId=l.ActionLeadersActionId,//关联行动id
                                            userId=l.ActionLeadersUserId,//关联带队领导id
                                            userName = lua.UserName!=null?lua.UserName:null,//关联带队领导姓名
                                        }
                        ).ToList(); 

                    #region 旧逻辑，带队领导从处室中去取
                    //var officeList = (from o in db.OfficeTeams
                    //                  join a in db.ActionGroupTeams on o.OfficeTeamTeam equals a.ActionGroupTeamId into oa
                    //                  from oaa in oa.DefaultIfEmpty()
                    //                  join l in db.TeamLeaders on o.OfficeTeamTeam equals l.TeamLearderTeam into ol
                    //                  from ola in ol.DefaultIfEmpty()
                    //                  join of in db.Offices on o.OfficeTeamTeam equals of.OfficeId into ofo
                    //                  from ofoa in ofo.DefaultIfEmpty()
                    //                  join u in db.Users on ola.TeamLeaderUser equals u.UserId into olau
                    //                  from olaua in olau.DefaultIfEmpty()
                    //                  where o.OfficeTeamOffice .HasValue && officeIds.Contains(Guid.Parse(o.OfficeTeamOffice.ToString()))
                    //                  select new
                    //                  {
                    //                      officeId=o.OfficeTeamOffice,//处室id
                    //                      officeName=ofoa.OfficeName,//处室名称
                    //                      teamLeaderId= ola.TeamLeaderUser,//带队领导id
                    //                      teamLeaderName = olaua.UserName,//带队领导姓名
                    //                      officeLeader = ofoa.OfficeLeader,//处室负责人
                    //                  }
                    //                );
                    #endregion



                    var dataInfo = t.Select(x => new
                    {
                        x.specialActionId,
                        x.planName,
                        x.planId,
                        x.startTime,
                        x.endTime,
                        //x.officeId,
                        teamLeaderName=teamLeaderList.Where(l=>l.actionId==x.specialActionId).ToList(),//带队领导列表
                        x.basicRequire,
                        x.createTime,
                        x.updateTime,
                        officeInfo=officeList.Where(o=>o.officeId==x.officeId).FirstOrDefault(),//因为单条记录只会有一个
                        fileInfo = fileList.Where(f => f.UploadFilesAssociateId == x.specialActionId).ToList().OrderByDescending(f => f.UploadFilesUploadTime).Count(),//附件数量
                        scoreInfo= scoreList.Where(s=>s.actionId==x.specialActionId ).ToList().OrderBy(s=>s.groupTeamName)//关联打分记录信息
                    }).ToList().OrderByDescending(x=>x.startTime);


                       //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = dataInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = dataInfo.Count(),
                        };
                    }
                    else 
                    {
                        return new
                        {
                            list = dataInfo,
                            count = dataInfo.Count(),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return       ex.Message;
            }
        }

        /// <summary>
        /// 获取专项行动列表（数据为历史数据，从记录中取数据）
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> getSpecialActionListNew(JObject json)
        {
            try
            {


                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)
                //过滤条件先做获取
                string key = js.key;
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                //分页应该放在外层？
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    //获取专项行动的数据
                    var t = await (from x in db.SpecialActions
                                   join a in db.ActionClassPlans on x.SpecialActionActionClassPlanid equals a.ActionClassPlanId into xa//关联的原因是因为需要进行数据过滤
                                   from xai in xa.DefaultIfEmpty()
                                   select new
                                   {
                                       specialActionId = x.SpecialActionId,
                                       planName = xai.ActionClassPlanName,
                                       planId = x.SpecialActionActionClassPlanid,
                                       startTime = x.SpecialActionStartTime,
                                       endTime = x.SpecialActionEndTime,
                                       officeId = x.SpecialActionOfficeId,
                                       officeName=x.SpecialActionOfficeOldName,//任务创建时，处室名称
                                       leaderId = x.SpecialActionOfficeLeaderId,//任务创建时，处室责任人名称
                                       leaderName = x.SpecialActionOfficeLeaderName,//任务创建时，处室责任人名称
                                       basicRequire = x.SpecialActionBasicRequire,
                                       createTime = x.SpecialActionCreateTime,
                                       updateTime = x.SpecialActionUpdateTime,
                                   }).ToListAsync();
                    //数据条件过滤
                    if (!string.IsNullOrEmpty(key))
                    {
                        t = t.Where(x => x.planName.Contains(key)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        t = t.Where(x => x.startTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        t = t.Where(x => x.startTime < endTime).ToList();
                    }

                    //先获取关联数据
                    //专项行动id列表
                    var ids = t.Select(x => x.specialActionId).ToList();
                    //获取文件列表
                    var fileList = db.UploadFiles.Where(x => ids.Contains(x.UploadFilesAssociateId) && x.UploadFilesAssociateType == type).ToList();
                    //相关绩效分列表,因为分组信息不多，所以做到一起关联查询 取所有分组信息的打分记录
                    //拼接数据需要所有的年度分组，所以取打分信息时，不考虑年份分组，只在展示时候才用到
                    var scoreList = (from s in db.ActionScores
                                     join a in db.ActionGroupTeams on s.ActionScoreActionGroupTeamId equals a.ActionGroupTeamId into sa
                                     from saa in sa.DefaultIfEmpty()
                                     where ids.Contains(s.ActionScoreActionId)
                                     select new
                                     {
                                         actionId = s.ActionScoreActionId,//行动id
                                         actionScoreId = s.ActionScoreId,//打分记录id
                                         //year=sgtaga.ActionGroupYear,//分组年份
                                         groupTeamId = s.ActionScoreActionGroupTeamId,//分组id
                                         groupTeamName = s.ActionScoreActionGroupTeamName,//任务创建时，分组名称
                                         reality = s.ActionScoreReality,//分组专项行动绩效分
                                         target = s.ActionScoreTarget,//分组专项行动目标分
                                         sort=saa.ActionGroupTeamSort,//排序字段
                                     }).ToList();
                    //关联带队领导信息
                    var teamLeaderList = (from l in db.ActionLeaderss
                                          where ids.Contains(l.ActionLeadersActionId)
                                          select new
                                          {
                                              actionId = l.ActionLeadersActionId,//关联行动id
                                              userId = l.ActionLeadersUserId,//关联带队领导id
                                              userName = l.ActionLeadersUserOldName,//任务创建时，关联带队领导姓名

                                          }
                        ).ToList();




                    var dataInfo = t.Select(x => new
                    {
                        x.specialActionId,
                        x.planName,
                        x.planId,
                        x.startTime,
                        x.endTime,
                        //x.officeId,
                        teamLeaderName = teamLeaderList.Where(l => l.actionId == x.specialActionId).ToList(),//带队领导列表
                        x.basicRequire,
                        x.createTime,
                        x.updateTime,
                        officeInfo = new
                        {
                            officeId = x.officeId,
                            officeName = x.officeName,
                            officeLeaderId = x.leaderId,
                            officeLeaderName = x.leaderName,
                        },
                        fileInfo = fileList.Where(f => f.UploadFilesAssociateId == x.specialActionId).ToList().OrderByDescending(f => f.UploadFilesUploadTime).Count(),//附件数量
                        scoreInfo = scoreList.Where(s => s.actionId == x.specialActionId).ToList().OrderBy(s => s.sort)//关联打分记录信息
                    }).ToList().OrderByDescending(x => x.startTime);


                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = dataInfo.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = dataInfo.Count(),
                        };
                    }
                    else
                    {
                        return new
                        {
                            list = dataInfo,
                            count = dataInfo.Count(),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取所有专项行动列表
        /// </summary>
        /// <returns></returns>
        public async Task<object> getSpecialActionListTitle(JObject json)
        {
            dynamic js = json;
            int? year = js.year;//赋分类型（必传，不然就是全部）关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)
            using (var db = new NingBoServeContext())
            {
                var t = await (from x in db.SpecialActions
                               join a in db.ActionClassPlans on x.SpecialActionActionClassPlanid equals a.ActionClassPlanId into xa//关联的原因是因为需要进行数据过滤
                               from xai in xa.DefaultIfEmpty()
                               select new
                               {
                                   specialActionId = x.SpecialActionId,
                                   planName = xai.ActionClassPlanName,
                                   planId = x.SpecialActionActionClassPlanid,
                                   year = x.SpecialActionStartTime.Year,
                               }).ToListAsync();
                if (year.HasValue)
                {
                    t = t.Where(x => x.year == year).ToList();
                }
                return t.Select(x => new
                {
                    specialActionId = x.specialActionId,
                    planName = x.planName,
                    planId = x.planId
                }).Distinct().ToList();
            }
        }

        /// <summary>
        /// 根据id获取行动详情
        /// </summary>
        /// <param name="json">
        /// {*specialActionId:行动记录id}
        /// </param>
        /// <returns></returns>
        public async Task<object> getSpecialActionById(JObject json) 
        {
            try
            {
                dynamic js = json;
                Guid specialActionId = js.specialActionId;
                using (var db = new NingBoServeContext())
                {
                    //获取行动的基本信息
                    var t = await (from x in db.SpecialActions
                                   join p in db.ActionClassPlans on x.SpecialActionActionClassPlanid equals p.ActionClassPlanId into xp //计划
                                   from xpa in xp.DefaultIfEmpty()
                                   where x.SpecialActionId==specialActionId
                                   select new
                                   {
                                       planId= xpa.ActionClassPlanId,
                                       planName=xpa.ActionClassPlanName,
                                       officeId = x.SpecialActionOfficeId,
                                       startTime=x.SpecialActionStartTime,
                                       endTime=x.SpecialActionEndTime,
                                       basicRequire= x.SpecialActionBasicRequire,
                                   }).FirstOrDefaultAsync();
                    //文件列表
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == specialActionId )
                        .OrderByDescending(x=>x.UploadFilesUploadTime).Select(f=>new
                        {
                            fileId=f.UploadFilesId,//文件记录id
                            filesUploadTime = f.UploadFilesUploadTime,
                            filesName= f.UploadFilesName,
                            filesPath=f.UploadFilesPath,
                            filesUploader = f.UploadFilesUploader,
                        }).ToList();

                    //相关绩效分列表,因为分组信息不多，所以做到一起关联查询 
                    var scoreList = (from s in db.ActionScores
                                     join g in db.ActionGroupTeams on s.ActionScoreActionGroupTeamId equals g.ActionGroupTeamId into sg
                                     from sga in sg.DefaultIfEmpty()
                                     where s.ActionScoreActionId== specialActionId
                                     select new
                                     {
                                         actionId = s.ActionScoreActionId,//行动id
                                         actionScoreId = s.ActionScoreId,//打分记录id
                                         groupTeamId = s.ActionScoreActionGroupTeamId,//分组id
                                         groupTeamName = sga.ActionGroupTeamName,//分组名称
                                         reality = s.ActionScoreReality,//分组专项行动绩效分
                                         target = s.ActionScoreTarget//分组专项行动目标分
                                     }).ToList();
                    //带队领导
                    var teamLeaderList = (from l in db.ActionLeaderss
                                          join u in db.Users on l.ActionLeadersUserId equals u.UserId into lu
                                          from lua in lu.DefaultIfEmpty()
                                          where l.ActionLeadersActionId==specialActionId
                                          select new
                                          {
                                              l.ActionLeadersActionId,//关联行动id
                                              lua.UserId,//关联带队领导id
                                              lua.UserName,//关联带队领导姓名
                                          }
                                          ).ToList();

                    //处室信息从接口中获取，因为要获取一遍接口，所以不再次请求
                    return new {baseInfo=t, scoreList= scoreList, fileList = fileList, teamLeaderList=teamLeaderList };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// 根据id获取行动详情
        /// </summary>
        /// <param name="json">
        /// {*specialActionId:行动记录id}
        /// </param>
        /// <returns></returns>
        public async Task<object> getSpecialActionByIdNew(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid specialActionId = js.specialActionId;
                using (var db = new NingBoServeContext())
                {
                    //获取行动的基本信息
                    var t = await (from x in db.SpecialActions
                                   join p in db.ActionClassPlans on x.SpecialActionActionClassPlanid equals p.ActionClassPlanId into xp //计划
                                   from xpa in xp.DefaultIfEmpty()
                                   where x.SpecialActionId == specialActionId
                                   select new
                                   {
                                       planId = xpa.ActionClassPlanId,
                                       planName = xpa.ActionClassPlanName,
                                       officeId = x.SpecialActionOfficeId,
                                       OfficeName=x.SpecialActionOfficeOldName,
                                       officeLeaderId = x.SpecialActionOfficeLeaderId,
                                       officeLeaderName = x.SpecialActionOfficeLeaderName,
                                       startTime = x.SpecialActionStartTime,
                                       endTime = x.SpecialActionEndTime,
                                       basicRequire = x.SpecialActionBasicRequire,
                                   }).FirstOrDefaultAsync();
                    //文件列表
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == specialActionId)
                        .OrderByDescending(x => x.UploadFilesUploadTime).Select(f => new
                        {
                            fileId = f.UploadFilesId,//文件记录id
                            filesUploadTime = f.UploadFilesUploadTime,
                            filesName = f.UploadFilesName,
                            filesPath = f.UploadFilesPath,
                            filesUploader = f.UploadFilesUploader,
                        }).ToList();

                    //相关绩效分列表,因为分组信息不多，所以做到一起关联查询 
                    var scoreList = (from s in db.ActionScores
                                     where s.ActionScoreActionId == specialActionId
                                     select new
                                     {
                                         actionId = s.ActionScoreActionId,//行动id
                                         actionScoreId = s.ActionScoreId,//打分记录id
                                         groupTeamId = s.ActionScoreActionGroupTeamId,//分组id
                                         groupTeamName = s.ActionScoreActionGroupTeamName,//分组名称
                                         reality = s.ActionScoreReality,//分组专项行动绩效分
                                         target = s.ActionScoreTarget//分组专项行动目标分
                                     }).ToList();
                    //带队领导
                    var teamLeaderList = (from l in db.ActionLeaderss
                                          where l.ActionLeadersActionId == specialActionId
                                          select new
                                          {
                                              actionId = l.ActionLeadersActionId,//关联行动id
                                              userId = l.ActionLeadersUserId,//关联带队领导id
                                              userOldName=l.ActionLeadersUserOldName,//关联带队领导姓名
                                          }
                                          ).ToList();

                    //处室信息从接口中获取，因为要获取一遍接口，所以不再次请求
                    return new { baseInfo = t, scoreList = scoreList, fileList = fileList, teamLeaderList = teamLeaderList };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        //队领队需要新增一个数据接口
        /// <summary>
        /// 根据处室id获取处室信息,包含所有带队领导
        /// </summary>
        /// <param name="json">
        /// </param>
        /// <returns></returns>
        public async Task<object> getOfficeInfoByOfficeId(JObject json) 
        {
            try
            {
                dynamic js = json;
                Guid officeId = js.officeId;
                int year = js.year;//因为考虑到分组会有不同年度，取关联领导的时候需要用到
                using (var db = new NingBoServeContext())
                {
                    //获取处室基础信息（处室）
                    var officeInfo = await (from o in db.Offices
                                            where o.OfficeId == officeId
                                            select new
                                            {
                                                o.OfficeId,
                                                o.OfficeLeader,
                                                o.OfficeName,
                                            }
                                   ).ToListAsync();
                    ////获取年度分组信息(处室所在年份分组)，因为分组中带有年度，所以不从年度分组中取
                    //var gourpID = db.ActionGroups.Where(x => x.ActionGroupYear == year).FirstOrDefault().ActionGroupId;

                    //获取处室所处分组（处室所在的该年分组）
                    //因为需要判断是否分组，所以拆分判断
                    var guroupTeamList = db.OfficeTeams.Where(x => x.OfficeTeamOffice == officeId && x.OfficeTeamYear == year).ToList();
                    var teamLeader = new List<Guid?>();
                    if (guroupTeamList.Count>0)
                    {
                        var guroupTeam = guroupTeamList.FirstOrDefault().OfficeTeamTeam;
                        //然后根据分组id去查找带队领导信息（处室该年度所在组的带队领导）
                         teamLeader = db.TeamLeaders.Where(x => x.TeamLearderTeam == guroupTeam).Select(x => x.TeamLeaderUser).ToList();
                    }
              
                    //处室责任人id
                    //var officeLeader = officeInfo.Select(x => x.OfficeLeader).ToList();
                    var officeLeader =( from  o in  officeInfo
                                        select o.OfficeLeader
                                        ).ToList();
                    //先将关联的用户信息都查询出来（包含责任人和处室领导的用户清单）
                    var userInfo = (from u in db.Users
                                    where teamLeader.Contains(u.UserId) || officeLeader.Contains(u.UserId)
                                    select new
                                    {
                                        userName = u.UserName,
                                        userId = u.UserId,
                                    }).ToList();
                    //将用户清单和处室关联
                    var info = from office in officeInfo
                               select new
                               {
                                   officeName = office.OfficeName,//处室名称
                                   officeLeaderName = userInfo.Where(x => x.userId == office.OfficeLeader).FirstOrDefault().userName,//处室责任人
                                   officeLeaderId = userInfo.Where(x => x.userId == office.OfficeLeader).FirstOrDefault().userId,//处室责任人
                                   teamLeader = userInfo.Where(x => teamLeader.Contains(x.userId)).ToList(),//带队领导信息
                               };
                    return info;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        /// <summary>
        /// 根据行动id删除专项行动信息
        /// </summary>
        /// <param name="json">
        /// {specialActionId:行动id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> DeleteSpecialActionById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid specialActionId = js.specialActionId;
                using (var db = new NingBoServeContext())
                {
                    var actionProblem = db.ActionProblems.Where(x => x.ActionProblemSpecialActionId == specialActionId).ToList();
                    if (actionProblem.Count>0)
                    {
                        return new { start=false,msg="该行动下存在环境问题，无法删除" };
                    }
                    //删除关联表数据
                    var score = db.ActionScores.Where(x => x.ActionScoreActionId == specialActionId).ToList();
                    if (score.Count() > 0)
                    {
                        db.ActionScores.RemoveRange(score);
                    }
                    var leaders = db.ActionLeaderss.Where(x => x.ActionLeadersActionId == specialActionId).ToList();
                    if (leaders.Count() > 0)
                    {
                        db.ActionLeaderss.RemoveRange(leaders);
                    }
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == specialActionId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.SpecialActions.Where(x => x.SpecialActionId == specialActionId).ToList();
                    if (d.Count() > 0)
                    {
                        db.SpecialActions.RemoveRange(d);
                    }
                    //var d = new SpecialAction() { SpecialActionId = specialActionId };
                    //db.SpecialActions.Attach(d);
                 
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 过滤专项行动数据
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public  List<SpecialAction> getSpecialActionData(JObject json)
        {
            dynamic js = json;
            Guid? officeId = js.officeId;//处室id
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
                var specialActionDataList = db.SpecialActions.ToList();
                //对专项行动进行过滤
                if (officeId.HasValue)
                {
                    specialActionDataList = specialActionDataList.Where(s => s.SpecialActionOfficeId == officeId).ToList();
                }
                if (startTime.HasValue)
                {
                    specialActionDataList = specialActionDataList.Where(s => s.SpecialActionStartTime >= startTime).ToList();
                }
                if (endTime.HasValue)
                {
                    specialActionDataList = specialActionDataList.Where(s => s.SpecialActionStartTime < endTime).ToList();
                }
                return specialActionDataList;
            }
        }

        public  List<ActionScore> getActionScoresData(List<Guid> guids, JObject json)
        {
            dynamic js = json;//主要为了获取分组id
            Guid? groupId = js.groupId;//组别id
            //获取数据
            using (var db = new NingBoServeContext())
            {
                var scoreDataList = db.ActionScores.Where(a => guids.Contains(a.ActionScoreActionId)).ToList();
                if (groupId.HasValue)
                {
                    scoreDataList = scoreDataList.Where(s => s.ActionScoreActionGroupTeamId == groupId).ToList();
                }
                return scoreDataList;
            }
        }



     
    }
}
