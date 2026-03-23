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
    /// 环境信访评估值处理类
    /// </summary>
    public class PetitionDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public PetitionDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 新增修改环境信访评估值记录
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdatePetition(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    Petition i = null;

                    if (rstate == "add")
                    {
                        i = new Petition();
                        i.PetitionCreateTime = DateTime.Now;//创建时间
                        i.PetitionCreateId = js.userId;//修改人id
                        i.PetitionCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.Petitions
                                   where o.PetitionId == id
                                   select o).FirstOrDefaultAsync();
                        i.PetitionUpdateTime = DateTime.Now;//修改时间
                        i.PetitionUpdateId = js.userId;//修改人id
                        i.PetitionUpdateUser = js.userName;//修改人id
                    }
                    i.PetitionId = id;//环境信访评估值记录记录id
                    i.PetitionTime= js.time;//年份日期
                    i.PetitionAreaName = js.areaName;//区域名称
                    i.PetitionAreaId = js.areaId;//区域id
                    i.PetitionTotal = js.total;//信访总量/ 件
                    i.PetitionRepeat = js.repeat;//重复信访量/ 件
                    i.PetitionAvgDuration = js.avgDuration;//平均办理时长/ 天
                    i.PetitionQuality = js.quality;//信访办理质量（百分比）
                    i.PetitionClosedLoop = js.closedLoop;//信访问题未整个闭环/ 件
                    i.PetitionDisposalRate = js.disposalRate;//转执法平台处置率(百分比)
                    i.PetitionSatisfactionRate = js.satisfactionRate;//信访满意率（百分比）
                    if (rstate == "add") db.Petitions.Add(i);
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
        /// 获取环境信访评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{year:填报日期年,areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetPetitionList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year;//填报日期
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var petitionData = await (from m in db.Petitions
                                              select new
                                              {
                                                  id = m.PetitionId,//环境信访评估值记录记录id
                                                  time = m.PetitionTime,//年份
                                                  areaName = m.PetitionAreaName,//区域名称
                                                  areaId = m.PetitionAreaId,//区域id
                                                  total = m.PetitionTotal,//信访总量/件
                                                  repeat = m.PetitionRepeat,//重复信访量/件
                                                  avgDuration = m.PetitionAvgDuration,//平均办理时长/天
                                                  quality = m.PetitionQuality,//信访办理质量（百分比）
                                                  closedLoop = m.PetitionClosedLoop,//信访问题未整个闭环/件
                                                  disposalRate = m.PetitionDisposalRate,//转执法平台处置率
                                                  satisfactionRate=m.PetitionSatisfactionRate,//信访满意率
                                                  createTime=m.PetitionCreateTime,//创建时间
                                                  createId = m.PetitionCreateId,//创建人id
                                                  createUser = m.PetitionCreateUser,//创建人
                                                  updateTime = m.PetitionUpdateTime,//更新时间
                                                  updateUser = m.PetitionUpdateUser,//修改人
                                                  updateId = m.PetitionUpdateId,//修改人id
                                              }
                                                  ).ToListAsync();
                    //数据过滤
                    if (year.HasValue)
                    {
                        petitionData = petitionData.Where(t => t.time.Year == year).ToList();
                    }
                    if (areaId.HasValue)
                    {
                        petitionData = petitionData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        petitionData = petitionData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                   
                    if (startTime.HasValue)
                    {
                        petitionData = petitionData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        petitionData = petitionData.Where(x => x.time < endTime).ToList();
                    }
                    petitionData = petitionData.OrderByDescending(x => x.time).ToList();
                    //因为需要计算所以单独取一个
                    var resultInfo = (from m in petitionData
                                select new
                                {
                                    id = m.id,//环境信访评估值记录记录id
                                    time = m.time,//年份(日期)
                                    year = m.time.Year,//年份
                                    areaName = m.areaName,//区域名称
                                    areaId = m.areaId,//区域id
                                    total = m.total,//信访总量/件
                                    threeYearsAvg = db.Petitions.Where(x => x.PetitionAreaId == m.areaId && x.PetitionTime.Year > (m.time.Year - 3)
                                    && x.PetitionTime.Year <= m.time.Year
                                    ).Average(x => x.PetitionTotal),//3年平均
                                    lastYear = db.Petitions.Where(x => x.PetitionAreaId == m.areaId && x.PetitionTime.Year == (m.time.Year - 1)
                                    ).Count() > 0 ? db.Petitions.Where(x => x.PetitionAreaId == m.areaId && x.PetitionTime.Year == (m.time.Year - 1)
                                    ).FirstOrDefault().PetitionRepeat : null,//去年信访案件数
                                    repeat = m.repeat,//重复信访量/件
                                    avgDuration = m.avgDuration,//平均办理时长/天
                                    quality = m.quality,//信访办理质量（百分比）
                                    closedLoop = m.closedLoop,//信访问题未整个闭环/件
                                    disposalRate = m.disposalRate,//转执法平台处置率
                                    satisfactionRate = m.satisfactionRate,//信访满意率
                                    createTime = m.createTime,//创建时间
                                    createId = m.createId,//创建人id
                                    createUser = m.createUser,//创建人
                                    updateTime = m.updateTime,//更新时间
                                    updateUser = m.updateUser,//修改人
                                    updateId = m.updateId,//修改人id
                                }
                              ).ToList();
                    resultInfo = resultInfo.OrderByDescending(x => x.year).ThenBy(x => x.areaName).ToList();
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
                        return new
                        {
                            list = resultInfo,
                            count = resultInfo.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 获取环境信访评估值详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*petitionsId:执法规范化评估值详情记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetPetitionsById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid petitionsId = js.petitionsId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == petitionsId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.Petitions
                                   where m.PetitionId == petitionsId
                                   select new
                                   {
                                       id = m.PetitionId,//环境信访评估值记录记录id
                                       time = m.PetitionTime,//年份
                                       areaName = m.PetitionAreaName,//区域名称
                                       areaId = m.PetitionAreaId,//区域id
                                       total = m.PetitionTotal,//信访总量/件
                                       repeat = m.PetitionRepeat,//重复信访量/件
                                       avgDuration = m.PetitionAvgDuration,//平均办理时长/天
                                       quality = m.PetitionQuality,//信访办理质量（百分比）
                                       closedLoop = m.PetitionClosedLoop,//信访问题未整个闭环/件
                                       disposalRate = m.PetitionDisposalRate,//转执法平台处置率
                                       satisfactionRate = m.PetitionSatisfactionRate,//信访满意率
                                       createTime = m.PetitionCreateTime,//创建时间
                                       createId = m.PetitionCreateId,//创建人id
                                       createUser = m.PetitionCreateUser,//创建人
                                       updateTime = m.PetitionUpdateTime,//更新时间
                                       updateUser = m.PetitionUpdateUser,//修改人
                                       updateId = m.PetitionUpdateId,//修改人id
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
        /// 删除执法规范化评估值详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{petitionsId:执法规范化评估值详情记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeletePetition(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid petitionsId = js.petitionsId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == petitionsId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.Petitions.Where(x => x.PetitionId == petitionsId).ToList();
                    if (d.Count() > 0)
                    {
                        db.Petitions.RemoveRange(d);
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
        /// 检查数据是否唯一
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> CheckPetitionsUnique(JObject json)
        {
            try
            {
                dynamic js = json;
                DateTime time = js.time;//填报日期
                Guid areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                using (var db = new NingBoServeContext())
                {
                    var petitionsData = await db.Petitions.Where(x =>
                    x.PetitionTime == time &&
                    x.PetitionAreaId == areaId &&
                    x.PetitionAreaName == areaName 
                    ).ToListAsync();
                    return petitionsData.Count() >= 1;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
