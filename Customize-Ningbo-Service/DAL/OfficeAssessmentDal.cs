using Customize_Ningbo_Service.Models.DataModels;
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
    /// 目标分处理类
    /// </summary>
    public class OfficeAssessmentDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public OfficeAssessmentDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }


        /// <summary>
        /// 执法评估目标分
        /// </summary>
        /// <param name="json">
        /// {*year:年份,team:组别id,office:处室id}
        /// </param>
        /// <returns>
        /// {teamId:组别id,teamName:组别名,offices:[{officeId:处室id,officeName:处室名,specialNum:专项目标分,classicCaseNum:典型案例分值,classicCaseQuantity:典型案例个数,directCaseQuantity:直查案件个数,userItem:[{userId:用户id,userName:用户名,userNumber:个人目标分}]}]}
        /// </returns>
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
                    //因为数据分散在多个表中，所以夺标关联获取数据，当数据量过大之时，考虑改成先过滤再关联
                    //还缺少处室目标分，需要关联专项行动中的绩效要求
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
                                          userId =(Guid?) oui.UserId,
                                          userName = oui.UserName==null?null :oui.UserName,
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
                    //对数据按组别进行分类
                    var olist = list.GroupBy(x => new { x.teamId, x.teamName }).Select(x => new
                    {
                        x.Key.teamId,
                        x.Key.teamName,
                        //处室对应数据，按处室分类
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
                            officeTotal = y.Sum(x => x.userNumber) + y.Key.specialNum + y.Key.classicCaseNum,//处室目标分合计，各个处室内人员目标分合计+专项分+典型案例分
                            userTotal = y.Sum(x => x.userNumber) == 0 ? null : y.Sum(x => x.userNumber),//处室内个人目标分合计
                            userItem = y.Select(z => new
                            {
                                z.userId,
                                z.userName,
                                z.userNumber
                            }).ToList()//个人目标分详情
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
        public async Task<object> updateOfficeAssessment(JObject json)
        {
            try
            {
                dynamic js = json;
                int? year = js.year ?? DateTime.Now.Year;
                JArray offices = js.offices;

                string rstate = "upd";//更新处室分组详情标记
                string rstate2 = "upd";//更新个人目标分标记

                using (var db = new NingBoServeContext())
                {

                    foreach (JObject j in offices)
                    {
                        //修改处室目标基础信息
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


                        //便利修改该处室下的人员目标分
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
                            rstate2 = "upd";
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
    }
}
