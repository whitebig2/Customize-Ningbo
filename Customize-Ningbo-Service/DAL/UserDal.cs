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
    /// 用户基本信息数据处理类
    /// </summary>
    public class UserDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public UserDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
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
        public async Task<object> AddOrUpdateUser(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    User i = null;

                    if (rstate == "add") i = new User();
                    else i = await (from u in db.Users
                                    where u.UserId == id
                                    select u).FirstOrDefaultAsync();

                    i.UserId = id;
                    i.UserName = js.name;
                    i.UserJob = js.job;
                    i.UserTel = js.tel;

                    //当新增时，创建入库时间，当修改时，调整修改时间
                    if (rstate == "add") i.UserCreateTime = DateTime.Now;
                    else i.UserUpdateTime = DateTime.Now;

                    if (rstate == "add") db.Users.Add(i);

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
        /// 获取人员列表
        /// </summary>
        /// <param name="json">
        /// {office:处室,depart:部门id,key:搜索关键字,isHasOffice:是否有所属处室（用于新增处室获取人员列表）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}]}
        /// </returns>
        public async Task<object> getUserList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? office = js.office;
                Guid? depart = js.depart;
                string key = js.key;
                bool? isHasOffice = js.isHasOffice ?? false;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    //关联查询，获取全部用户信息和对应的处室信息，后续可以考虑先筛选再关联查询
                    var t = await (from x in db.Users
                                   join o in db.Offices on x.UserOffice equals o.OfficeId into xo
                                   from xoi in xo.DefaultIfEmpty()
                                   select new
                                   {
                                       userId = x.UserId,
                                       userName = x.UserName,
                                       officeId = x.UserOffice,
                                       officeName = xoi.OfficeName,
                                       //depart = x.UserDepart,
                                       //departName = xdi.DepartmentName,
                                       depart = x.UserDepart,
                                       job = x.UserJob,
                                       tel = x.UserTel,
                                   }).ToListAsync();
                    //数据条件过滤
                    if (!string.IsNullOrEmpty(key))
                    {
                        t = t.Where(x => x.userName.Contains(key)).ToList();
                    }
                    if (office.HasValue)
                    {
                        t = t.Where(x => x.officeId == office).ToList();
                    }
                    //目前部门考虑传递部门id查询
                    if (depart.HasValue)
                    {
                        t = t.Where(x => x.depart == depart).ToList();
                    }
                    if (isHasOffice == true)
                    {
                        t = t.Where(x => !x.officeId.HasValue && !x.depart.HasValue).ToList();
                    }
                    //分页处理
                    if (pageIndex > -1)
                    {
                        return new
                        {
                            list = t.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
                            count = t.Count(),
                        };
                    }
                    else
                        return new
                        {
                            list = t,
                            count = t.Count(),
                        };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public async Task<object> getUserById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid userId = js.userId;
                using (var db = new NingBoServeContext())
                {
                    var t = await (from x in db.Users
                                   join o in db.Offices on x.UserOffice equals o.OfficeId into xo
                                   from xoi in xo.DefaultIfEmpty()
                                   where x.UserId == userId
                                   select new
                                   {
                                       userId = x.UserId,
                                       userName = x.UserName,
                                       officeId = x.UserOffice,
                                       officeName = xoi.OfficeName,
                                       depart = x.UserDepart,
                                       job = x.UserJob,
                                       tel = x.UserTel,
                                   }).FirstOrDefaultAsync();
                    return t;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public async Task<object> DeleteUser(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var d = new User() { UserId = id };
                    db.Users.Attach(d);
                    db.Users.Remove(d);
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
