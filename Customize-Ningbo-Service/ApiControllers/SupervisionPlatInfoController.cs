using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
    /// 监管平台信息接口
    /// </summary>
    public class SupervisionPlatInfoController : ApiController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        DAL.SupervisionPlatInfoDal _supervisionPlatInfoDal;
        public SupervisionPlatInfoController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            this._hostingEnvironment = environment;
            this._supervisionPlatInfoDal = new DAL.SupervisionPlatInfoDal(dbContext);
        }
        /// <summary>
        /// 新增/修改监管平台信息
        /// </summary>
        /// <param name="json">
        /// 请求参数:<br/>
        /// [<br/>
        ///     {
        ///     <br/>"rowState":"add",//:add添加upd更新（必填）
        ///     <br/>"id(new)(必填)",},
        ///     <br/>"areaId":"区域ID",
        ///     <br/>"oneClassName":"一大类名称",
        ///     <br/>"twoClassName":"二大类名称",
        ///     <br/>"threeClassName":"三大类名称",
        ///     <br/>"value":"数值"
        ///     <br/>},
        ///     <br/>{
        ///     <br/>"rowState":"upd",//:add添加upd更新（必填）
        ///     <br/>"id(new)(必填)",},
        ///     <br/>"areaId":"区域ID",
        ///     <br/>"oneClassName":"一大类名称",
        ///     <br/>"twoClassName":"二大类名称",
        ///     <br/>"threeClassName":"三大类名称",
        ///     <br/>"value":"数值"
        ///     <br/>
        ///     }
        ///     <br/>]
        /// </param>
        /// <returns>{true/错误信息}</returns>
        /// <example>如：行政执法(一大类)->行政处罚案件数量(个)(二大类)->鄞州(8)(三大类)</example>
        [HttpPost]
        public async Task<object> UpsertAsync(JArray json)
        {
            return await _supervisionPlatInfoDal.UpsertAsync(json);
        }
        /// <summary>
        /// 根据指定条件查询列表记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{oneClassName:一大类名称，twoClassname:二大类名称,pageIndex:页码(-1返回所有),pageSize：每页数量(默认10)}
        /// <br/>
        /// 返回参数：
        /// <br/>{
        /// <br/>list:[
        /// <br/>{
        /// <br/>"id":"监管信息记录ID(主键)",
        /// <br/>"areaId":"区域Id",
        /// <br/>"oneClassName":"一大类名称",
        /// <br/>"twoClassName":"二大类名称",
        /// <br/>"threeClassName":"三大类名称",
        /// <br/>"value":"数值",
        /// <br/>}
        /// <br/>],
        /// <br/>count:总记录数
        /// <br/>}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetListAsync(JObject json)
        {
            return await _supervisionPlatInfoDal.GetListAsync(json);
        }
        /// <summary>
        /// 执法监管综合指挥平台统计数据列表
        /// </summary>
        /// <param name="json">
        /// 请求参数:{}
        /// 返回参数:
        /// <br/>{
        /// <br/>list:[
        /// <br/>{
        /// <br/>oneClassName:一大类名称
        /// <br/>twoClassName:二大类名称
        /// <br/>threeClassName:三大类名称
        /// <br/>xzzfajNum:行政执法-行政处罚案件-案件数量
        /// <br/>xzzfcfjeNum:行政执法-行政处罚案件-处罚金额
        /// <br/>xzzfwlajarcfNum:行政执法-五类案件统计-按日处罚
        /// <br/>xzzfwlajcfkyNum:行政执法-五类案件统计-查封扣押
        /// <br/>xzzfwlajxctcNum:行政执法-五类案件统计-限产停产
        /// <br/>xzzfwlajxfjlNum:行政执法-五类案件统计-行政拘留
        /// <br/>xzzfwlajxsajNum:行政执法-五类案件统计-刑事案件
        /// <br/>xzzfhbzxwtjbNum:行政执法-环保专项问题-问题交办数
        /// <br/>xzzfhbzxwtfkNum:行政执法-环保专项问题-反馈数
        /// <br/>xzzfhbzxwtcfNum:行政执法-环保专项问题-处罚数
        /// <br/>xzzfhbzxwtzgNum:行政执法-环保专项问题-整改数
        /// <br/>fwqyzmqdqyjNum:服务企业-正面清单管理-企业家数
        /// <br/>fwqyzmqdfxwtNum:服务企业-正面清单管理-发现问题数
        /// <br/>fwqyzmqdjcfwNum:服务企业-正面清单管理-检查服务家次
        /// <br/>fwqyhbzgfredcodeNum:服务企业-环保智管服-红码家数
        /// <br/>fwqyhbzgfyellowcodeNum:服务企业-环保智管服-黄码家数
        /// <br/>fwqyhbzgfgreencodeNum:服务企业-环保智管服-绿码家数
        /// <br/>fwqyhbzgfallcodeNum:服务企业-环保智管服-赋码企业家数
        /// <br/>dwglczfzryNum:队伍管理-持执法证人员数
        /// <br/>yjglyjsjtfhjsjNum:应急管理-应急事件-突发环境事件数
        /// <br/>yjglyjsjyjxysjNum:应急管理-应急事件-应急响应事件数
        /// <br/>yjglyhpczdfxzyjNum:应急管理-隐患排查-重点风险源家数
        /// <br/>yjglyhpcjcjNum:应急管理-隐患排查-检查家次
        /// <br/>yjglyhpczgRate:应急管理-隐患排查-整改率   
        /// <br/>yjglyjzbyjzjkrNum:应急管理-应急准备-应急专家库
        /// <br/>yjglyjzbyjwzkNum:应急管理-应急准备-应急物资库
        /// <br/>yjglyjzbyjjydNum:应急管理-应急准备-应急救援队
        /// <br/>xfglqxglxfslNum:信访管理-区县管理-信访受理数
        /// <br/>xfglqxqkmyRate:信访管理-区县管理-满意率
        /// <br/>xfglxflbsNum：信访管理-信访类别-水
        /// <br/>xfglxflbqNum：信访管理-信访类别-气
        /// <br/>xfglxflbsNum:信访管理-信访类别-声
        /// <br/>xfglxflbotherNum:信访管理-信访类别-其他
        /// <br/>wrjkzdwryjNum:污染监控-自动监控-重点污染源家数
        /// <br/>wrjkdwNum:污染监控-自动监控-点位数
        /// <br/>wrjkcbRate:污染监控-自动监控-超标率
        /// <br/>wrjkcsyxRate:污染监控-自动监控-传输有效率
        /// <br/>wrjkydydjkjNum:污染监控-用电监控-用电监控家数}
        /// <br/>wrjkyddeviceNum:污染监控-用电监控-设施数
        /// <br/>wrjkydczRate:污染监控-用电监控-处置率
        /// <br/>}
        /// <br/>],
        /// <br/>count:总记录数
        /// <br/>}
        /// </param>
        /// <returns></returns>
        //[HttpPost]
        //public async Task<object> GetStatistics(JObject json)
        //{
        //    return await _supervisionPlatInfoDal.GetStatistics(json);
        //}

        /// <summary>
        /// 获取导航仓(带区域)数据
        /// </summary>
        /// <param name="json">
        ///  请求参数:<br/>
        ///  {<br/>oneClassName:一类名称（必填）
        ///   <br/>twoClassName二类名称（必填）
        ///   <br/>threeClassName:三类名称（必填）
        ///  <br/>}
        ///  <br/>响应参数:
        ///  <br/>{
        ///  <br/>list:[
        ///     <br/>{
        ///     <br/>name:区域名
        ///     <br/>value:值
        ///    <br/>} 
        /// <br/>] 
        /// <br/>}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetStatisticsWthArea(JObject json) 
        {
            return await _supervisionPlatInfoDal.GetStatisticsWthArea(json);
        }
        /// <summary>
        /// 获取导航仓(不带区域)数据
        /// </summary>
        /// <param name="json">
        ///  请求参数:<br/>
        ///  {<br/>oneClassName:一类名称（必填）
        ///   <br/>twoClassName二类名称（必填）
        ///   <br/>threeClassName:三类名称（非必填）
        ///  <br/>}
        ///  <br/>响应参数:
        ///  <br/>{
        ///  <br/>list:[
        ///     <br/>{
        ///     <br/>name:区域名
        ///     <br/>value:值
        ///    <br/>} 
        /// <br/>] 
        /// <br/>}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetStattStatisticsNotArea(JObject json)
        {
            return await _supervisionPlatInfoDal.GetStattStatisticsNotArea(json);
        }
    }
}
