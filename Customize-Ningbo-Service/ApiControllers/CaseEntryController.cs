using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 案件录入情况及问题发现率接口
    /// </summary>
    public class CaseEntryController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.CaseEntryDal caseEntryDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public CaseEntryController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            caseEntryDal = new DAL.CaseEntryDal(dbContext);
        }

        /// <summary>
        ///  新增修改案件录入情况及问题发现率
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//上报时间
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "lawEnforcementAgencies":12//执法机构数量(个）
        ///  <br/> "reportingAgency":1,//上报机构数量(个)
        ///  <br/>"lawEnforcementOfficers":0,//执法人员数量(人)
        ///  <br/>"institutionProportion":2,//上报检查数据机构占比(百分比)
        ///  <br/>"inspectionRecords":2,//上报执法检查记录(条)
        ///  <br/>"reportPerCapita":2,//人均上报数量(条)
        ///  <br/>"numberOfPeople":2,//出动人数
        ///  <br/>"visits":2,//出动人次
        ///  <br/>"activeRate":2,//执法人员活跃率
        ///  <br/>"questions":2,//发现问题数量
        ///  <br/>"questionsProportion":2,//问题占比
        ///  <br/>"questionsAvg":2,//人均发现问题数量(个)
        ///  <br/>"remark":2,//备注
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateCaseEntry(JObject json)
        {
            return await caseEntryDal.AddOrUpdateCaseEntry(json);
        }


        /// <summary>
        /// 根据条件获取案件列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        ///  <br/>         "id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>         "time":"2022-01-01",//上报时间
        ///  <br/>         "areaName":"ad",//区域名称，一般不会变动
        ///  <br/>         "areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/>          "lawEnforcementAgencies":12//执法机构数量(个）
        ///  <br/>          "reportingAgency":1,//上报机构数量(个)
        ///  <br/>         "lawEnforcementOfficers":0,//执法人员数量(人)
        ///  <br/>         "institutionProportion":2,//上报检查数据机构占比(百分比)
        ///  <br/>         "inspectionRecords":2,//上报执法检查记录(条)
        ///  <br/>         "reportPerCapita":2,//人均上报数量(条)
        ///  <br/>         "numberOfPeople":2,//出动人数
        ///  <br/>         "visits":2,//出动人次
        ///  <br/>         "activeRate":2,//执法人员活跃率
        ///  <br/>         "questions":2,//发现问题数量
        ///  <br/>         "questionsProportion":2,//问题占比
        ///  <br/>         "questionsAvg":2,//人均发现问题数量(个)
        ///  <br/>         "remark":2,//备注
        /// <br/>         "createTime":"2022-03-22",//创建时间
        /// <br/>         "createId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/>         "createUser":"飒飒的3",//创建人
        /// <br/>         "updateTime":"2022-08-09",//数据历史记录时间，该记录最早生成时间
        /// <br/>         "updateId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//修改人id
        /// <br/>         "updateUser":"公共",//修改人
        /// <br/>  }
        /// <br/>  ],
        /// <br/>   "count":4//记录数
        /// <br/>   }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetEvaluateList(JObject json)
        {
            return await caseEntryDal.GetCaseEntryList(json);
        }

        /// <summary>
        /// 根据记录id获取案件录入情况及问题发现率记录详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*caseEntryId:案件录入情况及问题发现率记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/> "id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//上报时间
        ///  <br/> "areaName":"ad",//区域名称，一般不会变动
        ///  <br/> "areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "lawEnforcementAgencies":12//执法机构数量(个）
        ///  <br/> "reportingAgency":1,//上报机构数量(个)
        ///  <br/> "lawEnforcementOfficers":0,//执法人员数量(人)
        ///  <br/> "institutionProportion":2,//上报检查数据机构占比(百分比)
        ///  <br/> "inspectionRecords":2,//上报执法检查记录(条)
        ///  <br/> "reportPerCapita":2,//人均上报数量(条)
        ///  <br/> "numberOfPeople":2,//出动人数
        ///  <br/> "visits":2,//出动人次
        ///  <br/> "activeRate":2,//执法人员活跃率
        ///  <br/> "questions":2,//发现问题数量
        ///  <br/> "questionsProportion":2,//问题占比
        ///  <br/> "questionsAvg":2,//人均发现问题数量(个)
        ///  <br/> "remark":2,//备注
        /// <br/> "createTime":"2022-03-22",//创建时间
        /// <br/> "createId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/> "createUser":"飒飒的3",//创建人
        /// <br/> "updateTime":"2022-08-09",//数据历史记录时间，该记录最早生成时间
        /// <br/> "updateId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//修改人id
        /// <br/> "updateUser":"公共",//修改人
        /// <br/> "fileList": [{//文件列表
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        ///<br/> }],
        /// <br/>}
        /// </param>
        /// <returns></returns>0
        [HttpPost]
        public async Task<object> GetCaseEntryById(JObject json)
        {
            return await caseEntryDal.GetCaseEntryById(json);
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
        [HttpPost]
        public async Task<object> DeleteCaseEntry(JObject json)
        {
            return await caseEntryDal.DeleteCaseEntry(json);
        }

       
    }
}
