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
    /// 执法规范化评估值处理类
    /// </summary>
    public class EvaluateDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public EvaluateDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 新增修执法规范化评估值
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateEvaluate(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    Evaluate i = null;

                    if (rstate == "add")
                    {
                        i = new Evaluate();
                        i.EvaluateCreateTime = DateTime.Now;//创建时间
                        i.EvaluateCreateId = js.userId;//修改人id
                        i.EvaluateCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.Evaluates
                                   where o.EvaluateId == id
                                   select o).FirstOrDefaultAsync();
                        i.EvaluateUpdateTime = DateTime.Now;//修改时间
                        i.EvaluateUpdateId = js.userId;//修改人id
                        i.EvaluateUpdateUser = js.userName;//修改人id
                    }
                    i.EvaluateId = id;//执法规范化评估值记录id
                    i.EvaluateTime = js.time;//填报日期
                    i.EvaluateAreaName = js.areaName;//区域名称
                    i.EvaluateAreaId = js.areaId;//区域id
                    i.EvaluateReal = js.real;//得分
                    i.EvaluateTitle = js.title;//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                    i.EvaluateTimeType = js.timeType;//时间类别（0上半年，1下半年）
                    i.EvaluateReason = js.reason;//扣分原因
                    if (rstate == "add") db.Evaluates.Add(i);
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
        /// 获取执法规范化评估值清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{year:填报日期年，timeType:时间类别（0上半年，1下半年）,areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetEvaluateList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year;//填报日期
                int? timeType = js.timeType;//时间类别（0上半年，1下半年）
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var evaluateData = await (from m in db.Evaluates
                                                  select new
                                                  {
                                                      id = m.EvaluateId,//执法规范化评估值记录id
                                                      time = m.EvaluateTime,//填报日期
                                                      areaName = m.EvaluateAreaName,//区域名称
                                                      areaId = m.EvaluateAreaId,//区域id
                                                      real = m.EvaluateReal,//得分
                                                      title = m.EvaluateTitle,//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                                                      timeType = m.EvaluateTimeType,//时间类别（0上半年，1下半年）
                                                      reason = m.EvaluateReason,//扣分原因
                                                      createTime = m.EvaluateCreateTime,//创建时间
                                                      createId = m.EvaluateCreateId,//创建人id
                                                      createUser = m.EvaluateCreateUser,//创建人
                                                      updateTime = m.EvaluateUpdateTime,//更新时间
                                                      updateUser = m.EvaluateUpdateUser,//修改人
                                                      updateId = m.EvaluateUpdateId,//修改人id
                                                  }
                                                  ).ToListAsync();
                    //数据过滤
                    if (year.HasValue)
                    {
                        evaluateData = evaluateData.Where(t => t.time.Year == year).ToList();
                    }
                    if (areaId.HasValue)
                    {
                        evaluateData = evaluateData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        evaluateData = evaluateData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (timeType.HasValue)
                    {
                        evaluateData = evaluateData.Where(t => t.timeType== timeType).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        evaluateData = evaluateData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        evaluateData = evaluateData.Where(x => x.time < endTime).ToList();
                    }
                    evaluateData = evaluateData.OrderByDescending(x => x.time).ThenBy(x=>x.areaName).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = evaluateData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = evaluateData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = evaluateData,
                            count = evaluateData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 获取执法规范化评估值详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*evaluateId:执法规范化评估值详情记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetEvaluateById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid evaluateId = js.evaluateId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == evaluateId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from a in db.Evaluates
                                   where a.EvaluateId == evaluateId
                                   select new
                                   {
                                       id = a.EvaluateId,//执法规范化评估值记录id
                                       time = a.EvaluateTime,//填报日期
                                       areaName = a.EvaluateAreaName,//区域名称
                                       areaId = a.EvaluateAreaId,//区域id
                                       real = a.EvaluateReal,//得分
                                       title = a.EvaluateTitle,//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                                       timeType = a.EvaluateTimeType,//时间类别（0上半年，1下半年）
                                       reason = a.EvaluateReason,//扣分原因
                                       createTime = a.EvaluateCreateTime,//创建时间
                                       createId = a.EvaluateCreateId,//创建人id
                                       createUser = a.EvaluateCreateUser,//创建人
                                       updateTime = a.EvaluateUpdateTime,//更新时间
                                       updateUser = a.EvaluateUpdateUser,//修改人
                                       updateId = a.EvaluateUpdateId,//修改人id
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
        /// 请求参数：{evaluateId:执法规范化评估值详情记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteEvaluate(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid evaluateId = js.evaluateId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == evaluateId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.Evaluates.Where(x => x.EvaluateId == evaluateId).ToList();
                    if (d.Count() > 0)
                    {
                        db.Evaluates.RemoveRange(d);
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
        public async Task<object> CheckEvaluateUnique(JObject json) 
        {
            try
            {
                dynamic js = json;
                DateTime time = js.time;//填报日期
                int timeType = js.timeType;//时间类别（0上半年，1下半年）
                Guid areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                int titleTyp = js.title;//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                using (var db = new NingBoServeContext())
                {
                    var evaluateData = await db.Evaluates.Where(x =>
                    x.EvaluateTime== time &&
                    x.EvaluateTimeType== timeType&&
                    x.EvaluateAreaId== areaId&&
                    x.EvaluateAreaName== areaName&&
                    x.EvaluateTitle== titleTyp
                    ).ToListAsync();
                    return evaluateData.Count()>=1;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
