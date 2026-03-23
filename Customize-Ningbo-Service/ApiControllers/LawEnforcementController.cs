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
    /// 区域执法力度接口
    /// </summary>
    public class LawEnforcementController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.LawEnforcementDal lawEnforcementDal;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public LawEnforcementController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            lawEnforcementDal = new DAL.LawEnforcementDal(dbContext);
        }

        /// <summary>
        /// 新增或修改执法力度信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//执法力度id（必填,新增new一个）
        ///  <br/> "time":"2020-01-01",//执法力度记录时间
        ///  <br/>"amount":"1",//执法处罚金额
        ///  <br/>"casesNum":"12",//案件数
        ///  <br/> "areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443"//关联区域id
        ///  <br/> "areaName":"是撒"//关联区域名称（录入时） 
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/>
        ///  <br/> 其他说明：当修改时，会自动新增修改记录
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public Task<object> AddOrUpdateLawEnforcement(JObject json)
        {
            return lawEnforcementDal.AddOrUpdateLawEnforcement(json);
        }

        /// <summary>
        /// 按区域时间段获取单条记录详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id,startTime:开始时间,endTime:结束时间,time:数据时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>         "id":"b826065e-7aee-94fa-fabd-2de49e4bba53",//执法力度id
        /// <br/>         "time":"2022-06-09",//执法力度记录时间
        /// <br/>         "amount":"1",//执法处罚金额
        /// <br/>         "casesNum":"1",//案件数
        /// <br/>         "areaId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//关联区域id
        /// <br/>         "areaName":"挨打",//关联区域名称（录入时）
        /// <br/>         "createTime":"2021-01-11",//创建时间
        /// <br/>         "createUser":"a是的2",//创建人
        /// <br/>         "createId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//创建人id
        /// <br/>         "updateTime":"2021-01-11",//更新时间
        /// <br/>         "updateUser":"阿斯顿",//修改人
        /// <br/>         "updateId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//修改人id
        /// <br/>  }
        /// <br/>  ],
        /// <br/>   "count":4//记录数
        /// <br/>   }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public Task<object> GetListForAreaAndTime(JObject json)
        {
            return lawEnforcementDal.GetListForAreaAndTime(json);
        }
        /// <summary>
        /// 删除执法力度信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：{lawEnforcementId:执法力度信息id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteLawEnforcement(JObject json)
        {
            return await lawEnforcementDal.DeleteLawEnforcement(json);
        }

    }

    
    
}
