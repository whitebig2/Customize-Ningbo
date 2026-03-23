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
    /// 环境安全评估值
    /// </summary>
    public class EnvSafetyController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.EnvSafetyDal EnvSafetyDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public EnvSafetyController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            EnvSafetyDal = new DAL.EnvSafetyDal(dbContext);
        }



        /// <summary>
        ///  新增修改环境安全评估值
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "keyRiskSource":200//重点风险源
        ///  <br/>"keyRiskNum":100,//重点风险源隐患数
        ///  <br/>"abarbeitungNum":100,//整改完成数
        ///  <br/>"abarbeitungRate":22.2,//整改完成率
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateEnvSafety(JObject json)
        {
            return await EnvSafetyDal.AddOrUpdateEnvSafety(json);
        }
        /// <summary>
        /// 根据条件获取环境安全评估值列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "keyRiskSource":200//重点风险源
        ///  <br/>"keyRiskNum":100,//重点风险源隐患数
        ///  <br/>"abarbeitungNum":100,//整改完成数
        ///  <br/>"abarbeitungRate":22.2,//整改完成率
        ///  <br/>"overdueNum":200,//超期整改数
        ///  <br/>"overdueRate":44.4,//超期整改率
        ///  <br/>"keyRiskRate":33.3,//重点风险源隐患发现率
        ///  <br/>"keyRiskRanking":1,//重点风险源隐患排行
        ///  <br/>"abarbeitungRanking":1,//整改完成排行
        ///  <br/>"overdueRanking":1,//超期整改排行
        /// <br/>"createTime":"2022-03-22",//创建时间
        /// <br/>"createId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/>"createUser":"飒飒的3",//创建人
        /// <br/>"updateTime":"2022-08-09",//数据历史记录时间，该记录最早生成时间
        /// <br/>"updateId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//修改人id
        /// <br/>"updateUser":"公共",//修改人
        /// <br/>  }
        /// <br/>  ],
        /// <br/>   "count":4//记录数
        /// <br/>   }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> getEnvSafetyList(JObject json)
        {
            return await EnvSafetyDal.getEnvSafetyList(json);
        }

        /// <summary>
        /// 根据记录id获取环境安全评估值详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{envSafetyId:环境安全评估值记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "keyRiskSource":200//重点风险源
        ///  <br/>"keyRiskNum":100,//重点风险源隐患数
        ///  <br/>"abarbeitungNum":100,//整改完成数
        ///  <br/>"abarbeitungRate":22.2,//整改完成率
        ///  <br/>"overdueNum":200,//超期整改数
        ///  <br/>"overdueRate":44.4,//超期整改率
        /// <br/>"createTime":"2022-03-22",//创建时间
        /// <br/>"createId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/>"createUser":"飒飒的3",//创建人
        /// <br/>"updateTime":"2022-08-09",//数据历史记录时间，该记录最早生成时间
        /// <br/>"updateId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//修改人id
        /// <br/>"updateUser":"公共",//修改人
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
        public async Task<object> GetEnvSafetyById(JObject json)
        {
            return await EnvSafetyDal.getEnvSafetyById(json);
        }
        /// <summary>
        /// 删除新增环境安全评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{envSafetyId:环境安全评估值记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteEnvSafety(JObject json)
        {
            return await EnvSafetyDal.DeleteEnvSafety(json);
        }

        /// <summary>
        /// 检查环境安全评估值记录是否存在
        /// </summary>
        /// <param name="json">
        ///  <br/>请求参数：{time:填报日期年,areaId:区域id，areaName：区域名称}
        /// 返回参数：{true/false/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> CheckEnvSafetyUnique(JObject json)
        {

            return await EnvSafetyDal.CheckEnvSafetyUnique(json);
        }
    }
}
