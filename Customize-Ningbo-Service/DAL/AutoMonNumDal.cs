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
    /// 自动监控查处数
    /// </summary>
    public class AutoMonNumDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public AutoMonNumDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改自动监控查处数
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateAutoMonNum(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    AutoMonNum i = null;

                    if (rstate == "add")
                    {
                        i = new AutoMonNum();
                        i.AutoMonNumCreateTime = DateTime.Now;//创建时间
                        i.AutoMonNumCreateId = js.userId;//创建人id
                        i.AutoMonNumCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.AutoMonNums
                                   where o.AutoMonNumId == id
                                   select o).FirstOrDefaultAsync();
                        i.AutoMonNumUpdateTime = DateTime.Now;//修改时间
                        i.AutoMonNumUpdateId = js.userId;//修改人id
                        i.AutoMonNumUpdateUser = js.userName;//修改人id
                    }
                    i.AutoMonNumId = id;//环境行政处罚及刑事案件月报记录id                  
                    i.AutoMonNumAreaName = js.areaName;//区域名称，一般不会变动
                    i.AutoMonNumAreaId = js.areaId;//区域id
                    i.AutoMonNumTime = js.time;//时间
                    i.AutoMonNumQuarter = js.quarter;//季度
                    i.AutoMonNumSiteNum=js.siteNum;//自动监控站点数
                    i.AutoMonNumValidSiteNum= js.validSiteNum;//有效站点数
                    i.AutoMonNumOverHandleNum= js.overHandleNum;//超标督办数/件
                    i.AutoMonNumManageNum=js.manageNum;//超标督办件办理数
                    i.AutoMonNumEndNum=js.endNum;//超标督办办结数
                    i.AutoMonNumWarningNum=js.warningNum;//自动监控超标报警数
                    i.AutoMonNumInspectNum= js.inspectNum;//超标报警现场检查数
                    i.AutoMonNumUnfinishedNum=js.unfinishedNum;//未完成数
                    i.AutoMonNumSeverityPartNum=js.severityPartNum;//严重超标部督办数
                    i.AutoMonNumSeverityProvinceNum=js.severityProvinceNum;//严重超标省督办数
                    i.AutoMonNumMonitoringNum=js.monitoringNum;//视频监控异常数
                    if (rstate == "add") db.AutoMonNums.Add(i);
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
        /// 获取自动监控查处数列表
        /// </summary>
        /// <param name="json">           
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getAutoMonNumList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称          
                DateTime? Time = js.time;
                int? Quarter = js.quarter;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var AutoMonNumData = await (from m in db.AutoMonNums
                                               select new 
                                               {
                                                   id = m.AutoMonNumId,//自动监控查处数记录id                                                   
                                                   areaName = m.AutoMonNumAreaName,//区域名称
                                                   areaId = m.AutoMonNumAreaId,//区域id
                                                   time = m.AutoMonNumTime,//年份
                                                   siteNum=m.AutoMonNumSiteNum,//自动监控站点数
                                                   validSiteNum=m.AutoMonNumValidSiteNum,//有效站点数
                                                   overHandleNum=m.AutoMonNumOverHandleNum,//超标督办数/件
                                                   manageNum=m.AutoMonNumManageNum,//超标督办件办理数
                                                   endNum= m.AutoMonNumEndNum,//超标督办办结数
                                                   warningNum=m.AutoMonNumWarningNum,//自动监控超标报警数
                                                   inspectNum=m.AutoMonNumInspectNum,//超标报警现场检查数
                                                   unfinishedNum=m.AutoMonNumUnfinishedNum,//未完成数
                                                   severityPartNum=m.AutoMonNumSeverityPartNum,//严重超标部督办数
                                                   severityProvinceNum=m.AutoMonNumSeverityProvinceNum,//严重超标省督办数
                                                   monitoringNum=m.AutoMonNumMonitoringNum,//视频监控异常数
                                                   createTime = m.AutoMonNumCreateTime,//创建时间
                                                   createId = m.AutoMonNumCreateId,//创建人id
                                                   createUser = m.AutoMonNumCreateUser,//创建人
                                                   updateTime = m.AutoMonNumUpdateTime,//更新时间
                                                   updateUser = m.AutoMonNumUpdateUser,//修改人
                                                   updateId = m.AutoMonNumUpdateId,//修改人id
                                                   quarter=m.AutoMonNumQuarter,//季度
                                               }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        AutoMonNumData = AutoMonNumData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        AutoMonNumData = AutoMonNumData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (Time.HasValue)
                    {
                        AutoMonNumData = AutoMonNumData.Where(x => x.time.Year ==((DateTime)Time).Year).ToList();
                    }
                    if (Quarter.HasValue)
                    {
                        AutoMonNumData = AutoMonNumData.Where(x => x.quarter ==Quarter).ToList();
                    }
                   


                    AutoMonNumData = AutoMonNumData.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = AutoMonNumData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = AutoMonNumData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = AutoMonNumData,
                            count = AutoMonNumData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取自动监控查处数详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*AutoMonNumId:自动监控查处数记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getAutoMonNumById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid AutoMonNumId = js.autoMonNumId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == AutoMonNumId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.AutoMonNums
                                   where m.AutoMonNumId==AutoMonNumId
                                   select new
                                   {
                                       id = m.AutoMonNumId,//自动监控查处数记录id                                                   
                                       areaName = m.AutoMonNumAreaName,//区域名称
                                       areaId = m.AutoMonNumAreaId,//区域id
                                       time = m.AutoMonNumTime,//时间
                                       quarter=m.AutoMonNumQuarter,//季度
                                       siteNum = m.AutoMonNumSiteNum,//自动监控站点数
                                       validSiteNum = m.AutoMonNumValidSiteNum,//有效站点数
                                       overHandleNum = m.AutoMonNumOverHandleNum,//超标督办数/件
                                       manageNum = m.AutoMonNumManageNum,//超标督办件办理数
                                       endNum = m.AutoMonNumEndNum,//超标督办办结数
                                       warningNum = m.AutoMonNumWarningNum,//自动监控超标报警数
                                       inspectNum = m.AutoMonNumInspectNum,//超标报警现场检查数
                                       unfinishedNum = m.AutoMonNumUnfinishedNum,//未完成数
                                       severityPartNum = m.AutoMonNumSeverityPartNum,//严重超标部督办数
                                       severityProvinceNum = m.AutoMonNumSeverityProvinceNum,//严重超标省督办数
                                       monitoringNum = m.AutoMonNumMonitoringNum,//视频监控异常数
                                       createTime = m.AutoMonNumCreateTime,//创建时间
                                       createId = m.AutoMonNumCreateId,//创建人id
                                       createUser = m.AutoMonNumCreateUser,//创建人
                                       updateTime = m.AutoMonNumUpdateTime,//更新时间
                                       updateUser = m.AutoMonNumUpdateUser,//修改人
                                       updateId = m.AutoMonNumUpdateId,//修改人id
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
        /// 删除自动监控查处数统计
        /// </summary>
        /// <param name="json">
        /// 请求参数：{AutoMonNumId:自动监控查处数记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteAutoMonNum(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid AutoMonNumId = js.autoMonNumId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == AutoMonNumId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.AutoMonNums.Where(x => x.AutoMonNumId == AutoMonNumId).ToList();
                    if (d.Count() > 0)
                    {
                        db.AutoMonNums.RemoveRange(d);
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
