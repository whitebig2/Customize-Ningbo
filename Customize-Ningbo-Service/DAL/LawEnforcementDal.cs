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
    /// 执法力度处理类
    /// </summary>
    public class LawEnforcementDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public LawEnforcementDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 区域信息
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateLawEnforcement(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    LawEnforcement i = null;

                    if (rstate == "add")
                    {
                        i = new LawEnforcement();
                        i.LawEnforcementCreateTime =DateTime.Now;//创建时间
                        i.LawEnforcementCreateUser = js.userName;//创建用户
                        i.LawEnforcementCreateId = js.userId;//创建用户id
                    }
                    else
                    {
                        i = await (from o in db.LawEnforcements
                                   where o.LawEnforcementId == id
                                   select o).FirstOrDefaultAsync();
                        i.LawEnforcementUpdateTime = DateTime.Now;//修改时间
                        i.LawEnforcementUpdateUser = js.userName;//修改用户
                        i.LawEnforcementUpdateId = js.userId;//修改用户
                    }

                    i.LawEnforcementId = id;//执法力度id
                    i.LawEnforcementTime = js.time;//执法力度记录时间
                    i.LawEnforcementAmount = js.amount;//执法处罚金额
                    i.LawEnforcementCasesNum = js.casesNum;//案件数
                    i.LawEnforcementAreaId = js.areaId;//关联区域id
                    i.LawEnforcementAreaName = js.areaName;//关联区域名称（录入时） 

                    if (rstate == "add") db.LawEnforcements.Add(i);
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //按区域时间，获取单条记录详情
        /// <summary>
        /// 按区域时间段获取单条记录详情
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
         public async Task<object> GetListForAreaAndTime(JObject json) 
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                DateTime? startTime = js.startTime;//开始时间
                DateTime? endTime = js.endTime ;//结束时间
                DateTime? time = js.time;//数据时间
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext()) 
                {
                    var infoList = await (from l in db.LawEnforcements
                                          select new
                                          {
                                              id = l.LawEnforcementId,//执法力度id
                                              time = l.LawEnforcementTime,//执法力度记录时间
                                              amount = l.LawEnforcementAmount,//执法处罚金额
                                              casesNum = l.LawEnforcementCasesNum,//案件数 
                                              areaId = l.LawEnforcementAreaId,//关联区域id
                                              areaName = l.LawEnforcementAreaName,//关联区域名称（录入时）
                                              createTime = l.LawEnforcementCreateTime,//创建时间
                                              createUser = l.LawEnforcementCreateUser,//创建人
                                              createId = l.LawEnforcementCreateId,//创建人id
                                              updateTime = l.LawEnforcementUpdateTime,//更新时间
                                              updateUser = l.LawEnforcementUpdateUser,//修改人
                                              updateId = l.LawEnforcementUpdateId,//修改人id
                                          }
                                        ).ToListAsync();
                    //数据过滤部分
                    if (areaId.HasValue)
                    {
                        infoList = infoList.Where(i => i.areaId == areaId).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        infoList = infoList.Where(i => i.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        infoList = infoList.Where(i => i.time < endTime).ToList();
                    }
                    //正常情况之后有一条，如果多条，那么该月数据存在一次，需要核查
                    if (time.HasValue)
                    {
                        infoList = infoList.Where(i => i.time ==time).ToList();
                    }
                    infoList = infoList.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = infoList.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = infoList.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = infoList,
                            count = infoList.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }


        /// <summary>
        /// 删除执法力度信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：{lawEnforcementId:执法力度信息id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteLawEnforcement(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid lawEnforcementId = js.lawEnforcementId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == lawEnforcementId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.LawEnforcements.Where(x => x.LawEnforcementId == lawEnforcementId).ToList();
                    if (d.Count() > 0)
                    {
                        db.LawEnforcements.RemoveRange(d);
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

        //按区域id，时间段获取列表 ，可以和上一个合并


        //操作日志考虑单独出接口，做成日志表
    }
}
