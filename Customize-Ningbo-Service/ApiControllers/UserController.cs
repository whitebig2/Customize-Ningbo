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
    /// 用户人员信息(一人一档)
    /// </summary>
    public class UserController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.UserDal userDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public UserController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            userDal = new DAL.UserDal(dbContext);
        }

        /// <summary>
        /// 添加更新人员信息
        /// </summary>
        /// <param name="json">
        /// {rowState:add添加upd更新,id:用户id,name:用户名,job:职务,tel:联系电话}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateUser(JObject json)
        {
            return await userDal.AddOrUpdateUser(json);
        }


        /// <summary>
        /// 获取人员列表
        /// </summary>
        /// <param name="json">
        /// {office:处室,departid:部门,departName部门名称（暂时未用,key:搜索关键字,isHasOffice:是否有所属处室（用于新增处室获取人员列表）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getUserList(JObject json)
        {
            return await userDal.getUserList(json);
        }


        /// <summary>
        /// 获取人员详情
        /// </summary>
        /// <param name="json">
        /// {userId:用户id}
        /// </param>
        /// <returns>
        /// {userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}
        /// </returns>
        [HttpPost]
        public async Task<object> getUserById(JObject json)
        {
            return await userDal.getUserById(json);
        }

        /// <summary>
        /// 删除人员信息
        /// </summary>
        /// <param name="json">
        /// {userId:用户id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> DeleteUser(JObject json)
        {
            return await userDal.DeleteUser(json);
        }
    }
}
