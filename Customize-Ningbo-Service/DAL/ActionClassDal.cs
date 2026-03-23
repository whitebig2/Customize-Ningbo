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
    /// 专项行动处理类（专项现场检查（稽查）计划）
    /// </summary>
    public class ActionClassDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ActionClassDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #region 专项行动计划

        /// <summary>
        /// 添加专项行动计划
        /// </summary>
        /// <param name="json">
        /// {*rowState:add添加upd更新,*id:专项id(new),*year:年份,*name:专项名,*type:1-12对应月份、13其他、14日常交办,user:负责人id}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> AddOrUpdateActionClassPlan(JObject json)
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
        /// {year:年份（不传默认当年）}
        /// </param>
        /// <returns>
        /// [{type:1-12对应月份、13其他、14日常交办,items:[{id:专项id,name:专项名,userId:负责人id,userName:负责人名称}]}]
        /// </returns>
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
                    //对数据按类别进行分组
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


    }
}
