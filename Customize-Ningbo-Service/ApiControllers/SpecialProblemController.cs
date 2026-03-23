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
    /// 专项行动发现问题总汇接口
    /// </summary>
    public class SpecialProblemController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.SpecialProblemDal specialProblemDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public SpecialProblemController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            specialProblemDal = new DAL.SpecialProblemDal(dbContext);
        }

        /// <summary>
        ///  新增修改环境信访评估值记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "time":"2022-01-01",//填报时间
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "planName":"专项行动计划名称",//专项行动计划名称
        ///  <br/> "enterprise":"企业名称",//企业名称
        ///  <br/>"problemFound":"发现环境问题",//发现环境问题
        ///  <br/>"problemType":1,//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
        ///  <br/>"fileCase":1,//是否立案处罚(0否,1是)
        ///  <br/>"reason":"处罚理由",//处罚理由
        ///  <br/>"caseType":2,//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
        ///  <br/>"amount":4.2,//处罚金额
        ///  <br/>"measure":"整改措施",//整改措施
        ///  <br/>"rectification":1,////是否整改完毕(0否,1是) 
        ///  <br/> "timeLimit":"2022-01-01",//整改期限
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//用户id
        ///  <br/>"userName":"啊实打实的",//用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateSpecialProblem(JObject json)
        {
            return await specialProblemDal.AddOrUpdateSpecialProblem(json);
        }

        /// <summary>
        /// 获取专项行动发现问题总汇列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id,areaName:区域名称,key:搜索关键字,problemType:问题类别，startTime:开始时间，endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id
        /// <br/> "time":"2022-01-01",//填报时间
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "planName":"专项行动计划名称",//专项行动计划名称
        ///  <br/> "enterprise":"企业名称",//企业名称
        ///  <br/> "problemFound":"发现环境问题",//发现环境问题
        ///  <br/> "problemType":2,//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
        ///  <br/>"fileCase":1,//是否立案处罚(0否,1是)
        ///  <br/>"reason":"处罚理由",//处罚理由
        ///  <br/>"amount":4.2,//处罚金额
        ///  <br/>"caseType":4,//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
        ///  <br/>"measure":"整改措施",//整改措施
        ///  <br/>"rectification":1,//是否整改完毕(0否,1是) 
        ///  <br/>"timeLimit":"2022-01-01",//整改期限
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
        public async Task<object> GetSpecialProblems(JObject json)
        {
            return await specialProblemDal.GetSpecialProblems(json);
        }

        /// <summary>
        /// 根据记录id获取专项行动发现问题总汇详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{specialProblemsId:专项行动发现问题记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id
        /// <br/> "time":"2022-01-01",//填报时间
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "planName":"专项行动计划名称",//专项行动计划名称
        ///  <br/> "enterprise":"企业名称",//企业名称
        ///  <br/> "problemFound":"发现环境问题",//发现环境问题
        ///  <br/> "problemType":2,//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
        ///  <br/>"fileCase":1,//是否立案处罚(0否,1是)
        ///  <br/>"reason":"处罚理由",//处罚理由
        ///  <br/>"amount":4.2,//处罚金额
        ///  <br/>"caseType":4,//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
        ///  <br/>"measure":"整改措施",//整改措施
        ///  <br/>"rectification":1,//是否整改完毕(0否,1是) 
        ///  <br/>"timeLimit":"2022-01-01",//整改期限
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
        public async Task<object> GetSpecialProblemsById(JObject json)
        {
            return await specialProblemDal.GetSpecialProblemsById(json);
        }

        /// <summary>
        /// 根据记录id删除专项行动发现问题总汇记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{specialProblemsId:专项行动发现问题记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteSpecialProblems(JObject json)
        {
            return await specialProblemDal.DeleteSpecialProblems(json);
        }
    }
}
