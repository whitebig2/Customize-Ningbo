using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 带队领导
    /// </summary>
    public class ActionLeadersDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ActionLeadersDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 添加修改专项行动带队领导数据
        /// </summary>
        /// <param name="leaders">单条</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> AddOrUpdateSpecialAction(ActionLeaders leaders)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    ActionLeaders i = null;
                    var rowState = "upd";
                    i = (from u in db.ActionLeaderss
                         where u.ActionLeadersId == leaders.ActionLeadersId
                         select u).FirstOrDefault();
                    if (i == null)
                    {
                        i = new ActionLeaders();
                        rowState = "add";
                    }
                    i.ActionLeadersId = leaders.ActionLeadersId;//行动带队领导id
                    i.ActionLeadersActionId = leaders.ActionLeadersActionId;//关联行动id
                    i.ActionLeadersUserId = leaders.ActionLeadersUserId;//关联用户id
                    i.ActionLeadersUserOldName = leaders.ActionLeadersUserOldName;//关联用户id
                    if (rowState == "add") db.ActionLeaderss.Add(i);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = leaders };
            }

            #region back
            //try
            //{
            //    using (var db = new NingBoServeContext())
            //    {
            //        ActionLeaders i = null;

            //        if (rowState == "add") i = new ActionLeaders();
            //        else i = await (from u in db.ActionLeaderss
            //                        where u.ActionLeadersId == leaders.ActionLeadersId
            //                        select u).FirstOrDefaultAsync();
            //        i.ActionLeadersId = leaders.ActionLeadersId;//行动带队领导id
            //        i.ActionLeadersActionId = leaders.ActionLeadersActionId;//关联行动id
            //        i.ActionLeadersUserId = leaders.ActionLeadersUserId;//关联用户id

            //        if (rowState == "add") db.ActionLeaderss.Add(i);

            //        await db.SaveChangesAsync();
            //        return true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return new { msg = ex.Message, start = false, info = leaders };
            //}
            #endregion
        }

        /// <summary>
        /// 删除行动记录关联带队领导
        /// </summary>
        /// <param name="actionId">行动记录id</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> DeleteActionLeadersByActionId(Guid actionId)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var List = db.ActionLeaderss.Where(l => l.ActionLeadersActionId == actionId).ToList();
                    if (List.Count()>0)
                    {
                        db.ActionLeaderss.RemoveRange(List);
                    }
                    //foreach (var item in List)
                    //{
                    //    //var d = new ActionLeaders() { ActionLeadersActionId = item.id };
                    //    //db.ActionLeaderss.Attach(d);
                    //    db.ActionLeaderss.Remove(item);
                    //}
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = actionId };
            }
        }
    }
}
