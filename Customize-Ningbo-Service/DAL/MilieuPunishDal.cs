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
    /// 环境行政处罚（五类案件统计）处理类
    /// </summary>
    public class MilieuPunishDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public MilieuPunishDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 新增修改环境行政处罚
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateMilieuPunish(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                //行政处罚
                using (var db = new NingBoServeContext())
                {
                    MilieuPunish i = null;

                    if (rstate == "add")
                    {
                        i = new MilieuPunish();
                        i.MilieuPunishCreateTime = DateTime.Now;//创建时间
                        i.MilieuPunishCreateId = js.userId;//修改人id
                        i.MilieuPunishCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.MilieuPunishes
                                   where o.MilieuPunishId == id
                                   select o).FirstOrDefaultAsync();
                        i.MilieuPunishUpdateTime = DateTime.Now;//修改时间
                        i.MilieuPunishUpdateId = js.userId;//修改人id
                        i.MilieuPunishUpdateUser = js.userName;//修改人id
                    }
                    i.MilieuPunishId = id;//环境行政处罚及刑事案件月报记录id
                    i.MilieuPunishTime = js.time;//填报时间
                    i.MilieuPunishAreaName = js.areaName;//区域名称，一般不会变动
                    i.MilieuPunishAreaId = js.areaId;//区域id
                    i.MilieuPunishEnterprise = js.enterprise;//企业名称
                    i.MilieuPunishSummary = js.summary;//案由
                    i.MilieuPunishAmount = js.amount;//处罚金额 
                    i.MilieuPunishCaseType = js.caseType;//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪） 
                    if (rstate == "add") db.MilieuPunishes.Add(i);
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
        /// 获取五类案件（环境处罚）清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{caseType:案件类型类型（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）,areaId:区域id，areaName：区域名称，key：案由关键字,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getMilieuPunishList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? caseType = js.caseType;//案件类型类型
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                string key = js.key;//只查询关键字搜索
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var milieuPunishData = await (from m in db.MilieuPunishes
                                                  select new
                                                  {
                                                       id=m.MilieuPunishId,//环境行政处罚及刑事案件月报记录id
                                                       time=m.MilieuPunishTime,//填报时间
                                                      areaName =m.MilieuPunishAreaName,//区域名称
                                                      areaId=m.MilieuPunishAreaId,//区域id
                                                      enterprise=m.MilieuPunishEnterprise,//企业名称
                                                      summary=m.MilieuPunishSummary,//案由
                                                      amount=m.MilieuPunishAmount,//处罚金额
                                                      caseType=m.MilieuPunishCaseType,//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                                                      createTime=m.MilieuPunishCreateTime,//创建时间
                                                      createId=m.MilieuPunishCreateId,//创建人id
                                                      createUser=m.MilieuPunishCreateUser,//创建人
                                                      updateTime=m.MilieuPunishUpdateTime,//更新时间
                                                      updateUser=m.MilieuPunishUpdateUser,//修改人
                                                      updateId=m.MilieuPunishUpdateId,//修改人id
                                                  }
                                                  ).ToListAsync();
                    //数据过滤
                    if (caseType.HasValue)
                    {
                        milieuPunishData = milieuPunishData.Where(t => t.caseType == caseType).ToList();
                    }
                    if (areaId.HasValue)
                    {
                        milieuPunishData = milieuPunishData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        milieuPunishData = milieuPunishData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (!string.IsNullOrEmpty(key))
                    {
                        milieuPunishData = milieuPunishData.Where(t => t.summary.Contains(key)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        milieuPunishData = milieuPunishData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        milieuPunishData = milieuPunishData.Where(x => x.time < endTime).ToList();
                    }
                    milieuPunishData = milieuPunishData.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = milieuPunishData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = milieuPunishData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = milieuPunishData,
                            count = milieuPunishData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 获取环境处罚详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*milieuPunishId:环境行政处罚记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getMilieuPunishById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid milieuPunishId = js.milieuPunishId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == milieuPunishId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from a in db.MilieuPunishes
                                   where a.MilieuPunishId== milieuPunishId
                                   select new
                                   {
                                       id = a.MilieuPunishId,//环境行政处罚及刑事案件月报记录id
                                       areaName = a.MilieuPunishAreaName,//区域名称
                                       areaId = a.MilieuPunishAreaId,//区域id
                                       enterprise = a.MilieuPunishEnterprise,//企业名称
                                       time=a.MilieuPunishTime,//填报时间
                                       summary = a.MilieuPunishSummary,//案由
                                       amount = a.MilieuPunishAmount,//处罚金额
                                       caseType = a.MilieuPunishCaseType,//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                                       createTime = a.MilieuPunishCreateTime,//创建时间
                                       createId = a.MilieuPunishCreateId,//创建人id
                                       createUser = a.MilieuPunishCreateUser,//创建人
                                       updateTime = a.MilieuPunishUpdateTime,//更新时间
                                       updateUser = a.MilieuPunishUpdateUser,//修改人
                                       updateId = a.MilieuPunishUpdateId,//修改人id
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
        /// 删除环境行政执法
        /// </summary>
        /// <param name="json">
        /// 请求参数：{milieuPunishId:环境行政处罚记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteMilieuPunish(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid milieuPunishId = js.milieuPunishId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == milieuPunishId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.MilieuPunishes.Where(x => x.MilieuPunishId == milieuPunishId).ToList();
                    if (d.Count() > 0)
                    {
                        db.MilieuPunishes.RemoveRange(d);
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
