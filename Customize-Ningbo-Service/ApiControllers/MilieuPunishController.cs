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
    /// 环境行政处罚
    /// </summary>
    public class MilieuPunishController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.MilieuPunishDal milieuPunishDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public MilieuPunishController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            milieuPunishDal = new DAL.MilieuPunishDal(dbContext);
        }

        /// <summary>
        ///  新增修改环境行政处罚
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//填报时间
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "enterprise":"阿萨飒飒"//企业名称
        ///  <br/> "summary":"啊实打实的"//案由
        ///  <br/>"amount":"12.5",//处罚金额
        ///  <br/>"caseType":"1",//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪） 
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateMilieuPunish(JObject json)
        {
            return await milieuPunishDal.AddOrUpdateMilieuPunish(json);
        }


        /// <summary>
        /// 根据条件获取案件列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{caseType:案件类型类型（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）,areaId:区域id，areaName：区域名称，key：案由关键字,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>         "id":"b826065e-7aee-94fa-fabd-2de49e4bba53",//环境行政处罚及刑事案件月报记录id
        /// <br/>          "time":"2022-03-01",//填报时间
        /// <br/>         "areaName":"撒大苏打",//区域名称
        /// <br/>         "areaId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//区域id
        /// <br/>         "enterprise":"阿斯顿",//企业名称
        /// <br/>         "summary":"啊大苏打的",//案由
        /// <br/>         "amount":"15.5",//处罚金额
        /// <br/>         "caseType":"1",//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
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
        public async Task<object> GetMilieuPunishList(JObject json) 
        {
            return await milieuPunishDal.getMilieuPunishList(json);
        }

        /// <summary>
        /// 根据记录id获取环境行政执法详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{milieuPunishId:环境行政处罚记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/> "id": "777ac400-1ff7-1357-dfad-f9c8c74f4a44",//环境行政处罚及刑事案件月报记录id
        /// <br/> "areaName": "海曙区",//区域名称
        /// <br/> "areaId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//区域id
        /// <br/> "enterprise": "萨达萨达是"//企业名称
        /// <br/> "time": "2022-03-22"//填报时间
        /// <br/> "summary": "阿德撒旦"//案由
        /// <br/> "amount": "20.2"//处罚金额
        /// <br/> "caseType": "1"//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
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
        public async Task<object> GetMilieuPunishById(JObject json)
        {
            return await milieuPunishDal.getMilieuPunishById(json);
        }
        /// <summary>
        /// 删除环境行政处罚记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{milieuPunishId:环境行政处罚记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteMilieuPunish(JObject json)
        {
            return await milieuPunishDal.DeleteMilieuPunish(json);
        }

      
    }
}
