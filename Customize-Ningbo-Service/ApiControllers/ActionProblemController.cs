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
    ///  二级问题（type：2：环境问题）
    /// </summary>
    public class ActionProblemController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.ActionProblemDal actionProblemDal;
        DAL.ProblemScoreDal problemScoreDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public ActionProblemController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            actionProblemDal = new DAL.ActionProblemDal(dbContext);
            problemScoreDal = new DAL.ProblemScoreDal(dbContext);
        }


        /// <summary>
        /// 添加更新专项行动信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：
        ///  <br/>{
        ///  <br/>"rowState":"upd",//:add添加upd更新（必填）
        ///  <br/>  "id":"34F8DE70-8396-4E9D-A527-67A6C47B33C6",//专项行动问题记录id
        ///  <br/>"type":2,//专项行动对应问题类型（2:环境问题）
        ///  <br/>"actionGroupTeamId":"A37AFB5C-E080-1E7D-BCC2-238E95D58955",//专项行动分组id
        ///  <br/>"actionGroupTeamName":"阿萨飒飒",//任务创建时，关联组别名称
        ///  <br/>"checkTime":"2022-02-02",//检查时间（时间）
        ///  <br/>"startTimeTime":"2022-02-02",//检查开始时间（时间）
        ///  <br/>"endTime":"2022-02-02",//检查结束时间（时间）
        ///  <br/>"area":"nb",//区域（目前字符串，前端输入）
        ///  <br/>"checkEnterprise":"233323",//检查企业
        ///  <br/>"suggestion":0,//拟处理意见
        ///  <br/>"describe":"dasdaderwq",//问题描述
        ///  <br/>"specialActionId":"0C190F1D-DF8A-73DA-1C21-0546EC18ABEC",//专项行动id
        ///  <br/>'scoresList':
        ///  <br/>[{
        ///  <br/>"scoreId":"3F9CA6E7-3FB6-4515-B6FA-7F8EBECE2439",//问题打分记录id
        ///  <br/>"userType":0,//对应打分用户类型（0:主办人1: 副办人）
        ///  <br/>"userId":"A83A7594-4598-B923-7C8D-463B5EFCF902",//关联用户id
        ///  <br/>"userName":"大苏打";//任务创建时，用户名称(新增)
        ///  <br/>"problemId":"34F8DE70-8396-4E9D-A527-67A6C47B33C6",//问题记录id
        ///  <br/>"scoreReal":12//问题实际得分
        ///  <br/> }]
        ///  <br/> }
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateSpecialAction(JObject json)
        {
            dynamic js = json;
            Guid mainId = js.id;
            //需要考虑将数据拆分，便利入库
            var mainInfo = await actionProblemDal.AddOrUpdateActionProblem(json);
            bool mainInfoStart = false;
            bool.TryParse(mainInfo.ToString(), out mainInfoStart);
            string errInfo = "";
            //当主信息（专项行动信息）入库成功时，再录入下级子数据
            if (mainInfoStart)
            {

                //先移除个人打分成绩，然后再进行从新入库，因为多选，存在勾选取消的情况
                //先清除
                var deleteInfo = await problemScoreDal.DeleteActionLeadersByProblemId(mainId);
                bool deleteInfoStart = false;
                bool.TryParse(deleteInfo.ToString(), out deleteInfoStart);
                if (!deleteInfoStart)
                {
                    errInfo = errInfo + deleteInfo + ";";
                }


                JArray scoresList = js.scoresList;
                if (scoresList != null)
                {
                    foreach (var scores in scoresList)
                    {
                        var scoresData = new ProblemScore();
                        dynamic subjs = scores;
                        scoresData.ProblemScoreId = subjs.scoreId;//问题打分记录id
                        scoresData.ProblemScoreUserType = subjs.userType;//对应打分用户类型（0:主办人1: 副办人）
                        scoresData.ProblemScoreUserId = subjs.userId;//关联用户id
                        scoresData.ProblemScoreUserOldName = subjs.userName;//任务创建时，用户名称(新增)
                        scoresData.ProblemScoreProblemId = subjs.problemId == null ? mainId : subjs.problemId;//问题记录id
                        scoresData.ProblemScoreReal = subjs.scoreReal;//问题实际得分
                        var subInfo = await problemScoreDal.AddOrUpdateProblemScore(scoresData);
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
                //当主信息（专项行动）录入错误时返回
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

        /// <summary>
        /// 获取二级子问题列表清单
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:子问题类型（必传，不然就是全部）,actionGroupTeamId:组别id,userNameKey:执法人员关键字,specialActionId:专项行动id，startTime:开始时间，endTime:结束时间）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/>"list": [//列表信息
        /// <br/>{
        /// <br/> id,//专项行动下问题记录id
        /// <br/> type,// 专项行动对应问题类型（2:环境问题）
        /// <br/> actionGroupTeamId,//专项行动分组id
        /// <br/> actionGroupTeamName，//专项行动分组名称（新增）
        /// <br/> checkTime,//检查时间（时间）
        /// <br/> area,//区域（目前字符串，前端输入）
        /// <br/> specialActionId,//专项行动id
        /// <br/> userList{[//用户列表
        /// <br/> userId,//用户id
        /// <br/> userName,//用户名（有调整）
        /// <br/> userType,//对应打分用户类型（0:主办人1:副办人）
        /// <br/> userScore//分值
        /// <br/> ]}
        /// <br/> checkEnterprise,//检查企业
        /// <br/> suggestion,//拟处理意见(0:建议立案、1:立行立改)
        /// <br/> describe,//问题描述
        /// <br/> createTime,//创建时间
        /// <br/> updateTime,//修改时间
        /// <br/>"startTimeTime":"2022-02-02",//检查开始时间（时间）
        ///  <br/>"endTime":"2022-02-02",//检查结束时间（时间）
        /// <br/> fileCount//附件数量
        /// <br/>}
        /// <br/>],
        /// <br/>"count": 1 //数量
        /// <br/>}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getActionProblemList(JObject json)
        {
            //因留档发生变动
            //return await actionProblemDal.getActionProblemList(json);
            return await actionProblemDal.getActionProblemListNew(json);
        }

        /// <summary>
        /// 获取子问题（环境问题）详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*actionProblemId:二级问题（环境问题）id}
        ///  <br/>
        /// 返回参数：	
        ///  <br/>{
        ///  <br/> "id": "34f8de70-8396-4e9d-a527-67a6c47b33c6",//记录id
        ///  <br/> "type": 2,//专项行动对应问题类型（2:环境问题）
        ///  <br/>"actionGroupTeamId": "a37afb5c-e080-1e7d-bcc2-238e95d58955",//专项行动分组id
        ///  <br/> "checkTime": "2022-02-02T00:00:00",//检查时间（时间）
        ///  <br/> "area": "nb",// 区域（目前字符串，前端输入
        ///  <br/> "checkEnterprise": "233323",//检查企业
        ///  <br/> "suggestion": 0,//拟处理意见(0:建议立案、1:立行立改)
        ///  <br/> "describe": "dasdaderwq",//问题描述
        ///  <br/> "specialActionId": "0c190f1d-df8a-73da-1c21-0546ec18abec",//专项行动id
        ///  <br/>"userList": [//用户列表
        ///  <br/> {
        ///  <br/>   "userId": "a83a7594-4598-b923-7c8d-463b5efcf902",//用户id
        ///  <br/>   "userName":"撒啊",//任务创建时，用户名称（新增）
        ///  <br/>   "userType": 0,//对应打分用户类型（0:主办人1:副办人）
        ///  <br/>   "scoreReal": null//分值
        ///  <br/>  }
        ///  <br/>],
        /// <br/> "fileList": [{//文件列表
        /// <br/> fileId,//文件记录id
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        /// <br/> }],
        ///  <br/>"createTime": "2022-02-25T10:35:28.703",//创建时间
        ///  <br/>"updateTime": null//更新时间
        ///  <br/>"startTime":"2022-02-02",//检查开始时间（时间）
        ///  <br/>"endTime":"2022-02-02",//检查结束时间（时间）
        ///  <br/> }
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getActionProblemById(JObject json)
        {
            return await actionProblemDal.getActionProblemById(json);
        }

        /// <summary>
        /// 获取数据内组别列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{type:子问题类型（必传，不然就是全部）,actionGroupTeamId:组别id,userNameKey:执法人员关键字,specialActionId:专项行动id，startTime:开始时间，endTime:结束时间}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/>  "actionGroupTeamId": "c702a52c-2690-6594-fde8-0ea1439412c3",//组别id
        /// <br/>    "actionGroupTeamName": null//组别名称
        /// <br/>  }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> getGroupTempHistoryList(JObject json)
        {
            return await actionProblemDal.getGroupTempHistoryList(json);
        }
        
        /// <summary>
        /// 删除二级问（环境问题）
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*actionProblemId:二级问题（环境问题）id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteActionProblems(JObject json)
        {
            return await actionProblemDal.DeleteActionProblems(json);
        }
    }
}
