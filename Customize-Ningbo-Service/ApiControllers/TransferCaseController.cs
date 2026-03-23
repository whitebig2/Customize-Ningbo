using Customize_Ningbo_Service.DAL;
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
    /// 移交问题
    /// </summary>
    public class TransferCaseController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.TransferCaseDal TransferCaseDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public TransferCaseController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            TransferCaseDal = new DAL.TransferCaseDal(dbContext);
        }



        /// <summary>
        /// 新增移交问题
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Add(TransferCaseAddModel model)
        {
            return await TransferCaseDal.Add(model);
        }

        /// <summary>
        /// 修改移交问题
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Update(TransferCaseAddModel model)
        {
            return await TransferCaseDal.Update(model);
        }

        /// <summary>
        /// 删除移交问题
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Delete(List<Guid> ids)
        {
            return await TransferCaseDal.Delete(ids);
        }
        /// <summary>
        /// 获取移交问题详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetDetail(Guid id)
        {
            return await TransferCaseDal.GetDetail(id);
        }
        /// <summary>
        /// 获取移交问题列表
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> QuestList(TransferCaseSearchModel searchModel)
        {
            return await TransferCaseDal.QuestList(searchModel);
        }
    }
}
