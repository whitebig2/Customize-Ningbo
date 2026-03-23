using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;
#nullable enable

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 监管平台信息接口
    /// </summary>
    public class BureauInfoController : ApiController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        DAL.BureauInfoDal _bureauInfoDal;
        public BureauInfoController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            this._hostingEnvironment = environment;
            this._bureauInfoDal = new DAL.BureauInfoDal(dbContext);
        }
        /// <summary>
        /// 根据指定条件查询列表记录
        /// </summary>
        /// <param name="json">
        /// 请求参数：{id:局ID，bureauInfoName:局名称s,pageIndex:页码(-1返回所有),pageSize：每页数量(默认10)}
        /// <br/>
        /// 返回参数：
        /// <br/>{
        /// <br/>list:[
        /// <br/>{
        /// <br/>"id":"局ID(主键)",
        /// <br/>"bureauInfoName":"局名称",
        /// <br/>}
        /// <br/>],
        /// <br/>count:总记录数
        /// <br/>}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetListAsync([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JObject? json = null)
        {
            return await _bureauInfoDal.GetListAsync(json);
        }
    }
}
