using Customize_Ningbo_Service.Models.DataModels;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 二级问题信息处理类（目前就环境问题）  ///还缺一个打分
    /// </summary>
    public class ActionProblemDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ActionProblemDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 添加更新二级子问题
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateActionProblem(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                //赋分详情
                using (var db = new NingBoServeContext())
                {
                    ActionProblem i = null;

                    if (rstate == "add") i = new ActionProblem();
                    else i = await (from o in db.ActionProblems
                                    where o.ActionProblemId == id
                                    select o).FirstOrDefaultAsync();


                    i.ActionProblemId = id;//专项行动问题记录id
                    i.ActionProblemType = js.type;//专项行动对应问题类型（2:环境问题）
                    i.ActionProblemActionGroupTeamId = js.actionGroupTeamId;//专项行动分组id
                    //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                    i.ActionProblemActionGroupTeamName = js.actionGroupTeamName;//任务创建时，用户名称
                    i.ActionProblemCheckTime = js.checkTime;//检查时间（时间）
                    i.ActionProblemArea = js.area;//区域（目前字符串，前端输入）
                    i.ActionProblemCheckEnterprise = js.checkEnterprise;//检查企业
                    i.ActionProblemSuggestion = js.suggestion;//拟处理意见
                    i.ActionProblemDescribe = js.describe;//问题描述
                    i.ActionProblemSpecialActionId = js.specialActionId;//专项行动id

                    //20220322新增日期，改为时间段
                    i.ActionProblemStartTime = js.startTime;//开始时间
                    i.ActionProblemEndTime = js.endTime;//结束时间

                    //当新增时，创建入库时间，当修改时，调整修改时间
                    if (rstate == "add") i.ActionProblemCreateTime = DateTime.Now;
                    else i.ActionProblemUpdateTime = DateTime.Now;

                    //分值从专门打分接口入库
                    if (rstate == "add") db.ActionProblems.Add(i);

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
        /// 获取二级子问题列表清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:子问题类型(0专项行动,1特别赋分,2环境问题,3典型案例）,actionGroupTeamId:组别id,userNameKey:执法人员关键字,specialActionId:专项行动id，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getActionProblemList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）
                Guid? actionGroupTeamId = js.actionGroupTeamId;//组别id
                string userNameKey = js.userNameKey;//执法人员关键字
                Guid? specialActionId = js.specialActionId;//专项行动id
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    //所有含有打分记录的数据清单，后续要和问题做关联
                    var userList = (from p in db.ProblemScores 
                                    join u in db.Users on p.ProblemScoreUserId equals u.UserId into pu
                                    from pua in pu.DefaultIfEmpty()
                                    select new 
                                    {
                                        problemScoreId=p.ProblemScoreId,
                                        problemId=p.ProblemScoreProblemId,
                                        userId= p.ProblemScoreUserId,
                                        userName=pua.UserName,
                                        userType=p.ProblemScoreUserType,
                                        scoreReal=p.ProblemScoreReal,
                                    }
                                  );

                    //因为前端需要加载用户列表，所以不做关联，由前端匹配
                    var t = await (from a in db.ActionProblems
                                   select new
                                   {
                                       id = a.ActionProblemId,//专项行动问题记录id
                                       type = a.ActionProblemType,// 专项行动对应问题类型（2:环境问题）
                                       actionGroupTeamId = a.ActionProblemActionGroupTeamId,//专项行动分组id
                                       checkTime = a.ActionProblemCheckTime,//检查时间（时间）
                                       area = a.ActionProblemArea,//区域（目前字符串，前端输入）
                                       checkEnterprise = a.ActionProblemCheckEnterprise,//检查企业
                                       suggestion = a.ActionProblemSuggestion,//拟处理意见(0:建议立案、1:立行立改)
                                       describe = a.ActionProblemDescribe,//问题描述
                                       specialActionId = a.ActionProblemSpecialActionId,//专项行动id
                                       createTime = a.ActionProblemCreateTime,//创建时间
                                       updateTime = a.ActionProblemUpdateTime,//修改时间
                                       startTime=a.ActionProblemStartTime,//开始时间
                                       endTime=a.ActionProblemEndTime,//结束时间
                                   }).ToListAsync();
                    //数据条件过滤
                    if (type.HasValue)
                    {
                        t = t.Where(t => t.type == type).ToList();
                    }
                    if (actionGroupTeamId.HasValue)
                    {
                        t = t.Where(t => t.actionGroupTeamId == actionGroupTeamId).ToList();
                    }
                    if (specialActionId.HasValue)
                    {
                        t = t.Where(t => t.specialActionId == specialActionId).ToList();
                    }
                    //用户关键字查询
                    if (!string.IsNullOrEmpty(userNameKey))
                    {
                        //先过滤打分的用户，取出包含该关键字用户所有的问题id清单，再对id进行去重
                        var problemList = userList.Where(u => !string.IsNullOrEmpty(u.userName)&& u.userName.Contains(userNameKey)).Select(p => p.problemId).Distinct().ToList();
                        //过滤包含名字关键字的记录数据
                        t = t.Where(x => problemList.Contains(x.id)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        t = t.Where(x => x.startTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        t = t.Where(x => x.startTime < endTime).ToList();
                    }
                    //关联文件信息,先过滤，可以减少关联数量
                    var ids = t.Select(x => x.id);
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateType == type && ids.Contains(f.UploadFilesAssociateId)).ToList();
                    var info = (from tt in t
                                select new
                                {
                                    tt.id,//专项行动下问题记录id
                                    tt.type,// 专项行动对应问题类型（2:环境问题）
                                    tt.actionGroupTeamId,//专项行动分组id
                                    tt.checkTime,//检查时间（时间）
                                    tt.area,//区域（目前字符串，前端输入）
                                    tt.specialActionId,//专项行动id
                                    tt.startTime,//开始时间
                                    tt.endTime,//结束时间
                                    userList=userList.Where(u=>u.problemId==tt.id).Select(u=>new 
                                    {
                                        userId=u.userId,
                                        userName = u.userName,
                                        userType=u.userType,
                                        userScore = u.scoreReal
                                    }).ToList(),//关联主副办用户，type区分，对应打分用户类型（0:主办人1:副办人）
                                    tt.checkEnterprise,//检查企业
                                    tt.suggestion,//拟处理意见(0:建议立案、1:立行立改)
                                    tt.describe,//问题描述
                                    tt.createTime,//创建时间
                                    tt.updateTime,//修改时间
                                    fileCount = fileList.Where(f => f.UploadFilesAssociateId == tt.id).Count()//附件数量
                                }).ToList().OrderByDescending(x => x.startTime); ;

                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = info.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = info.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = info,
                            count = info.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取二级子问题列表清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:子问题类型(0专项行动,1特别赋分,2环境问题,3典型案例）,actionGroupTeamId:组别id,userNameKey:执法人员关键字,specialActionId:专项行动id，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getActionProblemListNew(JObject json)
        {
            try
            {
                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）
                Guid? actionGroupTeamId = js.actionGroupTeamId;//组别id
                string userNameKey = js.userNameKey;//执法人员关键字
                Guid? specialActionId = js.specialActionId;//专项行动id
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
   

                    //因为前端需要加载用户列表，所以不做关联，由前端匹配
                    var t = await (from a in db.ActionProblems
                                   select new
                                   {
                                       id = a.ActionProblemId,//专项行动问题记录id
                                       type = a.ActionProblemType,// 专项行动对应问题类型（2:环境问题）
                                       actionGroupTeamId = a.ActionProblemActionGroupTeamId,//专项行动分组id
                                       actionGroupTeamName = a.ActionProblemActionGroupTeamName,//专项行动分组名称
                                       checkTime = a.ActionProblemCheckTime,//检查时间（时间）
                                       area = a.ActionProblemArea,//区域（目前字符串，前端输入）
                                       checkEnterprise = a.ActionProblemCheckEnterprise,//检查企业
                                       suggestion = a.ActionProblemSuggestion,//拟处理意见(0:建议立案、1:立行立改)
                                       describe = a.ActionProblemDescribe,//问题描述
                                       specialActionId = a.ActionProblemSpecialActionId,//专项行动id
                                       createTime = a.ActionProblemCreateTime,//创建时间
                                       updateTime = a.ActionProblemUpdateTime,//修改时间
                                       startTime=a.ActionProblemStartTime,//开始时间
                                       endTime=a.ActionProblemEndTime,//结束时间
                                   }).ToListAsync();
                    //数据条件过滤
                    if (type.HasValue)
                    {
                        t = t.Where(t => t.type == type).ToList();
                    }
                    if (actionGroupTeamId.HasValue)
                    {
                        t = t.Where(t => t.actionGroupTeamId == actionGroupTeamId).ToList();
                    }
                    if (specialActionId.HasValue)
                    {
                        t = t.Where(t => t.specialActionId == specialActionId).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        t = t.Where(x => x.startTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        t = t.Where(x => x.startTime < endTime).ToList();
                    }
                    //因为需要关联查询所以放到最后，减少关联量
                    var problemIdsList = t.Select(x => x.id);
                    //所有含有打分记录的数据清单，后续要和问题做关联
                    var userList = (from p in db.ProblemScores
                                    where problemIdsList.Contains(p.ProblemScoreProblemId)
                                    select new
                                    {
                                        problemScoreId = p.ProblemScoreId,
                                        problemId = p.ProblemScoreProblemId,
                                        userId = p.ProblemScoreUserId,
                                        userName = p.ProblemScoreUserOldName,
                                        userType = p.ProblemScoreUserType,
                                        scoreReal = p.ProblemScoreReal,
                                    }
                                  );
                    //用户关键字查询
                    if (!string.IsNullOrEmpty(userNameKey))
                    {
                        //先过滤打分的用户，取出包含该关键字用户所有的问题id清单，再对id进行去重
                        var problemList = userList.Where(u => !string.IsNullOrEmpty(u.userName)&& u.userName.Contains(userNameKey)).Select(p => p.problemId).Distinct().ToList();
                        //过滤包含名字关键字的记录数据
                        t = t.Where(x => problemList.Contains(x.id)).ToList();
                    }


                    //关联文件信息,先过滤，可以减少关联数量
                    var ids = t.Select(x => x.id);
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateType == type && ids.Contains(f.UploadFilesAssociateId)).ToList();
                    var info = (from tt in t
                                select new
                                {
                                    tt.id,//专项行动下问题记录id
                                    tt.type,// 专项行动对应问题类型（2:环境问题）
                                    tt.actionGroupTeamId,//专项行动分组id
                                    tt.actionGroupTeamName,//专项行动分组名称
                                    tt.checkTime,//检查时间（时间）
                                    tt.area,//区域（目前字符串，前端输入）
                                    tt.specialActionId,//专项行动id
                                    tt.startTime,//开始时间
                                    tt.endTime,//结束时间
                                    userList = userList.Where(u => u.problemId == tt.id).Select(u => new
                                    {
                                        userId = u.userId,
                                        userName = u.userName,
                                        userType = u.userType,
                                        userScore = u.scoreReal
                                    }).ToList(),//关联主副办用户，type区分，对应打分用户类型（0:主办人1:副办人）
                                    tt.checkEnterprise,//检查企业
                                    tt.suggestion,//拟处理意见(0:建议立案、1:立行立改)
                                    tt.describe,//问题描述
                                    tt.createTime,//创建时间
                                    tt.updateTime,//修改时间
                                    fileCount = fileList.Where(f => f.UploadFilesAssociateId == tt.id).Count()//附件数量
                                }).ToList().OrderByDescending(x => x.startTime); ;

                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = info.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = info.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = info,
                            count = info.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取子问题（环境问题）详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*actionProblemId:二级问题（环境问题）id}
        ///  <br/>
        /// 返回参数：<br/> {
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getActionProblemById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid actionProblemId = js.actionProblemId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == actionProblemId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    //主副办及打分用户列表
                    var userList = db.ProblemScores.Where(p => p.ProblemScoreProblemId == actionProblemId).Select(u => new
                    {
                        userId = u.ProblemScoreUserId,//用户id
                        userName=u.ProblemScoreUserOldName,//任务创建时，用户名称
                        userType = u.ProblemScoreUserType,//关联主副办用户，type区分，对应打分用户类型（0:主办人1:副办人）
                        scoreReal = u.ProblemScoreReal,//打分值，赋分
                    }).ToList();

                    //因为外层都是下拉，所以不再做关联匹配
                    var t = await (from a in db.ActionProblems
                                   where a.ActionProblemId == actionProblemId
                                   select new
                                   {
                                       id = a.ActionProblemId,//专项行动问题记录id
                                       type = a.ActionProblemType,//专项行动对应问题类型（2:环境问题）
                                       actionGroupTeamId = a.ActionProblemActionGroupTeamId,//专项行动分组id
                                       actionGroupTeamName=a.ActionProblemActionGroupTeamName,//专项行动分组名称
                                       checkTime = a.ActionProblemCheckTime,//检查时间（时间）
                                       area = a.ActionProblemArea,// 区域（目前字符串，前端输入）
                                       checkEnterprise = a.ActionProblemCheckEnterprise,//检查企业
                                       suggestion = a.ActionProblemSuggestion,//拟处理意见(0:建议立案、1:立行立改)
                                       describe = a.ActionProblemDescribe,//问题描述
                                       specialActionId = a.ActionProblemSpecialActionId,//专项行动id
                                       userList = userList,//用户打分列表
                                       fileList = fileList,//附件列表
                                       createTime = a.ActionProblemCreateTime,//创建时间
                                       updateTime = a.ActionProblemUpdateTime,//修改时间
                                       startTime = a.ActionProblemStartTime,//开始时间
                                       endTime = a.ActionProblemEndTime,//结束时间
                                   }).FirstOrDefaultAsync();
                    return t;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取数据内组别列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> getGroupTempHistoryList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）
                Guid? actionGroupTeamId = js.actionGroupTeamId;//组别id
                string userNameKey = js.userNameKey;//执法人员关键字
                Guid? specialActionId = js.specialActionId;//专项行动id
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                using (var db = new NingBoServeContext())
                {

                    //因为前端需要加载用户列表，所以不做关联，由前端匹配
                    var t = await (from a in db.ActionProblems
                                   select new
                                   {
                                       id = a.ActionProblemId,//专项行动问题记录id
                                       type = a.ActionProblemType,// 专项行动对应问题类型（2:环境问题）
                                       actionGroupTeamId = a.ActionProblemActionGroupTeamId,//专项行动分组id'
                                       actionGroupTeamName=a.ActionProblemActionGroupTeamName,//专项行动分组名称
                                       checkTime = a.ActionProblemCheckTime,//检查时间（时间）
                                       area = a.ActionProblemArea,//区域（目前字符串，前端输入）
                                       checkEnterprise = a.ActionProblemCheckEnterprise,//检查企业
                                       suggestion = a.ActionProblemSuggestion,//拟处理意见(0:建议立案、1:立行立改)
                                       describe = a.ActionProblemDescribe,//问题描述
                                       specialActionId = a.ActionProblemSpecialActionId,//专项行动id
                                       createTime = a.ActionProblemCreateTime,//创建时间
                                       updateTime = a.ActionProblemUpdateTime,//修改时间
                                       startTime=a.ActionProblemStartTime,//开始时间
                                       endTime=a.ActionProblemEndTime,//结束时间
                                   }).ToListAsync();
                    //数据条件过滤
                    if (type.HasValue)
                    {
                        t = t.Where(t => t.type == type).ToList();
                    }
                    if (actionGroupTeamId.HasValue)
                    {
                        t = t.Where(t => t.actionGroupTeamId == actionGroupTeamId).ToList();
                    }
                    if (specialActionId.HasValue)
                    {
                        t = t.Where(t => t.specialActionId == specialActionId).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        t = t.Where(x => x.startTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        t = t.Where(x => x.startTime < endTime).ToList();
                    }
                    return t.Select(x => new { x.actionGroupTeamId, x.actionGroupTeamName }).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// 删除二级问（环境问题）
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*actionProblemId:二级问题（环境问题）id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteActionProblems(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid actionProblemId = js.actionProblemId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == actionProblemId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    //同时还要删除打分数据
                    var problemScoreList = db.ProblemScores.Where(x => x.ProblemScoreProblemId == actionProblemId).ToList();
                    if (problemScoreList.Count() > 0)
                    {
                        db.ProblemScores.RemoveRange(problemScoreList);
                    }
                    //var d = new AdditionalScore() { AdditionalScoreId = additionalScoreId };
                    //db.AdditionalScores.Attach(d);
                    //db.AdditionalScores.Remove(d);
                    var d = db.ActionProblems.Where(x => x.ActionProblemId == actionProblemId).ToList();
                    if (d.Count() > 0)
                    {
                        db.ActionProblems.RemoveRange(d);
                    }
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
        /// 获取二级问题数据
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public List<ActionProblem> GetActionProblemsData(JObject json)
        {
            dynamic js = json;
            int type = 2;//问题类型，因为目前只有环境问题（type=2），所以默认2
            if (js.type != null)
            {
                type = js.type;//类型：环境问题3 

            }
            Guid? officeId = js.officeId;//处室id
            Guid? groupId = js.groupId;//组别id
            Guid? userId = js.userId;//用户id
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
            using (var db = new NingBoServeContext())
            {
                var problemDataLits = db.ActionProblems.Where(p => p.ActionProblemType == type).ToList();
                //对环境问题进行过滤
                if (groupId.HasValue)
                {
                    problemDataLits = problemDataLits.Where(p => p.ActionProblemActionGroupTeamId == groupId).ToList();
                }
                if (startTime.HasValue)
                {
                    problemDataLits = problemDataLits.Where(p => p.ActionProblemStartTime >= startTime).ToList();
                }
                if (endTime.HasValue)
                {
                    problemDataLits = problemDataLits.Where(p => p.ActionProblemStartTime < endTime).ToList();
                }
                return problemDataLits;
            }
        }

    }
}
