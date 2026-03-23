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
    /// 专项行动分组
    /// </summary>
    public class ActionGroupController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.ActionGroupDal actionGroupDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public ActionGroupController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            actionGroupDal = new DAL.ActionGroupDal(dbContext);
        }

        #region 专项行动分组表
        /// <summary>
        /// 添加更新专项行动分组表基本要求
        /// </summary>
        /// <param name="json">
        /// {*year:年份,*requirement:基本要求}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateActionGroup(JObject json)
        {
            return await actionGroupDal.AddOrUpdateActionGroup(json);
        }


        /// <summary>
        /// 添加更新专项行动分组
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:组别id(new),*name:组别名,*year:年份,leaders:[{*rowState:add添加upd更新,*id:队领导id(new),*userId:用户id}],office:[{*rowState:add添加upd更新,*id:处室绑定分组id(new),*officeId:处室id}]}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateActionGroupTeam(JObject json)
        {
            return await actionGroupDal.AddOrUpdateActionGroupTeam(json);
        }


        /// <summary>
        /// 获取专项行动分组列表
        /// </summary>
        /// <param name="json">
        /// {*year:年份}
        /// </param>
        /// <returns>
        /// [{year:年份,requirement:基本要求,teams:[{teamId:组别id,teamName:组别名,leaders:[{id:队领导id,userId:用户id,userName:用户名}],offices:[{id:处室绑定分组id,officeId:处室id,officeName:处室名,leaderId:处室负责人id,leaderName:处室负责人名称}]}]}]
        /// </returns>
        [HttpPost]
        public async Task<object> getActionGroupTeamList(JObject json)
        {
            return await actionGroupDal.getActionGroupTeamList(json);
        }


        /// <summary>
        /// 删除专项行动分组
        /// </summary>
        /// <param name="json">
        /// {*id:组别id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteActionGroupTeam(JObject json)
        {
            return await actionGroupDal.DeleteActionGroupTeam(json);
        }

        #endregion
    }
}
