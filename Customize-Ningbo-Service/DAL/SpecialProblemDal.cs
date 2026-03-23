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
    /// 专项行动发现问题总汇处理类
    /// </summary>
    public class SpecialProblemDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public SpecialProblemDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改专项行动发现问题总汇记录
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateSpecialProblem(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    SpecialProblem i = null;

                    if (rstate == "add")
                    {
                        i = new SpecialProblem();
                        i.SpecialProblemCreateTime = DateTime.Now;//创建时间
                        i.SpecialProblemCreateId = js.userId;//创建人id
                        i.SpecialProblemCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.SpecialProblems
                                   where o.SpecialProblemId == id
                                   select o).FirstOrDefaultAsync();
                        i.SpecialProblemUpdateTime = DateTime.Now;//修改时间
                        i.SpecialProblemUpdateId = js.userId;//修改人id
                        i.SpecialProblemUpdateUser = js.userName;//修改人id
                    }
                    i.SpecialProblemId = id;//专项行动发现问题总汇记录id                  
                    i.SpecialProblemAreaName = js.areaName;//区域名称，一般不会变动
                    i.SpecialProblemAreaId = js.areaId;//区域id
                    i.SpecialProblemTime = js.time;//填报时间
                    i.SpecialProblemPlanName = js.planName;//专项行动计划名称
                    i.SpecialProblemEnterprise = js.enterprise;//企业名称
                    i.SpecialProblemProblemFound = js.problemFound;//发现环境问题
                    i.SpecialProblemProblemType = js.problemType;//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
                    i.SpecialProblemFileCase = js.fileCase;//是否立案处罚(0否,1是)
                    i.SpecialProblemReason = js.reason;//处罚理由
                    i.SpecialProblemAmount = js.amount;//处罚金额
                    i.SpecialProblemCaseType = js.caseType;//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                    i.SpecialProblemMeasure = js.measure;//整改措施
                    i.SpecialProblemRectification = js.rectification;//是否整改完毕(0否,1是) 
                    i.SpecialProblemTimeLimit = js.timeLimit;//整改期限
                    if (rstate == "add") db.SpecialProblems.Add(i);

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
        /// 获取专项行动发现问题总汇列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id,areaName:区域名称,key:搜索关键字,problemType:问题类别，startTime:开始时间，endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetSpecialProblems(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                string key = js.key;//只查询关键字搜索
                int? problemType = js.problemType;//问题类别
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var SpecialProblemsData = await (from m in db.SpecialProblems
                                                     select new
                                                     {
                                                         id = m.SpecialProblemId,//专项行动发现问题总汇记录id                                                   
                                                         areaName = m.SpecialProblemAreaName,//区域名称，一般不会变动
                                                         areaId = m.SpecialProblemAreaId,//区域id
                                                         time = m.SpecialProblemTime,//填报时间
                                                         planName = m.SpecialProblemPlanName,//专项行动计划名称
                                                         enterprise = m.SpecialProblemEnterprise,//企业名称
                                                         problemFound = m.SpecialProblemProblemFound,//发现环境问题
                                                         problemType = m.SpecialProblemProblemType,//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
                                                         fileCase = m.SpecialProblemFileCase,//是否立案处罚(0否,1是)
                                                         reason = m.SpecialProblemReason,//处罚理由
                                                         amount = m.SpecialProblemAmount,//处罚金额
                                                         caseType = m.SpecialProblemCaseType,//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                                                         measure = m.SpecialProblemMeasure,//整改措施
                                                         rectification = m.SpecialProblemRectification,//是否整改完毕(0否,1是) 
                                                         timeLimit = m.SpecialProblemTimeLimit,//整改期限                                  
                                                         createTime = m.SpecialProblemCreateTime,//创建时间
                                                         createId = m.SpecialProblemCreateId,//创建人id
                                                         createUser = m.SpecialProblemCreateUser,//创建人
                                                         updateTime = m.SpecialProblemUpdateTime,//更新时间
                                                         updateUser = m.SpecialProblemUpdateUser,//修改人
                                                         updateId = m.SpecialProblemUpdateId,//修改人id
                                                     }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        SpecialProblemsData = SpecialProblemsData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        SpecialProblemsData = SpecialProblemsData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (!string.IsNullOrEmpty(key))
                    {
                        //企业名称，环境问题，案由关键字需要匹配这三类
                        SpecialProblemsData = SpecialProblemsData.Where(t => (!string.IsNullOrEmpty(t.enterprise) && t.enterprise.Contains(key))
                        || (!string.IsNullOrEmpty(t.problemFound) && t.problemFound.Contains(key))
                        ||( !string.IsNullOrEmpty(t.reason) &&t.reason.Contains(key))).ToList();
                    }
                    if (problemType.HasValue)
                    {
                        SpecialProblemsData = SpecialProblemsData.Where(t => t.problemType == problemType).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        SpecialProblemsData = SpecialProblemsData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        SpecialProblemsData = SpecialProblemsData.Where(x => x.time < endTime).ToList();
                    }
                    SpecialProblemsData = SpecialProblemsData.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = SpecialProblemsData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = SpecialProblemsData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = SpecialProblemsData,
                            count = SpecialProblemsData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 根据id获取专项行动发现问题总汇详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*specialProblemsId:专项行动发现问题总汇记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetSpecialProblemsById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid specialProblemsId = js.specialProblemsId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == specialProblemsId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.SpecialProblems
                                   where m.SpecialProblemId == specialProblemsId
                                   select new
                                   {
                                       id = m.SpecialProblemId,//专项行动发现问题总汇记录id                                                   
                                       areaName = m.SpecialProblemAreaName,//区域名称，一般不会变动
                                       areaId = m.SpecialProblemAreaId,//区域id
                                       time = m.SpecialProblemTime,//填报时间
                                       planName = m.SpecialProblemPlanName,//专项行动计划名称
                                       enterprise = m.SpecialProblemEnterprise,//企业名称
                                       problemFound = m.SpecialProblemProblemFound,//发现环境问题
                                       problemType = m.SpecialProblemProblemType,//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
                                       fileCase = m.SpecialProblemFileCase,//是否立案处罚(0否,1是)
                                       reason = m.SpecialProblemReason,//处罚理由
                                       amount = m.SpecialProblemAmount,//处罚金额
                                       caseType = m.SpecialProblemCaseType,//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                                       measure = m.SpecialProblemMeasure,//整改措施
                                       rectification = m.SpecialProblemRectification,//是否整改完毕(0否,1是) 
                                       timeLimit = m.SpecialProblemTimeLimit,//整改期限                                          
                                       createTime = m.SpecialProblemCreateTime,//创建时间
                                       createId = m.SpecialProblemCreateId,//创建人id
                                       createUser = m.SpecialProblemCreateUser,//创建人
                                       updateTime = m.SpecialProblemUpdateTime,//更新时间
                                       updateUser = m.SpecialProblemUpdateUser,//修改人
                                       updateId = m.SpecialProblemUpdateId,//修改人id
                                       fileList = fileList,//附件列表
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
        /// 根据id删除专项行动发现问题总汇记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*specialProblemsId:专项行动发现问题总汇记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteSpecialProblems(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid specialProblemsId = js.specialProblemsId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == specialProblemsId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.SpecialProblems.Where(x => x.SpecialProblemId == specialProblemsId).ToList();
                    if (d.Count() > 0)
                    {
                        db.SpecialProblems.RemoveRange(d);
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
    }
}
