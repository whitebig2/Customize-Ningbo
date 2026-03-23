using Customize_Ningbo_Service.DAL;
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
    /// 部门信息（因为从基础框架中获取，所以目前不需要）
    /// </summary>
    public class DepartmentController /*不展示，所以注释: ApiController*/
    {
        /// <summary>
        /// 添加更新部门信息
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:部门id,*name:部门名称}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public Task<object> AddOrUpdateDepartment(JObject json)
        {
            return DepartmentDal.AddOrUpdateDepartment(json);
        }


        /// <summary>
        /// 获取部门列表
        /// </summary>
        /// <param name="json">
        /// {key:搜索关键字,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{id:部门id,name:部门名称}]}
        /// </returns>
        [HttpPost]
        public Task<object> getDepartmentsList(JObject json)
        {
            return DepartmentDal.getDepartmentsList(json);
        }


        /// <summary>
        /// 获取部门详情
        /// </summary>
        /// <param name="json">
        /// {*id:部门id}
        /// </param>
        /// <returns>
        /// {id:部门id,name:部门名称,createTime:创建时间}
        /// </returns>
        [HttpPost]
        public Task<object> getDepartmentById(JObject json)
        {
            return DepartmentDal.getDepartmentById(json);
        }

        /// <summary>
        /// 删除部门信息
        /// </summary>
        /// <param name="json">
        /// {*id:部门id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public Task<object> DeleteDepartment(JObject json)
        {
            return DepartmentDal.DeleteDepartment(json);
        }

    }
}
