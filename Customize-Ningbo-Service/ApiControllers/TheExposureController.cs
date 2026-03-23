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
    /// 曝光或挂牌督办问题数
    /// </summary>
    public class TheExposureController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.TheExposureDal TheExposureDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public TheExposureController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            TheExposureDal = new DAL.TheExposureDal(dbContext);
        }



        /// <summary>
        ///  新增修改曝光或挂牌督办问题数
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "eventName":"事件名称1"//事件名称
        ///  <br/>"type":1,//类别 1：部限批或挂牌-3,2：省限批或挂牌-2,3：被中央曝光或批示-3,4：被省曝光或批示-2,5：被市曝光或批示-1
        ///  <br/>"isFinish":true,//完成整改并结案
        ///  <br/>"isInitiative":true,//主动曝光或提供线索
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateTheExposure(JObject json)
        {
            return await TheExposureDal.AddOrUpdateTheExposure(json);
        }
        /// <summary>
        /// 根据条件获取曝光或挂牌督办问题数列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称，key：事件名称关键字,type:类别 (1：部限批或挂牌-3,2：省限批或挂牌-2,3：被中央曝光或批示-3,4：被省曝光或批示-2,5：被市曝光或批示-1) ,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "eventName":"事件名称1"//事件名称
        ///  <br/>"type":1,//类别 1：部限批或挂牌-3,2：省限批或挂牌-2,3：被中央曝光或批示-3,4：被省曝光或批示-2,5：被市曝光或批示-1
        ///  <br/>"isFinish":true,//完成整改并结案
        ///  <br/>"isInitiative":true,//主动曝光或提供线索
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
        public async Task<object> getTheExposureList(JObject json)
        {
            return await TheExposureDal.getTheExposureList(json);
        }

        /// <summary>
        /// 根据记录id获取曝光或挂牌督办问题数详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{theExposureId:满意度记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "time":"2022-1-1"//时间
        ///  <br/> "eventName":"事件名称1"//事件名称
        ///  <br/>"type":1,//类别 1：部限批或挂牌-3,2：省限批或挂牌-2,3：被中央曝光或批示-3,4：被省曝光或批示-2,5：被市曝光或批示-1
        ///  <br/>"isFinish":true,//完成整改并结案
        ///  <br/>"isInitiative":true,//主动曝光或提供线索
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
        public async Task<object> GetTheExposureById(JObject json)
        {
            return await TheExposureDal.getTheExposureById(json);
        }
        /// <summary>
        /// 删除曝光或挂牌督办问题数记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{theExposureId:曝光或挂牌督办问题数记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteTheExposure(JObject json)
        {
            return await TheExposureDal.DeleteTheExposure(json);
        }
    }
}
