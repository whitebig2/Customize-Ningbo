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
    /// 处室基本信息处理
    /// </summary>
    public class OfficeDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public OfficeDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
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
        public async Task<object> AddOrUpdateOffice(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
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

                    //原有处室人员先解绑
                    var uu = db.Users.Where(x => x.UserOffice == id).ToList();
                    foreach (var u in uu)
                    {
                        u.UserOffice = null;
                        u.UserDepart = null;
                        u.UserUpdateTime = DateTime.Now;
                    }

                    //当处室下面带有关联人员时，修改人员对应处室
                    if (users.Count() > 0)
                    {
                        var ulist = db.Users.Where(x => users.Contains(x.UserId)).ToList();
                        foreach (var s in ulist)
                        {
                            s.UserOffice = id;
                            s.UserDepart = depart;
                            s.UserUpdateTime = DateTime.Now;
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
        /// {depart:部门id,key:搜索关键字,pageIndex:页码（-1返回所有）,pageSize:每页数量（默认10）}
        /// </param>
        /// <returns>
        /// {count:数量,list:[{id:处室id,name:处室名,leader:处室负责人,depart:部门id}]}
        /// </returns>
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
                    //部门和领导考虑后续会改成相应对象信息
                    var list = await db.Offices.Select(x => new
                    {
                        id = x.OfficeId,
                        name = x.OfficeName,
                        leader = db.Users.Where(y => y.UserId == x.OfficeLeader).FirstOrDefault().UserName,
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
                    // 部门关键字查询，暂不新增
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
        public async Task<object> getOfficeById(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    //部门和领导考虑后续会改成相应对象信息
                    var t = await db.Offices
                        .Where(x => x.OfficeId == id)
                        .Select(x => new
                        {
                            id = x.OfficeId,
                            name = x.OfficeName,
                            depart = x.OfficeDepart,
                            leaderId = x.OfficeLeader,
                            leaderName = db.Users.Where(y => y.UserId == x.OfficeLeader).FirstOrDefault().UserName,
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
        public async Task<object> DeleteOffice(JObject json)
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var u = db.Users.Where(x => x.UserOffice == id).ToList();
                    if (u.Count() > 0)
                    {
                        foreach (var i in u)
                        {
                            i.UserOffice = null;
                            i.UserDepart = null;
                        }
                    };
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

        /// <summary>
        /// 获取处室负责人列表
        /// </summary>
        /// <param name="json"></param>
        /// <returns>
        /// [{UserId:用户id,UserName:用户名}]
        /// </returns>
        public static async Task<object> getOfficeLeaderList(JObject json)
        {
            try
            {
                dynamic js = json;
                using (var db = new NingBoServeContext())
                {
                    var t = await db.Offices
                        .Where(x => x.OfficeLeader.HasValue)
                        .Select(x => x.OfficeLeader)
                        .Distinct().ToListAsync();

                    var leaders = await db.Users.Where(x => t.Contains(x.UserId)).Select(x => new
                    {
                        userId = x.UserId,
                        userName = x.UserName,
                    }).ToListAsync();
                    return leaders;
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
        public static async Task<object> getOfficeTeamByYear(JObject json)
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
        /// 获取处室列表
        /// </summary>
        /// <param name="json"></param>
        /// <param name="userIds"></param>
        /// <returns></returns>
        public List<Office> GetOffices(JObject json, List<Guid> userIds)
        {
            dynamic js = json;
            Guid? officeId = js.officeId;//处室id
            Guid? userId = js.userId;//用户id
            using (var db = new NingBoServeContext()) 
            {
                if (userId.HasValue)
                {
                    userIds = userIds.Where(s => s == userId).ToList();
                }
                var officeIds = db.Users.Where(u => userIds.Contains(u.UserId)).ToList().Select(x => x.UserOffice).ToList();
                if (officeId.HasValue)
                {
                    //从处室id反算用户列表
                    officeIds = officeIds.Where(s =>s==officeId).ToList();
                }
                var officeDataList = db.Offices.Where(o => officeIds.Contains(o.OfficeId)).ToList();
                return officeDataList;
            }

        }
    }
}
