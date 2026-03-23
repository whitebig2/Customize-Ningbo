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
    /// 曝光或挂牌督办问题数
    /// </summary>
    public class TheExposureDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public TheExposureDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改曝光或挂牌督办问题数
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateTheExposure(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    TheExposure i = null;

                    if (rstate == "add")
                    {
                        i = new TheExposure();
                        i.TheExposureCreateTime = DateTime.Now;//创建时间
                        i.TheExposureCreateId = js.userId;//创建人id
                        i.TheExposureCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.TheExposures
                                   where o.TheExposureId == id
                                   select o).FirstOrDefaultAsync();
                        i.TheExposureUpdateTime = DateTime.Now;//修改时间
                        i.TheExposureUpdateId = js.userId;//修改人id
                        i.TheExposureUpdateUser = js.userName;//修改人id
                    }
                    i.TheExposureId = id;//环境行政处罚及刑事案件月报记录id                  
                    i.TheExposureAreaName = js.areaName;//区域名称，一般不会变动
                    i.TheExposureAreaId = js.areaId;//区域id
                    i.TheExposureType = js.type;//类别
                    i.TheExposureTime = js.time;//时间
                    i.TheExposureEventName = js.eventName;//事件名称
                    i.TheExposureIsFinish = js.isFinish;//是否完成整改并结案
                    i.TheExposureIsInitiative = js.isInitiative;//是否主动曝光或提供线索
                    i.TheExposureBak = js.bak;//备注
                    if (rstate == "add") db.TheExposures.Add(i);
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
        /// 获取曝光或挂牌督办问题数列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getTheExposureList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                string key = js.key;//只查询关键字搜索
                int? Type = js.type;//类别
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var TheExposureData = await (from m in db.TheExposures
                                                 select new
                                                 {
                                                     id = m.TheExposureId,//加减分记录id                                                   
                                                     areaName = m.TheExposureAreaName,//区域名称
                                                     areaId = m.TheExposureAreaId,//区域id
                                                     type = m.TheExposureType,//类别
                                                     time = m.TheExposureTime,//时间
                                                     eventName = m.TheExposureEventName,//事件名称
                                                     isFinish = m.TheExposureIsFinish,//是否完成整改并结案
                                                     isInitiative = m.TheExposureIsInitiative,//是否主动曝光或提供线索                                      
                                                     createTime = m.TheExposureCreateTime,//创建时间
                                                     createId = m.TheExposureCreateId,//创建人id
                                                     createUser = m.TheExposureCreateUser,//创建人
                                                     updateTime = m.TheExposureUpdateTime,//更新时间
                                                     updateUser = m.TheExposureUpdateUser,//修改人
                                                     updateId = m.TheExposureUpdateId,//修改人id
                                                     bak=m.TheExposureBak//备注
                                                 }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        TheExposureData = TheExposureData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        TheExposureData = TheExposureData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (!string.IsNullOrEmpty(key))
                    {
                        TheExposureData = TheExposureData.Where(t => t.eventName.Contains(key)).ToList();
                    }
                    if (Type.HasValue) {
                        TheExposureData = TheExposureData.Where(t => t.type == Type).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        TheExposureData = TheExposureData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        TheExposureData = TheExposureData.Where(x => x.time < endTime).ToList();
                    }
                    TheExposureData = TheExposureData.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = TheExposureData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = TheExposureData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = TheExposureData,
                            count = TheExposureData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取曝光或挂牌督办问题数详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*TheExposureId:满意度统计记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getTheExposureById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid TheExposureId = js.theExposureId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == TheExposureId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.TheExposures
                                   where m.TheExposureId==TheExposureId
                                   select new
                                   {
                                       id = m.TheExposureId,//加减分记录id                                                   
                                       areaName = m.TheExposureAreaName,//区域名称
                                       areaId = m.TheExposureAreaId,//区域id
                                       type = m.TheExposureType,//类别
                                       time = m.TheExposureTime,//时间
                                       eventName = m.TheExposureEventName,//事件名称
                                       isFinish = m.TheExposureIsFinish,//是否完成整改并结案
                                       isInitiative = m.TheExposureIsInitiative,//是否主动曝光或提供线索                                          
                                       createTime = m.TheExposureCreateTime,//创建时间
                                       createId = m.TheExposureCreateId,//创建人id
                                       createUser = m.TheExposureCreateUser,//创建人
                                       updateTime = m.TheExposureUpdateTime,//更新时间
                                       updateUser = m.TheExposureUpdateUser,//修改人
                                       updateId = m.TheExposureUpdateId,//修改人id
                                       bak = m.TheExposureBak,//备注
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
        /// 删除曝光或挂牌督办问题数统计
        /// </summary>
        /// <param name="json">
        /// 请求参数：{TheExposureId:环境行政处罚记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteTheExposure(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid TheExposureId = js.theExposureId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == TheExposureId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.TheExposures.Where(x => x.TheExposureId == TheExposureId).ToList();
                    if (d.Count() > 0)
                    {
                        db.TheExposures.RemoveRange(d);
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
