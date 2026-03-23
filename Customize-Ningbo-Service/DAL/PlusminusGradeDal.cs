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
    /// 加减分
    /// </summary>
    public class PlusminusGradeDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public PlusminusGradeDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }



        /// <summary>
        /// 新增修改加减分
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdatePlusminusGrade(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    PlusminusGrade i = null;

                    if (rstate == "add")
                    {
                        i = new PlusminusGrade();
                        i.PlusminusGradeCreateTime = DateTime.Now;//创建时间
                        i.PlusminusGradeCreateId = js.userId;//创建人id
                        i.PlusminusGradeCreateUser = js.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.PlusminusGrades
                                   where o.PlusminusGradeId == id
                                   select o).FirstOrDefaultAsync();
                        i.PlusminusGradeUpdateTime = DateTime.Now;//修改时间
                        i.PlusminusGradeUpdateId = js.userId;//修改人id
                        i.PlusminusGradeUpdateUser = js.userName;//修改人id
                    }
                    i.PlusminusGradeId = id;//环境行政处罚及刑事案件月报记录id                  
                    i.PlusminusGradeAreaName = js.areaName;//区域名称，一般不会变动
                    i.PlusminusGradeAreaId = js.areaId;//区域id
                    i.PlusminusGradeType = js.type;//类别
                    i.PlusminusGradeCause = js.cause;//加减分事由
                    i.PlusminusGradeStartTime = js.startTime;//开始时间
                    i.PlusminusGradeEndTime = js.endTime;//结束时间
                    i.PlusminusGradeIsAdd = js.isAdd;//true 加分，false减分
                    i.PlusminusGradeScore = js.score;//分值      
                    if (rstate == "add") db.PlusminusGrades.Add(i);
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
        /// 获取加减分列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getPlusminusGradeList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                string key = js.key;//只查询关键字搜索
                int? Type = js.type;//类别
                int? isAdd = js.isAdd;//null全部,1加分,2减分
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var PlusminusGradeData = await (from m in db.PlusminusGrades
                                                    select new
                                                    {
                                                        id = m.PlusminusGradeId,//加减分记录id                                                   
                                                        areaName = m.PlusminusGradeAreaName,//区域名称
                                                        areaId = m.PlusminusGradeAreaId,//区域id
                                                        type = m.PlusminusGradeType,//类别
                                                        cause = m.PlusminusGradeCause,//加减分事由
                                                        startTime = m.PlusminusGradeStartTime,//开始时间
                                                        endTime = m.PlusminusGradeEndTime,//结束时间
                                                        isAdd = m.PlusminusGradeIsAdd,//true 加分，false减分
                                                        score = m.PlusminusGradeScore,//分数                                                    
                                                        createTime = m.PlusminusGradeCreateTime,//创建时间
                                                        createId = m.PlusminusGradeCreateId,//创建人id
                                                        createUser = m.PlusminusGradeCreateUser,//创建人
                                                        updateTime = m.PlusminusGradeUpdateTime,//更新时间
                                                        updateUser = m.PlusminusGradeUpdateUser,//修改人
                                                        updateId = m.PlusminusGradeUpdateId,//修改人id
                                                    }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        PlusminusGradeData = PlusminusGradeData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        PlusminusGradeData = PlusminusGradeData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (!string.IsNullOrEmpty(key))
                    {
                        PlusminusGradeData = PlusminusGradeData.Where(t => t.cause.Contains(key)).ToList();
                    }
                    if (Type.HasValue) {
                        PlusminusGradeData = PlusminusGradeData.Where(t => t.type == Type).ToList();
                    }
                    if (isAdd.HasValue) {
                        PlusminusGradeData = PlusminusGradeData.Where(x => x.isAdd==isAdd).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        PlusminusGradeData = PlusminusGradeData.Where(x => x.startTime >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        PlusminusGradeData = PlusminusGradeData.Where(x => x.endTime < endTime).ToList();
                    }
                    PlusminusGradeData = PlusminusGradeData.OrderByDescending(x => x.startTime).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = PlusminusGradeData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = PlusminusGradeData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = PlusminusGradeData,
                            count = PlusminusGradeData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取加减分详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*PlusminusGradeId:加减分记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> getPlusminusGradeById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid PlusminusGradeId = js.plusminusGradeId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == PlusminusGradeId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.PlusminusGrades
                                   where m.PlusminusGradeId==PlusminusGradeId
                                   select new
                                   {
                                       id = m.PlusminusGradeId,//加减分记录id                                                   
                                       areaName = m.PlusminusGradeAreaName,//区域名称
                                       areaId = m.PlusminusGradeAreaId,//区域id
                                       type = m.PlusminusGradeType,//类别
                                       cause = m.PlusminusGradeCause,//加减分事由
                                       startTime = m.PlusminusGradeStartTime,//开始时间
                                       endTime = m.PlusminusGradeEndTime,//结束时间
                                       isAdd = m.PlusminusGradeIsAdd,//true 加分，false减分
                                       score = m.PlusminusGradeScore,//分数                                                    
                                       createTime = m.PlusminusGradeCreateTime,//创建时间
                                       createId = m.PlusminusGradeCreateId,//创建人id
                                       createUser = m.PlusminusGradeCreateUser,//创建人
                                       updateTime = m.PlusminusGradeUpdateTime,//更新时间
                                       updateUser = m.PlusminusGradeUpdateUser,//修改人
                                       updateId = m.PlusminusGradeUpdateId,//修改人id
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
        /// 删除加减分统计
        /// </summary>
        /// <param name="json">
        /// 请求参数：{PlusminusGradeId:加减分记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeletePlusminusGrade(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid PlusminusGradeId = js.plusminusGradeId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == PlusminusGradeId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.PlusminusGrades.Where(x => x.PlusminusGradeId == PlusminusGradeId).ToList();
                    if (d.Count() > 0)
                    {
                        db.PlusminusGrades.RemoveRange(d);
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
