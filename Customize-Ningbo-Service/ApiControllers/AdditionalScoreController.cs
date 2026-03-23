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
    /// 附加分（type：1:特别赋分3: 典型案例）
    /// </summary>
    public class AdditionalScoreController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.AdditionalScoreDal additionalScoreDal;
        DAL.AdditionalScoreSubDal additionalScoreSubDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public AdditionalScoreController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            additionalScoreDal = new DAL.AdditionalScoreDal(dbContext);
            additionalScoreSubDal = new DAL.AdditionalScoreSubDal(dbContext);
        }

        /// <summary>
        /// 添加更新特别赋分数据
        /// </summary>
        /// <param name="json">
        /// 请求参数：{
        ///  <br/>"rowState":"add",//:add添加upd更新（必填）
        ///  <br/>"id":"80047805-4CAF-4DBB-8DF1-910B853BC443",//记录id（必填,新增new一个）
        ///  <br/> "type":"1",//赋分类型（1:特别赋分3: 典型案例）必传
        ///  <br/>"scoreSubType":"1",//赋分类别，子类别（0:外派任务,1:案件移交,2:直查案件,3:共性问题）
        ///  <br/>"officeId":"53E3E35C-8376-7150-A77F-516040BC2145",//关联处室id（必填）
        ///  <br/> "officeOldName":"阿萨飒飒"//任务创建时，处室名称（新增）
        ///  <br/> "userOldName":"啊实打实的"//任务创建时，用户姓名（新增）
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id(必传)
        ///  <br/>"directions":"aaaaaaaa",//加分事由（加分说明）
        ///  <br/> "startTime":"2020-02-21",//开始时间(必传)
        ///  <br/>"endTime":"2021-02-10",//结束时间
        ///  <br/>"sendTime": "2021-02-10T00:00:00",//发文时间(必传)
        ///  <br/>"score":1//赋分值
        ///  <br/>'subList':
        ///  <br/>[{
        ///  <br/>"subId":"3F9CA6E7-3FB6-4515-B6FA-7F8EBECE2439",//赋分子表记录id
        ///  <br/>"subMainType":0,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
        ///  <br/>"subMainId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分记录id
        ///  <br/>"subUserType":0,//对应打分用户类型（0:主办人1: 副办人）
        ///  <br/>"subUserId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id
        ///  <br/>"subUserName":"大苏打";//任务创建时，用户名称(新增)
        ///  <br/>"subReal":12,//问题实际得分
        ///  <br/>"subOfficeId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分人员对应处室id
        ///  <br/>"subOfficeName":"asd达到",//赋分人员对应处室名称
        ///  <br/> }]
        ///  <br/>} 
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateAdditionalScore(JObject json)
        {
            dynamic js = json;
            Guid mainId = js.id;
            //需要考虑将数据拆分，便利入库
            var mainInfo = await additionalScoreDal.AddOrUpdateAdditionalScore(json);
            bool mainInfoStart = false;
            bool.TryParse(mainInfo.ToString(), out mainInfoStart);
            string errInfo = "";
            //当主信息（专项行动信息）入库成功时，再录入下级子数据
            if (mainInfoStart)
            {

                //先移除副办打分数据，然后再进行从新入库，因为多选，存在勾选取消的情况
                //先清除
                var deleteInfo = await additionalScoreSubDal.DeleteAdditionalScoreSubByMainId(mainId);
                bool deleteInfoStart = false;
                bool.TryParse(deleteInfo.ToString(), out deleteInfoStart);
                if (!deleteInfoStart)
                {
                    errInfo = errInfo + deleteInfo + ";";
                }
                JArray subList = js.subList;
                if (subList != null)
                {
                    foreach (var sub in subList)
                    {
                        var additionalScoreSubData = new AdditionalScoreSub();
                        dynamic subjs = sub;
                        additionalScoreSubData.AdditionalScoreSubId = subjs.subId;//赋分子表记录id
                        additionalScoreSubData.AdditionalScoreSubMainType = subjs.subMainType;//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
                        additionalScoreSubData.AdditionalScoreSubMainId = subjs.subMainId;//赋分记录id
                        additionalScoreSubData.AdditionalScoreSubUserType = subjs.subUserType;//对应打分用户类型（0:主办人1: 副办人）
                        additionalScoreSubData.AdditionalScoreSubUserId = subjs.subUserId;//关联用户id
                        additionalScoreSubData.AdditionalScoreSubUserName = subjs.subUserName;//任务创建时，用户名称
                        additionalScoreSubData.AdditionalScoreSubReal = subjs.subReal;//问题实际得分
                        additionalScoreSubData.AdditionalScoreSubOfficeId = subjs.subOfficeId;//赋分人员对应处室id
                        additionalScoreSubData.AdditionalScoreSubOfficeName = subjs.subOfficeName;//赋分人员对应处室名称
                        var subInfo = await additionalScoreSubDal.AddOrUpdateAdditionalScoreSub(additionalScoreSubData);
                        bool subInfoStart = false;
                        bool.TryParse(subInfo.ToString(), out subInfoStart);
                        if (!subInfoStart)
                        {
                            errInfo = errInfo + subInfo + ";";
                        }
                    }
                }
            }
            else
            {
                //当主信息（赋分）录入错误时返回
                return mainInfo;
            }

            if (string.IsNullOrEmpty(errInfo))
            {
                return true;
            }
            else
            {
                return errInfo;
            }
        }
        #region oldvoid
        //public async Task<object> AddOrUpdateAdditionalScore(JObject json)
        //{
        //    return await additionalScoreDal.AddOrUpdateAdditionalScore(json);

        //}
        #endregion




        /// <summary>
        /// 获取赋分列表清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:赋分类型（必传，不然就是全部）,subType:赋分贼类型,subType:赋分贼类型,userId:用户id,key:搜索关键字，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/> "list": [//列表信息
        /// <br/>   {
        /// <br/>     "id": "80047805-4caf-4dbb-8df1-910b853bc443",//赋分记录id
        /// <br/>   "type": 1,//赋分类型
        /// <br/>    "subType": 1,//赋分列别
        /// <br/>    "officeId":"183a7594-4598-b923-7c8d-463b5efcf902",//处室id（调整）
        /// <br/>    "officeName":"阿萨大大",//任务创建时，处室名称（调整）
        /// <br/>  "userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//关联用户id（调整）
        /// <br/>  "userName":"dasdasd1",//任务创建时，用户姓名（调整）
        /// <br/>   "directions": "aaaaaaaa",//加分说明
        /// <br/>   "startTime": "2020-02-21T00:00:00",//开始时间
        /// <br/>   "endTime": "2021-02-10T00:00:00",//结束时间
        /// <br/>  "sendTime": "2021-02-10T00:00:00",//发文时间
        /// <br/>  "score": 1,//加分值
        /// <br/>  "createTime": "2022-02-24T11:49:21.413",//创建时间
        /// <br/>  "updateTime": null,//更新时间
        /// <br/> "fileCount": 0//文件数量
        ///  <br/>'subList'://副办信息
        ///  <br/>[{
        ///  <br/>"subId":"3F9CA6E7-3FB6-4515-B6FA-7F8EBECE2439",//赋分子表记录id
        ///  <br/>"subMainType":0,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
        ///  <br/>"subMainId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分记录id
        ///  <br/>"subUserType":0,//对应打分用户类型（0:主办人1: 副办人）
        ///  <br/>"subUserId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id
        ///  <br/>"subUserName":"大苏打";//任务创建时，用户名称(新增)
        ///  <br/>"subReal":12//问题实际得分
        ///  <br/>"subOfficeId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分人员对应处室id
        ///  <br/>"subOfficeName":"asd达到",//赋分人员对应处室名称
        ///  <br/> }]
        /// <br/> }
        /// <br/>],
        /// <br/> "count": 1//记录总数
        /// <br/>  }
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getAdditionalScoresList(JObject json)
        {
            return await additionalScoreDal.getAdditionalScoresList(json);
        }


        /// <summary>
        /// 获取赋分详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*additionalScoresId:赋分记录id}
        ///  <br/>
        /// 返回参数：<br/> {
        /// <br/>"id": "80047805-4caf-4dbb-8df1-910b853bc443",//记录id
        /// <br/> "type": 1,//赋分类型
        /// <br/>"subType": 1,//赋分类别
        /// <br/> "officeId": "53e3e35c-8376-7150-a77f-516040bc2145",//关联处室id
        /// <br/>"officeName": "业务指导处",//关联处室名称(有调整)
        /// <br/>"userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//关联用户id
        /// <br/>"userName": "用户4",//关联用户姓名(有调整)
        /// <br/>"directions": "aaaaaaaa",//加分说明
        /// <br/> "startTime": "2020-02-21T00:00:00",//开始时间
        /// <br/>"endTime": "2021-02-10T00:00:00",//结束时间
        /// <br/>"sendTime": "2021-02-10T00:00:00",//发文时间
        /// <br/> "score": 1,//赋分值
        ///  <br/>'subList'://副办信息
        ///  <br/>[{
        ///  <br/>"subId":"3F9CA6E7-3FB6-4515-B6FA-7F8EBECE2439",//赋分子表记录id
        ///  <br/>"subMainType":0,//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
        ///  <br/>"subMainId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分记录id
        ///  <br/>"subUserType":0,//对应打分用户类型（0:主办人1: 副办人）
        ///  <br/>"subUserId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id
        ///  <br/>"subUserName":"大苏打";//任务创建时，用户名称(新增)
        ///  <br/>"subReal":12//问题实际得分
        ///  <br/>"subOfficeId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//赋分人员对应处室id
        ///  <br/>"subOfficeName":"asd达到",//赋分人员对应处室名称
        ///  <br/> }],
        /// <br/> "fileList": [{//文件列表
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        ///<br/> }],
        /// <br/>"createTime": "2022-02-24T11:49:21.413",//创建时间
        /// <br/> "updateTime": null//更新时间
        /// <br/> }
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getAdditionalScoresById(JObject json)
        {
            return await additionalScoreDal.getAdditionalScoresById(json);
        }

        /// <summary>
        /// 删除附加分信息
        /// </summary>
        /// <param name="json">
        /// {additionalScoreId:赋分记录id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteAdditionalScore(JObject json)
        {
            return await additionalScoreDal.DeleteAdditionalScore(json);
        }
    }
}
