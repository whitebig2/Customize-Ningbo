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
    /// 变更记录,因为在调整基础信息时，新增数据，所以不存在增删改
    /// </summary>
    public class AreaChangeLogDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public AreaChangeLogDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 获取区域列表，同时把核定人数带出来，以便于核定编制数列表页，通用展示
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetChangeInfoList(JObject json)
        {
            try
            {
                dynamic js = json;
                //区域关键字
                Guid? areaId = js.areaId;//区域id
                DateTime? startTime = js.startTime;//开始时间
                DateTime? endTime = js.endTime;//结束时间
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var areaLogsList = await (from a in db.AreaChangeLogs
                                              select new
                                              {
                                                  areaId = a.AreaChangeLogAreaId,//关联区域id
                                                  oldName = a.AreaChangeLogOldName,//旧区域名称记录
                                                  newName = a.AreaChangeLogNewName,//新区域名称记录
                                                  oldPeople = a.AreaChangeLogOldPeople,//旧区域核定人数记录
                                                  newPeople = a.AreaChangeLogNewPeople,//新区域核定人数记录
                                                  oldContact = a.AreaChangeLogOldContact,//旧区域联系人记录
                                                  newContact = a.AreaChangeLogNewContact,//新区域联系人记录
                                                  oldTelephone = a.AreaChangeLogOldTelephone,//旧区域联系电话记录
                                                  newTelephone = a.AreaChangeLogNewTelephone,//新区域联系电话记录
                                                  oldContactId = a.AreaChangeLogOldContactId,//旧区域联系人id记录
                                                  newContactId = a.AreaChangeLogNewContactId,//新区域联系人id记录
                                                  oldTime = a.AreaChangeLogOldTime,//数据历史记录时间，该记录最早生成时间
                                                  newTime = a.AreaChangeLogNewTime,//数据调整时间 数据上一次一次调整时间
                                                  time = a.AreaChangeLogTime,//数据记录调整时间记录,当前修改时间
                                                  userId = a.AreaChangeLogUserId,//创建人id
                                                  userName = a.AreaChangeLogUserName,//创建人
                                                  createTime = a.AreaChangeLogCreateTime,//创建时间
                                                  updateTime = a.AreaChangeLogUpdateTime,//更新时间
                                                                                         //因为日志，所以只存在新增，不会有修改
                                              }).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        areaLogsList = areaLogsList.Where(x => x.areaId == areaId).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        areaLogsList = areaLogsList.Where(x => x.time>= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        areaLogsList = areaLogsList.Where(x => x.time < endTime).ToList();
                    }
                    areaLogsList = areaLogsList.OrderByDescending(a => a.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = areaLogsList.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = areaLogsList.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = areaLogsList,
                            count = areaLogsList.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
