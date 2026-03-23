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
    /// 移交问题反馈
    /// </summary>
    public class TransferFeedbackController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.TransferFeedbackDal TransferFeedbackDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public TransferFeedbackController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            TransferFeedbackDal = new DAL.TransferFeedbackDal(dbContext);
        }



        /// <summary>
        /// 新增反馈
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Add(TransferFeedbackAddModel model)
        {
            return await TransferFeedbackDal.Add(model);
        }

        /// <summary>
        /// 修改反馈
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Update(TransferFeedbackAddModel model)
        {
            return await TransferFeedbackDal.Update(model);
        }

        /// <summary>
        /// 删除反馈
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Delete(List<Guid> ids)
        {
            return await TransferFeedbackDal.Delete(ids);
        }
        /// <summary>
        /// 获取反馈详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetDetail(Guid id)
        {
            return await TransferFeedbackDal.GetDetail(id);
        }
        /// <summary>
        ///  审核
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Audit(AuditModel model)
        {
            return await TransferFeedbackDal.Audit(model);
        }
        /// <summary>
        ///  审核日志
        /// </summary>
        /// <param name="id">反馈Id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> AuditLog(Guid id)
        {
            return await TransferFeedbackDal.AuditLog(id);
        }
    }
}
