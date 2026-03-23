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
    /// 处室信息（一处一档）
    /// </summary>
    public class OfficeController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.OfficeDal officeDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public OfficeController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            officeDal = new DAL.OfficeDal(dbContext);
        }


        /// <summary>
        /// 添加更新处室信息
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:处室id(new),*name:处室名,*depart:部门id,leader:处室负责人id,userids:处室人员id数组}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateOffice(JObject json)
        {
            return await officeDal.AddOrUpdateOffice(json);
        }


        /// <summary>
        /// 获取处室列表
        /// </summary>
        /// <param name="json">
        /// {depart:部门id,departName部门名称（暂时未用）,key:搜索关键字,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{id:处室id,name:处室名,leader:处室负责人,depart:部门id}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeList(JObject json)
        {
            return await officeDal.getOfficeList(json);
        }


        /// <summary>
        /// 获取处室详情
        /// </summary>
        /// <param name="json">
        /// {*id:处室id}
        /// </param>
        /// <returns>
        /// {id:处室id,name:处室名,depart:部门id,leaderId:科室负责人id,leaderName:处室负责人名称,users:[{userId:用户id,userName:用户名,tel:联系方式,job:职务}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeById(JObject json)
        {
            return await officeDal.getOfficeById(json);
        }

        /// <summary>
        /// 删除处室信息
        /// </summary>
        /// <param name="json">
        /// {*id:处室id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteOffice(JObject json)
        {
            return await officeDal.DeleteOffice(json);
        }


        /// <summary>
        /// 获取处室负责人列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns>
        /// [{UserId:用户id,UserName:用户名}]
        /// </returns>
        [HttpPost]
        public Task<object> getOfficeLeaderList(JObject json)
        {
            return OfficeDal.getOfficeLeaderList(json);
        }


        /// <summary>
        /// 获取该年未绑定分组的处室
        /// </summary>
        /// <param name="json">
        /// {year:年份（不传默认当年）}
        /// </param>
        /// <returns>
        /// [{officeId:科室id,officeName:科室名,leaderId:科室负责人id,leaderName:科室负责人名称}]
        /// </returns>
        [HttpPost]
        public Task<object> getOfficeTeamByYear(JObject json)
        {
            return OfficeDal.getOfficeTeamByYear(json);
        }
    }
}
