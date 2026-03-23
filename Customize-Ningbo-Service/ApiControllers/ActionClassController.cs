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
    /// 专项行动(专项现场检查（稽查）计划)
    /// </summary>
    public class ActionClassController : ApiController
    {

        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.ActionClassDal actionClassDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public ActionClassController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            actionClassDal = new DAL.ActionClassDal(dbContext);
        }

        #region 专项行动计划
        /// <summary>
        /// 添加专项行动计划
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:专项id(new),*year:年份,*name:专项名,*type:1-12对应月份、13其他、14日常交办,user:负责人id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateActionClassPlan(JObject json)
        {
            return await actionClassDal.AddOrUpdateActionClassPlan(json);
        }


        /// <summary>
        /// 获取专项行动计划
        /// </summary>
        /// <param name="json">
        /// {year:年份（不传默认当年）}
        /// </param>
        /// <returns>
        /// [{type:1-12对应月份、13其他、14日常交办,items:[{id:专项id,name:专项名,userId:负责人id,userName:负责人名称}]}]
        /// </returns>
        [HttpPost]
        public async Task<object> getActionClassPlanList(JObject json)
        {
            return await actionClassDal.getActionClassPlanList(json);
        }


        /// <summary>
        /// 删除专项行动计划
        /// </summary>
        /// <param name="json">
        /// {*id:专项id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteActionClassPlan(JObject json)
        {
            return await actionClassDal.DeleteActionClassPlan(json);
        }
        #endregion
    }
}
