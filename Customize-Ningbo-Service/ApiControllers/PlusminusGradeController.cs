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
    /// 加减分
    /// </summary>
    public class PlusminusGradeController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.PlusminusGradeDal PlusminusGradeDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public PlusminusGradeController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            PlusminusGradeDal = new DAL.PlusminusGradeDal(dbContext);
        }



        /// <summary>
        ///  新增修改加减分
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填） 
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "type":"优化创新评估值",//类别(0:优化创新评估值,1:部、省、市、判员评估值,2:典型案例录用和大案要案查处值,3:执法机构规范化建设值,4:执法干部违纪案件数,5:有奖举报案件数,6:执法大练兵评估值,7:行政处罚争议案件数)
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "cause":"干啥干啥"//加减分事由
        ///  <br/> "startTime":"2022-1-1"//开始时间
        ///  <br/>"endTime":"2022-2-1",//结束时间
        ///  <br/>"isAdd":"true",//null全部，true加分,false减分
        ///  <br/>"score":4,//分值
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//编辑用户id
        ///  <br/>"userName":"啊实打实的",//编辑用户姓名
        ///  <br/>} 
        ///  <br/> 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdatePlusminusGrade(JObject json)
        {
            return await PlusminusGradeDal.AddOrUpdatePlusminusGrade(json);
        }
        /// <summary>
        /// 根据条件获取加减分列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{areaId:区域id，areaName：区域名称，key：区域关键字,startTime:开始时间,isAdd:(null全部，true加分,false减分) ,type:类别（0:优化创新评估值,1:部、省、市、判员评估值,2:典型案例录用和大案要案查处值,3:执法机构规范化建设值,4:执法干部违纪案件数,5:有奖举报案件数,6:执法大练兵评估值,7:行政处罚争议案件数） ,endTime:结束时间,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数：
        /// <br/> {
        /// <br/> "list":[
        /// <br/>      {
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "type":"优化创新评估值",//类别(0:优化创新评估值,1:部、省、市、判员评估值,2:典型案例录用和大案要案查处值,3:执法机构规范化建设值,4:执法干部违纪案件数,5:有奖举报案件数,6:执法大练兵评估值,7:行政处罚争议案件数)
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "cause":"干啥干啥"//加减分事由
        ///  <br/> "startTime":"2022-1-1"//开始时间
        ///  <br/>"endTime":"2022-2-1",//结束时间
        ///  <br/>"isAdd":"true",//true加分,false减分
        ///  <br/>"score":4,//分值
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
        public async Task<object> getPlusminusGradeList(JObject json)
        {
            return await PlusminusGradeDal.getPlusminusGradeList(json);
        }

        /// <summary>
        /// 根据记录id获取加减分详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{plusminusGradeId:满意度记录id}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "type":"优化创新评估值",//类别(0:优化创新评估值,1:部、省、市、判员评估值,2:典型案例录用和大案要案查处值,3:执法机构规范化建设值,4:执法干部违纪案件数,5:有奖举报案件数,6:执法大练兵评估值,7:行政处罚争议案件数)
        ///  <br/>"areaName":"ad",//区域名称，一般不会变动
        ///  <br/>"areaId":"80047805-4CAF-4DBB-8DF1-910B853BC443",//区域id
        ///  <br/> "cause":"干啥干啥"//加减分事由
        ///  <br/> "startTime":"2022-1-1"//开始时间
        ///  <br/>"endTime":"2022-2-1",//结束时间
        ///  <br/>"isAdd":"true",//null全部，true加分,false减分
        ///  <br/>"score":4,//分值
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
            return await PlusminusGradeDal.getPlusminusGradeById(json);
        }
        /// <summary>
        /// 删除加减分记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{plusminusGradeId:加减分记录id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeletePlusminusGrade(JObject json)
        {
            return await PlusminusGradeDal.DeletePlusminusGrade(json);
        }
    }
}
