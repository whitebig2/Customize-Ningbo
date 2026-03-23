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
    /// 案件录入情况及问题发现率处理类
    /// </summary>
    public class CaseEntryDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public CaseEntryDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 新增修改案件录入情况及问题发现率
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateCaseEntry(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    CaseEntry i = null;

                    if (rstate == "add")
                    {
                        i = new CaseEntry();
                        i.CaseEntryCreateTime = DateTime.Now;//创建时间
                        i.CaseEntryCreateId = js.userId;//修改人id
                        i.CaseEntryCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.CaseEntries
                                   where o.CaseEntryId == id
                                   select o).FirstOrDefaultAsync();
                        i.CaseEntryUpdateTime = DateTime.Now;//修改时间
                        i.CaseEntryUpdateId = js.userId;//修改人id
                        i.CaseEntryUpdateUser = js.userName;//修改人id
                    }
                    i.CaseEntryId = id;//案件录入情况及问题发现率记录id
                    i.CaseEntryTime = js.time;//上报时间
                    i.CaseEntryAreaName = js.areaName;//区域名称
                    i.CaseEntryAreaId = js.areaId;//区域id
                    i.CaseEntryLawEnforcementAgencies = js.lawEnforcementAgencies;//执法机构数量(个
                    i.CaseEntryReportingAgency = js.reportingAgency;//上报机构数量(个)
                    i.CaseEntryLawEnforcementOfficers = js.lawEnforcementOfficers;//执法人员数量(人)
                    i.CaseEntryInstitutionProportion = js.institutionProportion;// 上报检查数据机构占比(百分比)
                    i.CaseEntryInspectionRecords = js.inspectionRecords;//上报执法检查记录(条)
                    i.CaseEntryReportPerCapita = js.reportPerCapita;// 人均上报数量(条)
                    i.CaseEntryNumberOfPeople = js.numberOfPeople;// 出动人数
                    i.CaseEntryVisits = js.visits;//出动人次
                    i.CaseEntryActiveRate = js.activeRate;//执法人员活跃率
                    i.CaseEntryQuestions = js.questions;//发现问题数量
                    i.CaseEntryQuestionsProportion = js.questionsProportion;//问题占比
                    i.CaseEntryQuestionsAvg = js.questionsAvg;//人均发现问题数量(个)
                    i.CaseEntryRemark = js.remark;//备注
                    if (rstate == "add") db.CaseEntries.Add(i);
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
        /// 获取案件录入情况及问题发现率列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetCaseEntryList(JObject json)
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
                    var caseEntryData = await (from m in db.CaseEntries
                                              select new
                                              {
                                                  id = m.CaseEntryId,//案件录入情况及问题发现率记录id
                                                  time = m.CaseEntryTime,//上报时间
                                                  areaName = m.CaseEntryAreaName,//区域名称
                                                  areaId = m.CaseEntryAreaId,//区域id
                                                  lawEnforcementAgencies = m.CaseEntryLawEnforcementAgencies,//执法机构数量(个)
                                                  reportingAgency = m.CaseEntryReportingAgency,//上报机构数量(个)
                                                  lawEnforcementOfficers = m.CaseEntryLawEnforcementOfficers,//执法人员数量(人)
                                                  institutionProportion = m.CaseEntryInstitutionProportion,//上报检查数据机构占比(百分比)
                                                  inspectionRecords = m.CaseEntryInspectionRecords,//上报执法检查记录(条)
                                                  reportPerCapita = m.CaseEntryReportPerCapita,//人均上报数量(条)
                                                  numberOfPeople = m.CaseEntryNumberOfPeople,//出动人数
                                                  visits = m.CaseEntryVisits,//出动人次
                                                  activeRate = m.CaseEntryActiveRate,//执法人员活跃率
                                                  questions = m.CaseEntryQuestions,//发现问题数量
                                                  questionsProportion=m.CaseEntryQuestionsProportion,//问题占比
                                                  questionsAvg = m.CaseEntryQuestionsAvg,//人均发现问题数量(个)
                                                  remark = m.CaseEntryRemark,//备注
                                                  createTime = m.CaseEntryCreateTime,//创建时间
                                                  createId = m.CaseEntryCreateId,//创建人id
                                                  createUser = m.CaseEntryCreateUser,//创建人
                                                  updateTime = m.CaseEntryUpdateTime,//更新时间
                                                  updateUser = m.CaseEntryUpdateUser,//修改人
                                                  updateId = m.CaseEntryUpdateId,//修改人id
                                              }
                                                  ).ToListAsync();
                    //数据过滤
                    if (areaId.HasValue)
                    {
                        caseEntryData = caseEntryData.Where(t => t.areaId == areaId).ToList();
                    }
                    if (!string.IsNullOrEmpty(areaName))
                    {
                        caseEntryData = caseEntryData.Where(t => t.areaName.Contains(areaName)).ToList();
                    }
                    if (startTime.HasValue)
                    {
                        caseEntryData = caseEntryData.Where(x => x.time >= startTime).ToList();
                    }
                    if (endTime.HasValue)
                    {
                        caseEntryData = caseEntryData.Where(x => x.time < endTime).ToList();
                    }
                    caseEntryData = caseEntryData.OrderByDescending(x => x.time).ToList();
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = caseEntryData.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = caseEntryData.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = caseEntryData,
                            count = caseEntryData.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }




        /// <summary>
        /// 获取案件录入情况及问题发现率详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*caseEntryId:案件录入情况及问题发现率记录}
        ///  <br/>
        /// 返回参数：<br/> 
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> GetCaseEntryById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid caseEntryId = js.caseEntryId;
                using (var db = new NingBoServeContext())
                {
                    //关联文件列表
                    var fileList = db.UploadFiles.Where(f => f.UploadFilesAssociateId == caseEntryId).Select(f => new
                    {
                        fileId = f.UploadFilesId,//
                        filesUploadTime = f.UploadFilesUploadTime,//文件上传时间
                        filesName = f.UploadFilesName,//文件名称
                        filesPath = f.UploadFilesPath,//文件路径
                        filesUploader = f.UploadFilesUploader,//文件上传人 
                    }).ToList();
                    var t = await (from m in db.CaseEntries
                                   where m.CaseEntryId == caseEntryId
                                   select new
                                   {
                                       id = m.CaseEntryId,//案件录入情况及问题发现率记录id
                                       time = m.CaseEntryTime,//上报时间
                                       areaName = m.CaseEntryAreaName,//区域名称
                                       areaId = m.CaseEntryAreaId,//区域id
                                       lawEnforcementAgencies = m.CaseEntryLawEnforcementAgencies,//执法机构数量(个)
                                       reportingAgency = m.CaseEntryReportingAgency,//上报机构数量(个)
                                       lawEnforcementOfficers = m.CaseEntryLawEnforcementOfficers,//执法人员数量(人)
                                       institutionProportion = m.CaseEntryInstitutionProportion,//上报检查数据机构占比(百分比)
                                       inspectionRecords = m.CaseEntryInspectionRecords,//上报执法检查记录(条)
                                       reportPerCapita = m.CaseEntryReportPerCapita,//人均上报数量(条)
                                       numberOfPeople = m.CaseEntryNumberOfPeople,//出动人数
                                       visits = m.CaseEntryVisits,//出动人次
                                       activeRate = m.CaseEntryActiveRate,//执法人员活跃率
                                       questions = m.CaseEntryQuestions,//发现问题数量
                                       questionsProportion = m.CaseEntryQuestionsProportion,//问题占比
                                       questionsAvg = m.CaseEntryQuestionsAvg,//人均发现问题数量(个)
                                       remark = m.CaseEntryRemark,//备注
                                       createTime = m.CaseEntryCreateTime,//创建时间
                                       createId = m.CaseEntryCreateId,//创建人id
                                       createUser = m.CaseEntryCreateUser,//创建人
                                       updateTime = m.CaseEntryUpdateTime,//更新时间
                                       updateUser = m.CaseEntryUpdateUser,//修改人
                                       updateId = m.CaseEntryUpdateId,//修改人id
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
        /// 删除案件录入情况及问题发现率记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*caseEntryId:案件录入情况及问题发现率记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<object> DeleteCaseEntry(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid caseEntryId = js.caseEntryId;
                using (var db = new NingBoServeContext())
                {
                    //同时还要删除附件
                    var fileList = db.UploadFiles.Where(x => x.UploadFilesAssociateId == caseEntryId).ToList();
                    foreach (var file in fileList)
                    {
                        db.UploadFiles.Remove(file);
                        Models.Tool.FileHelper.DeleteFile(file.UploadFilesPath);
                    }
                    var d = db.CaseEntries.Where(x => x.CaseEntryId == caseEntryId).ToList();
                    if (d.Count() > 0)
                    {
                        db.CaseEntries.RemoveRange(d);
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
