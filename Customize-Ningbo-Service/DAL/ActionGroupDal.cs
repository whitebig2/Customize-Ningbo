using Customize_Ningbo_Service.Models.DataModels;
using Customize_Ningbo_Service.Models.Tool;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 专项行动分组处理类
    /// </summary>
    public class ActionGroupDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ActionGroupDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }


        /// <summary>
        /// 添加更新专项行动分组表基本要求
        /// </summary>
        /// <param name="json">
        /// {*year:年份,*requirement:基本要求}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> AddOrUpdateActionGroup(JObject json)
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
                    //当年份数据不存在时，新增一个空的专项行动分组，存在时，进行修改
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
        /// 添加更新专项行动分组详情
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:组别id(new),*name:组别名,*year:年份,leaders:[{*rowState:add添加upd更新,*id:队领导id(new),*userId:用户id}],office:[{*rowState:add添加upd更新,*id:处室绑定分组id(new),*officeId:处室id}]}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> AddOrUpdateActionGroupTeam(JObject json)
        {
            try
            {
                dynamic js = json;
                string rstate = js.rowState;
                Guid id = js.id;
                int year = js.year;
                //排序字段由前端传递
                int sort = js.sort;
                Guid groupId;
                JArray leaders = js.leaders;
                JArray office = js.office;

                using (var db = new NingBoServeContext())
                {
                    int thisYear = DateTime.Now.Year;
                    //目前要求历年不可更改
                    if (year != thisYear && rstate == "upd")
                    {
                        return "历年内容不可更新";
                    };
                    //获取年份分组信息，当当年不存在时，新增一个当年分组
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

                    //分组详情

                    ActionGroupTeam i = null;
                    if (rstate == "add") i = new ActionGroupTeam();
                    else i = await (from a in db.ActionGroupTeams
                                    where a.ActionGroupTeamId == id
                                    select a).FirstOrDefaultAsync();

                    i.ActionGroupTeamId = id;
                    i.ActionGroupTeamGroup = groupId;
                    i.ActionGroupTeamName = js.name;
                    i.ActionGroupTeamCreateTime = DateTime.Now;
                    i.ActionGroupTeamSort = sort;

                    if (rstate == "add") db.ActionGroupTeams.Add(i);

                    //分组带队领导数据处理，逻辑暂时没看懂
                    await DataHelper.ProcessSubItems(from d in db.TeamLeaders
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

                    //分组关联处室数据处理，逻辑暂时没看懂
                    await DataHelper.ProcessSubItems(from d in db.OfficeTeams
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
        public async Task<object> getActionGroupTeamList(JObject json)
        {
            try
            {
                dynamic js = json;
                int year = js.year;
                using (var db = new NingBoServeContext())
                {
                    //查询年份分组信息，并按名称排序
                    var t = await (from ag in db.ActionGroups
                                   where ag.ActionGroupYear == year
                                   select new
                                   {
                                       year = ag.ActionGroupYear,
                                       requirement = ag.ActionGroupRequirement,
                                       //分组记录
                                       teams = db.ActionGroupTeams.Where(at => at.ActionGroupTeamGroup == ag.ActionGroupId)
                                       //.OrderBy.OrderBy(at => at.ActionGroupTeamName)
                                       .OrderBy(at=>at.ActionGroupTeamSort).ThenBy(at => at.ActionGroupTeamName).ThenBy(at=>at.ActionGroupTeamCreateTime)
                                       .Select(at => new
                                       {
                                           teamId = at.ActionGroupTeamId,
                                           teamName = at.ActionGroupTeamName,
                                           sort=at.ActionGroupTeamSort,
                                           leaders = db.TeamLeaders.Where(x => x.TeamLearderTeam == at.ActionGroupTeamId)
                                           .Select(x => new
                                           {
                                               id = x.TeamLeaderId,
                                               userId = x.TeamLeaderUser,
                                               userName = db.Users.Where(y => y.UserId == x.TeamLeaderUser).Select(y => y.UserName).FirstOrDefault()
                                           }).ToList(),//关联带队领导信息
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
                                                      }).ToList()//关联处室信息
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

    }
}
