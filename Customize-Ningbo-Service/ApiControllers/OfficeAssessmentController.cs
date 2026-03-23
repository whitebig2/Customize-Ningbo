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
    ///  执法评估目标分
    /// </summary>
    public class OfficeAssessmentController : ApiController
    {

        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.OfficeAssessmentDal officeAssessmentDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public OfficeAssessmentController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            officeAssessmentDal = new DAL.OfficeAssessmentDal(dbContext);
        }


        #region
        /// <summary>
        /// 执法评估目标分
        /// </summary>
        /// <param name="json">
        /// {*year:年份,team:组别id,office:处室id}
        /// </param>
        /// <returns>
        /// {teamId:组别id,teamName:组别名,offices:[{officeId:处室id,officeName:处室名,specialNum:专项目标分,classicCaseNum:典型案例分值,classicCaseQuantity:典型案例个数,directCaseQuantity:直查案件个数,userItem:[{userId:用户id,userName:用户名,userNumber:个人目标分}]}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeAssessment(JObject json)
        {
            return await officeAssessmentDal.getOfficeAssessment(json);
        }

        /// <summary>
        /// 修改执法评估目标分
        /// </summary>
        /// <param name="json">
        /// {*year:年份,offices:[{*officeId:处室id,*teamId:组别id,specialNum:专项目标分,classicCaseNum:典型案例分值,classicCaseQuantity:典型案例个数,directCaseQuantity:直查案件个数,userItem:[{*userId:用户id,userNumber:个人目标分}]}]}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> updateOfficeAssessment(JObject json)
        {
            return await officeAssessmentDal.updateOfficeAssessment(json);
        }
        #endregion
    }
}
