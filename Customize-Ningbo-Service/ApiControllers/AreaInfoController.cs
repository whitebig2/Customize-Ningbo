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
    /// 区域基本信息接口
    /// </summary>
    public class AreaInfoController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.AreaInfoDal areaInfoDal;
        DAL.AreaChangeLogDal areaChangeLogDal;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public AreaInfoController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            areaInfoDal = new DAL.AreaInfoDal(dbContext);
            areaChangeLogDal = new DAL.AreaChangeLogDal(dbContext);
        }

        /// <summary>
        /// 添加区域信息，当更新时，会新增修改记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "name":"1",//区域名称，一般不会变动
        ///  <br/>"people":"1",//区域核定人数
        ///  <br/>"telephone":"143434234234234",//区域联系电话
        ///  <br/> "contact":"阿萨飒飒"//区域联系人
        ///  <br/> "userOldName":"啊实打实的"//任务创建时，用户姓名（新增）
        ///  <br/>"contactId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//区域联系人id
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/>
        ///  <br/> 其他说明：当修改时，会自动新增修改记录
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public Task<object> AddOrUpdateDepartment(JObject json)
        {
            return areaInfoDal.AddOrUpdateAreaInfo(json);
        }

        /// <summary>
        /// 获取区域列表，同时把核定人数带出来，以便于核定编制数列表页，通用展示
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaKey:区域关键字,id:区域id}
        ///  <br/>
        /// 返回参数： 
        ///  <br/>[{
        ///  <br/>"name":"阿斯顿",//区域名称 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "people":"1",//最新核定人数
        ///  <br/>}]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public Task<object> GetListForArea(JObject json)
        {
            return areaInfoDal.GetListForArea(json);
        }

        /// <summary>
        /// 根据区域id获取区域详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{id:区域id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/> "id": "777ac400-1ff7-1357-dfad-f9c8c74f4a44",//区域id
        /// <br/> "name": "第一组",//区域名称
        /// <br/> "people": "1"//最新核定人数
        /// <br/> "telephone": "1231231245123"//联系电话
        /// <br/> "contact": "请问请问"//联系人
        /// <br/> "contactId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//联系人id
        /// <br/>}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public Task<object> GetAreaInfoById(JObject json)
        {
            return areaInfoDal.GetAreaInfoById(json);
        }

        //因为为区域基础信息历史记录，所以接口集成再区域基础信息内


        /// <summary>
        /// 按时间，区域id获取基本信息修改记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id,startTime:开始时间,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>         "areaId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//关联区域id
        /// <br/>         "oldName":"a撒大苏打",//旧区域名称记录
        /// <br/>         "newName":"撒大苏打",//新区域名称记录
        /// <br/>         "oldPeople":"1",//旧区域核定人数记录
        /// <br/>         "newPeople":"3",//新区域核定人数记录
        /// <br/>         "oldContact":"挨打",//旧区域联系人记录
        /// <br/>         "newContact":"威威日",//新区域联系人记录
        /// <br/>         "oldTelephone":"12345124123",//旧区域联系电话记录
        /// <br/>         "newTelephone":"34124156214",//新区域联系电话记录
        /// <br/>         "oldContactId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//旧区域联系人id记录
        /// <br/>         "newContactId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//新区域联系人id记录
        /// <br/>         "oldTime":"2022-08-09",//数据历史记录时间，该记录最早生成时间
        /// <br/>         "newTime":"2022-08-20",//数据调整时间 数据上一次一次调整时间
        /// <br/>         "time":"2022-08-20",//数据记录调整时间记录,当前修改时间
        /// <br/>         "userId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/>         "userName":"大苏打",//创建人
        /// <br/>         "createTime":"2022-08-20",//创建时间
        /// <br/>         "updateTime":null,//更新时间//因为日志，所以只存在新增，不会有修改
        /// <br/>  }
        /// <br/>  ],
        /// <br/>   "count":4//记录数
        /// <br/>   }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public Task<object> GetChangeInfoList(JObject json)
        {                                                  
            return areaChangeLogDal.GetChangeInfoList(json);
        }
        
    }
}
