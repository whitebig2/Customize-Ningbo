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
    /// 自动监控查处数
    /// </summary>
    public class AutoMonNumController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.AutoMonNumDal AutoMonNumDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public AutoMonNumController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            AutoMonNumDal = new DAL.AutoMonNumDal(dbContext);
        }



        /// <summary>
        ///  新增修改自动监控查处数
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/>"quarter":1,//季度
        ///  <br/> "siteNum":2//自动监控站点数
        ///  <br/>"validSiteNum":3,//有效站点数
        ///  <br/>"overHandleNum":2,//超标督办数/件
        ///  <br/>"manageNum":4,//超标督办件办理数
        ///  <br/>"endNum":2,//超标督办办结数
        ///  <br/>"warningNum":5,//自动监控超标报警数
        ///  <br/>"inspectNum":2,//超标报警现场检查数
        ///  <br/>"unfinishedNum":4,//未完成数
        ///  <br/>"severityPartNum":2,//严重超标部督办数
        ///  <br/>"severityProvinceNum":4,//严重超标省督办数
        ///  <br/>"monitoringNum":3,//视频监控异常数
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateAutoMonNum(JObject json)
        {
            return await AutoMonNumDal.AddOrUpdateAutoMonNum(json);
        }
        /// <summary>
        /// 根据条件获取自动监控查处数列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称,time:日期,quarter:季度,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1",//时间
        ///  <br/>"quarter":1,//季度
        ///  <br/> "siteNum":2//自动监控站点数
        ///  <br/>"validSiteNum":3,//有效站点数
        ///  <br/>"overHandleNum":2,//超标督办数/件
        ///  <br/>"manageNum":4,//超标督办件办理数
        ///  <br/>"endNum":2,//超标督办办结数
        ///  <br/>"warningNum":5,//自动监控超标报警数
        ///  <br/>"inspectNum":2,//超标报警现场检查数
        ///  <br/>"unfinishedNum":4,//未完成数
        ///  <br/>"severityPartNum":2,//严重超标部督办数
        ///  <br/>"severityProvinceNum":4,//严重超标省督办数
        ///  <br/>"monitoringNum":3,//视频监控异常数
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
        public async Task<object> getAutoMonNumList(JObject json)
        {
            return await AutoMonNumDal.getAutoMonNumList(json);
        }

        /// <summary>
        /// 根据记录id获取自动监控查处数详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{autoMonNumId:自动监控查处数记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/>"quarter":1,//季度
        ///  <br/> "siteNum":2//自动监控站点数
        ///  <br/>"validSiteNum":3,//有效站点数
        ///  <br/>"overHandleNum":2,//超标督办数/件
        ///  <br/>"manageNum":4,//超标督办件办理数
        ///  <br/>"endNum":2,//超标督办办结数
        ///  <br/>"warningNum":5,//自动监控超标报警数
        ///  <br/>"inspectNum":2,//超标报警现场检查数
        ///  <br/>"unfinishedNum":4,//未完成数
        ///  <br/>"severityPartNum":2,//严重超标部督办数
        ///  <br/>"severityProvinceNum":4,//严重超标省督办数
        ///  <br/>"monitoringNum":3,//视频监控异常数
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
        public async Task<object> GetAutoMonNumById(JObject json)
        {
            return await AutoMonNumDal.getAutoMonNumById(json);
        }
        /// <summary>
        /// 删除新增自动监控查处数记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{autoMonNumId:自动监控查处数记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteAutoMonNum(JObject json)
        {
            return await AutoMonNumDal.DeleteAutoMonNum(json);
        }
    }
}
