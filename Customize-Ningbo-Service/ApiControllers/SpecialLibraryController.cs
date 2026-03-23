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
    /// 专项行动库
    /// </summary>
    public class SpecialLibraryController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.SpecialLibraryDal SpecialLibraryDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public SpecialLibraryController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            SpecialLibraryDal = new DAL.SpecialLibraryDal(dbContext);
        }



        /// <summary>
        /// 新增专项行动库
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Add(SpecialLibraryAddModel model)
        {
            return await SpecialLibraryDal.Add(model);
        }

        /// <summary>
        /// 修改专项行动库
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Update(SpecialLibraryAddModel model)
        {
            return await SpecialLibraryDal.Update(model);
        }

        /// <summary>
        /// 删除专项行动库
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> Delete(List<Guid> ids)
        {
            return await SpecialLibraryDal.Delete(ids);
        }
        /// <summary>
        /// 获取专项行动库详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetDetail(Guid id)
        {
            return await SpecialLibraryDal.GetDetail(id);
        }
        /// <summary>
        /// 获取专项行动库列表
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> QuestList(SpecialLibrarySearchModel searchModel)
        {
            return await SpecialLibraryDal.QuestList(searchModel);
        }
    }
}
