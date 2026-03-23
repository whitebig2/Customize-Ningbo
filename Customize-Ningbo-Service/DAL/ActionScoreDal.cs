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
    /// 专项行动打分类
    /// </summary>
    public class ActionScoreDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ActionScoreDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 添加修改专项行动打分数据
        /// </summary>
        /// <param name="score">单条打分记录</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> AddOrUpdateSpecialAction( ActionScore score)
        {
            try
            {
                //需要测试验证
                using (var db = new NingBoServeContext())
                {
                    var rowState = "upd";
                    ActionScore i = null;
                    i = (from u in db.ActionScores
                         where u.ActionScoreId == score.ActionScoreId
                               select u).FirstOrDefault();
                    if (i==null)
                    {
                        i = new ActionScore();
                        i.ActionScoreCreateTime = DateTime.Now;//创建时间
                        rowState = "add";
                    }
                    else
                    {
                        i.ActionScoreUpdateTime = DateTime.Now;//更新时间
                    }

                    i.ActionScoreActionGroupTeamId = score.ActionScoreActionGroupTeamId;//专项行动关联行动分组id
                    //-----因历史记录需要留底，所以所有关联信息，都做入库，除专项计划外   2022-03-01
                    i.ActionScoreActionGroupTeamName = score.ActionScoreActionGroupTeamName;//打分时，专项行动分组分组名称
                    i.ActionScoreActionId = score.ActionScoreActionId;//专项行动关联id 
                    i.ActionScoreId = score.ActionScoreId;//打分记录id
                    i.ActionScoreTarget = score.ActionScoreTarget;//专项行动绩效要求（目标分）
                    i.ActionScoreReality = score.ActionScoreReality;//专项行动绩效分（实际分）
                  

                    if (rowState == "add") db.ActionScores.Add(i);
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message,start=false,info=score };
            }

            #region back
            //try
            //{
            //    using (var db = new NingBoServeContext())
            //    {
            //        ActionScore i = null;


            //        if (rowState == "add") i = new ActionScore();
            //        else i = await (from u in db.ActionScores
            //                        where u.ActionScoreId == score.ActionScoreId
            //                        select u).FirstOrDefaultAsync();

            //        i.ActionScoreActionGroupTeamId = score.ActionScoreActionGroupTeamId;//专项行动关联行动分组id
            //        i.ActionScoreActionId = score.ActionScoreActionId;//专项行动关联id
            //        i.ActionScoreId = score.ActionScoreId;//打分记录id
            //        i.ActionScoreTarget = score.ActionScoreTarget;//专项行动绩效要求（目标分）
            //        i.ActionScoreReality = score.ActionScoreReality;//专项行动绩效分（实际分）

            //        //当新增时，创建入库时间，当修改时，调整修改时间
            //        if (rowState == "add") i.ActionScoreCreateTime = DateTime.Now;//创建时间
            //        else i.ActionScoreUpdateTime = DateTime.Now;//更新时间

            //        if (rowState == "add") db.ActionScores.Add(i);

            //        await db.SaveChangesAsync();
            //        return true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return new { msg = ex.Message, start = false, info = score };
            //}
            #endregion
        }


    }
}
