using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class CusNbController /*: ApiController*/
    {
        /// <summary>
        /// 多表事务存储
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="q"></param>
        /// <param name="table"></param>
        /// <param name="primarykeyname"></param>
        /// <param name="populateCB"></param>
        /// <param name="removeCB"></param>
        /// <param name="InArray"></param>
        /// <param name="subitemcreatedelsewhere"></param>
        /// <returns></returns>
        public static async Task ProcessSubItems<T>(IQueryable<T> q, DbSet<T> table,
              string primarykeyname, Action<T, JObject> populateCB, Action<T> removeCB, JArray InArray, bool subitemcreatedelsewhere = false) where T : class
        {
            InArray = InArray ?? new JArray();

            var list = await q.ToListAsync();

            Dictionary<Guid, T> dict = new Dictionary<Guid, T>();
            foreach (var i in list)
            {
                Guid id = (Guid)i.GetType().GetProperty(primarykeyname).GetValue(i, null);
                dict.Add(id, i);
            }

            foreach (JObject a in InArray)
            {
                dynamic j = a;
                Guid id = j.id;
                string rs = j.rowState;
                T i = null;

                if (rs == "add")
                {
                    if (subitemcreatedelsewhere) i = await table.FindAsync(id);
                    else i = Activator.CreateInstance<T>();
                }
                else
                {
                    i = dict[id];
                }

                if (populateCB != null) populateCB.Invoke(i, a);

                if (rs == "add" && !subitemcreatedelsewhere) table.Add(i);

                if (dict.ContainsKey(id)) dict.Remove(id);
            }

            foreach (var i in dict.Values)
            {
                if (removeCB != null) removeCB.Invoke(i);
                table.Remove(i);
            }
        }

        #region 已调整
        #region 一人一档
        /// <summary>
        /// 添加更新人员信息
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:用户id(new),*name:用户名,job:职务,tel:联系电话}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> UpdateUser(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态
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
                    i.UserUpdateTime = DateTime.Now;

                    if (rstate == "add")
                    {
                        i.UserCreateTime = DateTime.Now;
                        db.Users.Add(i);
                    }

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
        /// {office:处室,depart:部门,key:搜索关键字,isHasOffice:是否有所属处室（用于新增处室获取人员列表,true已绑定false未绑定）,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getUserList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? office = js.office;
                Guid? depart = js.depart;
                string key = js.key;
                bool? isHasOffice = js.isHasOffice;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var t = await (from x in db.Users
                                   join o in db.Offices on x.UserOffice equals o.OfficeId into xo
                                   from xoi in xo.DefaultIfEmpty()
                                   select new
                                   {
                                       userId = x.UserId,
                                       userName = x.UserName,
                                       officeId = x.UserOffice,
                                       officeName = xoi.OfficeName,
                                       depart = x.UserDepart,
                                       job = x.UserJob,
                                       tel = x.UserTel,
                                   }).ToListAsync();

                    if (!string.IsNullOrEmpty(key))
                    {
                        t = t.Where(x => x.userName.Contains(key)).ToList();
                    }
                    if (office.HasValue)
                    {
                        t = t.Where(x => x.officeId == office).ToList();
                    }
                    if (depart.HasValue)
                    {
                        t = t.Where(x => x.depart == depart).ToList();
                    }
                    if (isHasOffice == true)
                    {
                        t = t.Where(x => x.officeId.HasValue && x.depart.HasValue).ToList();
                    }
                    if (isHasOffice == false)
                    {
                        t = t.Where(x => !x.officeId.HasValue && !x.depart.HasValue).ToList();
                    }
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
        /// {*userId:用户id}
        /// </param>
        /// <returns>
        /// {userId:用户id,userName:用户名,officeId:处室id,officeName:处室名,depart:部门id,job:职务,tel:联系方式}
        /// </returns>
        [HttpPost]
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
        /// {*userId:用户id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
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
        #endregion

        #region 一处一档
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
        public async Task<object> UpdateOffice(JObject json)
        {
            try
            {
                dynamic js = json;
                string rstate = js.rowState;
                Guid id = js.id;
                Guid depart = js.depart;
                JArray userids = js.userids;

                List<Guid> users = new List<Guid>();
                if (userids != null)
                {
                    users = userids.Select(x => (Guid)x).ToList();
                }
                using (var db = new NingBoServeContext())
                {
                    Office i = null;

                    if (rstate == "add") i = new Office();
                    else i = await (from o in db.Offices
                                    where o.OfficeId == id
                                    select o).FirstOrDefaultAsync();

                    i.OfficeId = id;
                    i.OfficeName = js.name;
                    i.OfficeDepart = depart;
                    i.OfficeLeader = js.leader;
                    i.OfficeCreateTime = DateTime.Now;

                    if (rstate == "add") db.Offices.Add(i);

                    if (users.Count() > 0)
                    {
                        var ulist = db.Users.Where(x => users.Contains(x.UserId)).ToList();
                        foreach (var s in ulist)
                        {
                            s.UserOffice = id;
                            s.UserDepart = depart;
                        }
                    }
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
        /// 获取处室列表
        /// </summary>
        /// <param name="json">
        /// {depart:部门,key:搜索关键字,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{id:处室id,name:处室名,leader:处室负责人,depart:部门id}]}
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeList(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid? depart = js.depart;
                string key = js.key;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var list = await db.Offices.Select(x => new
                    {
                        id = x.OfficeId,
                        name = x.OfficeName,
                        leader = db.Users.Where(y => y.UserId == x.OfficeLeader).Select(y => y.UserName).FirstOrDefault(),
                        depart = x.OfficeDepart,
                    }).OrderBy(y => y.name).ToListAsync();

                    if (!string.IsNullOrEmpty(key))
                    {
                        list = list.Where(x => x.name.Contains(key)).ToList();
                    }
                    if (depart.HasValue)
                    {
                        list = list.Where(x => x.depart == depart).ToList();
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
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var t = await db.Offices
                        .Where(x => x.OfficeId == id)
                        .Select(x => new
                        {
                            id = x.OfficeId,
                            name = x.OfficeName,
                            depart = x.OfficeDepart,
                            leaderId = x.OfficeLeader,
                            leaderName = db.Users.Where(y => y.UserId == x.OfficeLeader).Select(x => x.UserName).FirstOrDefault(),
                            users = db.Users.Where(y => y.UserOffice == id)
                            .Select(y => new
                            {
                                userId = y.UserId,
                                userName = y.UserName,
                                tel = y.UserTel,
                                job = y.UserJob,
                            }).ToList()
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
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var o = db.OfficeTeams.Where(x => x.OfficeTeamOffice == id).ToList();
                    if (o.Count() > 0)
                    {
                        db.OfficeTeams.RemoveRange(o);
                    }
                    var d = new Office() { OfficeId = id };
                    db.Offices.Attach(d);
                    db.Offices.Remove(d);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion
        #endregion


        #region 专项现场检查（稽查）计划
        ///// <summary>
        ///// 添加更新专项分类
        ///// </summary>
        ///// <param name="json">
        ///// {*rowState:add添加upd更新,*id:专项分类id(new),*name:专项分类名称,*year:年份}
        ///// </param>
        ///// <returns>
        ///// {true/错误信息}
        ///// </returns>
        //[HttpPost]
        //public async Task<object> UpdateActionClass(JObject json)
        //{
        //    try
        //    {
        //        dynamic js = json;
        //        string rstate = js.rowState;
        //        Guid id = js.id;
        //        using (var db = new NingBoServeContext())
        //        {
        //            ActionClass i = null;

        //            if (rstate == "add") i = new ActionClass();
        //            else i = await (from a in db.ActionClasses
        //                            where a.ActionClassId == id
        //                            select a).FirstOrDefaultAsync();

        //            i.ActionClassId = id;
        //            i.ActionClassName = js.name;
        //            i.ActionClassYear = js.year;

        //            if (rstate == "add") db.ActionClasses.Add(i);

        //            await db.SaveChangesAsync();
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}


        ///// <summary>
        ///// 获取专项分类列表
        ///// </summary>
        ///// <param name="json">
        ///// {year:年份,key:搜索关键字,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        ///// </param>
        ///// <returns>
        ///// {count:数量,list:[{id:专项分类id,name:专项分类名称,year:年份}]}
        ///// </returns>
        //[HttpPost]
        //public async Task<object> getActionClassList(JObject json)
        //{
        //    try
        //    {
        //        dynamic js = json;
        //        int? year = js.year;
        //        string key = js.key;
        //        int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
        //        int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
        //        using (var db = new NingBoServeContext())
        //        {
        //            var t = await db.ActionClasses.Select(x => new
        //            {
        //                id = x.ActionClassId,
        //                name = x.ActionClassName,
        //                year = x.ActionClassYear,
        //            }).OrderBy(x => x.name).ToListAsync();

        //            if (!string.IsNullOrEmpty(key))
        //            {
        //                t = t.Where(x => x.name.Contains(key)).ToList();
        //            }
        //            if (year.HasValue)
        //            {
        //                t = t.Where(x => x.year == year).ToList();
        //            }

        //            if (pageIndex > -1)
        //            {
        //                return new
        //                {
        //                    list = t.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList(),
        //                    count = t.Count(),
        //                };
        //            }
        //            else
        //                return new
        //                {
        //                    list = t,
        //                    count = t.Count(),
        //                };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}


        ///// <summary>
        ///// 删除专项分类
        ///// </summary>
        ///// <param name="json">
        ///// {*id:专项分类id}
        ///// </param>
        ///// <returns>
        ///// {true/错误信息}
        ///// </returns>
        //[HttpPost]
        //public async Task<object> DeleteActionClass(JObject json)
        //{
        //    try
        //    {
        //        dynamic js = json;
        //        Guid id = js.id;
        //        using (var db = new NingBoServeContext())
        //        {
        //            var p = db.ActionClassPlans.Where(x => x.ActionClassPlanClass == id).ToList();
        //            if (p.Count() > 0)
        //            {
        //                db.ActionClassPlans.RemoveRange(p);
        //            }
        //            var d = new ActionClass() { ActionClassId = id };
        //            db.ActionClasses.Attach(d);
        //            db.ActionClasses.Remove(d);

        //            await db.SaveChangesAsync();
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}


        ///// <summary>
        ///// 获取处室负责人列表
        ///// </summary>
        ///// <param name="json"></param>
        ///// <returns>
        ///// [{UserId:用户id,UserName:用户名}]
        ///// </returns>
        //[HttpPost]
        //public async Task<object> getOfficeLeaderList(JObject json)
        //{
        //    try
        //    {
        //        dynamic js = json;
        //        using (var db = new NingBoServeContext())
        //        {
        //            var t = await db.Offices
        //                .Where(x => x.OfficeLeader.HasValue)
        //                .Select(x => x.OfficeLeader)
        //                .Distinct().ToListAsync();

        //            var leaders = await db.Users.Where(x => t.Contains(x.UserId)).Select(x => new
        //            {
        //                userId = x.UserId,
        //                userName = x.UserName,
        //            }).ToListAsync();
        //            return leaders;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}


        /// <summary>
        /// 添加专项行动计划
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:专项id(new),*classId:专项分类id,*name:专项名,*type:1-12对应月份、13其他、14日常交办,user:负责人id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> UpdateActionClassPlan(JObject json)
        {
            try
            {
                dynamic js = json;
                string rstate = js.rowState;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    ActionClassPlan i = null;

                    if (rstate == "add") i = new ActionClassPlan();
                    else i = await (from a in db.ActionClassPlans
                                    where a.ActionClassPlanId == id
                                    select a).FirstOrDefaultAsync();

                    i.ActionClassPlanId = id;
                    i.ActionClassPlanYear = js.year;
                    i.ActionClassPlanName = js.name;
                    i.ActionClassPlanType = js.type;
                    i.ActionClassPlanUser = js.user;
                    i.ActionClassPlanCreateTime = DateTime.Now;

                    if (rstate == "add") db.ActionClassPlans.Add(i);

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
        /// 获取专项行动计划
        /// </summary>
        /// <param name="json">
        /// {*classId:专项分组id}
        /// </param>
        /// <returns>
        /// [{type:1-12对应月份、13其他、14日常交办,items:[{id:专项id,name:专项名,userId:负责人id,userName:负责人名称}]}]
        /// </returns>
        [HttpPost]
        public async Task<object> getActionClassPlanList(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year ?? DateTime.Now.Year;
                using (var db = new NingBoServeContext())
                {
                    var t = await db.ActionClassPlans.Where(x => x.ActionClassPlanYear == year)
                        .OrderBy(x => x.ActionClassPlanType)
                        .Select(x => new
                        {
                            id = x.ActionClassPlanId,
                            name = x.ActionClassPlanName,
                            type = x.ActionClassPlanType,
                            userId = x.ActionClassPlanUser,
                            userName = db.Users.Where(y => y.UserId == x.ActionClassPlanUser).Select(x => x.UserName).FirstOrDefault(),
                        }).ToListAsync();
                    var list = t.GroupBy(x => x.type).Select(x => new
                    {
                        type = x.Key,
                        items = x.Select(y => new
                        {
                            y.id,
                            y.name,
                            y.userId,
                            y.userName,
                        }).ToList()
                    }).ToList();

                    return list;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var d = new ActionClassPlan() { ActionClassPlanId = id };
                    db.ActionClassPlans.Attach(d);
                    db.ActionClassPlans.Remove(d);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion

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
        public async Task<object> UpdateActionGroup(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id;
                int year = js.year;
                string requirement = js.requirement;
                using (var db = new NingBoServeContext())
                {
                    ActionGroup i = null;

                    var g = db.ActionGroups.Where(x => x.ActionGroupYear == year).FirstOrDefault();
                    if (g == null)
                    {
                        id = Guid.NewGuid();
                        i = new ActionGroup();
                    }
                    else
                    {
                        id = g.ActionGroupId;
                        i = await (from a in db.ActionGroups
                                   where a.ActionGroupId == id
                                   select a).FirstOrDefaultAsync();
                    }


                    i.ActionGroupId = id;
                    i.ActionGroupYear = year;
                    i.ActionGroupRequirement = requirement;

                    if (g == null) db.ActionGroups.Add(i);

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
        /// 获取该年未绑定分组的处室
        /// </summary>
        /// <param name="json">
        /// {year:年份（不传默认当年）}
        /// </param>
        /// <returns>
        /// [{officeId:科室id,officeName:科室名,leaderId:科室负责人id,leaderName:科室负责人名称}]
        /// </returns>
        [HttpPost]
        public async Task<object> getOfficeTeamByYear(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year;
                if (!year.HasValue) year = DateTime.Now.Year;
                using (var db = new NingBoServeContext())
                {
                    var t = await db.OfficeTeams
                        .Where(x => x.OfficeTeamYear == year)
                        .Select(x => x.OfficeTeamOffice)
                        .ToListAsync();

                    var list = await db.Offices.Where(x => !t.Contains(x.OfficeId)).Select(x => new
                    {
                        officeId = x.OfficeId,
                        officeName = x.OfficeName,
                        leaderId = x.OfficeLeader,
                        leaderName = db.Users.Where(y => y.UserId == x.OfficeLeader).Select(y => y.UserName).FirstOrDefault()
                    }).ToListAsync();

                    return list;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
        public async Task<object> UpdateActionGroupTeam(JObject json)
        {
            try
            {
                dynamic js = json;
                string rstate = js.rowState;
                Guid id = js.id;
                int year = js.year;
                Guid groupId;
                JArray leaders = js.leaders;
                JArray office = js.office;

                using (var db = new NingBoServeContext())
                {
                    int thisYear = DateTime.Now.Year;
                    if (year == thisYear && rstate == "upd")
                    {
                        return "历年内容不可更新";
                    };
                    var group = db.ActionGroups.Where(x => x.ActionGroupYear == year).FirstOrDefault();
                    if (group == null)
                    {
                        ActionGroup g = new ActionGroup();
                        g.ActionGroupId = Guid.NewGuid();
                        g.ActionGroupYear = year;
                        db.ActionGroups.Add(g);
                        groupId = g.ActionGroupId;
                    }
                    else groupId = group.ActionGroupId;

                    ActionGroupTeam i = null;

                    if (rstate == "add") i = new ActionGroupTeam();
                    else i = await (from a in db.ActionGroupTeams
                                    where a.ActionGroupTeamId == id
                                    select a).FirstOrDefaultAsync();

                    i.ActionGroupTeamId = id;
                    i.ActionGroupTeamGroup = groupId;
                    i.ActionGroupTeamName = js.name;
                    i.ActionGroupTeamCreateTime = DateTime.Now;
                    

                    if (rstate == "add") db.ActionGroupTeams.Add(i);

                    await ProcessSubItems(from d in db.TeamLeaders
                                          where d.TeamLearderTeam == id
                                          select d,
                                          db.TeamLeaders, "TeamLeaderId",
                                          (a, b) =>
                                          {
                                              dynamic k = b;
                                              string rs = k.rowState;
                                              if (rs == "add" || rs == "upd")
                                              {
                                                  a.TeamLeaderId = k.id;
                                                  a.TeamLeaderUser = k.userId;
                                                  a.TeamLearderTeam = id;
                                              }
                                          }, null,
                                          leaders ?? new JArray());

                    await ProcessSubItems(from d in db.OfficeTeams
                                          where d.OfficeTeamTeam == id
                                          select d,
                                          db.OfficeTeams, "OfficeTeamId",
                                          (a, b) =>
                                          {
                                              dynamic k = b;
                                              string rs = k.rowState;
                                              if (rs == "add" || rs == "upd")
                                              {
                                                  a.OfficeTeamId = k.id;
                                                  a.OfficeTeamTeam = id;
                                                  a.OfficeTeamOffice = k.officeId;
                                                  a.OfficeTeamYear = year;
                                                  a.OfficeTeamCreateTime = DateTime.Now;
                                              }
                                          }, null,
                                          office ?? new JArray());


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
            try
            {
                dynamic js = json;
                int year = js.year;
                using (var db = new NingBoServeContext())
                {
                    var t = await (from ag in db.ActionGroups
                                   join at in db.ActionGroupTeams on ag.ActionGroupId equals at.ActionGroupTeamGroup
                                   where ag.ActionGroupYear == year
                                   orderby at.ActionGroupTeamName
                                   select new
                                   {
                                       year = ag.ActionGroupYear,
                                       requirement = ag.ActionGroupRequirement,
                                       teams = db.ActionGroupTeams.Where(at => at.ActionGroupTeamGroup == ag.ActionGroupId).Select(at => new
                                       {
                                           teamId = at.ActionGroupTeamId,
                                           teamName = at.ActionGroupTeamName,
                                           leaders = db.TeamLeaders.Where(x => x.TeamLearderTeam == at.ActionGroupTeamId)
                                           .Select(x => new
                                           {
                                               id = x.TeamLeaderId,
                                               userId = x.TeamLeaderUser,
                                               userName = db.Users.Where(y => y.UserId == x.TeamLeaderUser).Select(y => y.UserName).FirstOrDefault()
                                           }).ToList(),
                                           offices = (from ot in db.OfficeTeams
                                                      join of in db.Offices on ot.OfficeTeamOffice equals of.OfficeId
                                                      where ot.OfficeTeamYear == year && ot.OfficeTeamTeam == at.ActionGroupTeamId
                                                      select new
                                                      {
                                                          id = ot.OfficeTeamId,
                                                          officeId = of.OfficeId,
                                                          officeName = of.OfficeName,
                                                          leaderId = of.OfficeLeader,
                                                          leaderName = db.Users.Where(x => x.UserId == of.OfficeLeader).Select(x => x.UserName).FirstOrDefault()
                                                      }).ToList()
                                       }).ToList()
                                   }).ToListAsync();
                    return t;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var l = db.TeamLeaders.Where(x => x.TeamLearderTeam == id).ToList();
                    if (l.Count() > 0)
                    {
                        db.TeamLeaders.RemoveRange(l);
                    }
                    var o = db.OfficeTeams.Where(x => x.OfficeTeamTeam == id).ToList();
                    if (o.Count() > 0)
                    {
                        db.OfficeTeams.RemoveRange(o);
                    }
                    var d = new ActionGroupTeam() { ActionGroupTeamId = id };
                    db.ActionGroupTeams.Attach(d);
                    db.ActionGroupTeams.Remove(d);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        #endregion

        #region 执法评估目标分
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
            try
            {
                dynamic js = json;
                int year = js.year;
                Guid? team = js.team;
                Guid? office = js.office;
                using (var db = new NingBoServeContext())
                {
                    var list = await (from o in db.Offices
                                      join u in db.Users on o.OfficeId equals u.UserOffice into ou
                                      from oui in ou.DefaultIfEmpty()
                                      join ot in db.OfficeTeams on o.OfficeId equals ot.OfficeTeamOffice into oot
                                      from ooti in oot.DefaultIfEmpty()
                                      join t in db.ActionGroupTeams on ooti.OfficeTeamTeam equals t.ActionGroupTeamId into ot
                                      from oti in ot.DefaultIfEmpty()
                                      join us in db.UserScores on oui.UserId equals us.UserScoreUser into uus
                                      from uusi in uus.DefaultIfEmpty()
                                      where ooti.OfficeTeamYear == year
                                      select new
                                      {
                                          officeId = o.OfficeId,
                                          officeName = o.OfficeName,
                                          userId = oui.UserId,
                                          userName = oui.UserName,
                                          userNumber = uusi.UserScoreNumber,
                                          teamId = oti.ActionGroupTeamId,
                                          teamName = oti.ActionGroupTeamName,
                                          specialNum = ooti.OfficeTeamSpecialNum,
                                          classicCaseNum = ooti.OfficeTeamClassicCaseNum,
                                          classicCaseQuantity = ooti.OfficeTeamClassicCaseQuantity,
                                          directCaseQuantity = ooti.OfficeTeamDirectCaseQuantity
                                      }).ToListAsync();
                    if (team.HasValue)
                    {
                        list = list.Where(x => x.teamId == team).ToList();
                    }
                    if (office.HasValue)
                    {
                        list = list.Where(x => x.officeId == office).ToList();
                    }

                    var olist = list.GroupBy(x => new { x.teamId, x.teamName }).Select(x => new
                    {
                        x.Key.teamId,
                        x.Key.teamName,
                        offices = x.GroupBy(y => new
                        {
                            y.officeId,
                            y.officeName,
                            y.specialNum,
                            y.classicCaseNum,
                            y.classicCaseQuantity,
                            y.directCaseQuantity,
                        }).Select(y => new
                        {
                            y.Key.officeId,
                            y.Key.officeName,
                            y.Key.specialNum,
                            y.Key.classicCaseNum,
                            y.Key.classicCaseQuantity,
                            y.Key.directCaseQuantity,
                            officeTotal = y.Sum(x => x.userNumber) + y.Key.specialNum + y.Key.classicCaseNum,
                            userTotal = y.Sum(x => x.userNumber) == 0 ? null : y.Sum(x => x.userNumber),
                            userItem = y.Select(z => new
                            {
                                z.userId,
                                z.userName,
                                z.userNumber
                            }).ToList()
                        }).ToList()
                    }).ToList();
                    return olist;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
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
            try
            {
                dynamic js = json;
                int? year = js.year ?? DateTime.Now.Year;
                JArray offices = js.offices;

                string rstate = "upd";
                string rstate2 = "upd";

                using (var db = new NingBoServeContext())
                {
                    foreach (JObject j in offices)
                    {
                        dynamic i = j;
                        Guid officeId = i.officeId;
                        var t = await db.OfficeTeams.Where(x => x.OfficeTeamYear == year && x.OfficeTeamOffice == officeId).FirstOrDefaultAsync();
                        if (t == null)
                        {
                            rstate = "add";
                            t = new OfficeTeam();
                            t.OfficeTeamId = Guid.NewGuid();
                        }
                        t.OfficeTeamOffice = i.officeId;
                        t.OfficeTeamTeam = i.teamId;
                        t.OfficeTeamYear = year;
                        t.OfficeTeamSpecialNum = i.specialNum;
                        t.OfficeTeamClassicCaseNum = i.classicCaseNum;
                        t.OfficeTeamClassicCaseQuantity = i.classicCaseQuantity;
                        t.OfficeTeamDirectCaseQuantity = i.directCaseQuantity;
                        if (rstate == "add") db.OfficeTeams.Add(t);

                        foreach (var k in i.userItem)
                        {
                            Guid userId = k.userId;
                            var u = await db.UserScores.Where(x => x.UserScoreYear == year && x.UserScoreUser == userId).FirstOrDefaultAsync();
                            if (u == null)
                            {
                                rstate2 = "add";
                                u = new UserScore();
                                u.UserScoreId = Guid.NewGuid();
                            }
                            u.UserScoreUser = k.userId;
                            u.UserScoreNumber = k.userNumber;
                            u.UserScoreYear = year;
                            u.UserScoreCreateTime = DateTime.Now;
                            if (rstate2 == "add") db.UserScores.Add(u);
                        }

                        await db.SaveChangesAsync();

                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        #endregion
    }
}
