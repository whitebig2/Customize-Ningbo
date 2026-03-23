using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 部门信息，因为目前没有详情展示所以只做列表和增删改
    /// </summary>
    public class DepartmentDal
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
        public static async Task<object> AddOrUpdateDepartment(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                //新增部门
                using (var db = new NingBoServeContext())
                {
                    Department i = null;

                    if (rstate == "add") i = new Department();
                    else i = await (from o in db.Departments
                                    where o.DepartmentId == id
                                    select o).FirstOrDefaultAsync();

                    i.DepartmentId = id;
                    i.DepartmentName = js.name;
                    i.DepartmentCreateTime = DateTime.Now;

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public static async Task<object> getDepartmentsList(JObject json)
        {
            try
            {
                dynamic js = json;
                string key = js.key;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    //因为部门没有内容所以只有全部查询和关键字过滤
                    var list = await db.Departments.Select(x => new
                    {
                        id = x.DepartmentId,
                        name = x.DepartmentName,
                        createTime = x.DepartmentCreateTime
                    }).OrderBy(y => y.createTime).ToListAsync();

                    if (!string.IsNullOrEmpty(key))
                    {
                        list = list.Where(x => x.name.Contains(key)).ToList();
                    }
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = list.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = list.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = list,
                            count = list.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public static async Task<object> getDepartmentById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var t = await db.Departments
                        .Where(x => x.DepartmentId == id)
                        .FirstOrDefaultAsync();
                    return t;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public static async Task<object> DeleteDepartment(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var o = db.Departments.Where(x => x.DepartmentId == id).ToList();
                    if (o.Count() > 0)
                    {
                        db.Departments.RemoveRange(o);
                    }
                    var d = new Department() { DepartmentId = id };
                    db.Departments.Attach(d);
                    db.Departments.Remove(d);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
