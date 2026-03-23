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
    /// 附加分处理类
    /// </summary>
    public class AdditionalScoreDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public AdditionalScoreDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 添加更新特别赋分数据
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填）
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "type":"1",//赋分类型（1:特别赋分3: 典型案例）必传
        ///  <br/>"scoreSubType":"1",//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
        ///  <br/>"officeId":"53E3E35C-8376-7150-A77F-516040BC2145",//关联处室id（必填）
        ///  <br/>"officeOldName":"阿斯顿撒",//任务创建时，处室名称
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id(必传)
        ///  <br/>"userOldName":"阿萨",//任务创建时，用户姓名
        ///  <br/>"directions":"aaaaaaaa",//加分事由（加分说明）
        ///  <br/> "startTime":"2020-02-21",//开始时间(必传)
        ///  <br/>"endTime":"2021-02-10",//结束时间
        ///  <br/>"score":1//赋分值
        ///  <br/>} 
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> AddOrUpdateAdditionalScore(JObject json)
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
                    AdditionalScore i = null;

                    if (rstate == "add") i = new AdditionalScore();
                    else i = await (from o in db.AdditionalScores
                                    where o.AdditionalScoreId == id
                                    select o).FirstOrDefaultAsync();

                    i.AdditionalScoreId = id;//加分记录id
                    i.AdditionalScoreType = js.type;//加分类型（必传）
                    i.AdditionalScoreSubType = js.scoreSubType;//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
                    i.AdditionalScoreOfficeId = js.officeId;//关联处室id
                    i.AdditionalScoreUserId = js.userId;//关联用户id
                    i.AdditionalScoreDirections = js.directions;//加分事由（加分说明）
                    i.AdditionalScoreStartTime = js.startTime;//开始时间
                    i.AdditionalScoreEndTime = js.endTime;//结束时间
                    i.AdditionalScoreScore = js.score;//赋分值
                    //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                    i.AdditionalScoreOfficeOldName = js.officeOldName;//任务创建时，处室名称
                    i.AdditionalScoreUserOldName = js.userOldName;//任务创建时，用户姓名
                    //------2022.03.03新增需要，发文时间，所有时间匹配，统计都用该字段
                    // 发文时间，所有查询统计改成这个字段
                    i.AdditionalScoreSendTime = js.sendTime;
                    //当新增时，创建入库时间，当修改时，调整修改时间
                    if (rstate == "add") i.AdditionalScoreCreateTime = DateTime.Now;
                    else i.AdditionalScoreUpdateTime = DateTime.Now;

                    if (rstate == "add") db.AdditionalScores.Add(i);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //查询1个列表，一个详情

        /// <summary>
        /// 获取赋分列表清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/> "list": [//列表信息
        /// <br/>   {
        /// <br/>     "id": "80047805-4caf-4dbb-8df1-910b853bc443",//赋分记录id
        /// <br/>   "type": 1,//赋分类型
        /// <br/>    "subType": 1,//赋分列别
        /// <br/>  "userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//关联用户id
        /// <br/>   "directions": "aaaaaaaa",//加分说明
        /// <br/>   "startTime": "2020-02-21T00:00:00",//开始时间
        /// <br/>   "endTime": "2021-02-10T00:00:00",//结束时间
        /// <br/>  "score": 1,//加分值
        /// <br/>  "createTime": "2022-02-24T11:49:21.413",//创建时间
        /// <br/>  "updateTime": null,//更新时间
        /// <br/> "fileCount": 0//文件数量
        /// <br/> }
        /// <br/>],
        /// <br/> "count": 1//记录总数
        /// <br/>  }
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getAdditionalScoresList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? type = js.type;//赋分类型（必传，不然就是全部）
                int? subType = js.subType;//赋分贼类型
                Guid? userId = js.userId;
                string userNameKey = js.userNameKey;//执法人员关键字
                string key = js.key;//只查询关键字搜索
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var additionalScoreData =  getAdditionalScoreData(json);
                    //因为前端需要加载用户列表，所以不做关联，由前端匹配
                    var t =  (from a in additionalScoreData
                                   select new
                                   {
                                       id = a.AdditionalScoreId,//赋分记录id
                                       type = a.AdditionalScoreType,// 赋分类型（0:特别赋分1: 典型案例,4直查案件）必传
                                       subType = a.AdditionalScoreSubType,//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
                                       officeId = a.AdditionalScoreOfficeId,//关联处室id
                                       //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                                       officeName = a.AdditionalScoreOfficeOldName,//任务创建时，处室名称
                                       userId = a.AdditionalScoreUserId,//关联用户id
                                       userName = a.AdditionalScoreUserOldName,//任务创建时，用户姓名
                                       directions = a.AdditionalScoreDirections,//加分事由（加分说明）
                                       startTime = a.AdditionalScoreStartTime,//开始时间
                                       endTime = a.AdditionalScoreEndTime,//结束时间
                                       sendTime=a.AdditionalScoreSendTime,//
                                       score = a.AdditionalScoreScore,//赋分值
                                       createTime = a.AdditionalScoreCreateTime,//创建时间
                                       updateTime = a.AdditionalScoreUpdateTime,//修改时间
                                   }).ToList();
                    //数据条件过滤
                    //if (type.HasValue)
                    //{
                    //    t = t.Where(t => t.type == type).ToList();
                    //}
                    if (subType.HasValue)
                    {
                        t = t.Where(t => t.subType == subType).ToList();
                    }
                    if (userId.HasValue)
                    {
                        t = t.Where(t => t.userId == userId).ToList();
                    }
                    //if (!string.IsNullOrEmpty(userNameKey))
                    //{
                    //    t = t.Where(x =>!string.IsNullOrEmpty(x.userName )&&x.userName.Contains(userNameKey)).ToList();
                    //}
                    if (!string.IsNullOrEmpty(key))
                    {
                        t = t.Where(x => !string.IsNullOrEmpty(x.directions) && x.directions.Contains(key)).ToList();
                    }
                    //if (startTime.HasValue)
                    //{
                    //    t = t.Where(x => x.startTime >= startTime).ToList();
                    //}
                    //if (endTime.HasValue)
                    //{
                    //    t = t.Where(x => x.startTime < endTime).ToList();
                    //}
                    //关联文件信息,先过滤，可以减少关联数量
                    var ids = t.Select(x => x.id);
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateType == type && ids.Contains(f.UploadFilesAssociateId)).ToList();
                    var subList=db.AdditionalScoreSubs.Where(s=> ids.Contains(s.AdditionalScoreSubMainId))
                        .Select(s=>new
                        {
                            subId=s.AdditionalScoreSubId,//赋分子表记录id
                            subMainType =s.AdditionalScoreSubMainType,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
                            subMainId=s.AdditionalScoreSubMainId,//赋分记录id
                            subUserType=s.AdditionalScoreSubUserType,//对应打分用户类型（0:主办人1: 副办人）
                            subUserId=s.AdditionalScoreSubUserId,//关联用户id
                            subUerName=s.AdditionalScoreSubUserName,//任务创建时，用户名称(新增)
                            subReal=s.AdditionalScoreSubReal,//问题实际得分
                            subOfficeId = s.AdditionalScoreSubOfficeId,//赋分人员对应处室id
                            subOfficeName = s.AdditionalScoreSubOfficeName,//赋分人员对应处室名称
                        })
                        .ToList();
                    var info = (from tt in t
                                select new
                                {
                                    tt.id,//赋分记录id
                                    tt.type,// 赋分类型（0:特别赋分1: 典型案例）必传
                                    tt.subType,//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
                                    tt.officeId,//处室id
                                    tt.officeName,//任务创建时，处室名称(新增)
                                    tt.userId,//关联用户id
                                    tt.userName,//任务创建时，用户姓名(新增)
                                    tt.directions,//加分事由（加分说明）
                                    tt.startTime,//开始时间
                                    tt.endTime,//结束时间
                                    tt.sendTime,//发文时间
                                    tt.score,//赋分值
                                    tt.createTime,//创建时间
                                    tt.updateTime,//修改时间
                                    fileCount = fileList.Where(f => f.UploadFilesAssociateId == tt.id).Count(),//附件数量
                                    subList= subList.Where(s=>s.subMainId==tt.id && s.subMainType==tt.type).ToList()//副办人员信息
                                }).ToList().OrderByDescending(x => x.sendTime);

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
        /// 获取赋分详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*additionalScoresId:赋分记录id}
        ///  <br/>
        /// 返回参数：<br/> {
        /// <br/>"id": "80047805-4caf-4dbb-8df1-910b853bc443",//记录id
        /// <br/> "type": 1,//赋分类型
        /// <br/>"subType": 1,//赋分类别
        /// <br/> "officeId": "53e3e35c-8376-7150-a77f-516040bc2145",//关联处室id
        /// <br/>"officeName": "业务指导处",//关联处室名称
        /// <br/> "officeLeader": "51cad74a-9609-72ef-0c95-bbb68a65c94c",//关联处室责任人
        /// <br/>"userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//关联用户id
        /// <br/>"userName": "用户4",//关联用户姓名
        /// <br/>"directions": "aaaaaaaa",//加分说明
        /// <br/> "startTime": "2020-02-21T00:00:00",//开始时间
        /// <br/>"endTime": "2021-02-10T00:00:00",//结束时间
        /// <br/> "score": 1,//赋分值
        /// <br/> "fileList": [{//文件列表
        /// <br/> fileId,//文件记录id
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        ///<br/> }],
        /// <br/>"createTime": "2022-02-24T11:49:21.413",//创建时间
        /// <br/> "updateTime": null//更新时间
        /// <br/> }
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getAdditionalScoresById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid additionalScoresId = js.additionalScoresId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == additionalScoresId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    //关联副办信息
                    var subList = db.AdditionalScoreSubs.Where(s => s.AdditionalScoreSubMainId == additionalScoresId).Select(s => new
                    {
                        subId=s.AdditionalScoreSubId,//赋分子表记录id
                        subMainType=s.AdditionalScoreSubMainType.HasValue,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
                        subMainId=s.AdditionalScoreSubMainId,//赋分记录id
                        subUserType=s.AdditionalScoreSubUserType,// 对应打分用户类型（0:主办人1: 副办人）
                        subUserId=s.AdditionalScoreSubUserId,//关联用户id
                        subUserName = s.AdditionalScoreSubUserName,//任务创建时，用户名称 
                        subReal=s.AdditionalScoreSubReal,//问题实际得分
                        subCreateTime=s.AdditionalScoreSubCreateTime,//创建时间
                        subUpdateTime=s.AdditionalScoreSubUpdateTime,//修改时间
                        subOfficeId = s.AdditionalScoreSubOfficeId,//赋分人员对应处室id
                        subOfficeName = s.AdditionalScoreSubOfficeName,//赋分人员对应处室名称

                    }).ToList();
                    var t = await (from a in db.AdditionalScores
                                   join o in db.Offices on a.AdditionalScoreOfficeId equals o.OfficeId into ao //关联处室
                                   from aoa in ao.DefaultIfEmpty()
                                   join u in db.Users on a.AdditionalScoreUserId equals u.UserId into au //关联用户
                                   from aua in au.DefaultIfEmpty()
                                   where a.AdditionalScoreId == additionalScoresId
                                   select new
                                   {
                                       id = a.AdditionalScoreId,//赋分记录id
                                       type = a.AdditionalScoreType,// 赋分类型（0:特别赋分1: 典型案例,4直查案件）必传
                                       subType = a.AdditionalScoreSubType,//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
                                       officeId = a.AdditionalScoreOfficeId,//关联处室id
                                       officeName = aoa.OfficeName,//处室名称
                                       officeLeader = aoa.OfficeLeader,//处室责任人
                                       userId = a.AdditionalScoreUserId,//关联用户id
                                       userName = aua.UserName,//用户姓名
                                       directions = a.AdditionalScoreDirections,//加分事由（加分说明）
                                       startTime = a.AdditionalScoreStartTime,//开始时间
                                       endTime = a.AdditionalScoreEndTime,//结束时间
                                       sendTime=a.AdditionalScoreSendTime,//发文时间
                                       score = a.AdditionalScoreScore,//赋分值
                                       fileList = fileList,//附件列表
                                       subList= subList,//副办信息列表
                                       createTime = a.AdditionalScoreCreateTime,//创建时间
                                       updateTime = a.AdditionalScoreUpdateTime,//修改时间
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
        /// 获取赋分详情（带历史留档信息）
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*additionalScoresId:赋分记录id}
        ///  <br/>
        /// 返回参数：<br/> {
        /// <br/>"id": "80047805-4caf-4dbb-8df1-910b853bc443",//记录id
        /// <br/> "type": 1,//赋分类型
        /// <br/>"subType": 1,//赋分类别
        /// <br/> "officeId": "53e3e35c-8376-7150-a77f-516040bc2145",//关联处室id
        /// <br/>"officeName": "业务指导处",//关联处室名称
        /// <br/> "officeLeader": "51cad74a-9609-72ef-0c95-bbb68a65c94c",//关联处室责任人
        /// <br/>"userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//关联用户id
        /// <br/>"userName": "用户4",//关联用户姓名
        /// <br/>"directions": "aaaaaaaa",//加分说明
        /// <br/> "startTime": "2020-02-21T00:00:00",//开始时间
        /// <br/>"endTime": "2021-02-10T00:00:00",//结束时间
        /// <br/> "score": 1,//赋分值
        /// <br/> "fileList": [{//文件列表
        /// <br/> fileId,//文件记录id
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        ///<br/> }],
        /// <br/>"createTime": "2022-02-24T11:49:21.413",//创建时间
        /// <br/> "updateTime": null//更新时间
        /// <br/> }
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getAdditionalScoresByIdNew(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid additionalScoresId = js.additionalScoresId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == additionalScoresId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    //关联副办信息
                    var subList = db.AdditionalScoreSubs.Where(s => s.AdditionalScoreSubMainId == additionalScoresId).Select(s => new
                    {
                        subId = s.AdditionalScoreSubId,//赋分子表记录id
                        subMainType = s.AdditionalScoreSubMainType.HasValue,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
                        subMainId = s.AdditionalScoreSubMainId,//赋分记录id
                        subUserType = s.AdditionalScoreSubUserType,// 对应打分用户类型（0:主办人1: 副办人）
                        subUserId = s.AdditionalScoreSubUserId,//关联用户id
                        subUserName = s.AdditionalScoreSubUserName,//任务创建时，用户名称 
                        subReal = s.AdditionalScoreSubReal,//问题实际得分
                        subCreateTime = s.AdditionalScoreSubCreateTime,//创建时间
                        subUpdateTime = s.AdditionalScoreSubUpdateTime,//修改时间
                        subOfficeId = s.AdditionalScoreSubOfficeId,//赋分人员对应处室id
                        subOfficeName = s.AdditionalScoreSubOfficeName,//赋分人员对应处室名称
                    }).ToList();
                    var t = await (from a in db.AdditionalScores
                                   where a.AdditionalScoreId == additionalScoresId
                                   select new
                                   {
                                       id = a.AdditionalScoreId,//赋分记录id
                                       type = a.AdditionalScoreType,// 赋分类型（0:特别赋分1: 典型案例,4直查案件）必传
                                       subType = a.AdditionalScoreSubType,//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
                                       officeId = a.AdditionalScoreOfficeId,//关联处室id
                                       officeName = a.AdditionalScoreOfficeOldName,//处室名称
                                       //officeLeader = a.off,//处室责任人
                                       userId = a.AdditionalScoreUserId,//关联用户id
                                       userName = a.AdditionalScoreUserOldName,//用户姓名
                                       directions = a.AdditionalScoreDirections,//加分事由（加分说明）
                                       startTime = a.AdditionalScoreStartTime,//开始时间
                                       endTime = a.AdditionalScoreEndTime,//结束时间
                                       sendTime=a.AdditionalScoreSendTime,//03.03新增发文时间
                                       score = a.AdditionalScoreScore,//赋分值
                                       fileList = fileList,//附件列表
                                       subList = subList,//副办信息列表
                                       createTime = a.AdditionalScoreCreateTime,//创建时间
                                       updateTime = a.AdditionalScoreUpdateTime,//修改时间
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
        /// 删除附加分信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：{additionalScoreId:赋分记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteAdditionalScore(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid additionalScoreId = js.additionalScoreId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == additionalScoreId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    //删除副办信息
                    var subList = db.AdditionalScoreSubs.Where(x => x.AdditionalScoreSubMainId == additionalScoreId).ToList();
                    db.AdditionalScoreSubs.RemoveRange(subList);
                    //var d = new AdditionalScore() { AdditionalScoreId = additionalScoreId };
                    //db.AdditionalScores.Attach(d);
                    //db.AdditionalScores.Remove(d);
                    var d = db.AdditionalScores.Where(x => x.AdditionalScoreId == additionalScoreId).ToList();
                    if (d.Count() > 0)
                    {
                        db.AdditionalScores.RemoveRange(d);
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
        /// 过滤典型案例数据
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public List<AdditionalScore> getAdditionalScoreData(JObject json)
        {

            dynamic js = json;
            int year = DateTime.Now.Year;//年份
            if (js.year != null)
            {
                year = js.year;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）
            }
            int? type  = js.type;//赋分类型（必传，不然就是全部,）（1:特别赋分3: 典型案例）
            Guid? officeId = js.officeId;//处室id
            Guid? userId = js.userId;//执法人员id
            string userNameKey = js.userNameKey;//执法人员关键字
            DateTime? startTime = js.startTime == null ? DateTime.Parse(year + "-01-01 00:00") : js.startTime;//开始时间，年初
            DateTime? endTime = js.endTime == null ? DateTime.Parse((year + 1) + "-01-01 00:00") : js.endTime;//结束时间,下一年年末

            int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
            int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
            using (var db = new NingBoServeContext())
            {

                //取处室典型案例目标数

                //因为所有过滤都已经在数据表中了做了留底，所以从数据中直接过滤
                var dataList = db.AdditionalScores.ToList();
                if (type.HasValue)
                {
                    dataList = dataList.Where(a => a.AdditionalScoreType == type).ToList();
                }
                
                //数据过滤---基础部分
                if (startTime.HasValue)
                {
                    dataList = dataList.Where(x => x.AdditionalScoreSendTime >= startTime).ToList();
                }
                if (endTime.HasValue)
                {
                    dataList = dataList.Where(x => x.AdditionalScoreSendTime < endTime).ToList();
                }
                //数据过滤--查询部分
                //需要拿当前处室的目标分
                var officeInfoList = db.OfficeTeams.Where(o => o.OfficeTeamYear == year).ToList();
                if (officeId.HasValue)
                {
                    officeInfoList = officeInfoList.Where(o => o.OfficeTeamOffice == officeId).ToList();
                    dataList = dataList.Where(d => d.AdditionalScoreOfficeId == officeId).ToList();
                }
                if (!string.IsNullOrEmpty(userNameKey))
                {
                    dataList = dataList.Where(d => !string.IsNullOrEmpty(d.AdditionalScoreUserOldName) && d.AdditionalScoreUserOldName.Contains(userNameKey)).ToList();
                }
                if (userId.HasValue)
                {
                    dataList = dataList.Where(d =>  d.AdditionalScoreUserId== userId).ToList();
                }
                return dataList;
            }
        }
    }
}
