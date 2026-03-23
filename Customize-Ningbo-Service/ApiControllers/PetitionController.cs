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
    /// 环境信访评估值接口
    /// </summary>
    public class PetitionController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.PetitionDal petitionDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public PetitionController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            petitionDal = new DAL.PetitionDal(dbContext);
        }



        /// <summary>
        ///  新增修改环境信访评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//年份日期
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "total":1,//信访总量/ 件
        ///  <br/> "repeat":2,//重复信访量/ 件
        ///  <br/>"avgDuration":3,//平均办理时长/ 天
        ///  <br/>"quality":11,//信访办理质量（百分比）
        ///  <br/>"closedLoop":4,//信访问题未整个闭环/ 件
        ///  <br/>"disposalRate":4,//转执法平台处置率(百分比)
        ///  <br/>"satisfactionRate":4,//信访满意率（百分比）
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//用户id
        ///  <br/>"userName":"啊实打实的",//用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdatePetition(JObject json)
        {
            return await petitionDal.AddOrUpdatePetition(json);
        }
        /// <summary>
        /// 根据条件环境信访评估值
        /// </summary>
        /// <param name="json">
        /// 请求参数：{year:填报日期年,areaId:区域id，areaName：区域名称,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id
        /// <br/> "time":"2022-01-01",//年份(日期)
        /// <br/> "year":2022,//年份
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "total":1,//信访总量/ 件
        ///  <br/> "threeYearsAvg":1,//3年平均
        ///  <br/> "lastYear":1,//去年信访案件数
        ///  <br/> "repeat":2,//重复信访量/ 件
        ///  <br/>"avgDuration":3,//平均办理时长/ 天
        ///  <br/>"quality":11,//信访办理质量（百分比）
        ///  <br/>"closedLoop":4,//信访问题未整个闭环/ 件
        ///  <br/>"disposalRate":4,//转执法平台处置率(百分比)
        ///  <br/>"satisfactionRate":4,//信访满意率（百分比）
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
        public async Task<object> GetPetitionList(JObject json)
        {
            return await petitionDal.GetPetitionList(json);
        }

        /// <summary>
        /// 根据记录id获取环境信访评估值
        /// </summary>
        /// <param name="json">
        /// 请求参数：{petitionsId:满意度记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//年份日期
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "total":1,//信访总量/ 件
        ///  <br/> "repeat":2,//重复信访量/ 件
        ///  <br/>"avgDuration":3,//平均办理时长/ 天
        ///  <br/>"quality":11,//信访办理质量（百分比）
        ///  <br/>"closedLoop":4,//信访问题未整个闭环/ 件
        ///  <br/>"disposalRate":4,//转执法平台处置率(百分比)
        ///  <br/>"satisfactionRate":4,//信访满意率（百分比）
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
        public async Task<object> GetPlusminusGradeById(JObject json)
        {
            return await petitionDal.GetPetitionsById(json);
        }
        /// <summary>
        /// 删除环境信访评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{petitionsId:满意度记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeletePetition(JObject json)
        {
            return await petitionDal.DeletePetition(json);
        }
    }
}
