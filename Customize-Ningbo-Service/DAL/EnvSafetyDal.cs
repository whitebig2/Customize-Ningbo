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
    /// 环境安全评估值
    /// </summary>
    public class EnvSafetyDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public EnvSafetyDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改环境安全评估值
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateEnvSafety(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    EnvSafety i = null;

                    if (rstate == "add")
                    {
                        i = new EnvSafety();
                        i.EnvSafetyCreateTime = DateTime.Now;//创建时间
                        i.EnvSafetyCreateId = js.userId;//创建人id
                        i.EnvSafetyCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.EnvSafetys
                                   where o.EnvSafetyId == id
                                   select o).FirstOrDefaultAsync();
                        i.EnvSafetyUpdateTime = DateTime.Now;//修改时间
                        i.EnvSafetyUpdateId = js.userId;//修改人id
                        i.EnvSafetyUpdateUser = js.userName;//修改人id
                    }
                    i.EnvSafetyId = id;//环境行政处罚及刑事案件月报记录id                  
                    i.EnvSafetyAreaName = js.areaName;//区域名称，一般不会变动
                    i.EnvSafetyAreaId = js.areaId;//区域id
                    i.EnvSafetyTime = js.time;//时间
                    i.EnvSafetyKeyRiskSource = js.keyRiskSource;//重点风险源
                    i.EnvSafetyKeyRiskNum = js.keyRiskNum;//重点风险源隐患数
                    i.EnvSafetyAbarbeitungNum = js.abarbeitungNum;//整改完成数
                    i.EnvSafetyAbarbeitungRate = js.abarbeitungRate;//整改完成率
                    i.EnvSafetyOverdueNum = js.overdueNum;//超期整改数
                    i.EnvSafetyOverdueRate = js.overdueRate;//超期整改率
                    if (rstate == "add") db.EnvSafetys.Add(i);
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
        /// 获取环境安全评估值列表
        /// </summary>
        /// <param name="json">           
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getEnvSafetyList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称          
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var EnvSafetyData = await (from m in db.EnvSafetys
                                               select new EnvSafetyUseForRanking
                                               {
                                                   id = m.EnvSafetyId,//环境安全评估值记录id                                                   
                                                   areaName = m.EnvSafetyAreaName,//区域名称
                                                   areaId = m.EnvSafetyAreaId,//区域id
                                                   time = m.EnvSafetyTime,//年份
                                                   keyRiskSource = m.EnvSafetyKeyRiskSource,//重点风险源
                                                   keyRiskNum = m.EnvSafetyKeyRiskNum,//重点风险源隐患数
                                                   keyRiskRate = ((decimal)m.EnvSafetyKeyRiskNum / (decimal)m.EnvSafetyKeyRiskSource),
                                                   keyRiskRanking = 0,
                                                   abarbeitungNum = m.EnvSafetyAbarbeitungNum,//整改完成数
                                                   abarbeitungRate = m.EnvSafetyAbarbeitungRate,//整改完成率
                                                   abarbeitungRanking=0,
                                                   overdueNum = m.EnvSafetyOverdueNum,//超期整改数
                                                   overdueRate = m.EnvSafetyOverdueRate,//超期整改率
                                                   overdueRanking=0,                            //
                                                   createTime = m.EnvSafetyCreateTime,//创建时间
                                                   createId = m.EnvSafetyCreateId,//创建人id
                                                   createUser = m.EnvSafetyCreateUser,//创建人
                                                   updateTime = m.EnvSafetyUpdateTime,//更新时间
                                                   updateUser = m.EnvSafetyUpdateUser,//修改人
                                                   updateId = m.EnvSafetyUpdateId,//修改人id
                                               }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        EnvSafetyData = EnvSafetyData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        EnvSafetyData = EnvSafetyData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        EnvSafetyData = EnvSafetyData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        EnvSafetyData = EnvSafetyData.Where(x => x.time < endTime).ToList();
                    }
                    //重点风险源隐患发现率排序
                    EnvSafetyData = EnvSafetyData.OrderBy(x => x.keyRiskRate).ToList();
                    for (var i = 0; i < EnvSafetyData.Count; i++) {
                        EnvSafetyData[i].keyRiskRanking = i + 1;
                    }
                    //整改完成率排序
                    EnvSafetyData = EnvSafetyData.OrderBy(x => x.abarbeitungRate).ToList();
                    for (var i = 0; i < EnvSafetyData.Count; i++)
                    {
                        EnvSafetyData[i].abarbeitungRanking = i + 1;
                    }
                    ////整改完成率排序
                    //EnvSafetyData = EnvSafetyData.OrderBy(x => x.overdueRate).ToList();
                    //for (var i = 0; i < EnvSafetyData.Count; i++)
                    //{
                    //    EnvSafetyData[i].overdueRanking = i + 1;
                    //}

                    EnvSafetyData = EnvSafetyData.OrderByDescending(x => x.time).ThenBy(x=>x.areaName).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = EnvSafetyData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = EnvSafetyData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = EnvSafetyData,
                            count = EnvSafetyData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取环境安全评估详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*EnvSafetyId:环境安全评估记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getEnvSafetyById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid EnvSafetyId = js.envSafetyId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == EnvSafetyId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.EnvSafetys
                                   where m.EnvSafetyId==EnvSafetyId
                                   select new
                                   {
                                       id = m.EnvSafetyId,//环境安全评估值记录id                                                   
                                       areaName = m.EnvSafetyAreaName,//区域名称
                                       areaId = m.EnvSafetyAreaId,//区域id
                                       time = m.EnvSafetyTime,//时间
                                       keyRiskSource = m.EnvSafetyKeyRiskSource,//重点风险源
                                       keyRiskNum = m.EnvSafetyKeyRiskNum,//重点风险源隐患数
                                       abarbeitungNum = m.EnvSafetyAbarbeitungNum,//整改完成数
                                       abarbeitungRate = m.EnvSafetyAbarbeitungRate,//整改完成率
                                       overdueNum = m.EnvSafetyOverdueNum,//超期整改数
                                       overdueRate = m.EnvSafetyOverdueRate,//超期整改率        
                                       createTime = m.EnvSafetyCreateTime,//创建时间
                                       createId = m.EnvSafetyCreateId,//创建人id
                                       createUser = m.EnvSafetyCreateUser,//创建人
                                       updateTime = m.EnvSafetyUpdateTime,//更新时间
                                       updateUser = m.EnvSafetyUpdateUser,//修改人
                                       updateId = m.EnvSafetyUpdateId,//修改人id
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
        /// 删除环境安全评估统计
        /// </summary>
        /// <param name="json">
        /// 请求参数：{EnvSafetyId:环境安全评估记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteEnvSafety(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid EnvSafetyId = js.envSafetyId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == EnvSafetyId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.EnvSafetys.Where(x => x.EnvSafetyId == EnvSafetyId).ToList();
                    if (d.Count() > 0)
                    {
                        db.EnvSafetys.RemoveRange(d);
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
        public async Task<object> CheckEnvSafetyUnique(JObject json)
        {
            try
            {
                dynamic js = json;
                DateTime time = js.time;//填报日期
                Guid areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                using (var db = new NingBoServeContext())
                {
                    var evaluateData = await db.EnvSafetys.Where(x =>
                    x.EnvSafetyTime == time &&
                    x.EnvSafetyAreaId == areaId &&
                    x.EnvSafetyAreaName == areaName 
                    ).ToListAsync();
                    return evaluateData.Count() >= 1;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// 环境安全评估值，完成率和整改完成率
        /// </summary>
        public class EnvSafetyUseForRanking
        {
            ///<summary>
            ///环境安全Id
            ///</summary> 
            public Guid id { get; set; }
            ///<summary>
            ///时间
            ///</summary> 
            public DateTime time { get; set; }
            ///<summary>
            ///区域Id
            ///</summary> 
            public Guid areaId { get; set; }
            ///<summary>
            ///区县名称
            ///</summary> 
            public string areaName { get; set; }
            ///<summary>
            ///重点风险源
            ///</summary> 
            public int? keyRiskSource { get; set; }
            ///<summary>
            ///重点 风险源隐患数
            ///</summary> 
            public int? keyRiskNum { get; set; }
            ///<summary>
            ///整改完成数
            ///</summary> 
            public int? abarbeitungNum { get; set; }
            ///<summary>
            ///整改完成率
            ///</summary> 
            public decimal? abarbeitungRate { get; set; }
            ///<summary>
            ///超期整改数
            ///</summary> 
            public int? overdueNum { get; set; }
            ///<summary>
            ///超期整改率
            ///</summary> 
            public decimal? overdueRate { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public DateTime createTime { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public string createUser { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public Guid createId { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public DateTime? updateTime { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public string updateUser { get; set; }
            ///<summary>
            ///
            ///</summary> 
            public Guid? updateId { get; set; }
            public int? keyRiskRanking { get; set; }
            public int? overdueRanking { get; set; }
            public int? abarbeitungRanking { get; set; }

            public decimal? keyRiskRate { get; set;  }

        }
    }
}
