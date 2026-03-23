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
    /// 执法规范化评估值接口
    /// </summary>
    public class EvaluateController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.EvaluateDal evaluateDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public EvaluateController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            evaluateDal = new DAL.EvaluateDal(dbContext);
        }

        /// <summary>
        ///  新增修改执法规范化评估值
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//填报日期
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "real":12//得分
        ///  <br/> "title":1,//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
        ///  <br/>"timeType":0,//时间类别（0上半年，1下半年）
        ///  <br/>"reason":"asdadadasdasdasdas",//扣分原因 
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateEvaluate(JObject json)
        {
            return await evaluateDal.AddOrUpdateEvaluate(json);
        }


        /// <summary>
        /// 根据条件获取案件列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{year:填报日期年，timeType:时间类别（0上半年，1下半年）,areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>         "id":"b826065e-7aee-94fa-fabd-2de49e4bba53",//环境行政处罚及刑事案件月报记录id
        /// <br/>          "time":"2022-03-01",//填报时间
        /// <br/>         "areaName":"撒大苏打",//区域名称
        /// <br/>         "areaId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//区域id
        /// <br/>         "real":12//得分
        /// <br/>         "title":1,//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
        /// <br/>         "timeType":0,//时间类别（0上半年，1下半年）
        /// <br/>         "reason":"asdadadasdasdasdas",//扣分原因 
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
            return await evaluateDal.GetEvaluateList(json);
        }

        /// <summary>
        /// 根据记录id获取执法规范化评估值记录详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{evaluateId:执法规范化评估值记录记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/> "id": "777ac400-1ff7-1357-dfad-f9c8c74f4a44",//执法规范化评估值记录记录id
        /// <br/> "areaName": "海曙区",//区域名称
        /// <br/> "areaId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//区域id
        /// <br/> "time": "2022-03-22"//填报时间
        /// <br/> "real":12//得分
        /// <br/> "title":1,//三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
        /// <br/> "timeType":0,//时间类别（0上半年，1下半年）
        /// <br/> "reason":"asdadadasdasdasdas",//扣分原因 
        /// <br/> "createTime": "2022-03-21"//创建时间
        /// <br/> "createId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//创建人id
        /// <br/> "createUser": "阿德撒旦"//创建人
        /// <br/> "updateTime": "2022-03-25"//更新时间
        /// <br/> "updateUser": "阿德撒旦"//修改人
        /// <br/> "updateId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//修改人id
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
        public async Task<object> GetEvaluateById(JObject json)
        {
            return await evaluateDal.GetEvaluateById(json);
        }
        /// <summary>
        /// 删除执法规范化评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{evaluateId:执法规范化评估值记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteEvaluate(JObject json)
        {
            return await evaluateDal.DeleteEvaluate(json);
        }

        /// <summary>
        /// 检查执法规范化评估值记录是否存在
        /// </summary>
        /// <param name="json">
        ///  <br/>请求参数：{year:填报日期年（年份），timeType:时间类别（0上半年，1下半年）,areaId:区域id，areaName：区域名称，title：三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）}
        ///  <br/>
        /// 返回参数：{true/false/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> CheckEvaluateUnique(JObject json)
        {
            
            return await evaluateDal.CheckEvaluateUnique(json);
        }

        
    }
}
