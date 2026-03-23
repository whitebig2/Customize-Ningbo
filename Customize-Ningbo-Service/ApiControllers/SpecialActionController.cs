using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Customize_Ningbo_Service.DAL;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 专项行动接口
    /// </summary>
    public class SpecialActionController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.SpecialActionDAl sapecialActionDAl;
        DAL.ActionScoreDal actionScoreDal;
        DAL.ActionLeadersDal actionLeadersDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public SpecialActionController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            sapecialActionDAl = new DAL.SpecialActionDAl(dbContext);
            actionScoreDal = new DAL.ActionScoreDal(dbContext);
            actionLeadersDal = new DAL.ActionLeadersDal(dbContext);
        }

        /// <summary>
        /// 添加更新专项行动信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：
        ///  <br/>{
        ///  <br/>'rowState':'upd',//:add添加upd更新（必填）
        ///  <br/>'id':'CB8804BE-B082-4581-9E8C-6D6AC865D4B2',//记录id（必填,新增new一个）
        ///  <br/>'oficeId':'53E3E35C-8376-7150-A77F-516040BC2145' ,//关联处室id（必填）
        ///  <br/>'actionClassPlanid':'3CD03900-6D8D-FC93-D586-036D596798BF',//关联计划id（必填）
        ///  <br/>'officeOldName':'啊哇哇',//任务创建时，处室名称（新增）
        ///  <br/>'officeLeaderId':'3CD03900-6D8D-FC93-D586-036D596798BF',//任务创建时，处室责任人id
        ///  <br/>'officeLeaderName':'咋说',//任务创建时，处室责任人姓名（新增）
        ///  <br/>'startTime':'2020-10-10',//开始时间（必填）
        ///  <br/>'endTime':'2020-10-10',//结束时间
        ///  <br/>'basicRequire':'123123123',//基本要求
        ///  <br/>'scoresList'://分组打分列表
        ///  <br/>[{
        ///  <br/>'scoreId':'D621DB0F-873E-4A30-A41D-626C7D44955E',//打分记录id  （必填,新增new一个）
        ///   <br/>'actionGroupTeamName':'啊飒飒',//任务创建时关联带队领导姓名（新增）
        ///  <br/>'actionGroupTeamId':'FAF1862F-6451-41AB-9111-BBA9A4E6E07D',//打分关联分组id（必填）
        ///  <br/>'actionId':'CB8804BE-B082-4581-9E8C-6D6AC865D4B2',//专项行动关联id，即外层id(必填)
        ///  <br/>'target':12,//专项行动绩效要求（目标分）
        ///  <br/>'reality':13//专项行动绩效分（实际分）
        ///  <br/>}],
        ///  <br/>'leadersList':
        ///  <br/>[{
        ///  <br/>'leadersId':'70D784F1-99C1-4595-9B8D-AEF70CEE605F',//专项行动领导记录id（必填，新增new一个）
        ///  <br/>'actionId':'CB8804BE-B082-4581-9E8C-6D6AC865D4B2',//专项行动关联id，即外层id(必填)
        ///  <br/>'leadersUserId':'51CAD74A-9609-72EF-0C95-BBB68A65C94C',//带队领导的用户id
        ///  <br/>'leadersUserOldName':'啊实打实的',//任务创建时关联带队领导姓名（新增）
        ///  <br/>}]
        ///  <br/>} 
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
            var mainInfo= await sapecialActionDAl.AddOrUpdateSpecialAction(json);
            bool mainInfoStart = false;
            bool.TryParse(mainInfo.ToString(),out mainInfoStart);
            string errInfo = "";
            //当主信息（专项行动信息）入库成功时，再录入下级子数据
            if (mainInfoStart)
            {
                JArray scoresList = js.scoresList;
                if (scoresList != null)
                {
                    foreach (var scores in scoresList)
                    {
                        var scoresData = new ActionScore();
                        dynamic subjs = scores;
                        scoresData.ActionScoreId= subjs.scoreId;
                        scoresData.ActionScoreActionGroupTeamId = subjs.actionGroupTeamId;
                        scoresData.ActionScoreActionId = subjs.actionId==null?mainId:subjs.actionId;
                        scoresData.ActionScoreTarget = subjs.target;
                        scoresData.ActionScoreReality = subjs.reality;
                        scoresData.ActionScoreActionGroupTeamName = subjs.actionGroupTeamName;//2022.03.01新增
                        //var subInfo = await actionScoreDal.AddOrUpdateSpecialAction(scores);
                        var subInfo = await actionScoreDal.AddOrUpdateSpecialAction(scoresData);
                        bool subInfoStart = false;
                        bool.TryParse(subInfo.ToString(), out subInfoStart);
                        if (!subInfoStart)
                        {
                            errInfo = errInfo + subInfo + ";";
                        }
                    }
                    
                }

                //先移除关联的领导记录，然后进行从新入库
                //先清除
                var deleteInfo = await actionLeadersDal.DeleteActionLeadersByActionId(mainId);
                bool deleteInfoStart = false;
                bool.TryParse(deleteInfo.ToString(), out deleteInfoStart);
                if (!deleteInfoStart)
                {
                    errInfo = errInfo + deleteInfo + ";";
                }
                //再入库
                JArray leadersList = js.leadersList;
                if (leadersList != null)
                {
                    foreach (var leaders in leadersList)
                    {
                        var leadersData = new ActionLeaders();
                        dynamic subjs = leaders;
                        leadersData.ActionLeadersActionId = subjs.actionId == null ? mainId : subjs.actionId;
                        leadersData.ActionLeadersId = subjs.leadersId;
                        leadersData.ActionLeadersUserId = subjs.leadersUserId;
                        leadersData.ActionLeadersUserOldName = subjs.leadersUserOldName;//2022.03.22 新增
                        var subInfo = await actionLeadersDal.AddOrUpdateSpecialAction(leadersData);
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

            if (string.IsNullOrEmpty( errInfo))
            {
                return true;
            }
            else
            {
                return errInfo;
            }

        }

        /// <summary>
        /// 获取专项行动列表
        /// </summary>
        /// <param name="json">
        /// 请求参数：{key:搜索关键字(仅限计划标题),startTime:开始时间，endTime:结束时间，pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///  <br/>
        /// 返回参数： 
        /// <br/>{
        /// <br/>"list": [//列表信息
        ///   <br/>{
        ///     <br/>"specialActionId": "cb8804be-b082-4581-9e8c-6d6ac865d4b2",//行动id
        ///      <br/>"planName": "12312柔柔弱弱",//行动计划名称
        ///      <br/>"planId": "3cd03900-6d8d-fc93-d586-036d596798bf",//行动计划id
        ///      <br/>"startTime": "2020-10-10T00:00:00",//开始时间
        ///      <br/>"endTime": "2020-10-10T00:00:00",//结束时间
        ///      <br/>"teamLeaderName": [//带队领导信息(有调整)
        ///        <br/>{
        ///          <br/>"ActionLeadersActionId": "cb8804be-b082-4581-9e8c-6d6ac865d4b2",//专项行动id
        ///          <br/>"UserId": "51cad74a-9609-72ef-0c95-bbb68a65c94c",//带队领导用户id
        ///          <br/>"UserName": "admin"//带对领导用户名(有调整)
        ///       <br/>}
        ///      <br/>],
        ///      <br/>"basicRequire": "123123123",//基本要求
        ///      <br/>"createTime": "2022-02-23T14:17:41.34",//创建时间
        ///      <br/>"updateTime": "2022-02-23T15:01:48.47",//更新时间
        ///      <br/>"officeInfo": {//处室关联信息(有调整)
        ///        <br/>"officeId": "53e3e35c-8376-7150-a77f-516040bc2145",//处室id(有调整)
        ///        <br/>"officeName": "业务指导处", //处室名称(有调整)
        ///      <br/>},
        ///      <br/>"fileInfo": 0,//文件数量
        ///      <br/>"scoreInfo": [
        ///        <br/>{
        ///          <br/>"actionId": "cb8804be-b082-4581-9e8c-6d6ac865d4b2",//行动id
        ///          <br/>"actionScoreId": "d621db0f-873e-4a30-a41d-626c7d44955e",//行动打分记录id
        ///          <br/>"groupTeamId": "faf1862f-6451-41ab-9111-bba9a4e6e07d",//分组id(有调整)
        ///          <br/>"groupTeamName": "第一组",//分组名称(有调整)
        ///          "reality": 13,//分组绩效分 实际分
        /// <br/>"target": 12//分组绩效要求分，目标分
        /// <br/>}
        /// <br/>]
        /// <br/>}
        /// <br/>],
        /// <br/>"count": 1 //数量
        /// <br/>}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getSpecialActionList(JObject json)
        {
            //20220302 改完留档新接口
            //return await apecialActionDAl.getSpecialActionList(json);
            return await sapecialActionDAl.getSpecialActionListNew(json); 
        }


        /// <summary>
        /// 根据id获取行动详情
        /// </summary>
        /// <param name="json">
        /// 请求参数：{*specialActionId:行动记录id}
        ///  <br/>
        /// 返回参数：<br/> {
        /// <br/> "baseInfo": {//基本信息部门
        ///   <br/> "planId": "3cd03900-6d8d-fc93-d586-036d596798bf",//计划id
        ///   <br/> "planName": "12312柔柔弱弱",//计划名称
        ///    <br/>"officeId": "53e3e35c-8376-7150-a77f-516040bc2145",//处室id，处室信息从处室列表中获取
        ///    <br/>"startTime": "2020-10-10T00:00:00",//开始时间
        ///   <br/> "endTime": "2020-10-10T00:00:00"//结束时间
        /// <br/> },
        /// <br/> "scoreList": [//分组打分列表
        ///  <br/>  {
        ///        <br/>  "actionId": "cb8804be-b082-4581-9e8c-6d6ac865d4b2",//行动id
        ///         <br/> "actionScoreId": "d621db0f-873e-4a30-a41d-626c7d44955e",//行动打分记录id
        ///         <br/> "groupTeamId": "faf1862f-6451-41ab-9111-bba9a4e6e07d",//分组id
        ///       <br/>   "groupTeamName": "第一组",//分组名称
        ///      <br/>    "reality": 13,//分组绩效分 实际分
        ///     <br/>     "target": 12//分组绩效要求分，目标分
        ///  <br/>  }
        /// <br/> ],
        /// <br/> "fileList": [{//文件列表
        /// <br/> fileId,//文件记录id
        /// <br/> filesUploadTime,//文件上传时间
        /// <br/> filesName,//文件名称
        /// <br/> filesPath,//文件路径
        /// <br/> filesUploader,//文件上传人 
        ///<br/> }],
        /// <br/> "teamLeaderList": [//带队领导列表
        ///  <br/>  {
        ///  <br/>    "ActionLeadersActionId": "cb8804be-b082-4581-9e8c-6d6ac865d4b2",//带队领导id
        /// <br/>     "UserId": "51cad74a-9609-72ef-0c95-bbb68a65c94c",//带队领导用户id
        /// <br/>     "UserName": "admin"//带队领导用户姓名
        /// <br/>   }
        /// <br/> ]
        ///<br/>}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getSpecialActionById(JObject json)
        {
            //20220302 改完留档新接口
            //return await apecialActionDAl.getSpecialActionById(json);
            return await sapecialActionDAl.getSpecialActionByIdNew(json); 
        }

        /// <summary>
        /// 根据处室id获取处室信息,包含所有带队领导
        /// </summary>
        /// <param name="json">
        /// 请求参数：{officeId:处室id,year:年份}
        ///  <br/>
        /// 返回参数：<br/>[
        ///  <br/>{
        ///   <br/> "officeName": "测试3",//处室名称
        ///   <br/> "officeLeaderName": "admin",//处室责任人姓名
        ///   <br/> "teamLeader": [//带队领导用户列表
        ///    <br/>  {
        ///      <br/>  "userName": "用户2_1",//带队领导姓名
        ///       <br/> "userId": "dd04b6d1-44fe-e61d-d259-e4b8d99631d8"//带队领导用户id
        ///     <br/> }
        ///   <br/> ]
        /// <br/> }
        ///<br/> ]
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeInfoByOfficeId(JObject json)
        {
            return await sapecialActionDAl.getOfficeInfoByOfficeId(json);
        }


        /// <summary>
        /// 根据行动id删除专项行动信息
        /// </summary>
        /// <param name="json">
        /// 请求参数：{specialActionId:行动id}
        ///  <br/>
        /// 返回参数：{true/错误信息}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteSpecialActionById(JObject json)
        {
            return await sapecialActionDAl.DeleteSpecialActionById(json);
        }
        /// <summary>
        /// 获取专项行动列表（id+名称）
        /// </summary>
        /// <param>
        /// 请求参数：{year:年}
        ///  <br/>
        /// 返回参数：[{
        /// <br/> "planName": "伟大的",//名称
        /// <br/> "specialActionId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//行动id
        /// <br/> "planId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//计划id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> GetSpecialActionListTitle(JObject json)
        {
            return await sapecialActionDAl.getSpecialActionListTitle(json);
        }
        
    }
}
