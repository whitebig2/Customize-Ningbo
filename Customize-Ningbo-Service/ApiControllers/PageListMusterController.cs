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
    public class PageListMusterController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.PageListMusterDal pageListMusterDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public PageListMusterController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            pageListMusterDal = new DAL.PageListMusterDal(dbContext);
        }
        #region 典型案例关联列表
        /// <summary>
        /// 典型案例关联用户列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（1:特别赋分3: 典型案例），officeId：处室id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间}
        ///  <br/>
        /// 返回参数：<br/>[{
        /// <br/>"userName": null,//用户名
        /// <br/>"userId": "103d61e0-7567-4ac0-5aeb-d8acb106fbc3"//用户id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> getAdditionalScoreUserList(JObject json)
        {
            return await pageListMusterDal.getAdditionalScoreUserList(json);

        }
        /// <summary>
        /// 典型案例关联用户列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（1:特别赋分3: 典型案例），officeId：处室id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "officeName": "办公室",//处室名称
        /// <br/> "officeId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//处室id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> getAdditionalScoreOfficeList(JObject json)
        {
            return await pageListMusterDal.getAdditionalScoreOfficeList(json);
        }
        #endregion
        #region 处室专项行动汇总

        /// <summary>
        /// 专项行动处室总汇组处室列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupOfficeId：处室id,groupId:分组id，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "officeName": "办公室",//处室名称
        /// <br/> "officeId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//处室id
        /// <br/>}]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object getSpecialActionOfficeList(JObject json)
        {
            return  pageListMusterDal.getSpecialActionOfficeList(json);

        }
        /// <summary>
        /// 专项行动处室总汇组别列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupOfficeId：处室id,groupId:分组id，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "groupTempName": "第一组",//组别名称
        /// <br/> "groupTempId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//组别id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public  object getSpecialActionGourpTempList(JObject json)
        {
            return  pageListMusterDal.getSpecialActionGourpTempList(json);
        }

        #endregion

        #region 个人总汇过滤
        /// <summary>
        /// 返回个人总汇分组列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（2:环境问题），groupId:组别id，officeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "groupTempName": "第一组",//组别名称
        /// <br/> "groupTempId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//组别id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getActionProblemGroupTempList(JObject json)
        {
            return pageListMusterDal.getActionProblemGroupTempList(json);
        }

        /// <summary>
        ///  返回个人总汇处室列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（2:环境问题），groupId:组别id，officeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "officeName": "第一组",//处室名称
        /// <br/> "officeId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//处室id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getActionProblemOfficeList(JObject json)
        {
            return pageListMusterDal.getActionProblemOfficeList(json);
        }

        /// <summary>
        ///  返回个人总汇用户列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（2:环境问题），groupId:组别id，officeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "userName": "第一组",//用户名称
        /// <br/> "userId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//用户id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getActionProblemUserList(JObject json)
        {
            return pageListMusterDal.getActionProblemUserList(json);
        }
        #endregion

        #region 总汇过滤
        /// <summary>
        /// 返回总汇分组列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupId:组别id，groupOfficeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "groupTempName": "第一组",//组别名称
        /// <br/> "groupTempId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//组别id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getAggregateGroupTempList(JObject json)
        {
            return pageListMusterDal.getAggregateGroupTempList(json);
        }

        /// <summary>
        /// 返回总汇处室列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupId:组别id，groupOfficeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "officeName": "第一组",//处室名称
        /// <br/> "officeId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//处室id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getAggregateOfficeList(JObject json)
        {
            return pageListMusterDal.getAggregateOfficeList(json);
        }

        /// <summary>
        /// 返回总汇用户列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupId:组别id，groupOfficeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "userName": "第一组",//用户名称
        /// <br/> "userId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//用户id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getAggregateUserList(JObject json)
        {
            return pageListMusterDal.getAggregateUserList(json);
        }
        #endregion

        #region 其他
        /// <summary>
        /// 根据分组返回用户列表
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupTempId:组别id}
        ///  <br/>
        /// 返回参数：<br/>	[{
        /// <br/> "userName": "第一组",//用户名称
        /// <br/> "userId": "777ac400-1ff7-1357-dfad-f9c8c74f4a44"//用户id
        /// <br/>}]
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public object getGroupTeamUser(JObject json)
        {
            return pageListMusterDal.getGroupTeamUser(json);
        }
        #endregion

    }
}
