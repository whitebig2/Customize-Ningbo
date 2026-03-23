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
    /// 满意度
    /// </summary>
    public class SatisfactionDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public SatisfactionDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改满意度统计
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateSatisfaction(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                //满意度
                using (var db = new NingBoServeContext())
                {
                    Satisfaction i = null;

                    if (rstate == "add")
                    {
                        i = new Satisfaction();
                        i.SatisfactionCreateTime = DateTime.Now;//创建时间
                        i.SatisfactionCreateId = js.userId;//创建人id
                        i.SatisfactionCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.Satisfactions
                                   where o.SatisfactionId == id
                                   select o).FirstOrDefaultAsync();
                        i.SatisfactionUpdateTime = DateTime.Now;//修改时间
                        i.SatisfactionUpdateId = js.userId;//修改人id
                        i.SatisfactionUpdateUser = js.userName;//修改人id
                    }
                    i.SatisfactionId = id;//环境行政处罚及刑事案件月报记录id
                    i.SatisfactionDate = js.time;//满意度时间
                    i.SatisfactionAreaName = js.areaName;//区域名称，一般不会变动
                    i.SatisfactionAreaId = js.areaId;//区域id
                    i.SatisfactionScore = js.score;//得分
                    i.SatisfactionSatisfaction = js.satisfaction;//满意度
                    i.SatisfactionReason = js.reason;//扣分原因
                    if (rstate == "add") db.Satisfactions.Add(i);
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
        /// 获取满意度列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getSatisfactionList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                string key = js.key;//只查询关键字搜索
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var satisfactionData = await (from m in db.Satisfactions
                                                  select new
                                                  {
                                                      id = m.SatisfactionId,//环境行政处罚及刑事案件月报记录id
                                                      time = m.SatisfactionDate,//填报时间
                                                      areaName = m.SatisfactionAreaName,//区域名称
                                                      areaId = m.SatisfactionAreaId,//区域id
                                                      score=m.SatisfactionScore,//分数
                                                      satisfaction=m.SatisfactionSatisfaction,//满意度
                                                      reason= m.SatisfactionReason,//原因
                                                      createTime = m.SatisfactionCreateTime,//创建时间
                                                      createId = m.SatisfactionCreateId,//创建人id
                                                      createUser = m.SatisfactionCreateUser,//创建人
                                                      updateTime = m.SatisfactionUpdateTime,//更新时间
                                                      updateUser = m.SatisfactionUpdateUser,//修改人
                                                      updateId = m.SatisfactionUpdateId,//修改人id
                                                  }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        satisfactionData = satisfactionData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        satisfactionData = satisfactionData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (!string.IsNullOrEmpty(key))
                    {
                        satisfactionData = satisfactionData.Where(t => t.areaName.Contains(key)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        satisfactionData = satisfactionData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        satisfactionData = satisfactionData.Where(x => x.time < endTime).ToList();
                    }
                    satisfactionData = satisfactionData.OrderByDescending(x => x.time).ThenBy(x=>x.areaName).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = satisfactionData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = satisfactionData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = satisfactionData,
                            count = satisfactionData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取满意度详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*satisfactionId:满意度统计记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getSatisfactionById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid satisfactionId = js.satisfactionId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == satisfactionId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.Satisfactions
                                   where m.SatisfactionId==satisfactionId
                                   select new
                                   {
                                       id = m.SatisfactionId,//环境行政处罚及刑事案件月报记录id
                                       time = m.SatisfactionDate,//填报时间
                                       areaName = m.SatisfactionAreaName,//区域名称
                                       areaId = m.SatisfactionAreaId,//区域id
                                       score = m.SatisfactionScore,//分数
                                       satisfaction = m.SatisfactionSatisfaction,//满意度
                                       reason = m.SatisfactionReason,//原因
                                       createTime = m.SatisfactionCreateTime,//创建时间
                                       createId = m.SatisfactionCreateId,//创建人id
                                       createUser = m.SatisfactionCreateUser,//创建人
                                       updateTime = m.SatisfactionUpdateTime,//更新时间
                                       updateUser = m.SatisfactionUpdateUser,//修改人
                                       updateId = m.SatisfactionUpdateId,//修改人id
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
        /// 删除满意度统计
        /// </summary>
        /// <param name="json">
        /// 请求参数：{satisfactionId:满意度记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteSatisfaction(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid satisfactionId = js.satisfactionId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == satisfactionId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.Satisfactions.Where(x => x.SatisfactionId == satisfactionId).ToList();
                    if (d.Count() > 0)
                    {
                        db.Satisfactions.RemoveRange(d);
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
