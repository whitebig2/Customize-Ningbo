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
    /// 正面清单及培育企业服务值处理类
    /// </summary>
    public class PositiveListDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public PositiveListDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }


        /// <summary>
        /// 新增修改正面清单及培育企业服务值
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdatePositiveList(JObject json)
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
                    PositiveList i = null;

                    if (rstate == "add")
                    {
                        i = new PositiveList();
                        i.PositiveListCreateTime = DateTime.Now;//创建时间
                        i.PositiveListCreateId = js.userId;//修改人id
                        i.PositiveListCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.PositiveLists
                                   where o.PositiveListId == id
                                   select o).FirstOrDefaultAsync();
                        i.PositiveListUpdateTime = DateTime.Now;//修改时间
                        i.PositiveListUpdateId = js.userId;//修改人id
                        i.PositiveListUpdateUser = js.userName;//修改人id
                    }
                    i.PositiveListId = id;//正面清单及培育企业服务值记录id
                    i.PositiveListAreaId = js.areaId;//区域id
                    i.PositiveListAreaName = js.areaName;//区域名称，一般不会变动
                    i.PositiveListYear = js.year;//年份
                    i.PositiveListTeam = js.team;//队伍组建情况（0无组建1有组建）
                    i.PositiveListNurtureEnterprise = js.nurtureEnterprise;//培育企业数
                    i.PositiveListServiceEnterprise = js.serviceEnterprise;//服务企业数 
                    i.PositiveListProblemFound = js.problemFound;//发现问题数
                    if (rstate == "add") db.PositiveLists.Add(i);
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
        /// 获取正面清单及培育企业服务列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（关联类型(0专项行动,1特别赋分,2环境问题,3典型案例)）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetPositiveListList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year;//案件类型类型
                int? team = js.team;//是否组建队伍
                Guid? areaId = js.areaId;//区域id
                string areaName = js.areaName;//区域名称
                DateTime? startTime = js.startTime;
                DateTime? endTime = js.endTime;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var positiveListData = await (from m in db.PositiveLists
                                                  select new
                                                  {
                                                      id = m.PositiveListId,//正面清单及培育企业服务值记录id
                                                      areaId = m.PositiveListAreaId,//区域id
                                                      areaName = m.PositiveListAreaName,//区域名称
                                                      year=m.PositiveListYear,//年份
                                                      team = m.PositiveListTeam,//队伍组建情况（0无组建1有组建）
                                                      nurtureEnterprise = m.PositiveListNurtureEnterprise,//培育企业数
                                                      serviceEnterprise = m.PositiveListServiceEnterprise,//服务企业数
                                                      problemFound = m.PositiveListProblemFound,//发现问题数
                                                      createTime = m.PositiveListCreateTime,//创建时间
                                                      createId = m.PositiveListCreateId,//创建人id
                                                      createUser = m.PositiveListCreateUser,//创建人
                                                      updateTime = m.PositiveListUpdateTime,//更新时间
                                                      updateUser = m.PositiveListUpdateUser,//修改人
                                                      updateId = m.PositiveListUpdateId,//修改人id
                                                  }
                                                  ).ToListAsync();
                    //数据过滤
                    if (year.HasValue)
                    {
                        positiveListData = positiveListData.Where(t => t.year == year).ToList();
                    }
                    if (team.HasValue)
                    {
                        positiveListData = positiveListData.Where(t => t.team == team).ToList();
                    }
                    if (areaId.HasValue)
                    {
                        positiveListData = positiveListData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        positiveListData = positiveListData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }

                    //if (startTime.HasValue)
                    //{
                    //    positiveListData = positiveListData.Where(x => x.time >= startTime).ToList();
                    //}
                    //if (endTime.HasValue)
                    //{
                    //    positiveListData = positiveListData.Where(x => x.time < endTime).ToList();
                    //}
                    positiveListData = positiveListData.OrderByDescending(x => x.year).ThenBy(x=>x.areaName).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = positiveListData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = positiveListData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = positiveListData,
                            count = positiveListData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 获取正面清单及培育企业服务详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*positiveListsId:正面清单及培育企业服务记录id}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetPositiveListById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid positiveListsId = js.positiveListsId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == positiveListsId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.PositiveLists
                                   where m.PositiveListId==positiveListsId
                                   select new
                                   {
                                       id = m.PositiveListId,//正面清单及培育企业服务值记录id
                                       areaId = m.PositiveListAreaId,//区域id
                                       areaName = m.PositiveListAreaName,//区域名称
                                       year = m.PositiveListYear,//年份
                                       team = m.PositiveListTeam,//队伍组建情况（0无组建1有组建）
                                       nurtureEnterprise = m.PositiveListNurtureEnterprise,//培育企业数
                                       serviceEnterprise = m.PositiveListServiceEnterprise,//服务企业数
                                       problemFound = m.PositiveListProblemFound,//发现问题数
                                       createTime = m.PositiveListCreateTime,//创建时间
                                       createId = m.PositiveListCreateId,//创建人id
                                       createUser = m.PositiveListCreateUser,//创建人
                                       updateTime = m.PositiveListUpdateTime,//更新时间
                                       updateUser = m.PositiveListUpdateUser,//修改人
                                       updateId = m.PositiveListUpdateId,//修改人id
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
        /// 删除正面清单及培育企业服务记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{positiveListsId:正面清单及培育企业服务记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeletePositiveList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid positiveListsId = js.positiveListsId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == positiveListsId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.PositiveLists.Where(x => x.PositiveListId == positiveListsId).ToList();
                    if (d.Count() > 0)
                    {
                        db.PositiveLists.RemoveRange(d);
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
